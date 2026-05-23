using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Database.Tool_data.Blob
{
    public class BlobToolSpec : ToolSpecBase
    {
        private double _normalSize=0;
        private double _upperDeviation=0;
        private double _lowerDeviation = 0;
        private double _maximumSize = 0;
        private double _minimumSize = 0;

        [DisplayName("Normal Size")]
        public double NormalSize
        {
            get => _normalSize;
            set
            {
                if (_normalSize != value)
                {
                    _normalSize = value;
                    OnPropertyChanged();
                }
            }
        }

        [DisplayName("Upper Deviation")]
        public double UpperDeviation
        {
            get => _upperDeviation;
            set
            {
                if (_upperDeviation != value)
                {
                    _upperDeviation = value;
                    OnPropertyChanged();
                }
            }
        }

        [DisplayName("Lower Deviation")]
        public double LowerDeviation
        {
            get => _lowerDeviation;
            set
            {
                if (_lowerDeviation != value)
                {
                    _lowerDeviation = value;
                    OnPropertyChanged();
                }
            }
        }

        [DisplayName("Maximum Size")]
        public double MaximumSize
        {
            get => _maximumSize;
            set
            {
                if (_maximumSize != value)
                {
                    _maximumSize = value;
                    OnPropertyChanged();
                }
            }
        }

        [DisplayName("Minimum Size")]
        public double MinimumSize
        {
            get => _minimumSize;
            set
            {
                if (_minimumSize != value)
                {
                    _minimumSize = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
