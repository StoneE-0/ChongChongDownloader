using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CCDownloader.Language;
using Microsoft.Win32;

namespace CCDownloader.Services {
    internal static class ChromeDriverUpdater {
        static string GetChromeVersion() {
            var registryPaths = new string[]{
                @"HKEY_CURRENT_USER\Software\Google\Chrome\BLBeacon",
                @"HKEY_LOCAL_MACHINE\Software\Google\Chrome\BLBeacon",
                @"HKEY_LOCAL_MACHINE\Software\WOW6432Node\Google\Chrome\BLBeacon"
            };
            foreach(var path in registryPaths) {
                var version = Registry.GetValue(path, "version", null) as string;
                if(!string.IsNullOrEmpty(version)) {
                    return version;
                }
            }
            return string.Empty;
        }
        static int GetChromeDriverMajorVersion(string exe) {
            if(!File.Exists(exe)) {
                return -1;
            }

            var psi = new ProcessStartInfo {
                FileName = exe,
                Arguments = "--version",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try {
                using var p = Process.Start(psi);
                if(p == null) {
                    return -1;
                }

                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();

                if(string.IsNullOrWhiteSpace(output)) {
                    return -1;
                }

                var parts = output.Split(' ');
                foreach(var part in parts) {
                    if(int.TryParse(part.Split('.')[0], out var major)){
                        return major;
                    }
                }
            } catch {
                return -1;
            }
            return -1;
        }

        public static async Task<bool> UpdateChromeDriver(
            string DriverDir,
            IProgress<double> progress = null,
            IProgress<string> messages = null,
            CancellationToken ct = default
        ) {
            using var client = new HttpClient() {
                Timeout = TimeSpan.FromSeconds(15)
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");
            messages?.Report(LanguageManager.Get("ChromeDriver_Checking"));
            var GetVerSuccess = int.TryParse(
                GetChromeVersion().Split('.')[0], out int ChromeMVer
            );
            if(!GetVerSuccess) {
                progress?.Report(100d);
                messages?.Report(LanguageManager.Get("ChromeDriver_ChromeVersionFailed"));
                return false;
            }
            var json = string.Empty;
            try {
                json = await client.GetStringAsync(
                    "https://googlechromelabs.github.io/chrome-for-testing/known-good-versions-with-downloads.json",
                    ct
                );
            } catch {
                messages?.Report(LanguageManager.Get("ChromeDriver_VersionInfoFailed"));
                return false;
            }

            var driverVer = string.Empty;

            using(JsonDocument doc = JsonDocument.Parse(json)) {
                driverVer = doc.RootElement.GetProperty("versions").EnumerateArray().Select(
                    v => v.GetProperty("version").GetString()
                ).Where(
                    v => v.StartsWith($"{ChromeMVer}.")
                ).LastOrDefault() ?? "";
            }

            if(driverVer == string.Empty) {
                messages?.Report(
                    string.Format(
                        LanguageManager.Get("ChromeDriver_NotFound"),
                        ChromeMVer
                    )
                );
                return false;
            }
            var driverEXE = Path.Combine(DriverDir, "chromedriver-win64", "chromedriver.exe");
            if(File.Exists(driverEXE)) {
                var currDriverMVer = GetChromeDriverMajorVersion(driverEXE);
                if(currDriverMVer == ChromeMVer) {
                    progress?.Report(100d);
                    messages?.Report(LanguageManager.Get("ChromeDriver_AlreadyAvailable"));
                    await Task.Delay(100 , ct);
                    //messages?.Report(LanguageManager.Get("ChromeDriver_UpdateCompleted"));
                    return true;
                }
            }

            var url = $"https://storage.googleapis.com/chrome-for-testing-public/{driverVer}/win64/chromedriver-win64.zip";

            Directory.CreateDirectory(DriverDir);
            messages?.Report(LanguageManager.Get("ChromeDriver_Downloading"));
            var zipPath = Path.Combine(DriverDir, "chromedriver.zip");
            using(
                var response = await client.GetAsync(
                    url, 
                    HttpCompletionOption.
                    ResponseHeadersRead, ct
                )
            ) {
                response.EnsureSuccessStatusCode();
                var totalBytes = response.Content.Headers.ContentLength ?? -1L;
                var canReportProgress = totalBytes != -1 && progress != null;

                using var contentStream = await response.Content.ReadAsStreamAsync(ct);
                using var fileStream = new FileStream(
                    zipPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    8192,
                    true
                );

                var totalRead = 0L;
                var buffer = new byte[8192];
                int read;
                while((read = await contentStream.ReadAsync(buffer, 0, buffer.Length, ct)) > 0) {
                    await fileStream.WriteAsync(buffer, 0, read, ct);
                    totalRead += read;
                    if(canReportProgress) {
                        progress?.Report(
                            Math.Min(100d, totalRead * 100d / totalBytes)
                        );
                    }
                }
            }
            messages?.Report(LanguageManager.Get("ChromeDriver_DownloadCompleted"));
            await Task.Delay(200, ct);

            messages?.Report(LanguageManager.Get("ChromeDriver_Extracting"));

            // temp
            var extractDir = Path.Combine(DriverDir, "chromedriver-win64");
            var tempDir = Path.Combine(DriverDir, "chromedriver-win64.tmp");

            if(Directory.Exists(tempDir)) {
                Directory.Delete(tempDir, true);
            }

            ZipFile.ExtractToDirectory(zipPath, tempDir);

            var extractedDir = Path.Combine(tempDir, "chromedriver-win64");

            if(!Directory.Exists(extractedDir)) {
                throw new DirectoryNotFoundException("ChromeDriver 解壓縮失敗");
            }

            if(Directory.Exists(extractDir)) {
                Directory.Delete(extractDir, true);
            }

            Directory.Move(extractedDir, extractDir);
            Directory.Delete(tempDir, true);

            File.Delete(zipPath);

            await Task.Delay(100, ct);

            messages?.Report(LanguageManager.Get("ChromeDriver_ExtractCompleted"));
            progress?.Report(100d);
            await Task.Delay(50, ct);
            messages?.Report(LanguageManager.Get("ChromeDriver_UpdateCompleted"));
            return true;
        }
    }
}
