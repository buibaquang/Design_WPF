using Bonding_Vision.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Data_config.model
{
    public class ModelFileData
    {
        public Guid? CurrentModelId { get; set; }
        public List<ModelConfig> Models { get; set; } = new List<ModelConfig>();
    }
}
