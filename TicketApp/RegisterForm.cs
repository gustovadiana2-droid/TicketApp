using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace TicketApp
{
	public partial class RegisterForm : Form
	{
		public RegisterForm()
		{
			InitializeComponent();

			toolTip1.SetToolTip(textBoxName, "Ваше полное имя (ФИО)");
			toolTip1.SetToolTip(textBoxLogin, "Логин");
			toolTip1.SetToolTip(txtBoxPassword, "Придумайте надежный пароль");
			toolTip1.SetToolTip(chkShowPassword, "Показать введенный пароль");

			toolTip1.SetToolTip(groupBox1, "Выберите, кем вы являетесь в системе");
			toolTip1.SetToolTip(radioButton1, "Покупка билетов и просмотр афиши");
			toolTip1.SetToolTip(radioButton2, "Продажа билетов и отчеты");
			toolTip1.SetToolTip(radioButton3, "Полный доступ к системе и управление афишей");

			toolTip1.SetToolTip(comboBoxSource, "Откуда вы узнали о нашем сервисе?");
			toolTip1.SetToolTip(buttonSubmit, "Отправить данные и создать аккаунт");
			toolTip1.SetToolTip(btnGoToLogin, "Вернуться на страницу входа, если аккаунт уже есть");
		}

		private void RegisterForm_Load(object sender, EventArgs e)
		{
			comboBoxSource.Items.Clear();
			comboBoxSource.Items.Add("Реклама в интернете");
			comboBoxSource.Items.Add("От друзей");
			comboBoxSource.Items.Add("Соцсети");
			comboBoxSource.Items.Add("Наружная реклама");
			comboBoxSource.SelectedIndex = 0;
		}

		private void buttonSubmit_Click(object sender, EventArgs e)
		{
			string fullName = textBoxName.Text.Trim();
			string encryptedName = CaesarCipher.Encrypt(fullName);
			string login = textBoxLogin.Text.Trim();
			string password = txtBoxPassword.Text;

			string role = "user";
			if (radioButton1.Checked) role = "user"; 
			if (radioButton2.Checked) role = "cashier";
			if (radioButton3.Checked) role = "admin";

			if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
			{
				MessageBox.Show("Заполните все обязательные поля!", "Ошибка");
				return;
			}

			string salt = PasswordHelper.GetSalt();
			string hash = PasswordHelper.HashPassword(password, salt);

			try
			{
				string connStr = CurrentUser.ConnStr;
				using (MySqlConnection conn = new MySqlConnection(connStr))
				{
					conn.Open();

					string checkSql = "SELECT COUNT(*) FROM users WHERE login = @login";
					using (MySqlCommand checkCmd = new MySqlCommand(checkSql, conn))
					{
						checkCmd.Parameters.AddWithValue("@login", login);
						int count = Convert.ToInt32(checkCmd.ExecuteScalar());
						if (count > 0)
						{
							MessageBox.Show("Пользователь с таким логином уже существует!");
							return;
						}
					}

					string sql = "INSERT INTO users (login, password_hash, salt, role, full_name) " +
								 "VALUES (@login, @hash, @salt, @role, @fullName)";

					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@login", login);
						cmd.Parameters.AddWithValue("@hash", hash);
						cmd.Parameters.AddWithValue("@salt", salt);
						cmd.Parameters.AddWithValue("@role", role);
						cmd.Parameters.AddWithValue("@fullName", CaesarCipher.Encrypt(fullName));
						cmd.ExecuteNonQuery();
					}
				}

				MessageBox.Show("Регистрация успешна!", "Регистрация");
				this.Hide();
				LoginForm loginForm = new LoginForm();
				loginForm.Show();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка БД: " + ex.Message);
			}
		}

		private void comboBoxSource_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Text = "Регистрация в БилетОнлайн — " + comboBoxSource.SelectedItem.ToString();
		}

		private void btnGoToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.Hide();
			LoginForm loginForm = new LoginForm();
			loginForm.Show();
		}

		private void RegisterForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}

		private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
		{
			txtBoxPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
		}
	}
}
