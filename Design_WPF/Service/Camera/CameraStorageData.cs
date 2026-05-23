using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Camera
{
    public class CameraStorageData
    {
        public List<CameraItem> Cameras { get; set; } = new List<CameraItem>();
        public int Count_per_row { get; set; } = 1;
    }
}
