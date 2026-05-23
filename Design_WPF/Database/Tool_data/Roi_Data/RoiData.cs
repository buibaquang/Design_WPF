using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Database.Tool_data.Roi_Data
{
    //public class RoiData : INotifyPropertyChanged
    //{
    //    private RoiType _roiType;
    //    private bool _isSelected;
    //    private string _name;
    //    private RoiMaskMode _maskMode;
    //    private RoiPolarity _polarity;
    //    private bool _isEnabled = true;
    //    private string _description;

    //    private RoiCategory _category;
    //    public RoiCategory Category
    //    {
    //        get => _category;
    //        set
    //        {
    //            if (_category != value)
    //            {
    //                _category = value;
    //                OnPropertyChanged();
    //                OnPropertyChanged(nameof(DisplayName));
    //            }
    //        }
    //    }
    //    public RoiType RoiType
    //    {
    //        get => _roiType;
    //        set
    //        {
    //            if (_roiType != value)
    //            {
    //                _roiType = value;
    //                OnPropertyChanged();
    //                OnPropertyChanged(nameof(DisplayName));
    //            }
    //        }
    //    }

    //    public bool IsSelected
    //    {
    //        get => _isSelected;
    //        set
    //        {
    //            if (_isSelected != value)
    //            {
    //                _isSelected = value;
    //                OnPropertyChanged();
    //            }
    //        }
    //    }

    //    public string Name
    //    {
    //        get => _name;
    //        set
    //        {
    //            if (_name != value)
    //            {
    //                _name = value;
    //                OnPropertyChanged();
    //                OnPropertyChanged(nameof(DisplayName));
    //            }
    //        }
    //    }

    //    public RoiMaskMode MaskMode
    //    {
    //        get => _maskMode;
    //        set
    //        {
    //            if (_maskMode != value)
    //            {
    //                _maskMode = value;
    //                OnPropertyChanged();
    //            }
    //        }
    //    }

    //    public RoiPolarity Polarity
    //    {
    //        get => _polarity;
    //        set
    //        {
    //            if (_polarity != value)
    //            {
    //                _polarity = value;
    //                OnPropertyChanged();
    //            }
    //        }
    //    }

    //    public bool IsEnabled
    //    {
    //        get => _isEnabled;
    //        set
    //        {
    //            if (_isEnabled != value)
    //            {
    //                _isEnabled = value;
    //                OnPropertyChanged();
    //            }
    //        }
    //    }

    //    public string Description
    //    {
    //        get => _description;
    //        set
    //        {
    //            if (_description != value)
    //            {
    //                _description = value;
    //                OnPropertyChanged();
    //            }
    //        }
    //    }

    //    public string DisplayName
    //    {
    //        //get
    //        //{
    //        //    if (string.IsNullOrWhiteSpace(Name))
    //        //        return RoiType.ToString();

    //        //    return $"{Name} ({RoiType})";
    //        //}
    //        get
    //        {
    //            var name = string.IsNullOrWhiteSpace(Name) ? RoiType.ToString() : Name;
    //            return $"{name} [{Category}]";
    //        }
    //    }

    //    public ObservableCollection<RoiExtraProperty> ExtraProperties { get; set; }
    //        = new ObservableCollection<RoiExtraProperty>();

    //    // Rectangle / Line
    //    public double Row1 { get; set; }
    //    public double Col1 { get; set; }
    //    public double Row2 { get; set; }
    //    public double Col2 { get; set; }

    //    // Circle / Ellipse
    //    public double CenterRow { get; set; }
    //    public double CenterCol { get; set; }
    //    public double Radius { get; set; }

    //    // Ellipse / Rectangle2
    //    public double Phi { get; set; }
    //    public double Radius1 { get; set; }
    //    public double Radius2 { get; set; }

    //    // Polygon / FreeDraw
    //    public List<double> Rows { get; set; } = new List<double>();
    //    public List<double> Cols { get; set; } = new List<double>();

    //    public void Refresh()
    //    {
    //        OnPropertyChanged(nameof(RoiType));
    //        OnPropertyChanged(nameof(Name));
    //        OnPropertyChanged(nameof(DisplayName));
    //        OnPropertyChanged(nameof(Row1));
    //        OnPropertyChanged(nameof(Col1));
    //        OnPropertyChanged(nameof(Row2));
    //        OnPropertyChanged(nameof(Col2));
    //        OnPropertyChanged(nameof(CenterRow));
    //        OnPropertyChanged(nameof(CenterCol));
    //        OnPropertyChanged(nameof(Radius));
    //        OnPropertyChanged(nameof(Phi));
    //        OnPropertyChanged(nameof(Radius1));
    //        OnPropertyChanged(nameof(Radius2));
    //        OnPropertyChanged(nameof(Rows));
    //        OnPropertyChanged(nameof(Cols));
    //    }

    //    public event PropertyChangedEventHandler PropertyChanged;

    //    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    //    {
    //        var handler = PropertyChanged;
    //        if (handler != null)
    //            handler(this, new PropertyChangedEventArgs(propertyName));
    //    }
    //}
    public class RoiData : INotifyPropertyChanged
    {
        private RoiType _roiType;
        private bool _isSelected;
        private string _name;
        private RoiMaskMode _maskMode;
        private RoiPolarity _polarity;
        private bool _isEnabled = true;
        private string _description;

        public RoiType RoiType
        {
            get => _roiType;
            set
            {
                if (_roiType != value)
                {
                    _roiType = value;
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

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DisplayName));
                }
            }
        }

        public RoiMaskMode MaskMode
        {
            get => _maskMode;
            set
            {
                if (_maskMode != value)
                {
                    _maskMode = value;
                    OnPropertyChanged();
                }
            }
        }

        public RoiPolarity Polarity
        {
            get => _polarity;
            set
            {
                if (_polarity != value)
                {
                    _polarity = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DisplayName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Name))
                    return RoiType.ToString();

                return $"{Name} ({RoiType})";
            }
        }

        public ObservableCollection<RoiExtraProperty> ExtraProperties { get; set; }
            = new ObservableCollection<RoiExtraProperty>();

        // Rectangle / Line
        public double Row1 { get; set; }
        public double Col1 { get; set; }
        public double Row2 { get; set; }
        public double Col2 { get; set; }

        // Circle / Ellipse / Rectangle2
        public double CenterRow { get; set; }
        public double CenterCol { get; set; }
        public double Radius { get; set; }
        public double Phi { get; set; }
        public double Radius1 { get; set; }
        public double Radius2 { get; set; }

        // Polygon / FreeDraw
        public List<double> Rows { get; set; } = new List<double>();
        public List<double> Cols { get; set; } = new List<double>();

        public void Refresh()
        {
            OnPropertyChanged(nameof(RoiType));
            OnPropertyChanged(nameof(IsSelected));
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(DisplayName));
            OnPropertyChanged(nameof(MaskMode));
            OnPropertyChanged(nameof(Polarity));
            OnPropertyChanged(nameof(IsEnabled));
            OnPropertyChanged(nameof(Description));
            OnPropertyChanged(nameof(Row1));
            OnPropertyChanged(nameof(Col1));
            OnPropertyChanged(nameof(Row2));
            OnPropertyChanged(nameof(Col2));
            OnPropertyChanged(nameof(CenterRow));
            OnPropertyChanged(nameof(CenterCol));
            OnPropertyChanged(nameof(Radius));
            OnPropertyChanged(nameof(Phi));
            OnPropertyChanged(nameof(Radius1));
            OnPropertyChanged(nameof(Radius2));
            OnPropertyChanged(nameof(Rows));
            OnPropertyChanged(nameof(Cols));
            OnPropertyChanged(nameof(ExtraProperties));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
