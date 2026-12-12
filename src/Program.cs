using VoidstrapTools;

string path = args.Length > 0 ? args[0] : "configs/voidstrap_flags.json";
if (!File.Exists(path))
{
    Console.Error.WriteLine($"Preset not found: {path}");
    return 1;
}

var issues = FastFlagValidator.ValidateJson(File.ReadAllText(path));
if (issues.Count == 0)
{
    Console.WriteLine($"Voidstrap FastFlags OK: {path}");
    return 0;
}

foreach (var err in issues)
    Console.Error.WriteLine($"[WARN] {err}");
return 2;
