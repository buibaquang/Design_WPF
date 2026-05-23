using Design_WPF.Camera;
using Design_WPF.UI_paramester.ui_camera;
using DevExpress.Xpf.Docking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WPF_study.UI.UI_camera
{
    internal static class Creat_camera_dock
    {
        public static CameraLayoutSettings CurrentSettings { get; private set; }
        public static int _maxRow = 0; // Số cột tối đa trong layout
        public static int CameraCount = 0;
        public static void Load_config_select_Camera()
        {
            string _configPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "CameraLayoutSettings.json");
            CurrentSettings = CameraLayoutSettings.LoadFromFile(_configPath);
            _maxRow = CurrentSettings.MaxCamerasPerRow;
            CameraCount = CurrentSettings.CameraCount;
        }
        public static void CreateCameraDocks(LayoutGroup rootGroup,
            List<CameraDockItem> _cameraDocks)
        {
            rootGroup.Items.Clear();
            _cameraDocks.Clear();

            LayoutGroup currentRow = null;

            for (int i = 1; i <= CameraRuntimeStore.Cameras.Count; i++)
            {
                // Nếu bắt đầu hàng mới
                if ((i - 1) % CameraRuntimeStore.Count_per_row == 0)
                {
                    currentRow = new LayoutGroup
                    {
                        Orientation = Orientation.Horizontal,
                        ShowCloseButton = false

                    };

                    rootGroup.Items.Add(currentRow);
                }

                var panel = CreateCameraPanel(_cameraDocks,i, CameraRuntimeStore.Cameras[i-1].CameraName);

                currentRow.Items.Add(panel);
            }
        }
        private static LayoutPanel CreateCameraPanel
            (List<CameraDockItem> _cameraDocks,int cameraIndex,string Camera_name)
        {
            var panel = new LayoutPanel
            {
                Caption = Camera_name,
                AllowClose = false,
                AllowFloat = true,
                AllowDock = true,
                AllowHide = true
            };

            var view = new CameraDockView();
            view.SetTitle(Camera_name);

            panel.Content = view;

            _cameraDocks.Add(new CameraDockItem
            {
                CameraIndex = cameraIndex,
                Panel = panel,
                View = view,
                HWindowControl = view.WindowControl
            });

            return panel;
        }

        public static void CreateCameraDocksLive(LayoutGroup rootGroup,
            List<CameraDockItem_live> _cameraDocks)
        {
            rootGroup.Items.Clear();
            _cameraDocks.Clear();

            LayoutGroup currentRow = null;

            for (int i = 1; i <= CameraRuntimeStore.Cameras.Count; i++)
            {
                // Nếu bắt đầu hàng mới
                if ((i - 1) % CameraRuntimeStore.Count_per_row == 0)
                {
                    currentRow = new LayoutGroup
                    {
                        Orientation = Orientation.Horizontal,
                        ShowCloseButton = false
                    };

                    rootGroup.Items.Add(currentRow);
                }

                var panel = CreateCameraPanel_live(_cameraDocks, i, CameraRuntimeStore.Cameras[i-1].CameraName);

                currentRow.Items.Add(panel);
            }
        }
        private static LayoutPanel CreateCameraPanel_live
            (List<CameraDockItem_live> _cameraDocks, int cameraIndex,string Camera_name)
        {
            var panel = new LayoutPanel
            {
                Caption = Camera_name,
                AllowClose = false,
                AllowFloat = true,
                AllowDock = true,
                AllowHide = true
            };

            var view = new Camera_dock_Live();
            view.SetTitle(Camera_name);

            panel.Content = view;

            _cameraDocks.Add(new CameraDockItem_live
            {
                CameraIndex = cameraIndex,
                Panel = panel,
                View = view,
                HWindowControl = view.WindowControl
            });

            return panel;
        }
    }
}
