using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class Sindo : Form
	{
		private IContainer components;

		private Panel panel1;

		private Panel panel2;

		private Panel panel3;

		public Sindo()
		{
			InitializeComponent();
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
			this.panel3 = new System.Windows.Forms.Panel();
			base.SuspendLayout();
			this.panel1.Location = new System.Drawing.Point(12, 12);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(800, 426);
			this.panel1.TabIndex = 0;
			this.panel2.Location = new System.Drawing.Point(818, 12);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(800, 426);
			this.panel2.TabIndex = 1;
			this.panel3.Location = new System.Drawing.Point(9, 435);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(800, 426);
			this.panel3.TabIndex = 1;
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			base.ClientSize = new System.Drawing.Size(1600, 853);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("굴림", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 129);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.MaximumSize = new System.Drawing.Size(1600, 853);
			base.Name = "Sindo";
			this.Text = "금강장사3.0";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.ResumeLayout(false);
		}
	}
}
