using Design_WPF.Camera;
using DevExpress.Mvvm;
using DevExpress.Xpf.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Design_WPF.Database.Tool_data.Roi_Data;
namespace Design_WPF.View.MainViewModel
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<ToolVision> VisionTools { get; set; }
        public ObservableCollection<TurnSnap> TurnSnaps { get; set; } =
            new ObservableCollection<TurnSnap>();
        public ObservableCollection<CameraNode> Cameras { get; set; }
        = new ObservableCollection<CameraNode>();
        private CameraNode _selectedCamera;
        public CameraNode SelectedCamera
        {
            get => _selectedCamera;
            set => SetProperty(ref _selectedCamera, value, nameof(SelectedCamera));
        }
        public ObservableCollection<string> Items { get; set; }
        public string SelectedItem { get; set; }
        private ToolVision _selectedTool;
        public ToolVision SelectedTool
        {
            get => _selectedTool;
            set => SetProperty(ref _selectedTool, value, nameof(SelectedTool));
        }
        public string TextValue { get; set;}
        private string current_model = "";
        public string Current_model
        {
            get => current_model;
            set
            {
                current_model = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public ObservableCollection<string> List_model { get; set; }
        public ObservableCollection<RoiData> RoiItems { get; set; } =
    new ObservableCollection<RoiData>();

        private RoiData _selectedRoi;
        public RoiData SelectedRoi
        {
            get => _selectedRoi;
            set => SetProperty(ref _selectedRoi, value, nameof(SelectedRoi));
        }
        public MainViewModel()
        {
            initial_Tool_vision();
            //SyncCamerasFromRuntimeStore();
            //SyncCamerasFromRuntimeStorePreserveTurns();
            Items = new ObservableCollection<string>
                {
                    "Apple",
                    "Banana",
                    "Orange"
                };
            //for (int i = 1; i <= 6; i++)
            //{
            //    var turnSnap = new TurnSnap
            //    {
            //        Index = i
            //    };
            //    if (i == 1)
            //    {
            //        turnSnap.Tools.Add(new ToolVision { Name = "Find Circle", Index = turnSnap.Tools.Count + 1 });
            //        turnSnap.Tools.Add(new ToolVision { Name = "Read OCR", Index = turnSnap.Tools.Count + 1 });
            //        for (int j = 0; j < 20; j++)
            //        {
            //            turnSnap.Tools.Add(new ToolVision { Name = "Find Circle", Index = turnSnap.Tools.Count + 1 });
            //        }
            //    }
            //    if (i == 2)
            //    {
            //        turnSnap.Tools.Add(new ToolVision { Name = "Blob" });
            //    }
            //    TurnSnaps.Add(turnSnap);
            //}
        }
        private object _currentParameterView;
        public object CurrentParameterView
        {
            get { return _currentParameterView; }
            set { SetProperty(ref _currentParameterView, value, nameof(CurrentParameterView)); }
        }
        private void initial_Tool_vision()
        {
            VisionTools = new ObservableCollection<ToolVision>
            {
                new ToolVision
                {
                    Name = "Acquisition",
                    Icon = DXImageHelper.GetImageSource("Images/Miscellaneous/Satellite_32x32.png"),
                    Children =
                    {
                        new ToolVision
                        {
                            Name = "Camera Live",
                            Icon = DXImageHelper.GetImageSource("Images/Miscellaneous/Video_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Image Loader",
                            Icon = DXImageHelper.GetImageSource("Images/Business Objects/BOFolder_32x32.png")
                        }
                    }
                },

                new ToolVision
                {
                    Name = "Master",
                    Icon = DXImageHelper.GetImageSource("Images/Spreadsheet/GroupRows_32x32.png"),
                    Children =
                    {
                        new ToolVision
                        {
                            Name = "Select Master",
                            Icon = DXImageHelper.GetImageSource("Images/Spreadsheet/Encrypt_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Shape Model",
                            Icon = DXImageHelper.GetImageSource("Images/Trendlines/Exponential_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Boding box master",
                            Icon = DXImageHelper.GetImageSource("Images/Snap/HighlightActiveElement_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Min area master",
                            Icon = DXImageHelper.GetImageSource("Images/Snap/GroupFieldsCollection_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Position master",
                            Icon = DXImageHelper.GetImageSource("Images/Reports/DesignReport_32x32.png"),
                            Children =
                            {
                                new ToolVision
                                {
                                    Name = "Intersecting Lines",
                                    Icon = DXImageHelper.GetImageSource("Images/RichEdit/BordersInside_32x32.png")
                                },
                                new ToolVision
                                {
                                    Name = "Circle master",
                                    Icon = DXImageHelper.GetImageSource("Images/Filter/PieSeries_32x32.png")
                                },
                            }
                        },
                        new ToolVision
                        {
                            Name = "Angle master",
                            Icon = DXImageHelper.GetImageSource("Images/Analysis/UpDownBars_32x32.png"),
                            Children =
                            {
                                new ToolVision
                                {
                                    Name = "Angle LTL",
                                    Icon = DXImageHelper.GetImageSource("Images/Chart/DrillDownOnArguments_Pie_32x32.png")
                                },
                                new ToolVision
                                {
                                    Name = "Angle CTC",
                                    Icon = DXImageHelper.GetImageSource("Images/Conditional Formatting/IconSetTrafficLights3_32x32.png")
                                },
                            }
                        },
                    }
                },

                new ToolVision
                {
                    Name = "Inspection",
                    Icon = DXImageHelper.GetImageSource("Images/Appearance/ColorMixer_32x32.png"),
                    Children =
                    {
                        new ToolVision
                        {
                            Name = "Blob Detection",
                            Icon = DXImageHelper.GetImageSource("Images/Chart/Point_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Histogram",
                            Icon = DXImageHelper.GetImageSource("Images/Chart/Column_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Pattern Matching",
                            Icon = DXImageHelper.GetImageSource("Images/Chart/Spline_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Contour",
                            Icon = DXImageHelper.GetImageSource("Images/Chart/ScatterWithSmoothLines_32x32.png")
                        }
                    }
                },

                new ToolVision
                {
                    Name = "Measuring",
                    Icon = DXImageHelper.GetImageSource("Images/Gauges/GaugeStyleLinearHorizontal_32x32.png"),
                    Children =
                    {
                        new ToolVision
                        {
                            Name = "Find Circle",
                            Icon = DXImageHelper.GetImageSource("Images/Chart/PieStyleDonut_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Find Line",
                            Icon = DXImageHelper.GetImageSource("Images/Chart/LabelsRight_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Find Bounding box",
                            Icon = DXImageHelper.GetImageSource("Images/Chart/BottomLeftHorizontalOutside_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Distance object",
                            Icon = DXImageHelper.GetImageSource("Images/Grid/ColumnWidth_32x32.png")
                        }
                    }
                },

                new ToolVision
                {
                    Name = "Recognition",
                    Icon = DXImageHelper.GetImageSource("Images/Chart/VerticalAxisTitles_VerticalText_32x32.png"),
                    Children =
                    {
                        new ToolVision
                        {
                            Name = "OCR",
                            Icon = DXImageHelper.GetImageSource("Images/Alignment/ContentAutoArrange_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "OCV",
                            Icon = DXImageHelper.GetImageSource("Images/Dashboards/DashboardTitle_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Barcode Reader",
                            Icon = DXImageHelper.GetImageSource("Images/Content/Barcode_32x32.png")
                        },
                        new ToolVision
                        {
                            Name = "Matrixcode Reader",
                            Icon = DXImageHelper.GetImageSource("GrayScaleImages/Other/DeleteCells_32x32.png")
                        },
                    }
                }
            };
        }
        public void SyncCamerasFromRuntimeStore()
        {
            var oldSelectedName = SelectedCamera?.CameraInfo?.CameraName;

            Cameras.Clear();

            int index = 1;
            foreach (var cam in CameraRuntimeStore.Cameras)
            {
                Cameras.Add(new CameraNode
                {
                    Index = index++,
                    CameraInfo = cam
                });
            }

            if (!string.IsNullOrWhiteSpace(oldSelectedName))
            {
                SelectedCamera = Cameras.FirstOrDefault(c => c.CameraInfo?.CameraName == oldSelectedName);
            }

            if (SelectedCamera == null)
                SelectedCamera = Cameras.FirstOrDefault();
        }
        public void SyncCamerasFromRuntimeStorePreserveTurns()
        {
            var existing = Cameras.ToDictionary(
                x => x.CameraInfo?.CameraName ?? "",
                x => x);

            var newList = new ObservableCollection<CameraNode>();
            int index = 1;

            foreach (var cam in CameraRuntimeStore.Cameras)
            {
                if (existing.TryGetValue(cam.CameraName, out var oldNode))
                {
                    oldNode.Index = index++;
                    oldNode.CameraInfo = cam;
                    newList.Add(oldNode);
                }
                else
                {
                    newList.Add(new CameraNode
                    {
                        Index = index++,
                        CameraInfo = cam
                    });
                }
            }

            Cameras.Clear();
            foreach (var item in newList)
                Cameras.Add(item);

            if (SelectedCamera == null || !Cameras.Contains(SelectedCamera))
                SelectedCamera = Cameras.FirstOrDefault();
        }
    }
}
