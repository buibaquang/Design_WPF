using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Log_vision
{
    public static class LogSettingStorageService
    {
        public static void Save(string filePath, LogSettingConfig config)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("filePath is null or empty.", nameof(filePath));

            string folder = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(folder) && !Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string json = JsonConvert.SerializeObject(config ?? new LogSettingConfig(), Formatting.Indented);
            File.WriteAllText(filePath, json);

            LogSettingRuntimeStore.Set(config);
        }

        public static LogSettingConfig Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("filePath is null or empty.", nameof(filePath));

            if (!File.Exists(filePath))
            {
                var empty = new LogSettingConfig();
                LogSettingRuntimeStore.Set(empty);
                return empty;
            }

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                var empty = new LogSettingConfig();
                LogSettingRuntimeStore.Set(empty);
                return empty;
            }

            var config = JsonConvert.DeserializeObject<LogSettingConfig>(json)
                         ?? new LogSettingConfig();

            LogSettingRuntimeStore.Set(config);
            return config;
        }

    }
}
