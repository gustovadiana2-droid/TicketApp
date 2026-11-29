namespace TicketApp
{
	partial class SettingsForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
			this.tabControl1 = new System.Windows.Forms.TabControl();
			this.tabProfile = new System.Windows.Forms.TabPage();
			this.txtProfileLogin = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.txtProfileRole = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.txtProfileName = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.tabSettings = new System.Windows.Forms.TabPage();
			this.numRefreshInterval = new System.Windows.Forms.NumericUpDown();
			this.label5 = new System.Windows.Forms.Label();
			this.trackFontSize = new System.Windows.Forms.TrackBar();
			this.label4 = new System.Windows.Forms.Label();
			this.checkFullScreen = new System.Windows.Forms.CheckBox();
			this.tabFeedback = new System.Windows.Forms.TabPage();
			this.txtFeedbackEmail = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.btnSendFeedback = new System.Windows.Forms.Button();
			this.rtbFeedback = new System.Windows.Forms.RichTextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.btnSaveSettings = new System.Windows.Forms.Button();
			this.btnClose = new System.Windows.Forms.Button();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.tabControl1.SuspendLayout();
			this.tabProfile.SuspendLayout();
			this.tabSettings.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numRefreshInterval)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.trackFontSize)).BeginInit();
			this.tabFeedback.SuspendLayout();
			this.SuspendLayout();
			// 
			// tabControl1
			// 
			this.tabControl1.Controls.Add(this.tabProfile);
			this.tabControl1.Controls.Add(this.tabSettings);
			this.tabControl1.Controls.Add(this.tabFeedback);
			this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.tabControl1.Location = new System.Drawing.Point(34, 38);
			this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new System.Drawing.Size(1100, 600);
			this.tabControl1.TabIndex = 0;
			// 
			// tabProfile
			// 
			this.tabProfile.BackColor = System.Drawing.Color.WhiteSmoke;
			this.tabProfile.Controls.Add(this.txtProfileLogin);
			this.tabProfile.Controls.Add(this.label3);
			this.tabProfile.Controls.Add(this.txtProfileRole);
			this.tabProfile.Controls.Add(this.label2);
			this.tabProfile.Controls.Add(this.txtProfileName);
			this.tabProfile.Controls.Add(this.label1);
			this.tabProfile.Location = new System.Drawing.Point(4, 40);
			this.tabProfile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.tabProfile.Name = "tabProfile";
			this.tabProfile.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.tabProfile.Size = new System.Drawing.Size(1092, 556);
			this.tabProfile.TabIndex = 0;
			this.tabProfile.Text = "Профиль";
			// 
			// txtProfileLogin
			// 
			this.txtProfileLogin.BackColor = System.Drawing.Color.White;
			this.txtProfileLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtProfileLogin.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtProfileLogin.Location = new System.Drawing.Point(330, 330);
			this.txtProfileLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtProfileLogin.Name = "txtProfileLogin";
			this.txtProfileLogin.ReadOnly = true;
			this.txtProfileLogin.Size = new System.Drawing.Size(480, 39);
			this.txtProfileLogin.TabIndex = 5;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label3.Location = new System.Drawing.Point(69, 334);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(86, 32);
			this.label3.TabIndex = 4;
			this.label3.Text = "Логин:";
			// 
			// txtProfileRole
			// 
			this.txtProfileRole.BackColor = System.Drawing.Color.White;
			this.txtProfileRole.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtProfileRole.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtProfileRole.Location = new System.Drawing.Point(330, 210);
			this.txtProfileRole.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtProfileRole.Name = "txtProfileRole";
			this.txtProfileRole.ReadOnly = true;
			this.txtProfileRole.Size = new System.Drawing.Size(480, 39);
			this.txtProfileRole.TabIndex = 3;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label2.Location = new System.Drawing.Point(69, 214);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(252, 32);
			this.label2.TabIndex = 2;
			this.label2.Text = "Ваша роль в системе:";
			// 
			// txtProfileName
			// 
			this.txtProfileName.BackColor = System.Drawing.Color.White;
			this.txtProfileName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtProfileName.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtProfileName.Location = new System.Drawing.Point(330, 90);
			this.txtProfileName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtProfileName.Name = "txtProfileName";
			this.txtProfileName.ReadOnly = true;
			this.txtProfileName.Size = new System.Drawing.Size(480, 39);
			this.txtProfileName.TabIndex = 1;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label1.Location = new System.Drawing.Point(69, 94);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(137, 32);
			this.label1.TabIndex = 0;
			this.label1.Text = "Ваше ФИО:";
			// 
			// tabSettings
			// 
			this.tabSettings.BackColor = System.Drawing.Color.WhiteSmoke;
			this.tabSettings.Controls.Add(this.numRefreshInterval);
			this.tabSettings.Controls.Add(this.label5);
			this.tabSettings.Controls.Add(this.trackFontSize);
			this.tabSettings.Controls.Add(this.label4);
			this.tabSettings.Controls.Add(this.checkFullScreen);
			this.tabSettings.Location = new System.Drawing.Point(4, 40);
			this.tabSettings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.tabSettings.Name = "tabSettings";
			this.tabSettings.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.tabSettings.Size = new System.Drawing.Size(1092, 556);
			this.tabSettings.TabIndex = 1;
			this.tabSettings.Text = "Настройки";
			// 
			// numRefreshInterval
			// 
			this.numRefreshInterval.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.numRefreshInterval.Location = new System.Drawing.Point(82, 360);
			this.numRefreshInterval.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.numRefreshInterval.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
			this.numRefreshInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
			this.numRefreshInterval.Name = "numRefreshInterval";
			this.numRefreshInterval.Size = new System.Drawing.Size(165, 39);
			this.numRefreshInterval.TabIndex = 4;
			this.numRefreshInterval.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label5.Location = new System.Drawing.Point(76, 300);
			this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(325, 32);
			this.label5.TabIndex = 3;
			this.label5.Text = "Интервал обновления (сек):";
			// 
			// trackFontSize
			// 
			this.trackFontSize.Location = new System.Drawing.Point(82, 195);
			this.trackFontSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.trackFontSize.Maximum = 20;
			this.trackFontSize.Minimum = 8;
			this.trackFontSize.Name = "trackFontSize";
			this.trackFontSize.Size = new System.Drawing.Size(688, 80);
			this.trackFontSize.TabIndex = 2;
			this.trackFontSize.Value = 10;
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label4.Location = new System.Drawing.Point(76, 135);
			this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(318, 32);
			this.label4.TabIndex = 1;
			this.label4.Text = "Размер шрифта в таблицах:";
			// 
			// checkFullScreen
			// 
			this.checkFullScreen.AutoSize = true;
			this.checkFullScreen.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.checkFullScreen.Location = new System.Drawing.Point(82, 60);
			this.checkFullScreen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.checkFullScreen.Name = "checkFullScreen";
			this.checkFullScreen.Size = new System.Drawing.Size(303, 36);
			this.checkFullScreen.TabIndex = 0;
			this.checkFullScreen.Text = "Полноэкранный режим";
			this.checkFullScreen.UseVisualStyleBackColor = true;
			this.checkFullScreen.CheckedChanged += new System.EventHandler(this.checkFullScreen_CheckedChanged);
			// 
			// tabFeedback
			// 
			this.tabFeedback.BackColor = System.Drawing.Color.WhiteSmoke;
			this.tabFeedback.Controls.Add(this.txtFeedbackEmail);
			this.tabFeedback.Controls.Add(this.label7);
			this.tabFeedback.Controls.Add(this.btnSendFeedback);
			this.tabFeedback.Controls.Add(this.rtbFeedback);
			this.tabFeedback.Controls.Add(this.label6);
			this.tabFeedback.Location = new System.Drawing.Point(4, 40);
			this.tabFeedback.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.tabFeedback.Name = "tabFeedback";
			this.tabFeedback.Size = new System.Drawing.Size(1092, 556);
			this.tabFeedback.TabIndex = 2;
			this.tabFeedback.Text = "Обратная связь";
			// 
			// txtFeedbackEmail
			// 
			this.txtFeedbackEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtFeedbackEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.txtFeedbackEmail.Location = new System.Drawing.Point(82, 435);
			this.txtFeedbackEmail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtFeedbackEmail.Name = "txtFeedbackEmail";
			this.txtFeedbackEmail.Size = new System.Drawing.Size(412, 39);
			this.txtFeedbackEmail.TabIndex = 4;
			this.txtFeedbackEmail.Text = "user@example.com";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label7.Location = new System.Drawing.Point(76, 390);
			this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(200, 32);
			this.label7.TabIndex = 3;
			this.label7.Text = "Email для ответа:";
			// 
			// btnSendFeedback
			// 
			this.btnSendFeedback.BackColor = System.Drawing.Color.MistyRose;
			this.btnSendFeedback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSendFeedback.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnSendFeedback.Location = new System.Drawing.Point(550, 435);
			this.btnSendFeedback.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnSendFeedback.Name = "btnSendFeedback";
			this.btnSendFeedback.Size = new System.Drawing.Size(206, 60);
			this.btnSendFeedback.TabIndex = 2;
			this.btnSendFeedback.Text = "Отправить";
			this.btnSendFeedback.UseVisualStyleBackColor = false;
			this.btnSendFeedback.Click += new System.EventHandler(this.btnSendFeedback_Click);
			// 
			// rtbFeedback
			// 
			this.rtbFeedback.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.rtbFeedback.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.rtbFeedback.Location = new System.Drawing.Point(82, 120);
			this.rtbFeedback.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.rtbFeedback.Name = "rtbFeedback";
			this.rtbFeedback.Size = new System.Drawing.Size(892, 223);
			this.rtbFeedback.TabIndex = 1;
			this.rtbFeedback.Text = "";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.label6.Location = new System.Drawing.Point(76, 60);
			this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(510, 32);
			this.label6.TabIndex = 0;
			this.label6.Text = "Опишите вашу проблему или предложение:";
			// 
			// btnSaveSettings
			// 
			this.btnSaveSettings.BackColor = System.Drawing.Color.MistyRose;
			this.btnSaveSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSaveSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnSaveSettings.Location = new System.Drawing.Point(34, 675);
			this.btnSaveSettings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnSaveSettings.Name = "btnSaveSettings";
			this.btnSaveSettings.Size = new System.Drawing.Size(344, 68);
			this.btnSaveSettings.TabIndex = 1;
			this.btnSaveSettings.Text = "Сохранить настройки";
			this.btnSaveSettings.UseVisualStyleBackColor = false;
			this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
			// 
			// btnClose
			// 
			this.btnClose.BackColor = System.Drawing.Color.MistyRose;
			this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnClose.Location = new System.Drawing.Point(791, 675);
			this.btnClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(344, 68);
			this.btnClose.TabIndex = 2;
			this.btnClose.Text = "Закрыть";
			this.btnClose.UseVisualStyleBackColor = false;
			this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
			// 
			// SettingsForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
			this.ClientSize = new System.Drawing.Size(1169, 780);
			this.Controls.Add(this.btnClose);
			this.Controls.Add(this.btnSaveSettings);
			this.Controls.Add(this.tabControl1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "SettingsForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Личный кабинет - БилетОнлайн";
			this.tabControl1.ResumeLayout(false);
			this.tabProfile.ResumeLayout(false);
			this.tabProfile.PerformLayout();
			this.tabSettings.ResumeLayout(false);
			this.tabSettings.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.numRefreshInterval)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.trackFontSize)).EndInit();
			this.tabFeedback.ResumeLayout(false);
			this.tabFeedback.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TabControl tabControl1;
		private System.Windows.Forms.TabPage tabProfile;
		private System.Windows.Forms.TabPage tabSettings;
		private System.Windows.Forms.TabPage tabFeedback;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtProfileName;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtProfileLogin;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtProfileRole;
		private System.Windows.Forms.TrackBar trackFontSize;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.CheckBox checkFullScreen;
		private System.Windows.Forms.ToolTip toolTip1;
		private System.Windows.Forms.NumericUpDown numRefreshInterval;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox txtFeedbackEmail;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Button btnSendFeedback;
		private System.Windows.Forms.RichTextBox rtbFeedback;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Button btnSaveSettings;
		private System.Windows.Forms.Button btnClose;
	}
}