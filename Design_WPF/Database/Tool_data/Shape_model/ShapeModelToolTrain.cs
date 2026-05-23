using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Database.Tool_data.Shape_model
{
    public class ShapeModelToolTrain : ToolTrainBase
    {
        private double _threshold_Max;
        [Category("Parameter")]
        [DisplayName("Threshold Max")]
        public double Threshold_Max
        {
            get => _threshold_Max;
            set
            {
                if (_threshold_Max != value)
                {
                    _threshold_Max = value;
                    OnPropertyChanged();
                }
            }
        }
        private double _threshold_Min;
        [Category("Parameter")]
        [DisplayName("Threshold Min")]
        public double Threshold_Min
        {
            get => _threshold_Min;
            set
            {
                if (_threshold_Min != value)
                {
                    _threshold_Min = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
