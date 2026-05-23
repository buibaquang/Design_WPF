using DevExpress.Xpf.Core;
using System;
using System.Collections.Generic;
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
using System.IO;
//using WPF_study.UI.UI_main;

namespace WPF_study.UI.UI_camera
{
    /// <summary>
    /// Interaction logic for CameraSettingsWindow.xaml
    /// </summary>
    public partial class CameraSettingsWindow : ThemedWindow
    {
        private readonly string _configPath;

        public CameraLayoutSettings CurrentSettings { get; private set; }

        public CameraSettingsWindow()
        {
            InitializeComponent();
            _configPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "CameraLayoutSettings.json");
            //CurrentSettings = CameraLayoutSettings.LoadFromFile(_configPath);
            Creat_camera_dock.Load_config_select_Camera();
            ShowSettings(Creat_camera_dock.CurrentSettings);
        }

        private void ShowSettings(CameraLayoutSettings settings)
        {
            txtCameraCount.Text = settings.CameraCount.ToString();
            txtMaxCamerasPerRow.Text = settings.MaxCamerasPerRow.ToString();
        }

        private bool TryGetSettingsFromUI(out CameraLayoutSettings settings)
        {
            settings = null;

            if (!int.TryParse(txtCameraCount.Text, out int cameraCount) || cameraCount <= 0)
                return false;

            if (!int.TryParse(txtMaxCamerasPerRow.Text, out int maxCamerasPerRow) || maxCamerasPerRow <= 0)
                return false;

            settings = new CameraLayoutSettings
            {
                CameraCount = cameraCount,
                MaxCamerasPerRow = maxCamerasPerRow
            };
            return true;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!TryGetSettingsFromUI(out var settings))
                    return;
                CameraLayoutSettings.SaveToFile(_configPath, settings);
                CurrentSettings = settings;
                //if (Home.Instance != null)
                //{
                //    Home.Instance.load_layout_Camera();
                //}
                //if (CameraWindow.Instance != null)
                //{
                //    CameraWindow.Instance.load_layout_Camera();
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving settings: {ex.Message}");
            }
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            //CurrentSettings = CameraLayoutSettings.LoadFromFile(_configPath);
            //ShowSettings(CurrentSettings);
            Creat_camera_dock.Load_config_select_Camera();
            ShowSettings(Creat_camera_dock.CurrentSettings);
        }

        private void btnApply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!TryGetSettingsFromUI(out var settings))
                    return;

                CurrentSettings = settings;
                DialogResult = true;
                //if (Home.Instance != null)
                //{
                //    Home.Instance.load_layout_Camera();
                //}
                //if (CameraWindow.Instance != null)
                //{
                //    CameraWindow.Instance.load_layout_Camera();
                //}
                Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error applying settings: {ex.Message}");
            }   
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
