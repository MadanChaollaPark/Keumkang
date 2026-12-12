using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class Mail_Send_Set_List_Save1 : Form
	{
		private IContainer components;

		private Label label1;

		private Panel panel1;

		private Button button2;

		private Button button1;

		private TextBox textBox1;

		private Label label2;

		public Mail_Send_Set_List_Save1()
		{
			InitializeComponent();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (textBox1.Text == "")
			{
				MessageBox.Show("리스트명을 입력해 주세요.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				textBox1.Select();
			}
			else if (MessageBox.Show("우편발송 리스트를 저장하시겠습니까?", "금강장사3.0", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				Post1.mail_send_set_list1_name1 = textBox1.Text;
				button2.PerformClick();
				DialogResult = DialogResult.OK;
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{
			Panel panel = (Panel)sender;
			ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle, Color.Gray, 2, ButtonBorderStyle.Solid, Color.Gray, 2, ButtonBorderStyle.Solid, Color.Gray, 2, ButtonBorderStyle.Solid, Color.Gray, 2, ButtonBorderStyle.Solid);
		}

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				button1.PerformClick();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.Mail_Send_Set_List_Save1));
			this.label1 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(18, 2);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(197, 25);
			this.label1.TabIndex = 0;
			this.label1.Text = "우편발송 리스트 저장";
			this.panel1.Controls.Add(this.button2);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Controls.Add(this.textBox1);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Location = new System.Drawing.Point(10, 14);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(357, 100);
			this.panel1.TabIndex = 1;
			this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Location = new System.Drawing.Point(267, 57);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 33);
			this.button2.TabIndex = 3;
			this.button2.Text = "닫기";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.Location = new System.Drawing.Point(181, 57);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 33);
			this.button1.TabIndex = 2;
			this.button1.Text = "저장";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox1.Location = new System.Drawing.Point(81, 21);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(266, 25);
			this.textBox1.TabIndex = 1;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(10, 24);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(65, 19);
			this.label2.TabIndex = 0;
			this.label2.Text = "리스트명";
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(378, 124);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Mail_Send_Set_List_Save1";
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "금강장사3.0";
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
