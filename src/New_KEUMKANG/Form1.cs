using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class Form1 : Form
	{
		private IContainer components;

		private Label label1;

		private Button button1;

		private TextBox textBox1;

		private TextBox textBox2;

		private Label label2;

		private TextBox textBox3;

		private Label label3;

		private Button button2;

		private Button button3;

		private ComboBox comboBox1;

		public Form1()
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
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("굴림", 10f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(12, 46);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(52, 14);
			this.label1.TabIndex = 0;
			this.label1.Text = "수정일";
			this.button1.Location = new System.Drawing.Point(86, 106);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 30);
			this.button1.TabIndex = 1;
			this.button1.Text = "저 장";
			this.button1.UseVisualStyleBackColor = true;
			this.textBox1.Location = new System.Drawing.Point(66, 43);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(100, 23);
			this.textBox1.TabIndex = 2;
			this.textBox2.Location = new System.Drawing.Point(238, 43);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(100, 23);
			this.textBox2.TabIndex = 4;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("굴림", 10f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(187, 46);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(49, 14);
			this.label2.TabIndex = 3;
			this.label2.Text = "금  액";
			this.textBox3.Location = new System.Drawing.Point(66, 77);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(272, 23);
			this.textBox3.TabIndex = 6;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("굴림", 10f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(12, 80);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(49, 14);
			this.label3.TabIndex = 5;
			this.label3.Text = "내  역";
			this.button2.Location = new System.Drawing.Point(172, 106);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 30);
			this.button2.TabIndex = 7;
			this.button2.Text = "삭 제";
			this.button2.UseVisualStyleBackColor = true;
			this.button3.Location = new System.Drawing.Point(258, 106);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(80, 30);
			this.button3.TabIndex = 8;
			this.button3.Text = "닫 기";
			this.button3.UseVisualStyleBackColor = true;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new System.Drawing.Point(258, 12);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(80, 21);
			this.comboBox1.TabIndex = 9;
			base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(350, 148);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.textBox3);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("굴림", 10f);
			base.Name = "Form1";
			this.Text = "Form1";
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
