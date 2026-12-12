using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class FormClass : Form
	{
		private IContainer components;

		public FormClass()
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
			base.SuspendLayout();
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			base.ClientSize = new System.Drawing.Size(1600, 853);
			this.Font = new System.Drawing.Font("굴림", 10f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.MaximumSize = new System.Drawing.Size(1600, 853);
			base.Name = "Chukwon";
			this.Text = "금강장사3.0";
			base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			base.ResumeLayout(false);
		}
	}
}
