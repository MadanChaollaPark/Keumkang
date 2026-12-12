using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class PRT_Class : Form
	{
		private IContainer components;

		public PRT_Class()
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
			base.ClientSize = new System.Drawing.Size(1584, 822);
			this.Font = new System.Drawing.Font("굴림", 10f);
			base.MaximizeBox = false;
			base.Name = "PRT_Class";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "PRT_Class";
			base.ResumeLayout(false);
		}
	}
}
