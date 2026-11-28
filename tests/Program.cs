using System.Text;
using LbrPatcher;

// Synthetic fixtures only; no game files are distributed.
var mappings = new[] {"11 {28} 1401","19 {28} 1402","20 {28} 1153","40 {10} 1110","43 {9} 1152","62 {60, 61} 1810","67 {4} 1401","74 {39} 1652","77 {8} 91","148 {50} 1625","152 {70} 1653","154 {3} 1402","181 {17} 1432","182 {17} 1645","189 {7} 1106","124 {400} 33772","125 {400} 33770","126 {400} 33770","798 {59} 1107","105 {12} 1402","46 {12, 59} 1106","#130 {4} 1652","122 {228} 1153","132 {228} 2116","187 {210} 52","188 {210} 52","791 {220} 11","174 {30} 2418"};
var pairs = new (int,int)[]{(9,9),(10,7),(11,3),(19,3),(20,4),(28,5),(40,9),(43,11),(62,14),(67,70),(74,18),(76,27),(77,19),(148,23),(152,26),(154,28),(181,67),(182,30),(189,31),(124,20),(125,21),(126,21),(798,63),(46,63),(122,200),(132,68),(187,201),(188,202),(791,203),(174,66),(192,200)};
var original = new Dictionary<string,byte[]> {
 ["Body.def"] = Encoding.Latin1.GetBytes(string.Join("\r\n",mappings)+"\r\n"),
 ["Bodyconv.def"] = Encoding.Latin1.GetBytes(string.Join("\r\n",pairs.Select(p=>$"{p.Item1}\t{p.Item2}\t-1\t-1\t-1\t-1"))+"\r\n832\t-1\t-1\t-1\t145\t-1 # Phoenix\r\n#130 17 -1 -1 -1\r\n"),
 ["mobtypes.txt"] = Encoding.Latin1.GetBytes("124\tMONSTER\t0\r\n125 MONSTER 0 # mage\r\n126\tMONSTER\t0\r\n# 130\tMONSTER\t8\r\n189\tMONSTER\t10000\r\n832\tMONSTER\t10008\t0 # Phoenix\r\n130\tMONSTER\t10000 # Modern\r\n# byte preservation: \u00e9\n")
};
void Assert(bool condition,string what) { if (!condition) throw new Exception(what); }
// Regression: clean baselines may already have Daemon and Giant Spider redirects disabled.
var legacy = original.ToDictionary(p => p.Key, p => p.Value.ToArray());
string legacyBc = Encoding.Latin1.GetString(legacy["Bodyconv.def"])
    .Replace("9\t9\t-1\t-1\t-1\t-1\r\n", "#9\t9\t-1\t-1\t-1\t-1\r\n9  -1 -1 -1 -1 -1 # existing legacy\r\n")
    .Replace("28\t5\t-1\t-1\t-1\t-1\r\n", "#28\t5\t-1\t-1\t-1\t-1\r\n28\t-1\t-1\t-1\t-1\t-1\r\n");
