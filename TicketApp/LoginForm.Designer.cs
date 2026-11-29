namespace TicketApp
{
	partial class LoginForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
			this.label1 = new System.Windows.Forms.Label();
			this.txtLogin = new System.Windows.Forms.TextBox();
			this.txtPassword = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.btnLogin = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			this.linkRegister = new System.Windows.Forms.LinkLabel();
			this.chkShowPasswordLog = new System.Windows.Forms.CheckBox();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(69, 90);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(86, 32);
			this.label1.TabIndex = 0;
			this.label1.Text = "Логин:";
			// 
			// txtLogin
			// 
			this.txtLogin.BackColor = System.Drawing.Color.Gainsboro;
			this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLogin.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtLogin.Location = new System.Drawing.Point(220, 86);
			this.txtLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtLogin.Name = "txtLogin";
			this.txtLogin.Size = new System.Drawing.Size(384, 39);
			this.txtLogin.TabIndex = 1;
			// 
			// txtPassword
			// 
			this.txtPassword.BackColor = System.Drawing.Color.Gainsboro;
			this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtPassword.Location = new System.Drawing.Point(220, 180);
			this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtPassword.Name = "txtPassword";
			this.txtPassword.PasswordChar = '*';
			this.txtPassword.Size = new System.Drawing.Size(384, 39);
			this.txtPassword.TabIndex = 2;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(69, 184);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(101, 32);
			this.label2.TabIndex = 3;
			this.label2.Text = "Пароль:";
			// 
			// btnLogin
			// 
			this.btnLogin.BackColor = System.Drawing.Color.MistyRose;
			this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnLogin.Location = new System.Drawing.Point(82, 360);
			this.btnLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnLogin.Name = "btnLogin";
			this.btnLogin.Size = new System.Drawing.Size(248, 68);
			this.btnLogin.TabIndex = 4;
			this.btnLogin.Text = "Войти";
			this.btnLogin.UseVisualStyleBackColor = false;
			this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
			// 
			// btnCancel
			// 
			this.btnCancel.BackColor = System.Drawing.Color.MistyRose;
			this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnCancel.Location = new System.Drawing.Point(358, 360);
			this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(248, 68);
			this.btnCancel.TabIndex = 5;
			this.btnCancel.Text = "Отмена";
			this.btnCancel.UseVisualStyleBackColor = false;
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			// 
			// linkRegister
			// 
			this.linkRegister.AutoSize = true;
			this.linkRegister.Cursor = System.Windows.Forms.Cursors.Hand;
			this.linkRegister.Font = new System.Drawing.Font("Segoe UI", 9F);
			this.linkRegister.LinkColor = System.Drawing.Color.MistyRose;
			this.linkRegister.Location = new System.Drawing.Point(248, 480);
			this.linkRegister.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.linkRegister.Name = "linkRegister";
			this.linkRegister.Size = new System.Drawing.Size(208, 30);
			this.linkRegister.TabIndex = 6;
			this.linkRegister.TabStop = true;
			this.linkRegister.Text = "Зарегистрироваться";
			this.linkRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkRegister_LinkClicked);
			// 
			// chkShowPasswordLog
			// 
			this.chkShowPasswordLog.AutoSize = true;
			this.chkShowPasswordLog.Font = new System.Drawing.Font("Segoe UI", 8F);
			this.chkShowPasswordLog.ForeColor = System.Drawing.Color.White;
			this.chkShowPasswordLog.Location = new System.Drawing.Point(220, 234);
			this.chkShowPasswordLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.chkShowPasswordLog.Name = "chkShowPasswordLog";
			this.chkShowPasswordLog.Size = new System.Drawing.Size(186, 29);
			this.chkShowPasswordLog.TabIndex = 17;
			this.chkShowPasswordLog.Text = "Показать пароль";
			this.chkShowPasswordLog.UseVisualStyleBackColor = true;
			this.chkShowPasswordLog.CheckedChanged += new System.EventHandler(this.chkShowPasswordLog_CheckedChanged);
			// 
			// LoginForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
			this.ClientSize = new System.Drawing.Size(688, 570);
			this.Controls.Add(this.chkShowPasswordLog);
			this.Controls.Add(this.linkRegister);
			this.Controls.Add(this.btnCancel);
			this.Controls.Add(this.btnLogin);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtPassword);
			this.Controls.Add(this.txtLogin);
			this.Controls.Add(this.label1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "LoginForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Вход в систему";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtLogin;
		private System.Windows.Forms.TextBox txtPassword;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button btnLogin;
		private System.Windows.Forms.Button btnCancel;
		private System.Windows.Forms.LinkLabel linkRegister;
		private System.Windows.Forms.CheckBox chkShowPasswordLog;
		private System.Windows.Forms.ToolTip toolTip1;
	}
}