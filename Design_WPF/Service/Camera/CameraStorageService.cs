using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Design_WPF.Camera
{
    public static class CameraStorageService
    {
        public static void Save(string filePath, IEnumerable<CameraItem> cameras, int countPerRow)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("filePath is null or empty.", nameof(filePath));

            string folder = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(folder) && !Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var data = new CameraStorageData
            {
                Cameras = cameras?.ToList() ?? new List<CameraItem>(),
                Count_per_row = countPerRow > 0 ? countPerRow : 1
            };

            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(filePath, json);

            CameraRuntimeStore.SetData(data.Cameras, data.Count_per_row);
        }

        public static CameraStorageData Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("filePath is null or empty.", nameof(filePath));

            if (!File.Exists(filePath))
            {
                var emptyData = new CameraStorageData();
                CameraRuntimeStore.SetData(emptyData.Cameras, emptyData.Count_per_row);
                return emptyData;
            }

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                var emptyData = new CameraStorageData();
                CameraRuntimeStore.SetData(emptyData.Cameras, emptyData.Count_per_row);
                return emptyData;
            }

            var data = JsonConvert.DeserializeObject<CameraStorageData>(json)
                       ?? new CameraStorageData();

            if (data.Cameras == null)
                data.Cameras = new List<CameraItem>();

            if (data.Count_per_row <= 0)
                data.Count_per_row = 1;

            CameraRuntimeStore.SetData(data.Cameras, data.Count_per_row);
            return data;
        }
    }
}
