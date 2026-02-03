using System;
using System.Drawing;
using System.Windows.Forms;

namespace Drawing_Tool
{
    public partial class Form1 : Form
    {
        private Bitmap canvasBitmap;
        private Graphics g;
        private Point startPoint;
        private Point currentPoint;
        private bool isDrawing = false;

        private enum Tool { Pencil, Line, Rectangle, Circle, Eraser }
        private Tool currentTool = Tool.Pencil;

        private Pen drawPen = new Pen(Color.Black, 2);

        public Form1()
        {
            InitializeComponent();
            canvasBitmap = new Bitmap(picCanvas.Width, picCanvas.Height);
            picCanvas.Image = canvasBitmap;
            g = Graphics.FromImage(canvasBitmap);
            g.Clear(Color.White);
        }

        private void picCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            startPoint = e.Location;
            currentPoint = e.Location;
        }

        private void picCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;

            if (currentTool == Tool.Pencil || currentTool == Tool.Eraser)
            {
                Pen pen = currentTool == Tool.Eraser ? new Pen(Color.White, 10) : drawPen;
                g.DrawLine(pen, currentPoint, e.Location);
                currentPoint = e.Location;
                picCanvas.Invalidate();
            }
        }

        private void picCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;

            Rectangle rect = GetRectangle(startPoint, e.Location);

            switch (currentTool)
            {
                case Tool.Line:
                    g.DrawLine(drawPen, startPoint, e.Location);
                    break;
                case Tool.Rectangle:
                    g.DrawRectangle(drawPen, rect);
                    break;
                case Tool.Circle:
                    g.DrawEllipse(drawPen, rect);
                    break;
            }

            picCanvas.Invalidate();
        }

        private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),
                Math.Min(p1.Y, p2.Y),
                Math.Abs(p1.X - p2.X),
                Math.Abs(p1.Y - p2.Y));
        }

        private void btnPencil_Click(object sender, EventArgs e) => currentTool = Tool.Pencil;
        private void btnLine_Click(object sender, EventArgs e) => currentTool = Tool.Line;
        private void btnRect_Click(object sender, EventArgs e) => currentTool = Tool.Rectangle;
        private void btnCircle_Click(object sender, EventArgs e) => currentTool = Tool.Circle;
        private void btnEraser_Click(object sender, EventArgs e) => currentTool = Tool.Eraser;

        private void btnColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
                drawPen.Color = cd.Color;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            g.Clear(Color.White);
            picCanvas.Invalidate();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG Image|*.png";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                canvasBitmap.Save(sfd.FileName);
                MessageBox.Show("Image saved successfully!");
            }
        }
    }
}
