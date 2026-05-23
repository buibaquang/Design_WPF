using Design_WPF.Database.Tool_data.Roi_Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Database.Tool_data
{
    public class FindCircleToolConfig : ToolConfigBase
    {
        private double _minRadius;
        private double _maxRadius;
        private double _length;
        private RoiData _roi = new RoiData();

        public double MinRadius
        {
            get => _minRadius;
            set
            {
                if (_minRadius != value)
                {
                    _minRadius = value;
                    OnPropertyChanged();
                }
            }
        }

        public double MaxRadius
        {
            get => _maxRadius;
            set
            {
                if (_maxRadius != value)
                {
                    _maxRadius = value;
                    OnPropertyChanged();
                }
            }
        }

        public double Length
        {
            get => _length;
            set
            {
                if (_length != value)
                {
                    _length = value;
                    OnPropertyChanged();
                }
            }
        }

        public RoiData ROI
        {
            get => _roi;
            set
            {
                if (_roi != value)
                {
                    _roi = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
