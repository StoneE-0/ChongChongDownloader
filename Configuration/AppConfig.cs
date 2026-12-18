using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using static CCDownloader.Configuration.AppState;

namespace CCDownloader.Configuration {
    internal class AppConfig {
        public string OutputFolder { get; set; } = @".\output";
        public string Language { get; set; } = "en-US";
        public void CopyFrom(AppConfig other) {
            OutputFolder = other.OutputFolder;
            Language = other.Language;
        }
        public void WriteToFile(string filePath) {
            var dir = Path.GetDirectoryName(filePath);
            if(!string.IsNullOrEmpty(dir)) {
                Directory.CreateDirectory(dir);
            }
            File.WriteAllText(
                filePath,
                JsonSerializer.Serialize<AppConfig>(this, DefaultJsonOptions),
                encoding
            );
        }
        public static AppConfig ReadFromFile(string filePath) {
            var dir = Path.GetDirectoryName(filePath);
            if(!string.IsNullOrEmpty(dir)) {
                Directory.CreateDirectory(dir);
            }
            if(!File.Exists(filePath)) {
                return new AppConfig();
            }
            try {
                var text = File.ReadAllText(filePath, Encoding.UTF8);
                return JsonSerializer.Deserialize<AppConfig>(text, DefaultJsonOptions) ?? new AppConfig();
            } catch {
                return new AppConfig();
            }
        }
        public AppConfig Clone() {
            return new AppConfig() {
                OutputFolder = this.OutputFolder,
                Language = this.Language
            };
        }
    }
}
