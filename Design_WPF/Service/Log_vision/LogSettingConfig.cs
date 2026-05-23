using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Log_vision
{
    public class LogSettingConfig
    {
        public string SavePath { get; set; }
        public string FileFormat { get; set; }
        public bool NGSave { get; set; }
        public bool OKSave { get; set; }
        public bool LostMasterSave { get; set; }
    }
}
