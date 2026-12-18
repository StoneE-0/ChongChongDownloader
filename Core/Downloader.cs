using System;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

using HtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace CCDownloader.Core {
    internal class Downloader: IDisposable {
        const string ROOT_URL = "https://www.gangqinpu.com";

        readonly string _outputFolder;

        readonly ChromeDriver _driver;
        readonly ChromeDriverService _service;

        public event Action<int, string> StateChanged;
        public event Action<int> ProgressChanged;

        public Downloader(string outputFolder) {
            _outputFolder = outputFolder;

            var options = new ChromeOptions();
            options.AddArgument("--headless");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--accept-language=zh-TW");

            _service = ChromeDriverService.CreateDefaultService();
            _service.HideCommandPromptWindow = true;

            _driver = new ChromeDriver(_service, options);
        }

        static async Task<string> GetSrc(string link, CancellationToken ct) {
            using var client = new HttpClient();

            var html = await client.GetStringAsync(link, ct);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var iframe = doc.DocumentNode.SelectSingleNode("//iframe[@id='ai-score']");

            return iframe?.GetAttributeValue("src", null);
        }

        string SavePageAsPDF(string url, string suffix, CancellationToken ct) {
            _driver.Navigate().GoToUrl(url);
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                @"
                    (function(){
                        'use strict';

                        if(!document.referrer){
                            location.href += '';
                        }

                        var style = document.createElement('style');
                        style.innerHTML =
                            '.print{display:none!important}';

                        document.head.appendChild(style);

                    })();
                "
            );

            var wait = new WebDriverWait(
                _driver,
                TimeSpan.FromSeconds(15)
            );

            wait.Until(
                d => {
                    if(ct.IsCancellationRequested) {
                        return true;
                    }
                    var result = ((IJavaScriptExecutor)d).ExecuteAsyncScript(@"
                        const done = arguments[0];

                        const svg = document.querySelector('svg');

                        if (!svg) {
                            done(false);
                            return;
                        }

                        let last = svg.innerHTML;
                        let count = 0;

                        const timer = setInterval(
                            () => {
                                const current = svg.innerHTML;

                                if(current === last){
                                    count++;
                                }
                                else{
                                    count = 0;
                                    last = current;
                                }

                                if(count >= 5){
                                    clearInterval(timer);
                                    done(true);
                                }

                            },
                            200
                        );
                    ");

                    return result is bool b && b;
                }
            );

            var elements = wait.Until(d =>
                d.FindElements(
                    By.XPath("//*[name()='text' and @text-anchor='middle']")
                )
            );
            if(elements.Count == 0){
                return "Unknown";
            }

            var title = elements[0].Text.Trim();

            var folder = Path.Combine(_outputFolder, title);

            Directory.CreateDirectory(folder);

            var fileName = Regex.Replace(
                $"{title}{suffix}.pdf",
                "[\\\\/:*?\"<>|]",
                "_"
            );


            var parameters = new Dictionary<string, object> {
                ["paperWidth"] = 8.27,
                ["paperHeight"] = 11.69,
                ["marginTop"] = 0,
                ["marginBottom"] = 0,
                ["marginLeft"] = 0,
                ["marginRight"] = 0,
                ["printBackground"] = true,
                ["landscape"] = false
            };


            var result = _driver.ExecuteCdpCommand(
                "Page.printToPDF",
                parameters
            );

            var dict = (Dictionary<string, object>)result;

            var base64 = dict["data"].ToString();


            File.WriteAllBytes(
                Path.Combine(folder, fileName),
                Convert.FromBase64String(base64)
            );

            base64 = null;
            dict = null;

            return title;
        }
        async Task Download(IReadOnlyList<(string, bool, bool)> scores, CancellationToken ct) {
            var finish = 0;
            var total = scores.Sum(t => Convert.ToInt32(t.Item2) + Convert.ToInt32(t.Item3));

            void UpdateProgress() {
                ProgressChanged?.Invoke(total == 0 ? 100 : finish * 100 / total);
            }

            for(var index = 0; index < scores.Count; index++) {
                ct.ThrowIfCancellationRequested();

                var (score, staff, numeric) = scores[index];

                var curr = 0;
                var count = Convert.ToInt32(staff) + Convert.ToInt32(numeric);

                StateChanged?.Invoke(index, $"下載中(0 / {count})");

                var url = string.Empty;

                if(
                    Regex.IsMatch(
                        score,
                        @"^https:\/\/www\.gangqinpu\.com\/cchtml\/\d+\.htm$"
                    )
                ) {
                    url = score;
                } else if(Regex.IsMatch(score, @"^\d+$")) {
                    url = $"{ROOT_URL}/cchtml/{score}.htm";
                } else {
                    finish += count;
                    UpdateProgress();

                    StateChanged?.Invoke(index, "網址格式錯誤");
                    continue;
                }

                var src = await GetSrc(url, ct);

                if(src == null) {
                    finish += count;
                    UpdateProgress();

                    StateChanged?.Invoke(index, "失敗");
                    continue;
                }

                var pdfUrl = ROOT_URL + src;

                if(staff) {
                    ct.ThrowIfCancellationRequested();

                    SavePageAsPDF(pdfUrl, "-五線譜", ct);

                    curr++;
                    finish++;

                    StateChanged?.Invoke(index, $"下載中({curr} / {count})");
                    UpdateProgress();
                }

                if(numeric) {
                    ct.ThrowIfCancellationRequested();

                    SavePageAsPDF(
                        pdfUrl.Replace("jianpuMode=0", "jianpuMode=1"),
                        "-簡譜",
                        ct
                    );

                    curr++;
                    finish++;

                    StateChanged?.Invoke(index, $"下載中({curr} / {count})");
                    UpdateProgress();
                }

                StateChanged?.Invoke(index, "已完成");
            }

            ProgressChanged?.Invoke(100);
        }
        public Task StartAsync(IReadOnlyList<(string, bool, bool)> scores, CancellationToken ct) {
            return Task.Run(async () => await Download(scores, ct), ct);
        }

        public void Dispose() {
            try {
                _driver?.Quit();
            } catch {}

            try {
                _driver?.Dispose();
            } catch {}


            try {
                _service?.Dispose();
            } catch { }
        }
    }
}
