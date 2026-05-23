using DevExpress.Data.Svg;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media;
using System.Collections.ObjectModel;
namespace Design_WPF.UI_paramester.ui_home
{
    /// <summary>
    /// Interaction logic for Log_ui.xaml
    /// </summary>
    public partial class Log_ui : UserControl
    {
        public ObservableCollection<LogItem> Logs { get; set; }
        public Log_ui()
        {
            InitializeComponent();
            Logs = new ObservableCollection<LogItem>
        {
            new LogItem{ Time="10:24:18", Message="System Started", Tag="INFO",
                StatusColor=Brushes.LimeGreen, TagColor=Brushes.LightBlue, TagBg=new SolidColorBrush(Color.FromArgb(30,0,150,255))},

            new LogItem{ Time="10:23:45", Message="Camera 1 Connected", Tag="INFO",
                StatusColor=Brushes.LimeGreen, TagColor=Brushes.LightBlue, TagBg=new SolidColorBrush(Color.FromArgb(30,0,150,255))},

            new LogItem{ Time="10:24:02", Message="Model Loaded: SIM", Tag="WARN",
                StatusColor=Brushes.Gold, TagColor=Brushes.Gold, TagBg=new SolidColorBrush(Color.FromArgb(40,255,200,0))},

            new LogItem{ Time="10:24:15", Message="System Ready", Tag="INFO",
                StatusColor=Brushes.LimeGreen, TagColor=Brushes.LightBlue, TagBg=new SolidColorBrush(Color.FromArgb(30,0,150,255))}
        };

            LogList.ItemsSource = Logs;
        }
    }
    public class LogItem
    {
        public string Time { get; set; }
        public string Message { get; set; }
        public string Tag { get; set; }

        public Brush StatusColor { get; set; }
        public Brush TagColor { get; set; }
        public Brush TagBg { get; set; }
    }
}
