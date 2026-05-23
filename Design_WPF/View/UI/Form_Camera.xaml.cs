using Design_WPF.Camera;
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
using WPF_study.UI.UI_camera;


namespace Design_WPF.UI
{
    /// <summary>
    /// Interaction logic for Form_Camera.xaml
    /// </summary>
    public partial class Form_Camera : ThemedWindow
    {
        private readonly List<CameraDockItem_live> _cameraDocks =
            new List<CameraDockItem_live>();
        public static Form_Camera Instance { get; private set; }
        public Form_Camera()
        {
            InitializeComponent();
            Instance = this;
            load_layout_Camera();
        }
        public void load_layout_Camera()
        {
            Creat_camera_dock.CreateCameraDocksLive
                (rootGroup, _cameraDocks);
            if (CameraRuntimeStore.Cameras.Count <= 0)
            {
                return;
            }
            //foreach (var Cameras in CameraRuntimeStore.Cameras)
            //{
            //    Select_camera.Items.Add(Cameras.CameraName);
            //}
            //Select_camera.Text = CameraRuntimeStore.Cameras[0].CameraName;
        }
    }
}
