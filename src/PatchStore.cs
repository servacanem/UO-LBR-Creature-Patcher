using System.Security.Cryptography;
using System.Text.Json;

namespace LbrPatcher;

internal sealed record PatchState(Dictionary<string,string> Original, Dictionary<string,string> Current, bool Main, bool Mounts);
internal static class PatchStore
{
    internal const string BackupName = "UO-LBR-Patcher-Backup";
    private const string StateName = "state.json";
    private static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data));
    private static Dictionary<string,string> Hashes(Dictionary<string,byte[]> data) => data.ToDictionary(p => p.Key, p => Hash(p.Value));
    private static Dictionary<string,byte[]> Read(string folder) => PatchRules.Names.ToDictionary(n => n, n => File.ReadAllBytes(Path.Combine(folder,n)));
    private static void Verify(Dictionary<string,byte[]> files, Dictionary<string,string> expected, string message)
    {
        if (PatchRules.Names.Any(n => !expected.TryGetValue(n,out var h) || Hash(files[n]) != h))
            throw new InvalidDataException(message);
    }
    private static PatchState Load(string backup) => JsonSerializer.Deserialize<PatchState>(File.ReadAllText(Path.Combine(backup,StateName))) ?? throw new InvalidDataException("Invalid backup manifest.");
    private static byte[] StateBytes(PatchState state) => JsonSerializer.SerializeToUtf8Bytes(state,new JsonSerializerOptions { WriteIndented = true });
    private static void RejectLink(string path)
    {
        if ((File.Exists(path) || Directory.Exists(path)) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException($"Symbolic links and junctions are not supported: {path}");
    }
    private static void CheckFolder(string folder)
    {
        if (!Directory.Exists(folder)) throw new DirectoryNotFoundException("Select the Classic Client installation directory.");
        foreach (var n in PatchRules.Names) RejectLink(Path.Combine(folder,n));
        var backup = Path.Combine(folder,BackupName);
        RejectLink(backup);
        foreach (var n in PatchRules.Names.Append(StateName)) RejectLink(Path.Combine(backup,n));
    }
    internal static PatchState? Inspect(string folder)
    {
        CheckFolder(folder);
        var current = Read(folder);
        var backup = Path.Combine(folder,BackupName);
        if (!Directory.Exists(backup)) return null;
        var state = Load(backup);
        Verify(Read(backup),state.Original,"Backup integrity check failed. No files changed.");
        Verify(current,state.Current,"Client files changed since the last patch (possibly an official update). No files changed. See README for recovery.");
        return state;
    }
    internal static string Apply(string folder, bool main, bool mounts, bool restoreOnly = false)
    {
        CheckFolder(folder);
        var backup = Path.Combine(folder,BackupName);
        var lockPath = Path.Combine(folder,".uo-lbr-patcher.lock");
        RejectLink(lockPath);
        using var guard = new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None,1,FileOptions.DeleteOnClose);
        var current = Read(folder);
        bool existing = Directory.Exists(backup);
        if (restoreOnly && !existing) throw new InvalidOperationException("No backup exists yet.");
        var state = existing ? Load(backup) : new PatchState(Hashes(current),Hashes(current),false,false);
        var original = existing ? Read(backup) : current;
        Verify(original,state.Original,"Backup integrity check failed. No files changed.");
        Verify(current,state.Current,"Client files changed since the last patch. No files changed. See README for recovery.");
        var target = PatchRules.Build(original,main,mounts);
        if (!existing)
        {
            if (!main && !mounts) return "No patches selected; nothing to change.";
            // Stage the complete backup before exposing it as an available backup.
            string staging = backup + ".new-" + Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(staging);
            try
            {
                foreach (var n in PatchRules.Names) File.WriteAllBytes(Path.Combine(staging,n),original[n]);
                File.WriteAllBytes(Path.Combine(staging,StateName),StateBytes(state));
                Directory.Move(staging,backup);
            }
            finally { if (Directory.Exists(staging)) Directory.Delete(staging,true); }
        }
        var next = new PatchState(state.Original,Hashes(target),main,mounts);
        var oldStateBytes = File.ReadAllBytes(Path.Combine(backup,StateName));
        var changed = PatchRules.Names.Where(n => !current[n].SequenceEqual(target[n])).ToArray();
        var written = new List<string>();
        try
        {
            Verify(Read(folder),state.Current,"Client files changed during preparation. No files changed.");
            foreach (var n in changed)
            {
                AtomicWrite(Path.Combine(folder,n),target[n]);
                written.Add(n);
            }
            AtomicWrite(Path.Combine(backup,StateName),StateBytes(next));
        }
        catch (Exception failure)
        {
            var errors = new List<string>();
            foreach (var n in written)
            {
                try { AtomicWrite(Path.Combine(folder,n),current[n]); }
                catch (Exception ex) { errors.Add(n + ": " + ex.Message); }
            }
            try { if (!File.ReadAllBytes(Path.Combine(backup,StateName)).SequenceEqual(oldStateBytes)) AtomicWrite(Path.Combine(backup,StateName),oldStateBytes); }
            catch (Exception ex) { errors.Add("manifest: " + ex.Message); }
            if (errors.Count > 0) throw new IOException("Rollback incomplete. Preserve the backup and seek help: " + string.Join("; ",errors),failure);
            throw;
        }
        return $"Classic creatures: {(main ? "on" : "off")} | Pre-final mountables: {(mounts ? "on" : "off")}\r\nChanged: {(changed.Length == 0 ? "none" : string.Join(", ",changed))}\r\nBackup: {backup}";
    }
    private static void AtomicWrite(string path, byte[] bytes)
    {
        string temporary = path + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { stream.Write(bytes); stream.Flush(true); }
            File.Move(temporary,path,true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}
