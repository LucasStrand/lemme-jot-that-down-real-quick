using System.Diagnostics;
using System.Text;
using Wox.Plugin;

namespace JotitPlugin;

public class Main : IPlugin, IPluginI18n
{
    public static string PluginID => "7C3E8A1F4B2D4E6A9F0C1D2E3F4A5B6C";

    private PluginInitContext? _context;

    public string Name => "jotit";

    public string Description => "Append a line to the eureka README";

    public string GetTranslatedPluginTitle() => Name;

    public string GetTranslatedPluginDescription() => Description;

    public void Init(PluginInitContext context)
    {
        _context = context;
    }

    public List<Result> Query(Query query)
    {
        var raw = query?.RawQuery ?? "";
        if (!raw.StartsWith("input://", StringComparison.Ordinal))
            return [];

        var text = Extract(raw);
        var icon = IconPath();
        if (text.Length == 0)
        {
            return
            [
                new Result
                {
                    Title = "input://\"text\"",
                    SubTitle = "Text to append to the eureka README",
                    IcoPath = icon,
                    Score = 10000,
                    Action = _ => false,
                },
            ];
        }

        return
        [
            new Result
            {
                Title = text,
                SubTitle = "Append to the eureka README",
                IcoPath = icon,
                Score = 10000,
                Action = _ => Jot(raw),
            },
        ];
    }

    private bool Jot(string raw)
    {
        var dir = Path.GetDirectoryName(typeof(Main).Assembly.Location);
        if (string.IsNullOrEmpty(dir))
        {
            Show("jotit plugin folder is missing");
            return false;
        }

        var exe = Path.Combine(dir, "jotit.exe");
        if (!File.Exists(exe))
        {
            Show("jotit.exe is not next to the plugin");
            return false;
        }

        var psi = new ProcessStartInfo
        {
            FileName = exe,
            Arguments = Quote(raw),
            WorkingDirectory = dir,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
        };

        using var process = Process.Start(psi);
        if (process == null)
        {
            Show("could not start jotit");
            return false;
        }

        var errTask = process.StandardError.ReadToEndAsync();
        var outTask = process.StandardOutput.ReadToEndAsync();
        if (!process.WaitForExit(30000))
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
            }

            Show("jotit timed out");
            return false;
        }

        if (process.ExitCode == 0)
            return true;

        var err = errTask.GetAwaiter().GetResult().Trim();
        if (err.Length == 0)
            err = outTask.GetAwaiter().GetResult().Trim();
        Show(err.Length == 0 ? "jotit failed" : err);
        return false;
    }

    private void Show(string message)
    {
        _context?.API.ShowMsg("jotit", message, string.Empty, false);
    }

    private string IconPath()
    {
        var dir = _context?.CurrentPluginMetadata.PluginDirectory;
        if (string.IsNullOrEmpty(dir))
            return "Images\\jotit.dark.png";
        return Path.Combine(dir, "Images", "jotit.dark.png");
    }

    internal static string Extract(string raw)
    {
        var text = raw.Trim();
        const string prefix = "input://";
        if (text.StartsWith(prefix, StringComparison.Ordinal))
            text = text[prefix.Length..].Trim();
        if (text.Length >= 2 && text[0] == '"' && text[^1] == '"')
            text = text[1..^1];
        try
        {
            return Uri.UnescapeDataString(text);
        }
        catch (UriFormatException)
        {
            return text;
        }
    }

    internal static string Quote(string value)
    {
        var builder = new StringBuilder();
        builder.Append('"');
        var slashes = 0;
        foreach (var ch in value)
        {
            if (ch == '\\')
            {
                slashes++;
                continue;
            }

            if (ch == '"')
            {
                builder.Append('\\', (slashes * 2) + 1);
                builder.Append('"');
                slashes = 0;
                continue;
            }

            if (slashes > 0)
            {
                builder.Append('\\', slashes);
                slashes = 0;
            }

            builder.Append(ch);
        }

        if (slashes > 0)
            builder.Append('\\', slashes * 2);
        builder.Append('"');
        return builder.ToString();
    }
}
