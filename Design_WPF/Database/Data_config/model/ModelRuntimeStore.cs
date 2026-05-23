using Bonding_Vision.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Data_config.model
{
    public static class ModelRuntimeStore
    {
        public static ObservableCollection<ModelConfig> Models { get; private set; }
            = new ObservableCollection<ModelConfig>();

        public static ModelConfig CurrentModel { get; private set; }

        public static void SetModels(IEnumerable<ModelConfig> models)
        {
            Models = new ObservableCollection<ModelConfig>(
                models ?? Enumerable.Empty<ModelConfig>());
        }

        public static void SetCurrentModel(ModelConfig model)
        {
            CurrentModel = model;
        }

        public static void ClearCurrentModel()
        {
            CurrentModel = null;
        }

        public static ModelConfig GetById(Guid id)
        {
            return Models.FirstOrDefault(x => x.Id == id);
        }
    }
}
