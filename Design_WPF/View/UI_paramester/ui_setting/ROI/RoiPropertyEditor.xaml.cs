using Design_WPF.Database.Tool_data.Roi_Data;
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


namespace Design_WPF.View.UI_paramester.ui_setting
{
    /// <summary>
    /// Interaction logic for RoiPropertyEditor.xaml
    /// </summary>
    public partial class RoiPropertyEditor : ThemedWindow
    {
        public RoiPropertyEditor()
        {
            InitializeComponent();
            Loaded += RoiPropertyEditor_Loaded;
        }
        private void RoiPropertyEditor_Loaded(object sender, RoutedEventArgs e)
        {
            // Nếu muốn dùng ComboBox chuẩn với enum, bạn đổi x:Name cho 2 combobox rồi gán tại đây
        }

        private void AddProperty_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is RoiData roi)
            {
                roi.ExtraProperties.Add(new RoiExtraProperty
                {
                    Key = "NewProperty",
                    Value = ""
                });
            }
        }

        private void DeleteProperty_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is RoiData roi)
            {
                var selected = dgExtraProperties.SelectedItem as RoiExtraProperty;
                if (selected != null)
                    roi.ExtraProperties.Remove(selected);
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
