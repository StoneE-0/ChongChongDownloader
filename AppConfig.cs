using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCDownloader {
    internal class AppConfig {
        public string OutputFolder { get; set; } = @".\output";
        public int EnableMultiThread { get; set; } = 0;
        public void CopyFrom(AppConfig other) {
            OutputFolder = other.OutputFolder;
            EnableMultiThread = other.EnableMultiThread;
        }
        public AppConfig Clone() {
            return new AppConfig() {
                OutputFolder = this.OutputFolder,
                EnableMultiThread = this.EnableMultiThread
            };
        }
    }
}
