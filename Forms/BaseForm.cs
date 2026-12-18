using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CCDownloader.Language;

namespace CCDownloader.Forms {
    public class BaseForm: Form, ILanguageAware {
        public BaseForm() {
            LanguageManager.LanguageChanged += OnLanguageChanged;
        }

        private void OnLanguageChanged(object sender, EventArgs e) {
            if(IsDisposed){
                return;
            }

            this.ApplyLanguage();
        }

        public virtual void ApplyLanguage() {}

        protected override void OnLoad(EventArgs e) {
            base.OnLoad(e);

            if(!DesignMode) {
                this.ApplyLanguage();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e) {
            LanguageManager.LanguageChanged -= OnLanguageChanged;

            base.OnFormClosed(e);
        }
    }
}
