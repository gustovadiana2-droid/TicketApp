namespace TicketApp
{
	partial class RegisterForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
			this.textBoxName = new System.Windows.Forms.TextBox();
			this.txtBoxPassword = new System.Windows.Forms.TextBox();
			this.textBoxComment = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.checkBoxSendNews = new System.Windows.Forms.CheckBox();
			this.checkBoxSendLetter = new System.Windows.Forms.CheckBox();
			this.comboBoxSource = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.buttonSubmit = new System.Windows.Forms.Button();
			this.textBoxLogin = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.btnGoToLogin = new System.Windows.Forms.LinkLabel();
			this.chkShowPassword = new System.Windows.Forms.CheckBox();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// textBoxName
			// 
			this.textBoxName.BackColor = System.Drawing.Color.Gainsboro;
			this.textBoxName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBoxName.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.textBoxName.Location = new System.Drawing.Point(180, 70);
			this.textBoxName.Name = "textBoxName";
			this.textBoxName.Size = new System.Drawing.Size(250, 39);
			this.textBoxName.TabIndex = 0;
			// 
			// txtBoxPassword
			// 
			this.txtBoxPassword.BackColor = System.Drawing.Color.Gainsboro;
			this.txtBoxPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtBoxPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtBoxPassword.Location = new System.Drawing.Point(180, 180);
			this.txtBoxPassword.Name = "txtBoxPassword";
			this.txtBoxPassword.PasswordChar = '*';
			this.txtBoxPassword.Size = new System.Drawing.Size(250, 39);
			this.txtBoxPassword.TabIndex = 1;
			// 
			// textBoxComment
			// 
			this.textBoxComment.BackColor = System.Drawing.Color.Gainsboro;
			this.textBoxComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBoxComment.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.textBoxComment.Location = new System.Drawing.Point(180, 300);
			this.textBoxComment.Multiline = true;
			this.textBoxComment.Name = "textBoxComment";
			this.textBoxComment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBoxComment.Size = new System.Drawing.Size(250, 60);
			this.textBoxComment.TabIndex = 2;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(30, 73);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(82, 32);
			this.label1.TabIndex = 3;
			this.label1.Text = "Ф.И.О.";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(30, 183);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(96, 32);
			this.label2.TabIndex = 4;
			this.label2.Text = "Пароль";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(30, 303);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(167, 32);
			this.label3.TabIndex = 5;
			this.label3.Text = "Комментарий";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.radioButton3);
			this.groupBox1.Controls.Add(this.radioButton2);
			this.groupBox1.Controls.Add(this.radioButton1);
			this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.groupBox1.ForeColor = System.Drawing.Color.White;
			this.groupBox1.Location = new System.Drawing.Point(180, 380);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(250, 110);
			this.groupBox1.TabIndex = 6;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Ваша роль";
			// 
			// radioButton3
			// 
			this.radioButton3.AutoSize = true;
			this.radioButton3.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.radioButton3.Location = new System.Drawing.Point(15, 80);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(189, 34);
			this.radioButton3.TabIndex = 2;
			this.radioButton3.Text = "Администратор";
			this.radioButton3.UseVisualStyleBackColor = true;
			// 
			// radioButton2
			// 
			this.radioButton2.AutoSize = true;
			this.radioButton2.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.radioButton2.Location = new System.Drawing.Point(15, 50);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(105, 34);
			this.radioButton2.TabIndex = 1;
			this.radioButton2.Text = "Кассир";
			this.radioButton2.UseVisualStyleBackColor = true;
			// 
			// radioButton1
			// 
			this.radioButton1.AutoSize = true;
			this.radioButton1.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.radioButton1.Location = new System.Drawing.Point(15, 20);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(150, 34);
			this.radioButton1.TabIndex = 0;
			this.radioButton1.Text = "Покупатель";
			this.radioButton1.UseVisualStyleBackColor = true;
			// 
			// checkBoxSendNews
			// 
			this.checkBoxSendNews.AutoSize = true;
			this.checkBoxSendNews.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.checkBoxSendNews.ForeColor = System.Drawing.Color.White;
			this.checkBoxSendNews.Location = new System.Drawing.Point(180, 510);
			this.checkBoxSendNews.Name = "checkBoxSendNews";
			this.checkBoxSendNews.Size = new System.Drawing.Size(245, 34);
			this.checkBoxSendNews.TabIndex = 7;
			this.checkBoxSendNews.Text = "Подписка на новости";
			this.checkBoxSendNews.UseVisualStyleBackColor = true;
			// 
			// checkBoxSendLetter
			// 
			this.checkBoxSendLetter.AutoSize = true;
			this.checkBoxSendLetter.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.checkBoxSendLetter.ForeColor = System.Drawing.Color.White;
			this.checkBoxSendLetter.Location = new System.Drawing.Point(180, 540);
			this.checkBoxSendLetter.Name = "checkBoxSendLetter";
			this.checkBoxSendLetter.Size = new System.Drawing.Size(231, 34);
			this.checkBoxSendLetter.TabIndex = 8;
			this.checkBoxSendLetter.Text = "Подписка на афишу";
			this.checkBoxSendLetter.UseVisualStyleBackColor = true;
			// 
			// comboBoxSource
			// 
			this.comboBoxSource.BackColor = System.Drawing.Color.Gainsboro;
			this.comboBoxSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBoxSource.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.comboBoxSource.FormattingEnabled = true;
			this.comboBoxSource.Location = new System.Drawing.Point(180, 600);
			this.comboBoxSource.Name = "comboBoxSource";
			this.comboBoxSource.Size = new System.Drawing.Size(250, 39);
			this.comboBoxSource.TabIndex = 9;
			this.comboBoxSource.SelectedIndexChanged += new System.EventHandler(this.comboBoxSource_SelectedIndexChanged);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(30, 603);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(139, 32);
			this.label4.TabIndex = 10;
			this.label4.Text = "Откуда вы?";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Microsoft JhengHei", 15.85714F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(90, 10);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(551, 47);
			this.label5.TabIndex = 11;
			this.label5.Text = "Регистрация в БилетОнлайн";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// buttonSubmit
			// 
			this.buttonSubmit.BackColor = System.Drawing.Color.MistyRose;
			this.buttonSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.buttonSubmit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.buttonSubmit.Location = new System.Drawing.Point(180, 660);
			this.buttonSubmit.Name = "buttonSubmit";
			this.buttonSubmit.Size = new System.Drawing.Size(250, 40);
			this.buttonSubmit.TabIndex = 12;
			this.buttonSubmit.Text = "Зарегистрироваться";
			this.buttonSubmit.UseVisualStyleBackColor = false;
			this.buttonSubmit.Click += new System.EventHandler(this.buttonSubmit_Click);
			// 
			// textBoxLogin
			// 
			this.textBoxLogin.BackColor = System.Drawing.Color.Gainsboro;
			this.textBoxLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBoxLogin.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.textBoxLogin.Location = new System.Drawing.Point(180, 120);
			this.textBoxLogin.Name = "textBoxLogin";
			this.textBoxLogin.Size = new System.Drawing.Size(250, 39);
			this.textBoxLogin.TabIndex = 13;
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label6.ForeColor = System.Drawing.Color.White;
			this.label6.Location = new System.Drawing.Point(30, 123);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(81, 32);
			this.label6.TabIndex = 14;
			this.label6.Text = "Логин";
			// 
			// btnGoToLogin
			// 
			this.btnGoToLogin.AutoSize = true;
			this.btnGoToLogin.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnGoToLogin.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.btnGoToLogin.LinkColor = System.Drawing.Color.MistyRose;
			this.btnGoToLogin.Location = new System.Drawing.Point(230, 730);
			this.btnGoToLogin.Name = "btnGoToLogin";
			this.btnGoToLogin.Size = new System.Drawing.Size(183, 30);
			this.btnGoToLogin.TabIndex = 15;
			this.btnGoToLogin.TabStop = true;
			this.btnGoToLogin.Text = "Перейти ко входу";
			this.btnGoToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.btnGoToLogin_LinkClicked);
			// 
			// chkShowPassword
			// 
			this.chkShowPassword.AutoSize = true;
			this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 8F);
			this.chkShowPassword.ForeColor = System.Drawing.Color.White;
			this.chkShowPassword.Location = new System.Drawing.Point(180, 215);
			this.chkShowPassword.Name = "chkShowPassword";
			this.chkShowPassword.Size = new System.Drawing.Size(186, 29);
			this.chkShowPassword.TabIndex = 16;
			this.chkShowPassword.Text = "Показать пароль";
			this.chkShowPassword.UseVisualStyleBackColor = true;
			this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
			// 
			// RegisterForm
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.AutoScroll = true;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
			this.ClientSize = new System.Drawing.Size(500, 780);
			this.Controls.Add(this.chkShowPassword);
			this.Controls.Add(this.btnGoToLogin);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.textBoxLogin);
			this.Controls.Add(this.buttonSubmit);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.comboBoxSource);
			this.Controls.Add(this.checkBoxSendLetter);
			this.Controls.Add(this.checkBoxSendNews);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.textBoxComment);
			this.Controls.Add(this.txtBoxPassword);
			this.Controls.Add(this.textBoxName);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "RegisterForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Регистрация в БилетОнлайн";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RegisterForm_FormClosing);
			this.Load += new System.EventHandler(this.RegisterForm_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox textBoxName;
		private System.Windows.Forms.TextBox txtBoxPassword;
		private System.Windows.Forms.TextBox textBoxComment;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.RadioButton radioButton1;
		private System.Windows.Forms.RadioButton radioButton3;
		private System.Windows.Forms.RadioButton radioButton2;
		private System.Windows.Forms.CheckBox checkBoxSendNews;
		private System.Windows.Forms.CheckBox checkBoxSendLetter;
		private System.Windows.Forms.ComboBox comboBoxSource;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Button buttonSubmit;
		private System.Windows.Forms.TextBox textBoxLogin;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.LinkLabel btnGoToLogin;
		private System.Windows.Forms.CheckBox chkShowPassword;
		private System.Windows.Forms.ToolTip toolTip1;
	}
}