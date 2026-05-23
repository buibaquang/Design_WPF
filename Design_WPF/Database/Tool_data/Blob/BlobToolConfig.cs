using Design_WPF.Database.Tool_data.Roi_Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Database.Tool_data
{
    public class BlobToolConfig : ToolConfigBase
    {
        private double _thresholdMin;
        private double _thresholdMax;
        private double _minArea;
        private double _maxArea;
        private RoiData _roi = new RoiData();
        [DisplayName("Threshold Min")]
        public double ThresholdMin
        {
            get => _thresholdMin;
            set
            {
                if (_thresholdMin != value)
                {
                    _thresholdMin = value;
                    OnPropertyChanged();
                }
            }
        }
        [DisplayName("Threshold Max")]
        public double ThresholdMax
        {
            get => _thresholdMax;
            set
            {
                if (_thresholdMax != value)
                {
                    _thresholdMax = value;
                    OnPropertyChanged();
                }
            }
        }
        [DisplayName("Min Area")]
        public double MinArea
        {
            get => _minArea;
            set
            {
                if (_minArea != value)
                {
                    _minArea = value;
                    OnPropertyChanged();
                }
            }
        }
        [DisplayName("Max Area")]
        public double MaxArea
        {
            get => _maxArea;
            set
            {
                if (_maxArea != value)
                {
                    _maxArea = value;
                    OnPropertyChanged();
                }
            }
        }
        [Browsable(false)]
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
