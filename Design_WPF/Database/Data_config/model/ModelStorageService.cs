using Bonding_Vision.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Data_config.model
{
    public static class ModelStorageService
    {
        public static void Save(string filePath,
                        IEnumerable<ModelConfig> models,
                        ModelConfig currentModel)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("filePath is null");

            string folder = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(folder) && !Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var data = new ModelFileData
            {
                Models = models?.ToList() ?? new List<ModelConfig>(),
                CurrentModelId = currentModel?.Id
            };

            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(filePath, json);

            // update runtime
            ModelRuntimeStore.SetModels(data.Models);
            ModelRuntimeStore.SetCurrentModel(currentModel);
        }

        public static List<ModelConfig> Load(string filePath)
        {
            if (!File.Exists(filePath))
            {
                ModelRuntimeStore.SetModels(new List<ModelConfig>());
                ModelRuntimeStore.ClearCurrentModel();
                return new List<ModelConfig>();
            }

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                ModelRuntimeStore.SetModels(new List<ModelConfig>());
                ModelRuntimeStore.ClearCurrentModel();
                return new List<ModelConfig>();
            }

            var data = JsonConvert.DeserializeObject<ModelFileData>(json)
                       ?? new ModelFileData();

            ModelRuntimeStore.SetModels(data.Models);

            // 🔥 restore current model
            if (data.CurrentModelId != null)
            {
                var current = data.Models
                    .FirstOrDefault(x => x.Id == data.CurrentModelId);

                ModelRuntimeStore.SetCurrentModel(current);
            }
            else
            {
                ModelRuntimeStore.ClearCurrentModel();
            }

            return data.Models;
        }
    }
}
