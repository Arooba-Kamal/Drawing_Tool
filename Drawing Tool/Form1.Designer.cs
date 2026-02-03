namespace Drawing_Tool
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.picCanvas = new System.Windows.Forms.PictureBox();
            this.btnPencil = new System.Windows.Forms.Button();
            this.btnLine = new System.Windows.Forms.Button();
            this.btnRect = new System.Windows.Forms.Button();
            this.btnCircle = new System.Windows.Forms.Button();
            this.btnEraser = new System.Windows.Forms.Button();
            this.btnColor = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.picCanvas)).BeginInit();
            this.SuspendLayout();

            // Form
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Text = "Drawing Tools App";
            this.BackColor = System.Drawing.Color.LightGray;

            // picCanvas
            this.picCanvas.BackColor = System.Drawing.Color.White;
            this.picCanvas.Location = new System.Drawing.Point(20, 70);
            this.picCanvas.Size = new System.Drawing.Size(850, 450);
            this.picCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCanvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseDown);
            this.picCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseMove);
            this.picCanvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseUp);

            // Buttons
            int x = 20;

            this.btnPencil.Text = "Pencil";
            this.btnPencil.Location = new System.Drawing.Point(x, 20);
            this.btnPencil.Click += new System.EventHandler(this.btnPencil_Click);

            x += 80;
            this.btnLine.Text = "Line";
            this.btnLine.Location = new System.Drawing.Point(x, 20);
            this.btnLine.Click += new System.EventHandler(this.btnLine_Click);

            x += 80;
            this.btnRect.Text = "Rectangle";
            this.btnRect.Location = new System.Drawing.Point(x, 20);
            this.btnRect.Click += new System.EventHandler(this.btnRect_Click);

            x += 90;
            this.btnCircle.Text = "Circle";
            this.btnCircle.Location = new System.Drawing.Point(x, 20);
            this.btnCircle.Click += new System.EventHandler(this.btnCircle_Click);

            x += 80;
            this.btnEraser.Text = "Eraser";
            this.btnEraser.Location = new System.Drawing.Point(x, 20);
            this.btnEraser.Click += new System.EventHandler(this.btnEraser_Click);

            x += 80;
            this.btnColor.Text = "Color";
            this.btnColor.Location = new System.Drawing.Point(x, 20);
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);

            x += 80;
            this.btnSave.Text = "Save";
            this.btnSave.Location = new System.Drawing.Point(x, 20);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            x += 80;
            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(x, 20);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // Controls
            this.Controls.Add(this.picCanvas);
            this.Controls.Add(this.btnPencil);
            this.Controls.Add(this.btnLine);
            this.Controls.Add(this.btnRect);
            this.Controls.Add(this.btnCircle);
            this.Controls.Add(this.btnEraser);
            this.Controls.Add(this.btnColor);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClear);

            ((System.ComponentModel.ISupportInitialize)(this.picCanvas)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox picCanvas;
        private System.Windows.Forms.Button btnPencil;
        private System.Windows.Forms.Button btnLine;
        private System.Windows.Forms.Button btnRect;
        private System.Windows.Forms.Button btnCircle;
        private System.Windows.Forms.Button btnEraser;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
    }
}
