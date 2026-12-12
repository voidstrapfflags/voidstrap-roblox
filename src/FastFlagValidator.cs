using System.Text.Json;

namespace VoidstrapTools;

public static class FastFlagValidator
{
    private static readonly string[] ValidPrefixes =
        { "FFlag", "DFFlag", "FInt", "DFInt", "FString", "DFString", "FLog" };

    public static List<string> ValidateJson(string jsonText)
    {
        var issues = new List<string>();
        using var doc = JsonDocument.Parse(jsonText);
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            issues.Add("Root FastFlag document must be a JSON object");
            return issues;
        }

        bool preferVulkan = false;
        bool preferD3d11 = false;

        foreach (var prop in doc.RootElement.EnumerateObject())
        {
            if (!ValidPrefixes.Any(p => prop.Name.StartsWith(p, StringComparison.Ordinal)))
            {
                issues.Add($"Unrecognized FastFlag prefix: {prop.Name}");
            }
            if (prop.Name == "FFlagDebugGraphicsPreferVulkan" && prop.Value.ToString().Equals("True", StringComparison.OrdinalIgnoreCase))
                preferVulkan = true;
            if (prop.Name == "FFlagDebugGraphicsPreferD3D11" && prop.Value.ToString().Equals("True", StringComparison.OrdinalIgnoreCase))
                preferD3d11 = true;
            if (prop.Name == "DFIntTaskSchedulerTargetFps" && int.TryParse(prop.Value.ToString(), out int fps))
            {
                if (fps < 30 || fps > 999)
                    issues.Add($"DFIntTaskSchedulerTargetFps={fps} outside sane 30..999 range");
            }
        }

        if (preferVulkan && preferD3d11)
        {
            issues.Add("Conflicting renderer flags: Vulkan and D3D11 cannot both be True");
        }
        return issues;
    }
}
