using Design_WPF.Camera;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.View.MainViewModel
{
    public class CameraNode : INotifyPropertyChanged
    {
        private int _index;
        private bool _isSelected;
        private CameraItem _cameraInfo;

        public int Index
        {
            get => _index;
            set
            {
                if (_index != value)
                {
                    _index = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayName));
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

        public CameraItem CameraInfo
        {
            get => _cameraInfo;
            set
            {
                if (_cameraInfo != value)
                {
                    _cameraInfo = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Name));
                    OnPropertyChanged(nameof(DisplayName));
                }
            }
        }

        public string Name => CameraInfo?.CameraName ?? "Unknown Camera";

        public string DisplayName => $"Camera {Index}: {Name}";

        public ObservableCollection<TurnSnap> TurnSnaps { get; set; }
            = new ObservableCollection<TurnSnap>();

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
