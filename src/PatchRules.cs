using System.Text;
using System.Text.RegularExpressions;

namespace LbrPatcher;

// Pure transformation: no disk or network access. Latin-1 is used as a reversible
// byte-to-character mapping, so untouched lines (including their line endings) survive.
internal static class PatchRules
{
    internal static readonly string[] Names = ["Body.def", "Bodyconv.def", "mobtypes.txt"];
    private static readonly (int Id, int Lbr)[] Main =
        [(9,9),(10,7),(11,3),(19,3),(20,4),(28,5),(40,9),(43,11),(46,63),
         (62,14),(67,70),(74,18),(76,27),(77,19),
         (124,20),(125,21),(126,21),(148,23),(152,26),
         (154,28),(181,67),(182,30),(189,31),(798,63)];
    private static readonly (int Id, int Lbr)[] Mounts =
        [(122,200),(132,68),(187,201),(188,202),(791,203)];
    private static readonly (int Id, string Body, int Hue)[] MainMappings =
        [(11,"28",1401),(19,"28",1402),(20,"28",1153),(40,"10",1110),
         (43,"9",1152),(46,"12,59",1106),(105,"12",1402),(62,"60,61",1810),(67,"4",1401),(74,"39",1652),
         (77,"8",91),(124,"400",33772),(125,"400",33770),(126,"400",33770),
         (148,"50",1625),(152,"70",1653),(154,"3",1402),
         (181,"17",1432),(182,"17",1645),(189,"7",1106),(798,"59",1107)];
    private static readonly (int Id, string Body, int Hue)[] MountMappings =
        [(122,"228",1153),(132,"228",2116),(187,"210",52),(188,"210",52),(791,"220",11)];

    private static string Decode(byte[] bytes)
    {
        if (bytes.Contains((byte)0)) throw new InvalidDataException("Unexpected binary or UTF-16 definition file.");
        return Encoding.Latin1.GetString(bytes);
    }
    private static Regex Line(string pattern) => new("(?m)^" + pattern + "(?=\\r?$)", RegexOptions.CultureInvariant);
    private const string End = @"[ \t]*(?:#[^\r\n]*)?";
    private static string ReplaceOne(string text, string pattern, string replacement, string label)
    {
        var regex = Line(pattern);
        if (regex.Matches(text).Count != 1)
            throw new InvalidDataException($"Unexpected or missing entry: {label}. Restore clean client files before patching.");
        return regex.Replace(text, replacement);
    }
    private static void Count(string text, string pattern, int expected, string label)
    {
        if (Line(pattern).Matches(text).Count != expected)
            throw new InvalidDataException($"Unexpected or duplicate entry: {label}.");
    }
    private static void Mapping(string text, int id, string body, int hue)
    {
        Count(text, $@"[ \t]*{id}[ \t]+\{{{body.Replace(",", @",[ \t]*")}\}}[ \t]+{hue}" + End, 1, $"Body.def {id}");
        Count(text, $@"[ \t]*{id}[ \t]+[^\r\n]*", 1, $"Body.def {id}");
    }
    private static string Redirect(string text, int id, string original)
    {
        Count(text, $@"[ \t]*{id}[ \t]+[^\r\n]*", 1, $"Bodyconv.def {id}");
        // Some clean baselines already use the original Daemon and Giant Spider art.
        // Accept only this exact known legacy state, not arbitrary redirects.
        if ((id == 9 || id == 28) &&
            Line($@"[ \t]*{id}(?:[ \t]+-1){{5}}" + End).IsMatch(text))
            return text;
        return ReplaceOne(text, $@"([ \t]*{id}[ \t]+){original}({End})", "${1}-1\t-1\t-1\t-1\t-1${2}", $"Bodyconv.def {id}");
    }
    internal static Dictionary<string,byte[]> Build(IReadOnlyDictionary<string,byte[]> baseline, bool main, bool mounts)
    {
        var result = Names.ToDictionary(n => n, n => baseline[n].ToArray());
        if (!main && !mounts) return result;
        string bd = Decode(baseline[Names[0]]), bc = Decode(baseline[Names[1]]), mt = Decode(baseline[Names[2]]);
        if (main)
        {
            foreach (var (id, body, hue) in MainMappings) Mapping(bd, id, body, hue);
            foreach (var (id, lbr) in Main) bc = Redirect(bc, id, $@"{lbr}(?:[ \t]+-1){{4}}");
            bc = Redirect(bc, 832, @"-1[ \t]+-1[ \t]+-1[ \t]+145[ \t]+-1");
            // Fire gargoyle: original legacy alias and classification, not the later UOP override.
            Count(bc, @"[ \t]*130[ \t]+[^\r\n]*", 0, "active Bodyconv.def 130");
            Count(bd, @"[ \t]*130[ \t]+[^\r\n]*", 0, "active Body.def 130");
            bd = ReplaceOne(bd, @"[ \t]*#[ \t]*(130[ \t]+\{4\}[ \t]+1652" + End + ")", "$1", "legacy Body.def 130");
            Count(bd, @"[ \t]*#?[ \t]*832[ \t]+[^\r\n]*", 0, "existing Body.def 832");
            string eol = bd.Contains("\r\n") ? "\r\n" : "\n";
            bd += (bd.EndsWith('\n') ? "" : eol) + "832 {5} 1652" + eol;
            // Evil Mages: human equipment layers are rendered only with the human classification.
            // Keep the original flags (0); do not attempt to enable paperdolls.
            foreach (int id in new[] { 124, 125, 126 })
            {
                Count(mt, $@"[ \t]*{id}[ \t]+[^\r\n]*", 1, $"mobtypes.txt {id}");
                mt = ReplaceOne(mt, $@"([ \t]*{id}[ \t]+)MONSTER([ \t]+0{End})", "${1}HUMAN${2}", $"mobtypes.txt {id}");
            }
            Count(mt, @"[ \t]*130[ \t]+[^\r\n]*", 1, "active mobtypes.txt 130");
            mt = ReplaceOne(mt, @"[ \t]*#[ \t]*(130[ \t]+MONSTER[ \t]+8" + End + ")", "$1", "legacy mobtypes.txt 130");
            mt = ReplaceOne(mt, @"([ \t]*130[ \t]+MONSTER[ \t]+10000" + End + ")", "# $1", "modern mobtypes.txt 130");
            Count(mt, @"[ \t]*189[ \t]+[^\r\n]*", 1, "mobtypes.txt 189");
            mt = ReplaceOne(mt, @"([ \t]*189[ \t]+MONSTER[ \t]+)10000(" + End + ")", "${1}0${2}", "mobtypes.txt 189");
            Count(mt, @"[ \t]*832[ \t]+[^\r\n]*", 1, "mobtypes.txt 832");
            mt = ReplaceOne(mt, @"([ \t]*832[ \t]+MONSTER[ \t]+)10008([ \t]+0" + End + ")", "${1}8${2}", "mobtypes.txt 832");
        }
        if (mounts)
        {
            foreach (var (id, body, hue) in MountMappings) Mapping(bd,id,body,hue);
            foreach (var (id,lbr) in Mounts) bc = Redirect(bc,id,$@"{lbr}(?:[ \t]+-1){{4}}");
        }
        result[Names[0]] = Encoding.Latin1.GetBytes(bd);
        result[Names[1]] = Encoding.Latin1.GetBytes(bc);
        result[Names[2]] = Encoding.Latin1.GetBytes(mt);
        return result;
    }
}
