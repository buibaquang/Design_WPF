using HalconDotNet;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Design_WPF.UI_paramester.ui_camera
{
    /// <summary>
    /// Interaction logic for Camera_dock_Live.xaml
    /// </summary>
    public partial class Camera_dock_Live : UserControl
    {
        public Camera_dock_Live()
        {
            InitializeComponent();
        }
        public HSmartWindowControlWPF WindowControl => hWindow;
        public void SetTitle(string title)
        {
            //txtTitle.Text = title;
        }
    }
}
