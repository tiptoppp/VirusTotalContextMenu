using System.Diagnostics;
using System.Text;
using Newtonsoft.Json.Linq;
using VirusTotalNet;
using VirusTotalNet.Exceptions;
using VirusTotalNet.ResponseCodes;
using VirusTotalNet.Results;

namespace VirusTotalContextMenu;

public static class Program
{
    private const string FileType = "*"; // file type to register
    private const string KeyName = "VirusTotalContextMenu"; // context menu name in the registry
    private const string MenuText = "VirusTotal Scan"; // context menu text

    public static async Task Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        if (args.Length == 0)
        {
            if (FileShellExtension.IsRegistered(FileType, KeyName))
            {
                if (MessageBox.Show("VirusTotal Context Menu is currently registered.\nUnregister it?", "VirusTotal Context Menu Registration", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    FileShellExtension.Unregister(FileType, KeyName);
                    WriteSuccess($"The '{KeyName}' shell extension was unregistered.");
                }
            }
            else
            {
                if (MessageBox.Show("VirusTotal Context Menu is currently not registered.\nRegister it?", "VirusTotal Context Menu Registration", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bool showPrompt = MessageBox.Show("Do you want a confirmation popup showing scan results before opening the browser?\n\nYes: Show popup first\nNo: Open browser directly", "Browser Opening Mode", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
                    string command = showPrompt ? $"\"{Environment.ProcessPath}\" \"%L\" --prompt" : $"\"{Environment.ProcessPath}\" \"%L\"";
                    FileShellExtension.Register(FileType, KeyName, MenuText, command, Environment.ProcessPath!);
                    WriteSuccess($"The '{KeyName}' shell extension was registered.");
                }
            }
        }
        else
        {
            try
            {
                bool showPrompt = args.Length > 1 && args[1] == "--prompt";
                await VirusScanFile(args[0], showPrompt);
            }
            catch (Exception e)
            {
                WriteError($"Unknown error happened: {e.Message}");
            }
        }
    }

    private static void OpenUrl(string url, string prompt, bool showPrompt)
    {
        if (showPrompt && MessageBox.Show(prompt, "Open in Browser?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            return;

        using Process? p = Process.Start(new ProcessStartInfo
        {
            FileName = url,
            UseShellExecute = true
        });
    }

    private static void WriteError(string error) => MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    private static void WriteSuccess(string message) => MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private static async Task VirusScanFile(string filePath, bool showPrompt)
    {
        string path = Path.Combine(Path.GetDirectoryName(Environment.ProcessPath)!, "appsettings.json");

        JObject jObj = JObject.Parse(await File.ReadAllTextAsync(path));
        string? key = jObj.GetValue("apikey")?.ToString();

        if (string.IsNullOrWhiteSpace(key) || key.Length != 64)
        {
            WriteError("Invalid API key. Did you remember to change appsettings.json?");
            return;
        }

        using VirusTotal virusTotal = new VirusTotal(key);
        virusTotal.UseTLS = true;

        FileInfo info = new FileInfo(filePath);

        if (!info.Exists)
            return;

        // Check if the file has been scanned before.
        FileReport? report = await virusTotal.GetFileReportAsync(info);

        if (report == null || report.ResponseCode != FileReportResponseCode.Present)
        {
            try
            {
                ScanResult result = await virusTotal.ScanFileAsync(info);

                if (string.IsNullOrEmpty(result.MD5) || result.ScanId.Length < 66)
                {
                    WriteError($"Invalid scan ID received from VirusTotal: {result.ScanId}");
                    return;
                }

                string timestamp = result.ScanId.Split('-').Last();
                string analysisId = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{result.MD5}:{timestamp}"));
                OpenUrl($"https://www.virustotal.com/gui/file-analysis/{analysisId}", "File new to VirusTotal. Open in browser?", showPrompt);
            }
            catch (RateLimitException)
            {
                MessageBox.Show("Virus Total limits the number of calls you can make to 4 calls each 60 seconds.", "Rate Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SizeLimitException)
            {
                MessageBox.Show("Virus Total limits the filesize to 32 MB.", "Size Limitation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception e)
            {
                WriteError($"Unknown error happened: {e.Message}");
            }
        }
        else
        {
            if (string.IsNullOrEmpty(report.Permalink))
                WriteError("No permalink associated with the file. Cannot open URL.");
            else
                OpenUrl(report.Permalink, $"Results: {report.Positives}/{report.Total} positive hits.\nLast scanned: {report.ScanDate:dd MMM yyyy} ({(DateTime.Now - report.ScanDate).Days} days ago).\nOpen in browser?", showPrompt);
        }
    }
}
