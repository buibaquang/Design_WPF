using Design_WPF.Database.Tool_data.Blob;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Database.Tool_data.Shape_model
{
    public class ShapeModelParameterPanelViewModel
    {
        public ShapeModelToolConfig ShapeModelConfig { get; set; }
        public ShapeModelToolTrain ShapeModelTrain { get; set; }
        public ToolVision Tool { get; set; }
    }
}
