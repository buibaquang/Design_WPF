using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace WPF_study.UI.UI_camera
{
    public class CameraLayoutSettings
    {
        public int CameraCount { get; set; } = 4;
        public int MaxCamerasPerRow { get; set; } = 3;

        public static void SaveToFile(string filePath, CameraLayoutSettings settings)
        {
            string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        public static CameraLayoutSettings LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                return new CameraLayoutSettings();

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new CameraLayoutSettings();

            return JsonConvert.DeserializeObject<CameraLayoutSettings>(json)
                   ?? new CameraLayoutSettings();
        }
    }
}
