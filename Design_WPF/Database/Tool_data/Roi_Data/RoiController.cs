using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Design_WPF.Database.Tool_data.Roi_Data
{
    public class RoiController
    {
        private HDrawingObject _currentRoi;
        private RoiShape? _currentShape;
        private HObject _drawnRegion;

        public void Clear(HWindow windowControl)
        {
            if (_currentRoi != null)
            {
                try
                {
                    if (windowControl != null)
                        windowControl.DetachDrawingObjectFromWindow(_currentRoi);
                }
                catch
                {
                }

                try
                {
                    _currentRoi.Dispose();
                }
                catch
                {
                }

                _currentRoi = null;
            }

            if (_drawnRegion != null)
            {
                try
                {
                    _drawnRegion.Dispose();
                }
                catch
                {
                }

                _drawnRegion = null;
            }

            _currentShape = null;
        }

        public void ShowRoi(RoiShape shape, HWindow windowControl)
        {
            if (windowControl == null)
                return;

            Clear(windowControl);

            switch (shape)
            {
                case RoiShape.Rectangle:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.RECTANGLE1,
                        200, 200, 600, 800);
                    break;

                case RoiShape.Rectangle2:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.RECTANGLE2,
                        400,   // row
                        400,   // column
                        0.3,   // phi
                        150,   // length1
                        100);  // length2
                    break;

                case RoiShape.Circle:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.CIRCLE,
                        400, 400, 150);
                    break;

                case RoiShape.Ellipse:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.ELLIPSE,
                        400, 400, 0.0, 180, 100);
                    break;

                case RoiShape.Line:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.LINE,
                        300, 300, 700, 700);
                    break;

                case RoiShape.Polygon:
                    {
                        HTuple rows = new HTuple(new double[] { 100, 200, 300, 100 });
                        HTuple cols = new HTuple(new double[] { 100, 300, 250, 100 });

                        _currentRoi = HDrawingObject.CreateDrawingObject(
                            HDrawingObject.HDrawingObjectType.XLD_CONTOUR,
                            rows, cols);
                    }
                    break;

                case RoiShape.FreeDraw:
                    {
                        HTuple rows = new HTuple(new double[] { 150, 180, 220, 260, 300 });
                        HTuple cols = new HTuple(new double[] { 150, 210, 250, 220, 180 });

                        _currentRoi = HDrawingObject.CreateDrawingObject(
                            HDrawingObject.HDrawingObjectType.XLD_CONTOUR,
                            rows, cols);
                    }
                    break;

                case RoiShape.DrawRegion:
                    {
                        HObject region;
                        HOperatorSet.GenEmptyObj(out region);
                        HOperatorSet.DrawRegion(out region, windowControl);

                        _drawnRegion = region;
                        _currentShape = shape;

                        windowControl.SetColor("green");
                        windowControl.SetDraw("margin");
                        windowControl.DispObj(_drawnRegion);
                        return;
                    }
            }

            if (_currentRoi != null)
            {
                windowControl.AttachDrawingObjectToWindow(_currentRoi);
                _currentShape = shape;
            }
        }

        public void LoadRoi(RoiData roiData, HWindow windowControl)
        {
            if (roiData == null || windowControl == null)
                return;

            Clear(windowControl);

            switch (roiData.RoiType)
            {
                case RoiType.Rectangle1:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.RECTANGLE1,
                        roiData.Row1, roiData.Col1, roiData.Row2, roiData.Col2);
                    _currentShape = RoiShape.Rectangle;
                    break;

                case RoiType.Rectangle2:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.RECTANGLE2,
                        roiData.CenterRow,
                        roiData.CenterCol,
                        roiData.Phi,
                        roiData.Radius1,
                        roiData.Radius2);
                    _currentShape = RoiShape.Rectangle2;
                    break;

                case RoiType.Circle:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.CIRCLE,
                        roiData.CenterRow, roiData.CenterCol, roiData.Radius);
                    _currentShape = RoiShape.Circle;
                    break;

                case RoiType.Ellipse:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.ELLIPSE,
                        roiData.CenterRow, roiData.CenterCol, roiData.Phi, roiData.Radius1, roiData.Radius2);
                    _currentShape = RoiShape.Ellipse;
                    break;

                case RoiType.Line:
                    _currentRoi = HDrawingObject.CreateDrawingObject(
                        HDrawingObject.HDrawingObjectType.LINE,
                        roiData.Row1, roiData.Col1, roiData.Row2, roiData.Col2);
                    _currentShape = RoiShape.Line;
                    break;

                case RoiType.Polygon:
                    if (roiData.Rows != null && roiData.Cols != null &&
                        roiData.Rows.Count > 0 && roiData.Cols.Count > 0)
                    {
                        _currentRoi = HDrawingObject.CreateDrawingObject(
                            HDrawingObject.HDrawingObjectType.XLD_CONTOUR,
                            new HTuple(roiData.Rows.ToArray()),
                            new HTuple(roiData.Cols.ToArray()));
                        _currentShape = RoiShape.Polygon;
                    }
                    break;

                case RoiType.FreeDraw:
                    if (roiData.Rows != null && roiData.Cols != null &&
                        roiData.Rows.Count > 0 && roiData.Cols.Count > 0)
                    {
                        _currentRoi = HDrawingObject.CreateDrawingObject(
                            HDrawingObject.HDrawingObjectType.XLD_CONTOUR,
                            new HTuple(roiData.Rows.ToArray()),
                            new HTuple(roiData.Cols.ToArray()));
                        _currentShape = RoiShape.FreeDraw;
                    }
                    break;

                case RoiType.DrawRegion:
                    // DrawRegion hiện chưa load lại trực tiếp từ RoiData
                    // Nếu muốn load lại chính xác, nên lưu thêm file region hoặc contour points
                    _currentShape = RoiShape.DrawRegion;
                    break;
            }

            if (_currentRoi != null)
                windowControl.AttachDrawingObjectToWindow(_currentRoi);
        }

        public RoiData GetRoiData()
        {
            if (_currentShape == null)
                return null;

            switch (_currentShape.Value)
            {
                case RoiShape.Rectangle:
                    if (_currentRoi == null) return null;
                    return GetRectangleData();

                case RoiShape.Rectangle2:
                    if (_currentRoi == null) return null;
                    return GetRectangle2Data();

                case RoiShape.Circle:
                    if (_currentRoi == null) return null;
                    return GetCircleData();

                case RoiShape.Ellipse:
                    if (_currentRoi == null) return null;
                    return GetEllipseData();

                case RoiShape.Line:
                    if (_currentRoi == null) return null;
                    return GetLineData();

                case RoiShape.Polygon:
                    return new RoiData
                    {
                        RoiType = RoiType.Polygon
                    };

                case RoiShape.FreeDraw:
                    return new RoiData
                    {
                        RoiType = RoiType.FreeDraw
                    };

                case RoiShape.DrawRegion:
                    return new RoiData
                    {
                        RoiType = RoiType.DrawRegion
                    };

                default:
                    return null;
            }
        }
        private RoiData GetRectangle2Data()
        {
            return new RoiData
            {
                RoiType = RoiType.Rectangle2,
                CenterRow = GetDoubleParam("row"),
                CenterCol = GetDoubleParam("column"),
                Phi = GetDoubleParam("phi"),
                Radius1 = GetDoubleParam("length1"),
                Radius2 = GetDoubleParam("length2")
            };
        }
        public HObject GetDrawnRegion()
        {
            return _drawnRegion;
        }

        private double GetDoubleParam(string name)
        {
            if (_currentRoi == null)
                return 0;

            HTuple value = _currentRoi.GetDrawingObjectParams(name);
            return value.D;
        }

        private RoiData GetRectangleData()
        {
            return new RoiData
            {
                RoiType = RoiType.Rectangle1,
                Row1 = GetDoubleParam("row1"),
                Col1 = GetDoubleParam("column1"),
                Row2 = GetDoubleParam("row2"),
                Col2 = GetDoubleParam("column2")
            };
        }

        private RoiData GetCircleData()
        {
            return new RoiData
            {
                RoiType = RoiType.Circle,
                CenterRow = GetDoubleParam("row"),
                CenterCol = GetDoubleParam("column"),
                Radius = GetDoubleParam("radius")
            };
        }

        private RoiData GetEllipseData()
        {
            return new RoiData
            {
                RoiType = RoiType.Ellipse,
                CenterRow = GetDoubleParam("row"),
                CenterCol = GetDoubleParam("column"),
                Phi = GetDoubleParam("phi"),
                Radius1 = GetDoubleParam("radius1"),
                Radius2 = GetDoubleParam("radius2")
            };
        }

        private RoiData GetLineData()
        {
            return new RoiData
            {
                RoiType = RoiType.Line,
                Row1 = GetDoubleParam("row1"),
                Col1 = GetDoubleParam("column1"),
                Row2 = GetDoubleParam("row2"),
                Col2 = GetDoubleParam("column2")
            };
        }
    }
}
