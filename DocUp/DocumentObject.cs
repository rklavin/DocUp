using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DocUp
{
    public class DocumentObject
    {
        public Vector2 Location { get; set; } = Vector2.Zero;
        public Vector2 DragOffset { get; set; } = Vector2.Zero;
        public int Width { get; set; }
        public int Height { get; set; }
        public ContentAlignment Alignment { get; set; } = ContentAlignment.TopLeft;
        public bool Selected = false;

        internal bool MouseEntered = false;
        internal bool MouseDowned = false;
        internal Vector2 MouseDownLocation = Vector2.Zero;
        public bool MouseDragging { internal set; get; } = false;
        internal bool ShowOutline = false;
        internal bool Editing = false;
        internal DocumentMaker Parent;

        public static Dictionary<ContentAlignment, StringFormat> StringAlignmentLookup = new Dictionary<ContentAlignment, StringFormat>()  {
            { ContentAlignment.TopLeft, new StringFormat{ LineAlignment = StringAlignment.Near, Alignment = StringAlignment.Near } },
            { ContentAlignment.TopCenter, new StringFormat{ LineAlignment = StringAlignment.Near, Alignment = StringAlignment.Center } },
            { ContentAlignment.TopRight, new StringFormat{ LineAlignment = StringAlignment.Near, Alignment = StringAlignment.Far } },
            { ContentAlignment.MiddleLeft, new StringFormat{ LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Near } },
            { ContentAlignment.MiddleCenter, new StringFormat{ LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center } },
            { ContentAlignment.MiddleRight, new StringFormat{ LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Far } },
            { ContentAlignment.BottomLeft, new StringFormat{ LineAlignment = StringAlignment.Far, Alignment = StringAlignment.Near } },
            { ContentAlignment.BottomCenter, new StringFormat{ LineAlignment = StringAlignment.Far, Alignment = StringAlignment.Center } },
            { ContentAlignment.BottomRight, new StringFormat{ LineAlignment = StringAlignment.Far, Alignment = StringAlignment.Far } },
        };

        public DocumentObject(DocumentMaker parent)
        {
            Parent = parent;
        }

        public DocumentObject(DocumentMaker parent, Vector2 position) : this(parent)
        {
            Location = position;
        }

        public DocumentObject(DocumentMaker parent, Vector2 position, int width, int height) : this(parent, position)
        {
            Width = width;
            Height = height;
        }

        internal float GetDisplayX(float baseX)
        {
            return (Parent.Origin.X + Parent.DragOffset.X + baseX) * Parent.ZoomScale;
        }

        internal float GetDisplayY(float baseY)
        {
            return (Parent.Origin.Y + Parent.DragOffset.Y + baseY) * Parent.ZoomScale;
        }

        internal float GetMyX()
        {
            return Location.X + DragOffset.X;
        }

        internal float GetMyY()
        {
            return Location.Y + DragOffset.Y;
        }

        public bool IsPointColliding(Vector2 point)
        {
            return ((point.X >= GetDisplayX(Location.X + DragOffset.X)) && (point.X <= GetDisplayX(Location.X + DragOffset.X + Width))
                && (point.Y >= GetDisplayY(Location.Y + DragOffset.Y)) && (point.Y <= GetDisplayY(Location.Y + DragOffset.Y + Height)));
        }

        public virtual void MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                MouseDowned = true;
                MouseDownLocation = new Vector2(Control.MousePosition.X, Control.MousePosition.Y);
            }
        }

        public virtual void MouseDownOff(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                MouseDowned = false;
                if (Selected) Selected = false;
                Editing = false;
            }
        }

        public virtual void MouseUp(object sender, MouseEventArgs e)
        {
            if (MouseDowned)
            {
                MouseDowned = false;
                if ((!MouseDragging) && IsPointColliding(new Vector2(e.X, e.Y)))
                {
                    Selected = !Selected;
                }

                Parent.Cursor = Selected ? Cursors.SizeAll : Cursors.Default;
            }

            if (MouseDragging)
            {
                MouseDragging = false;
                Location += DragOffset;
                DragOffset = Vector2.Zero;
                Parent.ForceRedraw = false;
            }
        }

        public virtual void MouseEnter(object sender, EventArgs e)
        {
            if (!MouseEntered)
            {
                MouseEntered = true;
                ShowOutline = true;

                if (Selected) Parent.Cursor = Cursors.SizeAll;
            }
        }

        public virtual void MouseLeave(object sender, EventArgs e)
        {
            if (MouseEntered)
            {
                MouseEntered = false;
                ShowOutline = false;

                Parent.Cursor = Cursors.Default;
            }
        }

        public virtual void MouseMove(object sender, MouseEventArgs e)
        {
            Vector2 mousePosition = new Vector2(Control.MousePosition.X, Control.MousePosition.Y);
            Vector2 mouseDifference = (mousePosition - MouseDownLocation) / Parent.ZoomScale;

            if (MouseDowned)
            {
                if (mouseDifference.Length() >= 5)
                {
                    MouseDragging = true;
                    Selected = true;
                    Parent.Cursor = Cursors.SizeAll;
                }
            }

            if (MouseDragging)
            {
                if (Parent.GridSnap)
                {
                    // TODO: Change snap point by Alignment

                    Vector2 snapDifference = Vector2.Zero;
                    snapDifference.X = Location.X - ((float)Math.Round(Location.X / Parent.GridSize) * Parent.GridSize) + Parent.GridOffsetX;
                    snapDifference.Y = Location.Y - ((float)Math.Round(Location.Y / Parent.GridSize) * Parent.GridSize) + Parent.GridOffsetY;

                    Vector2 snapPosition = Vector2.Zero;
                    snapPosition.X = ((float)Math.Round(mouseDifference.X / Parent.GridSize) * Parent.GridSize) + Parent.GridOffsetX;
                    snapPosition.Y = ((float)Math.Round(mouseDifference.Y / Parent.GridSize) * Parent.GridSize) + Parent.GridOffsetY;
                    DragOffset = snapPosition - snapDifference;
                }
                else
                {
                    DragOffset = mouseDifference;
                }

                Parent.ForceRedraw = true;
            }
        }

        public virtual void MouseCaptureChanged(object sender, EventArgs e)
        {
            //Selected = false;
        }

        public virtual void MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Editing = true;
        }

        public virtual void KeyPress(object? sender, KeyPressEventArgs e)
        {

        }

        public virtual void KeyDown(object? sender, KeyEventArgs e)
        {

        }

        public virtual void KeyUp(object? sender, KeyEventArgs e)
        {

        }

        public virtual bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            return false;
        }

        public virtual void Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
