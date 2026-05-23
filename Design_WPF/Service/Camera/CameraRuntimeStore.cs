using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Camera
{
    public static class CameraRuntimeStore
    {
        public static ObservableCollection<CameraItem> Cameras { get; private set; }
            = new ObservableCollection<CameraItem>();

        public static int Count_per_row { get; private set; } = 1;

        public static void SetList(IEnumerable<CameraItem> cameras)
        {
            Cameras = new ObservableCollection<CameraItem>(
                cameras ?? Enumerable.Empty<CameraItem>());
        }

        public static void SetCountPerRow(int countPerRow)
        {
            Count_per_row = countPerRow > 0 ? countPerRow : 1;
        }

        public static void SetData(IEnumerable<CameraItem> cameras, int countPerRow)
        {
            Cameras = new ObservableCollection<CameraItem>(
                cameras ?? Enumerable.Empty<CameraItem>());

            Count_per_row = countPerRow > 0 ? countPerRow : 1;
        }

        public static CameraItem GetByName(string cameraName)
        {
            if (string.IsNullOrWhiteSpace(cameraName))
                return null;

            return Cameras.FirstOrDefault(x => x.CameraName == cameraName);
        }

        public static void Clear()
        {
            Cameras.Clear();
            Count_per_row = 1;
        }
    }
}
