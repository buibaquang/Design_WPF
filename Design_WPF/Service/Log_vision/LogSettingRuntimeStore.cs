using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Log_vision
{
    public static class LogSettingRuntimeStore
    {
        public static LogSettingConfig Current { get; private set; } 
            = new LogSettingConfig();
        public static void Set(LogSettingConfig config)
        {
            Current = config ?? new LogSettingConfig();
        }
        public static void Clear()
        {
            Current = new LogSettingConfig();
        }
    }
}
