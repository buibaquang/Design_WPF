using Design_WPF.Database.Tool_data;
using Design_WPF.Database.Tool_data.Roi_Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Design_WPF
{
    public class ToolVision : INotifyPropertyChanged
    {
        private int _index;
        private string _name;
        private bool _isSelected;
        private ToolType _toolType;
        private ToolConfigBase _config;

        private ToolSpecBase _spec;
        public ToolSpecBase Spec
        {
            get => _spec;
            set
            {
                if (_spec != value)
                {
                    _spec = value;
                    OnPropertyChanged();
                }
            }
        }
        private ToolTrainBase _trainModel;
        public ToolTrainBase TrainModel
        {
            get => _trainModel;
            set
            {
                if (_trainModel != value)
                {
                    _trainModel = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Index
        {
            get => _index;
            set
            {
                if (_index != value)
                {
                    _index = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public ToolType ToolType
        {
            get => _toolType;
            set
            {
                if (_toolType != value)
                {
                    _toolType = value;
                    OnPropertyChanged();
                }
            }
        }

        public ToolConfigBase Config
        {
            get => _config;
            set
            {
                if (_config != value)
                {
                    _config = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<ToolVision> Children { get; set; } = new ObservableCollection<ToolVision>();

        public ImageSource Icon { get; set; }

        public TurnSnap ParentTurnSnap { get; set; }

        public ObservableCollection<RoiData> RoiItems { get; set; } =
        new ObservableCollection<RoiData>();

        public ObservableCollection<RoiData> LimitRoiItems { get; set; } =
            new ObservableCollection<RoiData>();

        public ObservableCollection<RoiData> MaskRoiItems { get; set; } =
            new ObservableCollection<RoiData>();

        private RoiData _selectedRoi;
        public RoiData SelectedRoi
        {
            get => _selectedRoi;
            set
            {
                if (_selectedRoi != value)
                {
                    _selectedRoi = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
