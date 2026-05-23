using Design_WPF.Database.Tool_data;
using Design_WPF.Database.Tool_data.Blob;
using Design_WPF.Database.Tool_data.Roi_Data;
using Design_WPF.Database.Tool_data.Shape_model;
using Design_WPF.View.MainViewModel;
using Design_WPF.View.UI_paramester.ui_setting;
using Design_WPF.View.UI_paramester.ui_setting.Shape_model;
using DevExpress.Xpf.Core;
using HalconDotNet;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
namespace Design_WPF.UI
{
    /// <summary>
    /// Interaction logic for Form_setting.xaml
    /// </summary>
    public partial class Form_setting : ThemedWindow
    {
        HObject image_halcon;
        private bool _isPanning = false;
        private Point _lastMousePos;
        private RoiController _roiController = new RoiController();
        private enum RoiPanelType
        {
            Normal,
            Limit,
            Mask
        }
        private RoiPanelType _currentRoiPanelType = RoiPanelType.Normal;
        public Form_setting()
        {
            InitializeComponent();
        }
        #region Hwindow event
        private void HalconSmartWindow_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Chỉ pan khi nhấn nút giữa chuột
            if (e.ChangedButton == MouseButton.Middle)
            {
                _isPanning = true;
                _lastMousePos = e.GetPosition(Display_setting);

                Display_setting.CaptureMouse();
                Display_setting.Cursor = Cursors.SizeAll;

                e.Handled = true;
            }
        }
        private void HalconSmartWindow_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                _isPanning = false;

                if (Display_setting.IsMouseCaptured)
                    Display_setting.ReleaseMouseCapture();

                Display_setting.Cursor = Cursors.Arrow;

