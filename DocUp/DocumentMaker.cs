using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DocUp
{
    public partial class DocumentMaker : UserControl
    {
        private Form Parent;
        public Vector2 Origin { get; set; } = Vector2.Zero;
        private string message = "None";

        public Vector2 DragOrigin { get; set; } = Vector2.Zero;
        public Vector2 DragOffset { get; set; } = Vector2.Zero;
        public bool Dragging { get; set; } = false;
        public float ZoomScale { get; set; } = 1.0f;
        public bool ShowGrid { get; set; } = true;
        public float GridSize = 20.0f;
        public bool GridSnap { get; set; } = false;
        public float GridOffsetX { get; set; } = 0.0f;
        public float GridOffsetY { get; set; } = 0.0f;

        public bool ForceRedraw = false;

        private List<DocumentObject> DocumentObjects = new List<DocumentObject>();
        private DocumentObject? MousedObject = null;

        public DocumentMaker(Form parent)
        {
            InitializeComponent();
            Parent = parent;
            parent.KeyPreview = true;
            parent.KeyPress += DocumentMaker_KeyPress;
            parent.KeyUp += DocumentMaker_KeyUp;
            parent.KeyDown += DocumentMaker_KeyDown;

            typeof(Panel).InvokeMember("DoubleBuffered", BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic, null, panel1, new object[] { true });
            panel1.MouseWheel += panel1_MouseWheel;

            DocumentTextBox documentTextBox = new DocumentTextBox(this, new Vector2(10, 100), 200, 40);
            DocumentObjects.Add(documentTextBox);

            cbShowGrid.Checked = ShowGrid;
            cbSnapGrid.Checked = GridSnap;
            numGridSize.Value = (decimal)GridSize;
            numGridOffsetX.Value = (decimal)GridOffsetX;
            numGridOffsetY.Value = (decimal)GridOffsetY;
        }

        private float GetX(float baseX)
        {
            return (Origin.X + DragOffset.X + baseX) * ZoomScale;
        }

        private float GetY(float baseY)
        {
            return (Origin.Y + DragOffset.Y + baseY) * ZoomScale;
        }

        private float GetWidth(float baseWidth)
        {
            return baseWidth * ZoomScale;
        }

        private float GetHeight(float baseHeight)
        {
            return baseHeight * ZoomScale;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Black);
            Brush brush = new SolidBrush(Color.Black);

            DrawCanvas(g);
            if (ShowGrid)
            {
                DrawGrid(g);
            }

            Font font = new Font(FontFamily.GenericSerif, 16 * ZoomScale);
            g.DrawString(message, font, brush, GetX(10), GetY(10));
            g.DrawString("ZoomScale: " + ZoomScale, font, brush, GetX(10), GetY(40));
            g.DrawString("Origin: " + Origin.X + ", " + Origin.Y, font, brush, GetX(10), GetY(70));

            foreach (DocumentObject documentObject in DocumentObjects)
            {
                documentObject.Paint(sender, e);
            }
        }

        private void DrawCanvas(Graphics g)
        {
            Pen pen = new Pen(Color.Black);
            Brush brush = new SolidBrush(Color.White);

            g.FillRectangle(brush, GetX(0), GetY(0), GetWidth(816), GetHeight(1056));
        }

        private void DrawGrid(Graphics g)
        {
            float leftEdge = -(Origin.X + DragOffset.X);
            float rightEdge = (panel1.Width / ZoomScale) - (Origin.X + DragOffset.X);
            float topEdge = -(Origin.Y + DragOffset.Y);
            float bottomEdge = (panel1.Height / ZoomScale) - (Origin.Y + DragOffset.Y);

            // Round off the starting edge to the nearest grid line
            leftEdge = ((float)Math.Round(leftEdge / GridSize)) * GridSize;
            topEdge = ((float)Math.Round(topEdge / GridSize)) * GridSize;

            Pen pen = new Pen(Color.LightGray, 1);
            pen.DashPattern = [4, 2];

            for (float i = leftEdge; i < rightEdge; i += GridSize)
            {
                g.DrawLine(pen, GetX(i + GridOffsetX), 0, GetX(i + GridOffsetX), panel1.Height);
            }

            for (float i = topEdge; i < bottomEdge; i += GridSize)
            {
                g.DrawLine(pen, 0, GetY(i + GridOffsetY), panel1.Width, GetY(i + GridOffsetY));
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            message = e.Button.ToString();

            if (e.Button == MouseButtons.Middle)
            {
                Vector2 mousePosition = new Vector2(MousePosition.X, MousePosition.Y);
                DragOrigin = mousePosition;
                Dragging = true;
                message += " Dragging";
            }

            if (MousedObject != null)
            {
                MousedObject.MouseDown(sender, e);
                foreach (DocumentObject documentObject in DocumentObjects)
                {
                    // Check collision
                    if (MousedObject != documentObject)
                    {
                        documentObject.MouseDownOff(sender, e);
                    }
                }
            }
            else
            {
                bool clicked = false;
                foreach (DocumentObject documentObject in DocumentObjects)
                {
                    // Check collision
                    if (!clicked && documentObject.IsPointColliding(new Vector2(e.X, e.Y)))
                    {
                        documentObject.MouseDown(sender, e);
                        clicked = true;
                    }
                    else
                    {
                        documentObject.MouseDownOff(sender, e);
                    }
                }
            }

            panel1.Invalidate();
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            Dragging = false;
            //message = "None";

            Origin += DragOffset;
            DragOffset = Vector2.Zero;

            bool oneSelected = false;
            foreach (DocumentObject documentObject in DocumentObjects)
            {
                documentObject.MouseUp(sender, e);
                if (documentObject.Selected)
                {
                    oneSelected = true;
                    propertyGrid1.SelectedObject = documentObject;
                }
            }
            if (!oneSelected) propertyGrid1.SelectedObject = null;

            panel1.Invalidate();
        }

        private void panel1_MouseWheel(object? sender, MouseEventArgs e)
        {
            message = "Mouse Wheel: " + e.Delta;

            float change = 0f;
            if (e.Delta > 0) change = 0.1f;
            else change = -0.1f;

            ChangeZoom(ZoomScale + change, e);

            panel1.Invalidate();
        }

        private void panel1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            message = "Double Click: " + e.Button.ToString();

            if (e.Button == MouseButtons.Middle)
            {
                ChangeZoom(1.0f, e);
            }

            foreach (DocumentObject documentObject in DocumentObjects)
            {
                // Check collision
                if (documentObject.IsPointColliding(new Vector2(e.X, e.Y)))
                {
                    documentObject.MouseDoubleClick(sender, e);
                    break;
                }
            }

            panel1.Invalidate();
        }

        private void ChangeZoom(float zoomLevel, MouseEventArgs e)
        {
            float oldViewWidth = panel1.Width * (1f / ZoomScale);
            float oldViewHeight = panel1.Height * (1f / ZoomScale);

            ZoomScale = zoomLevel;
            if (ZoomScale < 0.1f) ZoomScale = 0.1f;

            float newViewWidth = panel1.Width * (1f / ZoomScale);
            float newViewHeight = panel1.Height * (1f / ZoomScale);
            float changeViewWidth = newViewWidth - oldViewWidth;
            float changeViewHeight = newViewHeight - oldViewHeight;

            Vector2 newOrigin = Origin;
            newOrigin.X += (changeViewWidth * ((float)e.X / (float)panel1.Width));
            newOrigin.Y += (changeViewHeight * ((float)e.Y / (float)panel1.Height));

            Origin = newOrigin;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Dragging)
            {
                Vector2 newDrag = new Vector2((MousePosition.X - DragOrigin.X) / ZoomScale, (MousePosition.Y - DragOrigin.Y) / ZoomScale);
                DragOffset = newDrag;
                //panel1.Refresh();
                panel1.Invalidate();
            }

            if (ForceRedraw)
            {
                panel1.Invalidate();
            }
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (MousedObject == null)
            {
                foreach (DocumentObject documentObject in DocumentObjects)
                {
                    // Check collision
                    if (documentObject.IsPointColliding(new Vector2(e.X, e.Y)))
                    {
                        MousedObject = documentObject;
                        documentObject.MouseEnter(sender, e);
                        documentObject.MouseMove(sender, e);
                        panel1.Invalidate();
                        break;
                    }
                }
            }
            else
            {
                // Check collision
                if (MousedObject.IsPointColliding(new Vector2(e.X, e.Y)))
                {
                    MousedObject.MouseMove(sender, e);
                }
                else if (!MousedObject.MouseDragging)
                {
                    MousedObject.MouseLeave(sender, e);
                    MousedObject = null;
                    panel1.Invalidate();
                }
                else
                {
                    MousedObject.MouseMove(sender, e);
                }
            }
        }

        private void cbShowGrid_CheckedChanged(object sender, EventArgs e)
        {
            ShowGrid = cbShowGrid.Checked;
            panel1.Invalidate();
        }

        private void cbSnapGrid_CheckedChanged(object sender, EventArgs e)
        {
            GridSnap = cbSnapGrid.Checked;
            panel1.Invalidate();
        }

        private void numGridSize_ValueChanged(object sender, EventArgs e)
        {
            GridSize = (float)numGridSize.Value;
            panel1.Invalidate();
        }

        private void numGridOffsetX_ValueChanged(object sender, EventArgs e)
        {
            GridOffsetX = (float)numGridOffsetX.Value;
            if (GridOffsetX > GridSize)
            {
                GridOffsetX = GridSize;
                numGridOffsetX.Value = (decimal)GridOffsetX;
            }
            panel1.Invalidate();
        }

        private void numGridOffsetY_ValueChanged(object sender, EventArgs e)
        {
            GridOffsetY = (float)numGridOffsetY.Value;
            if (GridOffsetY > GridSize)
            {
                GridOffsetY = GridSize;
                numGridOffsetY.Value = (decimal)GridOffsetY;
            }
            panel1.Invalidate();
        }

        private void DocumentMaker_KeyPress(object? sender, KeyPressEventArgs e)
        {
            foreach (DocumentObject documentObject in DocumentObjects)
            {
                documentObject.KeyPress(sender, e);
            }
        }

        private void panel1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            return base.ProcessCmdKey(ref msg, keyData);

            /*bool processed = false;
            foreach (DocumentObject documentObject in DocumentObjects)
            {
                processed |= documentObject.ProcessCmdKey(ref msg, keyData);
            }

            return processed;*/
        }

        private void DocumentMaker_KeyDown(object? sender, KeyEventArgs e)
        {

        }

        private void DocumentMaker_KeyUp(object? sender, KeyEventArgs e)
        {
            foreach (DocumentObject documentObject in DocumentObjects)
            {
                documentObject.KeyUp(sender, e);
            }
        }

        private void btnAddTextBox_Click(object sender, EventArgs e)
        {
            DocumentTextBox documentTextBox = new DocumentTextBox(this, new Vector2(10, 200), 200, 60);
            DocumentObjects.Add(documentTextBox);
        }
    }
}
