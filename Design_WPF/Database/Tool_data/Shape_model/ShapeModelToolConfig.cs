using Design_WPF.Database.Tool_data.Roi_Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Database.Tool_data.Shape_model
{
    public class ShapeModelToolConfig : ToolConfigBase
    {
        private double _angleStart;
        [Category("Parameter")]
        [DisplayName("Angle Start")]
        public double Angle_Start
        {
            get => _angleStart;
            set
            {
                if (_angleStart != value)
                {
                    _angleStart = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _angleExtent;
        [Category("Parameter")]
        [DisplayName("Angle Extent")]
        public double Angle_extent
        {
            get => _angleExtent;
            set
            {
                if (_angleExtent != value)
                {
                    _angleExtent = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _minScore = 0.2;
        [Category("Parameter")]
        [DisplayName("Min Score")]
        public double Min_score
        {
            get => _minScore;
            set
            {
                if (_minScore != value)
                {
                    _minScore = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _numMatched;
        [Category("Parameter")]
        [DisplayName("Num Matched")]
        public double Num_matched
        {
            get => _numMatched;
            set
            {
                if (_numMatched != value)
                {
                    _numMatched = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _maxOverlap = 0.55;
        [Category("Parameter")]
        [DisplayName("Max Overlap")]
        public double Max_overlap
        {
            get => _maxOverlap;
            set
            {
                if (_maxOverlap != value)
                {
                    _maxOverlap = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _numLevel;
        [Category("Parameter")]
        [DisplayName("Num Level")]
        public double Num_level
        {
            get => _numLevel;
            set
            {
                if (_numLevel != value)
                {
                    _numLevel = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _greediness = 0.7;
        [Category("Parameter")]
        [DisplayName("Greediness")]
        public double Greediness
        {
            get => _greediness;
            set
            {
                if (_greediness != value)
                {
                    _greediness = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _showRoi;
        [Category("Indicator")]
        [DisplayName("Show ROI")]
        public bool show_roi
        {
            get => _showRoi;
            set
            {
                if (_showRoi != value)
                {
                    _showRoi = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _showLimitRoi;
        [Category("Indicator")]
        [DisplayName("Show Limit ROI")]
        public bool show_limit_roi
        {
            get => _showLimitRoi;
            set
            {
                if (_showLimitRoi != value)
                {
                    _showLimitRoi = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _showText;
        [Category("Indicator")]
        [DisplayName("Show Text")]
        public bool show_text
        {
            get => _showText;
            set
            {
                if (_showText != value)
                {
                    _showText = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _useLostMaster;
        [Category("Judgment")]
        [DisplayName("Check lost data")]
        public bool Use_lost_master
        {
            get => _useLostMaster;
            set
            {
                if (_useLostMaster != value)
                {
                    _useLostMaster = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