                e.Handled = true;
            }
        }
        private void HalconSmartWindow_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isPanning)
                return;

            Point currentPos = e.GetPosition(Display_setting);

            double dx = currentPos.X - _lastMousePos.X;
            double dy = currentPos.Y - _lastMousePos.Y;

            _lastMousePos = currentPos;

            HWindow window = Display_setting.HalconWindow;

            HTuple row1, col1, row2, col2;
            window.GetPart(out row1, out col1, out row2, out col2);

            double partWidth = col2.D - col1.D + 1;
            double partHeight = row2.D - row1.D + 1;

            double controlWidth = Display_setting.ActualWidth;
            double controlHeight = Display_setting.ActualHeight;

            if (controlWidth <= 0 || controlHeight <= 0)
                return;

            // Quy đổi pixel chuột trên control sang hệ tọa độ ảnh
            double imageDx = dx * partWidth / controlWidth;
            double imageDy = dy * partHeight / controlHeight;

            // Kéo chuột sang phải thì ảnh đi sang phải cảm giác trực quan:
            // viewport phải dịch ngược lại
            double newRow1 = row1.D - imageDy;
            double newCol1 = col1.D - imageDx;
            double newRow2 = row2.D - imageDy;
            double newCol2 = col2.D - imageDx;

            window.SetPart(
                (int)newRow1,
                (int)newCol1,
                (int)newRow2,
                (int)newCol2);

            RedrawHalcon();

            e.Handled = true;
        }
        private void RedrawHalcon()
        {
            if (image_halcon != null && image_halcon.IsInitialized())
            {
                Display_setting.HalconWindow.ClearWindow();
                Display_setting.HalconWindow.DispObj(image_halcon);
            }
        }
        private void HalconSmartWindow_Initialized(object sender, EventArgs e)
        {
        }
        #endregion
        #region Tool management
        private void ToolButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null)
                return;

            var tool = button.Tag as ToolVision;
            if (tool == null)
                return;

            var vm = MainWindow.instance.MainViewModel;
            if (vm == null || vm.SelectedCamera == null)
                return;

            foreach (var turnSnap in vm.SelectedCamera.TurnSnaps)
            {
                turnSnap.IsSelected = false;
                foreach (var item in turnSnap.Tools)
                    item.IsSelected = false;
            }

            tool.IsSelected = true;
            vm.SelectedTool = tool;

            var parentTurnSnap = vm.SelectedCamera.TurnSnaps
                .FirstOrDefault(ts => ts.Tools.Contains(tool));

            if (parentTurnSnap != null)
                parentTurnSnap.IsSelected = true;

            Select_tool(tool);
        }
        private void DeleteTool_Click(object sender, RoutedEventArgs e)
        {
            var element = sender as FrameworkElement;
            if (element == null)
                return;

            var tool = element.Tag as ToolVision;
            if (tool == null)
                return;

            var vm = MainWindow.instance.MainViewModel;
            if (vm == null || vm.SelectedCamera == null)
                return;

            var turnSnap = vm.SelectedCamera.TurnSnaps
                .FirstOrDefault(ts => ts.Tools.Contains(tool));

            if (turnSnap == null)
                return;

            turnSnap.Tools.Remove(tool);

            for (int i = 0; i < turnSnap.Tools.Count; i++)
            {
                turnSnap.Tools[i].Index = i + 1;
            }

            if (vm.SelectedTool == tool)
            {
                vm.SelectedTool = null;
                vm.CurrentParameterView = null;
            }
        }
        private void Select_tool(ToolVision tool)
        {
            if (tool == null)
            {
                MainWindow.instance.MainViewModel.CurrentParameterView = null;
                return;
            }

            switch (tool.ToolType)
            {
                case ToolType.Blob:
                    MainWindow.instance.MainViewModel.CurrentParameterView =
                        new Blob_para
                        {
                            DataContext = new BlobParameterPanelViewModel
                            {
                                Tool = tool,
                                BlobConfig = tool.Config as BlobToolConfig,
                                BlobSpec = tool.Spec as BlobToolSpec
                            }
                        };
                    break;
                case ToolType.Shape_model:
                    MainWindow.instance.MainViewModel.CurrentParameterView =
                        new Shape_model_para
                        {
                            DataContext = new ShapeModelParameterPanelViewModel
                            {
                                Tool = tool,
                                ShapeModelConfig = tool.Config as ShapeModelToolConfig,
                                ShapeModelTrain = tool.TrainModel as ShapeModelToolTrain
                            }
                        };
                    break;

                //case ToolType.FindCircle:
                //    MainWindow.instance.MainViewModel.CurrentParameterView =
                //        new FindCircleConfigView { DataContext = tool.Config };
                //    break;

                default:
                    MainWindow.instance.MainViewModel.CurrentParameterView = null;
                    break;
            }
        }
        private ToolType GetToolTypeFromName(string toolName)
        {
            switch (toolName)
            {
                case "Blob Detection":
                    return ToolType.Blob;
                case "Find Circle":
                    return ToolType.FindCircle;
                case "Histogram":
                    return ToolType.Histogram;
                case "OCR":
                    return ToolType.OCR;
                case "Image Loader":
                    return ToolType.ImageLoader;
                case "Shape Model":
                    return ToolType.Shape_model;
                default:
                    return ToolType.Unknown;
            }
        }
        private ToolConfigBase CreateDefaultConfig(ToolType toolType)
        {
            switch (toolType)
            {
                case ToolType.Blob:
                    return new BlobToolConfig
                    {
                        ThresholdMin = 100,
                        ThresholdMax = 255,
                        MinArea = 10,
                        MaxArea = 999999,
                    };

                case ToolType.Shape_model:
                    return new ShapeModelToolConfig
                    {
                        Angle_Start = 0,
                        Angle_extent = 360,
                        Min_score = 0.2,
                        Num_matched = 0,
                        Max_overlap = 0.55,
                        Num_level = 0,
                        Greediness = 0.7,

                        show_roi = false,
                        show_limit_roi = false,
                        show_text = false,

                        Use_lost_master = false
                    };

                case ToolType.FindCircle:
                    return new FindCircleToolConfig
                    {
                        MinRadius = 10,
                        MaxRadius = 100,
                        Length = 30,
                    };

                default:
                    return null;
            }
        }
        #endregion
        #region TurnSnap management
        private void toolTreeView_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed)
                return;

            var tool = toolTreeView.SelectedItem as ToolVision;
            if (tool == null)
                return;

            DragDrop.DoDragDrop(toolTreeView, new DataObject("ToolVision", tool), DragDropEffects.Copy);
        }
        private void TurnSnap_DragOver(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent("ToolVision"))
            {
                e.Effects = DragDropEffects.None;
                e.Handled = true;
                return;
            }

            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }
        private void TurnSnap_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent("ToolVision"))
                return;

            var draggedTool = e.Data.GetData("ToolVision") as ToolVision;
            if (draggedTool == null)
                return;

            var border = sender as Border;
            if (border == null)
                return;

            var turnSnap = border.DataContext as TurnSnap;
            if (turnSnap == null)
                return;


            var toolType = GetToolTypeFromName(draggedTool.Name);

            var newTool = new ToolVision
            {
                Name = draggedTool.Name,
                Icon = draggedTool.Icon,
                Index = turnSnap.Tools.Count + 1,
                ParentTurnSnap = turnSnap,
                ToolType = toolType,
                Config = CreateDefaultConfig(toolType),
                Spec = CreateDefaultSpec(toolType),
                TrainModel = CreateDefaultTrain(toolType),
            };
            turnSnap.Tools.Add(newTool);
        }
        private void DeleteTurnSnap_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null)
                return;

            var turnSnap = button.Tag as TurnSnap;
            if (turnSnap == null)
                return;

            var vm = MainWindow.instance.MainViewModel;
            if (vm == null || vm.SelectedCamera == null)
                return;

            vm.SelectedCamera.TurnSnaps.Remove(turnSnap);

            for (int i = 0; i < vm.SelectedCamera.TurnSnaps.Count; i++)
            {
                vm.SelectedCamera.TurnSnaps[i].Index = i + 1;
            }

            vm.SelectedTool = null;
            vm.CurrentParameterView = null;
        }
        private void TurnSnapButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = MainWindow.instance.MainViewModel;
            if (vm?.SelectedCamera == null) return;

            if (sender is Button btn && btn.Tag is TurnSnap selectedTurnSnap)
            {
                foreach (var turnSnap in vm.SelectedCamera.TurnSnaps)
                {
                    turnSnap.IsSelected = false;
                    foreach (var tool in turnSnap.Tools)
                        tool.IsSelected = false;
                }

                selectedTurnSnap.IsSelected = true;
                vm.SelectedTool = null;
                vm.CurrentParameterView = null;
            }
        }
        private void AddTurnSnapFromTool_Click(object sender, RoutedEventArgs e)
        {
            var vm = MainWindow.instance.MainViewModel;
            if (vm?.SelectedCamera == null)
                return;

            var newTurnSnap = new TurnSnap
            {
                Index = vm.SelectedCamera.TurnSnaps.Count + 1,
                ParentCamera = vm.SelectedCamera
            };

            vm.SelectedCamera.TurnSnaps.Add(newTurnSnap);
        }
        private ToolSpecBase CreateDefaultSpec(ToolType toolType)
        {
            switch (toolType)
            {
                case ToolType.Blob:
                    return new BlobToolSpec
                    {
                        NormalSize = 100,
                        UpperDeviation = 10,
                        LowerDeviation = 10,
                        MaximumSize = 110,
                        MinimumSize = 90
                    };

                default:
                    return null;
            }
        }
        private ToolTrainBase CreateDefaultTrain(ToolType toolType)
        {
            switch (toolType)
            {
                case ToolType.Shape_model:
                    return new ShapeModelToolTrain
                    {
                        Threshold_Min = 5,
                        Threshold_Max = 30
                    };

                default:
                    return null;
            }
        }
        #endregion
        #region Camera management
        private void Open_image(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.gif; *.bmp)|*.jpg; *.jpeg; *.png; *.gif; *.bmp|All files (*.*)|*.*";
                openFileDialog.Title = "Select an Image File";
                if (openFileDialog.ShowDialog() == true)
                {
                    string selectedImagePath = openFileDialog.FileName;
                    HOperatorSet.ReadImage(out image_halcon, selectedImagePath);
                    HOperatorSet.DispObj(image_halcon, Display_setting.HalconWindow);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
        #region Roi
        private void RoiButton_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            var item = e.Item as DevExpress.Xpf.Bars.BarButtonItem;
            if (item == null || item.Tag == null)
                return;

            RoiShape shape;
            if (!Enum.TryParse(item.Tag.ToString(), out shape))
                return;

            var itemName = item.Name ?? "";

            if (itemName.Contains("_limit"))
                _currentRoiPanelType = RoiPanelType.Limit;
            else if (itemName.Contains("_mask_"))
                _currentRoiPanelType = RoiPanelType.Mask;
            else
                _currentRoiPanelType = RoiPanelType.Normal;

            _roiController.ShowRoi(shape, Display_setting.HalconWindow);
        }
        private void CopyRoiData(RoiData source, RoiData target)
        {
            if (source == null || target == null)
                return;

            target.RoiType = source.RoiType;

            target.Row1 = source.Row1;
            target.Col1 = source.Col1;
            target.Row2 = source.Row2;
            target.Col2 = source.Col2;

            target.CenterRow = source.CenterRow;
            target.CenterCol = source.CenterCol;
            target.Radius = source.Radius;

            target.Phi = source.Phi;
            target.Radius1 = source.Radius1;
            target.Radius2 = source.Radius2;

            target.Rows = source.Rows != null ? new List<double>(source.Rows) : new List<double>();
            target.Cols = source.Cols != null ? new List<double>(source.Cols) : new List<double>();

            target.Refresh();
        }
        private ToolVision GetSelectedTool()
        {
            var vm = MainWindow.instance.MainViewModel;
            return vm?.SelectedTool;
        }
        private void ClearAllRoiSelection(ToolVision tool)
        {
            if (tool == null)
                return;

            foreach (var roi in tool.RoiItems)
                roi.IsSelected = false;

            foreach (var roi in tool.LimitRoiItems)
                roi.IsSelected = false;

            foreach (var roi in tool.MaskRoiItems)
                roi.IsSelected = false;

            tool.SelectedRoi = null;
        }
        private ObservableCollection<RoiData> GetCurrentRoiList(ToolVision tool)
        {
            if (tool == null)
                return null;

            switch (_currentRoiPanelType)
            {
                case RoiPanelType.Limit:
                    return tool.LimitRoiItems;
                case RoiPanelType.Mask:
                    return tool.MaskRoiItems;
                default:
                    return tool.RoiItems;
            }
        }
        private void AddRoiToList(ObservableCollection<RoiData> targetList, string prefixName)
        {
            var tool = GetSelectedTool();
            if (tool == null)
            {
                MessageBox.Show("Hãy chọn một Tool trước.");
                return;
            }

            if (targetList == null)
                return;

            var roiData = _roiController.GetRoiData();
            if (roiData == null)
            {
                MessageBox.Show("Chưa có ROI trên HWindow để thêm.");
                return;
            }

            ClearAllRoiSelection(tool);

            roiData.Name = $"{prefixName} {targetList.Count + 1}";
            roiData.MaskMode = RoiMaskMode.Inside;
            roiData.Polarity = RoiPolarity.Positive;
            roiData.IsEnabled = true;
            roiData.Description = "";
            roiData.IsSelected = true;

            targetList.Add(roiData);
            tool.SelectedRoi = roiData;
        }
        private void AddRoi_Click(object sender, RoutedEventArgs e)
        {
            _currentRoiPanelType = RoiPanelType.Normal;
            AddRoiToList(GetSelectedTool()?.RoiItems, "ROI");
        }
        private void AddLimitRoi_Click(object sender, RoutedEventArgs e)
        {
            _currentRoiPanelType = RoiPanelType.Limit;
            AddRoiToList(GetSelectedTool()?.LimitRoiItems, "Limit ROI");
        }
        private void AddMaskRoi_Click(object sender, RoutedEventArgs e)
        {
            _currentRoiPanelType = RoiPanelType.Mask;
            AddRoiToList(GetSelectedTool()?.MaskRoiItems, "Mask ROI");
        }
        private void SelectRoiItemCore(RoiData roi, RoiPanelType panelType)
        {
            if (roi == null)
                return;

            var tool = GetSelectedTool();
            if (tool == null)
                return;

            ClearAllRoiSelection(tool);

            roi.IsSelected = true;
            tool.SelectedRoi = roi;
            _currentRoiPanelType = panelType;

            _roiController.LoadRoi(roi, Display_setting.HalconWindow);
        }
        private void RoiItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var roi = button?.Tag as RoiData;
            SelectRoiItemCore(roi, RoiPanelType.Normal);
        }
        private void LimitRoiItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var roi = button?.Tag as RoiData;
            SelectRoiItemCore(roi, RoiPanelType.Limit);
        }
        private void MaskRoiItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var roi = button?.Tag as RoiData;
            SelectRoiItemCore(roi, RoiPanelType.Mask);
        }
        private void UpdateSelectedRoi()
        {
            var tool = GetSelectedTool();
            if (tool == null)
            {
                MessageBox.Show("Hãy chọn một Tool trước.");
                return;
            }

            if (tool.SelectedRoi == null)
            {
                MessageBox.Show("Hãy chọn một ROI trong danh sách trước.");
                return;
            }

            var currentRoi = _roiController.GetRoiData();
            if (currentRoi == null)
            {
                MessageBox.Show("Không có ROI hiện tại trên HWindow.");
                return;
            }

            string oldName = tool.SelectedRoi.Name;
            RoiMaskMode oldMaskMode = tool.SelectedRoi.MaskMode;
            RoiPolarity oldPolarity = tool.SelectedRoi.Polarity;
            bool oldEnabled = tool.SelectedRoi.IsEnabled;
            string oldDescription = tool.SelectedRoi.Description;
            var oldExtraProperties = tool.SelectedRoi.ExtraProperties;
            bool oldIsSelected = tool.SelectedRoi.IsSelected;

            CopyRoiData(currentRoi, tool.SelectedRoi);

            tool.SelectedRoi.Name = oldName;
            tool.SelectedRoi.MaskMode = oldMaskMode;
            tool.SelectedRoi.Polarity = oldPolarity;
            tool.SelectedRoi.IsEnabled = oldEnabled;
            tool.SelectedRoi.Description = oldDescription;
            tool.SelectedRoi.ExtraProperties = oldExtraProperties;
            tool.SelectedRoi.IsSelected = oldIsSelected;

            tool.SelectedRoi.Refresh();

            _roiController.LoadRoi(tool.SelectedRoi, Display_setting.HalconWindow);
        }
        private void SelectRoi_Click(object sender, RoutedEventArgs e)
        {
            _currentRoiPanelType = RoiPanelType.Normal;
            UpdateSelectedRoi();
        }
        private void SelectLimitRoi_Click(object sender, RoutedEventArgs e)
        {
            _currentRoiPanelType = RoiPanelType.Limit;
            UpdateSelectedRoi();
        }
        private void SelectMaskRoi_Click(object sender, RoutedEventArgs e)
        {
            _currentRoiPanelType = RoiPanelType.Mask;
            UpdateSelectedRoi();
        }
        private void DeleteRoi_Click(object sender, RoutedEventArgs e)
        {
            var element = sender as FrameworkElement;
            if (element == null)
                return;

            var roi = element.Tag as RoiData;
            if (roi == null)
                return;

            var tool = GetSelectedTool();
            if (tool == null)
                return;

            if (tool.RoiItems.Contains(roi))
                tool.RoiItems.Remove(roi);
            else if (tool.LimitRoiItems.Contains(roi))
                tool.LimitRoiItems.Remove(roi);
            else if (tool.MaskRoiItems.Contains(roi))
                tool.MaskRoiItems.Remove(roi);

            if (tool.SelectedRoi == roi)
                tool.SelectedRoi = null;
        }
        private void EditRoi_Click(object sender, RoutedEventArgs e)
        {
            var element = sender as FrameworkElement;
            if (element == null)
                return;

            var roi = element.Tag as RoiData;
            if (roi == null)
                return;

            var editor = new RoiPropertyEditor
            {
                DataContext = roi
            };

            var ownerWindow = Window.GetWindow(element);
            if (ownerWindow != null && ownerWindow.IsLoaded)
            {
                editor.Owner = ownerWindow;
            }

            editor.ShowDialog();

            roi.Refresh();
        }
        #endregion
    }
}
