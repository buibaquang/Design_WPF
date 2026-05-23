using Design_WPF.Database.Tool_data;
using DevExpress.Xpf.Editors;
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

namespace Design_WPF.View.UI_paramester.ui_setting
{
    /// <summary>
    /// Interaction logic for Blob_para.xaml
    /// </summary>
    public partial class Blob_para : UserControl
    {
        public Blob_para()
        {
            InitializeComponent();
        }
        private void TrackBar_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            var editor = sender as TrackBarEdit;
            // Value mới
            var value = e.NewValue;
            // DataContext chính là PropertyGrid row
            var row = editor.DataContext;

            // Debug
            Console.WriteLine($"Changed: {value}");
        }
        private void Threshold_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            var config = propertyGrid.SelectedObject as BlobToolConfig;
            if (config == null)
                return;

            // ví dụ validate nhanh
            if (config.ThresholdMin > config.ThresholdMax)
            {
                // tự sửa hoặc cảnh báo
                config.ThresholdMax = config.ThresholdMin;
            }
            // preview / run thử
            // TrialRunBlob(config);
        }
        private void Area_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            var config = propertyGrid.SelectedObject as BlobToolConfig;
            if (config == null)
                return;

            if (config.MinArea > config.MaxArea)
            {
                config.MaxArea = config.MinArea;
            }

            // preview / run thử
            // TrialRunBlob(config);
        }
    }
}
