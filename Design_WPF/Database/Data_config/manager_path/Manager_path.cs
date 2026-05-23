//using Ama_Actro_HousingCorrosion.SysConfig;
using DevExpress.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bonding_Vision.Manager_path
{
    public static class Manager_path
    {
        //public static string path_manager = SYSTEM_VARS.MODELS_PATH;
        public static string path_manager = "C:\\Data_base_vision_DB\\Model";
        public static string path_Camera_Qty = "C:\\Data_base_vision_DB\\Model\\Camera_qty.json";
        public static string _logSettingJsonPath = "C:\\Data_base_vision_DB\\Model\\Log_vision_setting.json";
        public static string _modelJsonPath = "C:\\Data_base_vision_DB\\Model\\_modelJsonPath.json";
        public static string path_communication = "C:\\Data_base_vision_DB\\Communication";
        public static void Creat_path(string NameFolder) 
        {
            DirectoryInfo Dir = new DirectoryInfo(NameFolder);
            if (!Dir.Exists)
            {
                Dir.Create();
            }
        }
    }
}
