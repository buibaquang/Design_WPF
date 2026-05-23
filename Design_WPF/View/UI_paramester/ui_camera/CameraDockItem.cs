using Design_WPF.UI_paramester.ui_camera;
using DevExpress.Xpf.Docking;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_study.UI.UI_camera
{
    public class CameraDockItem
    {
        public int CameraIndex { get; set; }
        public LayoutPanel Panel { get; set; }
        public CameraDockView View { get; set; }
        public HSmartWindowControlWPF HWindowControl { get; set; }
    }
    public class CameraDockItem_live
    {
        public int CameraIndex { get; set; }
        public LayoutPanel Panel { get; set; }
        public Camera_dock_Live View { get; set; }
        public HSmartWindowControlWPF HWindowControl { get; set; }
    }
}
