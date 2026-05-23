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

namespace WPF_study.UI.UI_camera
{
    /// <summary>
    /// Interaction logic for CameraDockView.xaml
    /// </summary>
    public partial class CameraDockView : UserControl
    {
        public CameraDockView()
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