legacy["Bodyconv.def"] = Encoding.Latin1.GetBytes(legacyBc);
var legacyPatched = PatchRules.Build(legacy,true,true);
string legacyResult = Encoding.Latin1.GetString(legacyPatched["Bodyconv.def"]);
Assert(legacyResult.Contains("9  -1 -1 -1 -1 -1 # existing legacy\r\n"),"Existing daemon entry changed");
Assert(legacyResult.Contains("28\t-1\t-1\t-1\t-1\t-1\r\n"),"Existing spider entry changed");
Assert(legacyResult.Contains("10\t-1\t-1\t-1\t-1\t-1\r\n"),"Other redirects not patched");
var invalid = legacy.ToDictionary(p => p.Key, p => p.Value.ToArray());
invalid["Bodyconv.def"] = Encoding.Latin1.GetBytes(legacyBc.Replace("9  -1 -1 -1 -1 -1 # existing legacy", "9  99 -1 -1 -1 -1"));
bool invalidRefused = false;
try { PatchRules.Build(invalid,true,false); } catch (InvalidDataException) { invalidRefused = true; }
Assert(invalidRefused,"Unexpected Daemon redirect was accepted");
invalid["Bodyconv.def"] = Encoding.Latin1.GetBytes(legacyBc + "9 -1 -1 -1 -1 -1\r\n");
invalidRefused = false;
try { PatchRules.Build(invalid,true,false); } catch (InvalidDataException) { invalidRefused = true; }
Assert(invalidRefused,"Duplicate active Daemon redirect was accepted");
// Refuse unrecognized changes to the newly selected bodies.
foreach (var (name, oldLine, newLine) in new[]{
    ("Bodyconv.def", "798\t63\t-1\t-1\t-1\t-1", "798\t64\t-1\t-1\t-1\t-1"),
    ("Body.def", "124 {400} 33772", "124 {400} 0"),
    ("Body.def", "46 {12, 59} 1106", "46 {12, 59} 0"),
    ("Body.def", "105 {12} 1402", "105 {12} 0"),
    ("Bodyconv.def", "46\t63\t-1\t-1\t-1\t-1", "46\t64\t-1\t-1\t-1\t-1"),
    ("mobtypes.txt", "124\tMONSTER\t0", "124\tMONSTER\t10000")})
{
    var changed = original.ToDictionary(p => p.Key, p => p.Value.ToArray());
    changed[name] = Encoding.Latin1.GetBytes(Encoding.Latin1.GetString(changed[name]).Replace(oldLine,newLine));
    bool rejected = false;
    try { PatchRules.Build(changed,true,false); } catch (InvalidDataException) { rejected = true; }
    Assert(rejected,"Unexpected new creature entry was accepted: "+name);
}
string legacyDirectory = Path.Combine(Path.GetTempPath(),"lbr-legacy-test-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(legacyDirectory);
try {
    foreach (var (name,bytes) in legacy) File.WriteAllBytes(Path.Combine(legacyDirectory,name),bytes);
    foreach (var (main,mounts) in new[]{(true,false),(true,true),(false,true),(false,false)}) {
        PatchStore.Apply(legacyDirectory,main,mounts);
        var expected = PatchRules.Build(legacy,main,mounts);
        foreach (var n in PatchRules.Names) Assert(File.ReadAllBytes(Path.Combine(legacyDirectory,n)).SequenceEqual(expected[n]),"Legacy baseline configuration mismatch: "+n);
    }
    PatchStore.Apply(legacyDirectory,false,false,true);
    foreach (var n in PatchRules.Names) Assert(File.ReadAllBytes(Path.Combine(legacyDirectory,n)).SequenceEqual(legacy[n]),"Legacy baseline restore not exact: "+n);
} finally { Directory.Delete(legacyDirectory,true); }
string directory=Path.Combine(Path.GetTempPath(),"lbr-test-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
try {
 foreach(var (name,bytes) in original) File.WriteAllBytes(Path.Combine(directory,name),bytes);
 foreach(var (main,mounts) in new[]{(true,false),(true,true),(false,true),(false,false),(true,true),(false,false)}) {
  PatchStore.Apply(directory,main,mounts);
  var expected=PatchRules.Build(original,main,mounts);
  foreach(var n in PatchRules.Names) Assert(File.ReadAllBytes(Path.Combine(directory,n)).SequenceEqual(expected[n]),"File mismatch: "+n);
  string bc=Encoding.Latin1.GetString(expected["Bodyconv.def"]);
  Assert(bc.Contains(main?"9\t-1\t-1\t-1\t-1\t-1":"9\t9\t-1\t-1\t-1\t-1"),"Main flag");
  Assert(bc.Contains(mounts?"122\t-1\t-1\t-1\t-1\t-1":"122\t200\t-1\t-1\t-1\t-1"),"Mount flag");
  Assert(bc.Contains("174\t66\t-1\t-1\t-1\t-1") && bc.Contains("192\t200\t-1\t-1\t-1\t-1"),"Excluded bodies changed");
  foreach (var (id,lbr) in new[]{(124,20),(125,21),(126,21),(798,63),(46,63)}) {
   string expectedLine = main ? $"{id}\t-1\t-1\t-1\t-1\t-1\r\n" : $"{id}\t{lbr}\t-1\t-1\t-1\t-1\r\n";
   Assert(bc.Contains(expectedLine),"New creature redirect: "+id);
  }
  string bd=Encoding.Latin1.GetString(expected["Body.def"]);
  Assert(bd.Contains("46 {12, 59} 1106\r\n") && bd.Contains("105 {12} 1402\r\n") && bd.Contains("798 {59} 1107\r\n") && bd.Contains("124 {400} 33772\r\n") && bd.Contains("125 {400} 33770\r\n") && bd.Contains("126 {400} 33770\r\n"),"Legacy aliases changed");
  string mt=Encoding.Latin1.GetString(expected["mobtypes.txt"]);
  string classification = main ? "HUMAN" : "MONSTER";
  Assert(mt.Contains($"124\t{classification}\t0\r\n"),"Evil Mage 124 classification");
  Assert(mt.Contains($"125 {classification} 0 # mage\r\n"),"Evil Mage 125 classification/comment");
  Assert(mt.Contains($"126\t{classification}\t0\r\n"),"Evil Mage 126 classification");
  Assert(mt.Contains(main?"832\tMONSTER\t8\t0":"832\tMONSTER\t10008\t0"),"Phoenix flag");
 }
 foreach(var n in PatchRules.Names) Assert(File.ReadAllBytes(Path.Combine(directory,n)).SequenceEqual(original[n]),"Restore not exact");
 File.AppendAllText(Path.Combine(directory,"Body.def"),"# external change");
 bool refused=false; try { PatchStore.Apply(directory,true,true); } catch(InvalidDataException) { refused=true; }
 Assert(refused,"External edit not rejected");
 File.WriteAllBytes(Path.Combine(directory,"Body.def"),original["Body.def"]);
 File.AppendAllText(Path.Combine(directory,PatchStore.BackupName,"Body.def"),"# corruption");
 refused=false; try { PatchStore.Apply(directory,false,false,true); } catch(InvalidDataException) { refused=true; }
 Assert(refused,"Backup corruption not rejected");
 Console.WriteLine("All patch/restore configuration and integrity tests passed.");
} finally { Directory.Delete(directory,true); }
