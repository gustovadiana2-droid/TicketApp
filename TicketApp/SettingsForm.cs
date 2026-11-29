using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicketApp
{
	public partial class SettingsForm : Form
	{
		public SettingsForm()
		{
			InitializeComponent();

			txtProfileName.Text = CurrentUser.FullName;
			txtProfileRole.Text = CurrentUser.Role;
			txtProfileLogin.Text = CurrentUser.Login;

			toolTip1.SetToolTip(txtProfileName, "Ваше полное имя, указанное при регистрации");
			toolTip1.SetToolTip(txtProfileRole, "Роль определяет, какие кнопки вам доступны в системе");
			toolTip1.SetToolTip(txtProfileLogin, "Логин, под которым вы входите в систему");

			toolTip1.SetToolTip(checkFullScreen, "Разворачивает главное окно на весь экран при входе");
			toolTip1.SetToolTip(trackFontSize, "Меняет размер текста в таблицах мероприятий и мест");
			toolTip1.SetToolTip(numRefreshInterval, "Как часто список мероприятий будет обновляться с сервера (в секундах)");

			toolTip1.SetToolTip(rtbFeedback, "Здесь вы можете описать проблему или предложение по работе системы");
			toolTip1.SetToolTip(txtFeedbackEmail, "Укажите Email, чтобы мы могли вам ответить");
			toolTip1.SetToolTip(btnSendFeedback, "Отправить ваш отзыв администратору");
		}		

		private void btnSendFeedback_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(rtbFeedback.Text))
			{
				MessageBox.Show("Пожалуйста, напишите ваш отзыв перед отправкой.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			if (string.IsNullOrWhiteSpace(txtFeedbackEmail.Text))
			{
				MessageBox.Show("Укажите ваш Email, чтобы мы могли ответить.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			MessageBox.Show("Спасибо за обратную связь! Мы свяжемся с вами в ближайшее время.", "Обратная связь", MessageBoxButtons.OK, MessageBoxIcon.Information);

			rtbFeedback.Clear();
		}

		private void btnSaveSettings_Click(object sender, EventArgs e)
		{
			Form mainForm = Application.OpenForms["Form1"];

			if (mainForm != null)
			{
				float newSize = trackFontSize.Value;
				Font newFont = new Font(mainForm.Font.FontFamily, newSize);

				foreach (Control ctrl in mainForm.Controls)
				{
					if (ctrl is DataGridView grid) { grid.Font = newFont; }
				}

				if (checkFullScreen.Checked)
					mainForm.WindowState = FormWindowState.Maximized;
				else
					mainForm.WindowState = FormWindowState.Normal;
			}

			MessageBox.Show("Настройки успешно сохранены!", "Настройки");
		}

		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void checkFullScreen_CheckedChanged(object sender, EventArgs e)
		{

		}
	}
}
