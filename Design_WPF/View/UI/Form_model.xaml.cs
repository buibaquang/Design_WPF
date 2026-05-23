using Bonding_Vision.Manager_path;
using Bonding_Vision.Model;
using Design_WPF.Camera;
using Design_WPF.Data_config.model;
using Design_WPF.Log_vision;
using DevExpress.Xpf.Core;
using Microsoft.WindowsAPICodePack.Dialogs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
namespace Design_WPF.UI
{
    /// <summary>
    /// Interaction logic for Form_model.xaml
    /// </summary>
    public partial class Form_model : ThemedWindow
    {
        private ObservableCollection<ModelConfig> _models = new ObservableCollection<ModelConfig>();
        private ModelConfig _currentLoadedModel;

        private ObservableCollection<CameraItem> _cameraList =
            new ObservableCollection<CameraItem>();
        private int _columnsPerRow = 3;
        private CameraItem _selectedCamera = null;
        public Form_model()
        {
            InitializeComponent();
            itemsCameraList.ItemsSource = _cameraList;
            LoadDataToGrid();
            LoadFromRuntimeStore();
        }
        private void LoadFromRuntimeStore()
        {
            LoadCameraFromRuntimeStore();
            LoadLogSettingFromRuntimeStore();
            LoadModelFromRuntimeStore();
        }
        private void LoadCameraFromRuntimeStore()
        {
            _cameraList.Clear();

            foreach (var cam in CameraRuntimeStore.Cameras)
            {
                _cameraList.Add(cam);
            }

            Count_per_row.Value = CameraRuntimeStore.Count_per_row;
        }
        private void LoadModelFromRuntimeStore()
        {
            _models.Clear();

            foreach (var m in ModelRuntimeStore.Models)
            {
                _models.Add(m);
            }

            grid.ItemsSource = _models;

            if (ModelRuntimeStore.CurrentModel != null)
            {
                FillFormFromModel(ModelRuntimeStore.CurrentModel);
                Current_model.Text = ModelRuntimeStore.CurrentModel.Model_name;
            }
        }
        private void LoadLogSettingFromRuntimeStore()
        {
            var config = LogSettingRuntimeStore.Current;

            if (config != null)
            {
                FillLogSettingForm(config);
            }
        }
        private void LoadDataToGrid()
        {
            grid.ItemsSource = _models;
        }
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtModelName.Text))
            {
                System.Windows.MessageBox.Show("Vui lòng nhập Model Name.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtModelName.Focus();
                return false;
            }

            return true;
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateCurrentModelFromForm();

                ModelStorageService.Save(
                    Manager_path._modelJsonPath,
                    _models,
                    _currentLoadedModel
                );

                int countPerRow = Count_per_row.Value != null
                    ? Convert.ToInt32(Count_per_row.Value)
                    : 1;

                CameraStorageService.Save(
                    Manager_path.path_Camera_Qty,
                    _cameraList,
                    countPerRow
                );

                var logSetting = BuildLogSettingFromForm();
                LogSettingStorageService.Save(
                    Manager_path._logSettingJsonPath,
                    logSetting
                );

                SyncModelRuntimeStore();
                LogSettingRuntimeStore.Set(logSetting);

                Current_model.Text = ModelRuntimeStore.CurrentModel?.Model_name ?? "No model selected";
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Lưu dữ liệu thất bại.\n{ex.Message}",
                    "Thông báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        private void DeleteCamera_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.Button btn = sender as System.Windows.Controls.Button;
            if (btn?.Tag is CameraItem item)
            {
                var result = System.Windows.MessageBox.Show(
                    $"Bạn có chắc muốn xóa camera '{item.CameraName}'?",
                    "Xác nhận",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _cameraList.Remove(item);

                    if (_selectedCamera == item)
                        _selectedCamera = null;
                    SyncCameraRuntimeStore();
                    ClearForm();
                }
            }
        }
        private void CameraItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Grid grid && grid.DataContext is CameraItem item)
            {
                _selectedCamera = item;

                txtCameraName.Text = item.CameraName;
                txtCategory.Text = item.Category;
                txtCameraVersion.Text = item.Version;
                txtCameraTags.Text = item.Tags;
            }
        }
        private void ClearForm()
        {
            txtCameraName.Text = string.Empty;
            txtCategory.Text = string.Empty;
            txtVersion.Text = "1.0.0";
            txtTags.Text = string.Empty;
            _selectedCamera = null;
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtCameraName.Text))
            {
                System.Windows.MessageBox.Show("Vui lòng nhập tên camera.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCameraName.Focus();
                return false;
            }

            return true;
        }
        private void btnAddCamera_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCameraName.Text))
            {
                System.Windows.MessageBox.Show("Nhập tên camera trước!", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCameraName.Focus();
                return;
            }

            var cam = new CameraItem
            {
                CameraName = txtCameraName.Text.Trim(),
                Category = txtCategory.Text?.Trim(),
                Version = txtCameraVersion.Text?.Trim(),
                Tags = txtCameraTags.Text?.Trim()
            };

            _cameraList.Add(cam);
            SyncCameraRuntimeStore();
            ClearCameraForm();

            System.Windows.MessageBox.Show("Đã thêm camera.", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void btnEditCamera_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCamera == null)
            {
                System.Windows.MessageBox.Show("Vui lòng chọn 1 camera để sửa.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCameraName.Text))
            {
                System.Windows.MessageBox.Show("Vui lòng nhập tên camera.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtCameraName.Focus();
                return;
            }
            _selectedCamera.CameraName = txtCameraName.Text.Trim();
            _selectedCamera.Category = txtCategory.Text?.Trim();
            _selectedCamera.Version = txtCameraVersion.Text?.Trim();
            _selectedCamera.Tags = txtCameraTags.Text?.Trim();

            itemsCameraList.Items.Refresh();
            SyncCameraRuntimeStore();
            ClearCameraForm();

            System.Windows.MessageBox.Show("Đã cập nhật camera.", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void btnClearCamera_Click(object sender, RoutedEventArgs e)
        {
            if (_cameraList.Count == 0)
            {
                System.Windows.MessageBox.Show("Danh sách camera đang trống.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = System.Windows.MessageBox.Show(
                "Bạn có chắc muốn xóa toàn bộ danh sách camera?",
                "Xác nhận",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            _cameraList.Clear();   // 🔥 XÓA TOÀN BỘ LIST
            _selectedCamera = null;

            SyncCameraRuntimeStore();
            ClearCameraForm(); // optional: clear luôn form

            System.Windows.MessageBox.Show("Đã xóa toàn bộ camera.", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void ClearCameraForm()
        {
            txtCameraName.Text = string.Empty;
            txtCameraVersion.Text = "1.0.0";
            _selectedCamera = null;
        }
        private void LoadCameraList(string filePath)
        {
            try
            {
                var data = CameraStorageService.Load(filePath);

                _cameraList.Clear();
                foreach (var cam in data.Cameras)
                {
                    _cameraList.Add(cam);
                }

                Count_per_row.Value = data.Count_per_row;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Load camera thất bại.\n{ex.Message}", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void SyncCameraRuntimeStore()
        {
            CameraRuntimeStore.SetList(_cameraList);
        }
        // Log Setting
        private void btnSelectSavePath_Click(object sender, RoutedEventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Chọn thư mục lưu log";
                dialog.ShowNewFolderButton = true;

                if (!string.IsNullOrWhiteSpace(txtSavePath.Text))
                {
                    dialog.SelectedPath = txtSavePath.Text;
                }

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    txtSavePath.Text = dialog.SelectedPath;
                }
            }
        }
        private LogSettingConfig BuildLogSettingFromForm()
        {
            return new LogSettingConfig
            {
                SavePath = txtSavePath.Text?.Trim(),
                FileFormat = cbbFileFormat.Text?.Trim(),
                NGSave = chkNGSave.IsChecked == true,
                OKSave = chkOKSave.IsChecked == true,
                LostMasterSave = chkLostMasterSave.IsChecked == true
            };
        }
        private void FillLogSettingForm(LogSettingConfig config)
        {
            if (config == null)
                return;

            txtSavePath.Text = config.SavePath;
            cbbFileFormat.Text = config.FileFormat;
            chkNGSave.IsChecked = config.NGSave;
            chkOKSave.IsChecked = config.OKSave;
            chkLostMasterSave.IsChecked = config.LostMasterSave;
        }
        private void LoadLogSetting(string filePath)
        {
            try
            {
                var config = LogSettingStorageService.Load(filePath);
                FillLogSettingForm(config);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Load log setting thất bại.\n{ex.Message}",
                    "Thông báo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        // Model List
        private void LoadModelList(string filePath)
        {
            try
            {
                var list = ModelStorageService.Load(filePath);

                _models.Clear();
                foreach (var m in list)
                {
                    _models.Add(m);
                }
                grid.ItemsSource = _models;

                // 🔥 lấy current model sau khi load
                var current = ModelRuntimeStore.CurrentModel;

                if (current != null)
                {
                    FillFormFromModel(current);
                }
                if (ModelRuntimeStore.CurrentModel != null)
                {
                    Current_model.Text = ModelRuntimeStore.CurrentModel.Model_name;
                }
                grid.ItemsSource = _models;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Load model thất bại.\n{ex.Message}", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private ModelConfig BuildModelFromForm()
        {
            return new ModelConfig
            {
                Id = _currentLoadedModel?.Id ?? Guid.NewGuid(),

                Model_name = txtModelName.Text?.Trim(),
                Description = txtDescription.Text?.Trim(),
                Category = cbbCategory.Text?.Trim(),
                Version = txtVersion.Text?.Trim(),
                Tags = txtTags.Text?.Trim(),

                Created_By = txtCreatedBy.Text?.Trim(),
                //Created_Date = txtCreatedDate.Text?.Trim()
                Created_Date = _currentLoadedModel == null
                    ? DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
                    : _currentLoadedModel.Created_Date
            };
        }
        private void FillFormFromModel(ModelConfig model)
        {
            if (model == null) return;

            txtModelName.Text = model.Model_name;
            txtDescription.Text = model.Description;
            cbbCategory.Text = model.Category;
            txtVersion.Text = model.Version;
            txtTags.Text = model.Tags;
            txtCreatedBy.Text = model.Created_By;
            txtCreatedDate.Text = model.Created_Date;

            _currentLoadedModel = model;
            ModelRuntimeStore.SetCurrentModel(model);
        }
        private void ClearModelForm()
        {
            txtModelName.Text = string.Empty;
            txtDescription.Text = string.Empty;
            cbbCategory.Text = string.Empty;
            txtVersion.Text = "1.0.0";
            txtTags.Text = string.Empty;

            txtCreatedBy.Text = "Admin";
            txtCreatedDate.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            _currentLoadedModel = null;
            ModelRuntimeStore.ClearCurrentModel();
        }
        private void SyncModelRuntimeStore()
        {
            ModelRuntimeStore.SetModels(_models);
            ModelRuntimeStore.SetCurrentModel(_currentLoadedModel);
        }
        private void btnCreateModel_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            var model = BuildModelFromForm();

            _models.Add(model);
            _currentLoadedModel = model;

            //SaveModelList(Manager_path._modelJsonPath);
            ModelStorageService.Save(
                    Manager_path._modelJsonPath,
                    _models,
                    _currentLoadedModel
                );
            SyncModelRuntimeStore();

            grid.ItemsSource = null;
            grid.ItemsSource = _models;

        }
        private void btnLoadModel_Click(object sender, RoutedEventArgs e)
        {
            var selected = grid.SelectedItem as ModelConfig;
            if (selected == null)
            {
                System.Windows.MessageBox.Show("Vui lòng chọn 1 model trên danh sách để load.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FillFormFromModel(selected);
            ModelRuntimeStore.SetCurrentModel(selected);
            ModelStorageService.Save(
                    Manager_path._modelJsonPath,
                    _models,
                    _currentLoadedModel
                );
            if (ModelRuntimeStore.CurrentModel != null)
            {
                Current_model.Text = ModelRuntimeStore.CurrentModel.Model_name;
            }
        }
        private void btnDeleteModel_Click(object sender, RoutedEventArgs e)
        {
            var selected = grid.SelectedItem as ModelConfig;
            if (selected == null)
            {
                System.Windows.MessageBox.Show("Vui lòng chọn 1 model để xóa.", "Thông báo",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = System.Windows.MessageBox.Show(
                $"Bạn có chắc muốn xóa model '{selected.Model_name}'?",
                "Xác nhận",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            _models.Remove(selected);

            if (_currentLoadedModel != null && _currentLoadedModel.Id == selected.Id)
            {
                ClearModelForm();
            }

            //SaveModelList(Manager_path._modelJsonPath);
            ModelStorageService.Save(
                    Manager_path._modelJsonPath,
                    _models,
                    _currentLoadedModel
                );
            SyncModelRuntimeStore();

            grid.ItemsSource = null;
            grid.ItemsSource = _models;

            System.Windows.MessageBox.Show("Xóa model thành công.", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void UpdateCurrentModelFromForm()
        {
            if (_currentLoadedModel == null)
                return;
            _currentLoadedModel.Model_name = txtModelName.Text?.Trim();
            _currentLoadedModel.Description = txtDescription.Text?.Trim();
            _currentLoadedModel.Category = cbbCategory.Text?.Trim();
            _currentLoadedModel.Version = txtVersion.Text?.Trim();
            _currentLoadedModel.Tags = txtTags.Text?.Trim();
            _currentLoadedModel.Created_By = txtCreatedBy.Text?.Trim();
            _currentLoadedModel.Created_Date = txtCreatedDate.Text?.Trim();
        }
        private void grid_SelectedItemChanged(object sender, 
            DevExpress.Xpf.Grid.SelectedItemChangedEventArgs e)
        {
            var selected = e.NewItem as ModelConfig;
            if (selected == null)
                return;
            FillFormFromModel(selected);
        }
    }
}
