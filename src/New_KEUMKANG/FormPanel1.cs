using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using New_KEUMKANG.Properties;

namespace New_KEUMKANG
{
	public class FormPanel1 : Form
	{
		private Point mCurrentPosition = new Point(0, 0);

		private IContainer components;

		private Panel panel1;

		private Panel panel2;

		private Panel panel3;

		private Panel panel4;

		private Label label1;

		private Button button1;

		[DllImport("gdi32.dll")]
		private static extern IntPtr CreateRoundRectRgn(int x1, int y1, int x2, int y2, int cx, int cy);

		[DllImport("user32.dll")]
		private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

		public FormPanel1()
		{
			InitializeComponent();
		}

		private void FormPanel1_Load(object sender, EventArgs e)
		{
			IntPtr hRgn = CreateRoundRectRgn(0, 0, panel1.Width, panel1.Height, 15, 15);
			SetWindowRgn(panel1.Handle, hRgn, bRedraw: true);
			hRgn = CreateRoundRectRgn(0, 0, panel2.Width, panel2.Height, 15, 15);
			SetWindowRgn(panel2.Handle, hRgn, bRedraw: true);
		}

		private void panel2_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				panel1.Location = new Point(panel1.Location.X + (mCurrentPosition.X + e.X), panel1.Location.Y + (mCurrentPosition.Y + e.Y));
			}
		}

		private void panel2_MouseDown(object sender, MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left)
			{
				mCurrentPosition = new Point(-e.X, -e.Y);
			}
		}

		private void panel2_DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.FileDrop))
			{
				e.Effect = DragDropEffects.All;
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.panel1 = new System.Windows.Forms.Panel();
			this.panel2 = new System.Windows.Forms.Panel();
			this.button1 = new System.Windows.Forms.Button();
			this.panel4 = new System.Windows.Forms.Panel();
			this.panel3 = new System.Windows.Forms.Panel();
			this.label1 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel1.BackColor = System.Drawing.Color.Black;
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Location = new System.Drawing.Point(141, 62);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(900, 400);
			this.panel1.TabIndex = 0;
			this.panel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel2.BackColor = System.Drawing.Color.FromArgb(180, 218, 253);
			this.panel2.Controls.Add(this.button1);
			this.panel2.Controls.Add(this.panel4);
			this.panel2.Controls.Add(this.panel3);
			this.panel2.Controls.Add(this.label1);
			this.panel2.Location = new System.Drawing.Point(1, 1);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(898, 398);
			this.panel2.TabIndex = 1;
			this.panel2.DragEnter += new System.Windows.Forms.DragEventHandler(this.panel2_DragEnter);
			this.panel2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel2_MouseDown);
			this.panel2.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel2_MouseMove);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.FromArgb(188, 67, 50);
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.Font = new System.Drawing.Font("휴먼둥근헤드라인", 7f);
			this.button1.ForeColor = System.Drawing.Color.White;
			this.button1.Location = new System.Drawing.Point(861, 5);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(29, 21);
			this.button1.TabIndex = 5;
			this.button1.Text = "X";
			this.button1.UseVisualStyleBackColor = false;
			this.panel4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel4.BackgroundImage = New_KEUMKANG.Properties.Resources.KKICON;
			this.panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.panel4.Location = new System.Drawing.Point(8, 7);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(18, 18);
			this.panel4.TabIndex = 3;
			this.panel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel3.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Location = new System.Drawing.Point(8, 30);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(882, 360);
			this.panel3.TabIndex = 2;
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label1.Location = new System.Drawing.Point(26, 5);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(84, 19);
			this.label1.TabIndex = 4;
			this.label1.Text = "금강장사3.0";
			base.AutoScaleDimensions = new System.Drawing.SizeF(9f, 21f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(1184, 562);
			base.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 129);
			base.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			base.Name = "FormPanel1";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "FormPanel1";
			base.Load += new System.EventHandler(this.FormPanel1_Load);
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
