using Bonding_Vision.Manager_path;
using Design_WPF.Camera;
using Design_WPF.Data_config.model;
using Design_WPF.Log_vision;
using Design_WPF.UI;
using Design_WPF.View.MainViewModel;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Docking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace Design_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : ThemedWindow
    {
        public MainViewModel MainViewModel = new MainViewModel();
        public static MainWindow instance;
        public MainWindow()
        {
            InitializeComponent();
            instance = this;
            DataContext = MainViewModel;
            LoadAllRuntimeData();
            OpenDocument("Home", "Form_home", "View\\UI\\Form_home.xaml");
        }
        public void load_view_setting()
        {
            DataContext = MainViewModel;
        }
        private void Open_home(object sender, RoutedEventArgs e)
        {
            OpenDocument("Home", "Form_home", "View\\UI\\Form_home.xaml");
            SetActiveMenu(btnHome);
        }
        private void Open_camera(object sender, RoutedEventArgs e)
        {
            OpenDocument("Camera", "Form_Camera", "View\\UI\\Form_Camera.xaml");
            SetActiveMenu(btnCamera);
        }
        private void Open_setting(object sender, RoutedEventArgs e)
        {
            SetActiveMenu(btnSetting);
            OpenDocument("Setting", "Form_Setting", "View\\UI\\Form_setting.xaml");
        }
        private void Open_model(object sender, RoutedEventArgs e)
        {
            OpenDocument("Model", "Form_model", "View\\UI\\Form_model.xaml");
            SetActiveMenu(btnModel);
        }
        private void OpenDocument(string caption, string id, string xamlPath)
        {
            try
            {
                if (dockManager == null)
                    throw new Exception("dockManager is null");

                if (documentGroup == null)
                    throw new Exception("documentGroup is null");

                if (string.IsNullOrWhiteSpace(id))
                    throw new Exception("id is null or empty");

                if (string.IsNullOrWhiteSpace(xamlPath))
                    throw new Exception("xamlPath is null or empty");

                // 1) Đang mở
                var existing = documentGroup.Items
                    .OfType<DocumentPanel>()
                    .FirstOrDefault(x => x.Name == id);

                if (existing != null)
                {
                    existing.IsActive = true;
                    return;
                }

                // 2) Đã đóng
                var closed = dockManager.ClosedPanels
                    .OfType<DocumentPanel>()
                    .FirstOrDefault(x => x.Name == id);

                if (closed != null)
                {
                    dockManager.DockController.Restore(closed);
                    closed.IsActive = true;
                    return;
                }

                // 3) Chưa mở lần nào
                var panel = dockManager.DockController.AddDocumentPanel(
                    documentGroup,
                    new Uri(xamlPath, UriKind.Relative)
                );

                if (panel == null)
                    throw new Exception("AddDocumentPanel returned null");

                panel.Name = id;
                panel.Caption = caption;
                panel.IsActive = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "OpenDocument Error");
            }
        }
        private void SetActiveMenu(SimpleButton activeButton)
        {
            // Reset tất cả về normal
            btnHome.Style = (Style)FindResource("TopMenuButtonStyle");
            btnSetting.Style = (Style)FindResource("TopMenuButtonStyle");
            btnCamera.Style = (Style)FindResource("TopMenuButtonStyle");
            btnModel.Style = (Style)FindResource("TopMenuButtonStyle");

            // Set nút đang chọn thành active
            activeButton.Style = (Style)FindResource("ActiveTopMenuButtonStyle");
        }
        private void LoadAllRuntimeData()
        {
            CameraStorageService.Load(Manager_path.path_Camera_Qty);
            LogSettingStorageService.Load(Manager_path._logSettingJsonPath);
            ModelStorageService.Load(Manager_path._modelJsonPath);
            MainViewModel.SyncCamerasFromRuntimeStore();
            MainViewModel.SyncCamerasFromRuntimeStorePreserveTurns();
        }
        private void RefreshMainUI()
        {
            //cameraItemsControl.ItemsSource = null;
            //cameraItemsControl.ItemsSource = CameraRuntimeStore.Cameras;

            //myUniformGrid.Columns = CameraRuntimeStore.Count_per_row;
        }
    }
}
