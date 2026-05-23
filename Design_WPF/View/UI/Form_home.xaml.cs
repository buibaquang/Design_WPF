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
    /// Interaction logic for Form_home.xaml
    /// </summary>
    
    public partial class Form_home : ThemedWindow
    {
        private readonly List<CameraDockItem> _cameraDocks =
            new List<CameraDockItem>();
        public static Form_home Instance { get; private set; }
        public Form_home()
        {
            InitializeComponent();
            Instance = this;
            load_layout_Camera();
        }
        public void load_layout_Camera()
        {
            //Creat_camera_dock.Load_config_select_Camera();
            Creat_camera_dock.CreateCameraDocks
                (rootGroup, _cameraDocks);
        }
    }
}
