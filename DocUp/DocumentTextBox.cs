using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DocUp
{
    public partial class DocumentTextBox : DocumentObject
    {
        public string Text { get; set; } = string.Empty;
        public float FontSize = 16f;
        public Color FontColor = Color.Black;
        public int CursorPosition = 0;
        public bool CursorBlink = false;
        private System.Windows.Forms.Timer BlinkTimer = new System.Windows.Forms.Timer();

        public DocumentTextBox(DocumentMaker parent) : base(parent)
        {
            Text = "Hello World!";
            CursorPosition = Text.Length - 1;

            BlinkTimer.Interval = 500;
            BlinkTimer.Enabled = true;
            BlinkTimer.Tick += timer1_Tick;
        }

        public DocumentTextBox(DocumentMaker parent, Vector2 position) : base(parent, position)
        {
            Text = "Hello World!";
            CursorPosition = Text.Length - 1;

            BlinkTimer.Interval = 500;
            BlinkTimer.Enabled = true;
            BlinkTimer.Tick += timer1_Tick;
        }

        public DocumentTextBox(DocumentMaker parent, Vector2 position, int width, int height) : base(parent, position, width, height)
        {
            Text = "Hello World!";
            CursorPosition = Text.Length - 1;

            BlinkTimer.Interval = 500;
            BlinkTimer.Enabled = true;
            BlinkTimer.Tick += timer1_Tick;
        }


        private StringFormat GetStringFormat()
        {
            StringFormat stringFormat = StringAlignmentLookup[Alignment];

            return stringFormat;
        }

        public override void MouseDown(object sender, MouseEventArgs e)
        {
            base.MouseDown(sender, e);
        }

        public override void MouseUp(object sender, MouseEventArgs e)
        {
            base.MouseUp(sender, e);
        }

        public override void Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Black, 2 * Parent.ZoomScale);
            //pen.DashCap = System.Drawing.Drawing2D.DashCap.Round;
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            pen.DashPattern = [10, 5];

            if (ShowOutline || Selected)
            {
                //g.DrawRectangle(pen, GetX(Location.X + 2), GetY(Location.Y + 2), (Width - 3) * Parent.ZoomScale, (Height - 3) * Parent.ZoomScale);
                g.DrawLine(pen, GetDisplayX(GetMyX() + 1), GetDisplayY(GetMyY() + 1), GetDisplayX(GetMyX() + Width - 1), GetDisplayY(GetMyY() + 1));
                g.DrawLine(pen, GetDisplayX(GetMyX() + Width - 1), GetDisplayY(GetMyY() + 1), GetDisplayX(GetMyX() + Width - 1), GetDisplayY(GetMyY() + Height - 1));
                g.DrawLine(pen, GetDisplayX(GetMyX() + Width - 1), GetDisplayY(GetMyY() + Height - 1), GetDisplayX(GetMyX() + 1), GetDisplayY(GetMyY() + Height - 1));
                g.DrawLine(pen, GetDisplayX(GetMyX() + 1), GetDisplayY(GetMyY() + Height - 1), GetDisplayX(GetMyX() + 1), GetDisplayY(GetMyY() + 1));
            }

            // Draw grabbers
            if (Selected)
            {
                DrawGrabber(g, 1, 1);
                DrawGrabber(g, (Width - 0) / 2, 1);
                DrawGrabber(g, Width - 1, 1);
                DrawGrabber(g, 1, (Height - 0) / 2);
                DrawGrabber(g, 1, Height - 1);
                DrawGrabber(g, Width - 1, (Height - 0) / 2);
                DrawGrabber(g, (Width - 0) / 2, Height - 1);
                DrawGrabber(g, Width - 1, Height - 1);
            }

            int cursorCharacter = CursorPosition;
            if (cursorCharacter < 0) cursorCharacter = 0;
            CharacterRange[] characterRanges = { new CharacterRange(cursorCharacter, 1), new CharacterRange(cursorCharacter - 1, 2) };
            StringFormat stringFormat = GetStringFormat();
            stringFormat.SetMeasurableCharacterRanges(characterRanges);

            Font font = new Font(FontFamily.GenericSerif, FontSize * Parent.ZoomScale);
            Brush brush = new SolidBrush(FontColor);
            RectangleF layoutRectangle = new RectangleF(GetDisplayX(GetMyX()), GetDisplayY(GetMyY()), (Width - 5) * Parent.ZoomScale, (Height - 5) * Parent.ZoomScale);
            g.DrawString(Text, font, brush, layoutRectangle, stringFormat);

            if (Editing)
            {
                // Measure two ranges in string.
                Region[] stringRegions = e.Graphics.MeasureCharacterRanges(Text, font, layoutRectangle, stringFormat);

                // Get character rectangle
                RectangleF measureRect = stringRegions[0].GetBounds(e.Graphics);
                // For some reason the first "Space" character comes back with 0 measurement
                //if (measureRect.Width <= 0) measureRect = stringRegions[1].GetBounds(e.Graphics);

                // Draw cursor
                if (CursorBlink) g.DrawLine(new Pen(Color.Black, 2), measureRect.X + measureRect.Width, measureRect.Y, measureRect.X + measureRect.Width, measureRect.Y + measureRect.Height);
            }
        }

        private void DrawGrabber(Graphics g, float x, float y)
        {
            Brush brush = new SolidBrush(Color.Black);
            g.FillRectangle(brush, GetDisplayX(GetMyX() + x - 3), GetDisplayY(GetMyY() + y - 3), 6 * Parent.ZoomScale, 6 * Parent.ZoomScale);
        }

        public override void MouseEnter(object sender, EventArgs e)
        {
            base.MouseEnter(sender, e);
        }

        public override void MouseLeave(object sender, EventArgs e)
        {
            base.MouseLeave(sender, e);
        }

        public override void KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (Editing)
            {
                if (e.KeyChar == (char)Keys.Back)
                {
                    Text = Text.Remove(CursorPosition, 1);
                    CursorPosition -= 1;
                }
                else
                {
                    Text = Text.Insert(CursorPosition + 1, e.KeyChar.ToString());
                    CursorPosition += 1;
                }

                if (CursorPosition < 0) CursorPosition = 0;
                if (CursorPosition > Text.Length - 1) CursorPosition = Text.Length - 1;

                Parent.ForceRedraw = true;
            }
        }

        public override void KeyDown(object? sender, KeyEventArgs e)
        {
            base.KeyDown(sender, e);
        }

        public override void KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                CursorPosition -= 1;
            }
            else if (e.KeyCode == Keys.Right)
            {
                CursorPosition += 1;
            }

            if (CursorPosition < 0) CursorPosition = 0;
            if (CursorPosition > Text.Length - 1) CursorPosition = Text.Length - 1;

            Parent.ForceRedraw = true;
        }

        public override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            /*if (Editing)
            {
                Text += keyData;
                return true;
            }

            return false;*/

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void timer1_Tick(object? sender, EventArgs e)
        {
            CursorBlink = !CursorBlink;
            Parent.ForceRedraw = true;
        }
    }
}
