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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TicketApp
{
	public partial class LoginForm : Form
	{
		string connStr = "server=localhost;port=3306;database=ticket_operator_db;user=root;password=3927;charset=utf8mb4;";
		public LoginForm()
		{
			InitializeComponent();

			toolTip1.SetToolTip(txtLogin, "Введите логин, указанный при регистрации");
			toolTip1.SetToolTip(txtPassword, "Введите пароль");
			toolTip1.SetToolTip(chkShowPasswordLog, "Нажмите, чтобы увидеть введенный пароль");
			toolTip1.SetToolTip(btnLogin, "Войти в систему под своей учетной записью");
			toolTip1.SetToolTip(linkRegister, "Создать новый аккаунт, если у вас его еще нет");
		}

		private void btnLogin_Click(object sender, EventArgs e)
		{
			string login = txtLogin.Text.Trim();
			string password = txtPassword.Text;

			if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
			{
				MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				using (MySqlConnection conn = new MySqlConnection(connStr))
				{
					conn.Open();
					string sql = "SELECT password_hash, salt, role, full_name FROM users WHERE login = @login";

					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@login", login);

						using (MySqlDataReader reader = cmd.ExecuteReader())
						{
							if (!reader.Read())
							{
								MessageBox.Show("Пользователь не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
								return;
							}

							string dbHash = reader.GetString("password_hash");
							string dbSalt = reader.GetString("salt");
							string role = reader.GetString("role");
							string fullName = reader.GetString("full_name");

							if (PasswordHelper.Verify(password, dbSalt, dbHash))
							{
								MessageBox.Show($"Добро пожаловать, {CaesarCipher.Decrypt(fullName)}!\nВаша роль: {role}", "Вход", MessageBoxButtons.OK, MessageBoxIcon.Information);

								CurrentUser.Login = login;
								CurrentUser.Role = role;
								CurrentUser.FullName = CaesarCipher.Decrypt(fullName);

								switch (role)
								{
									case "admin":
										CurrentUser.ConnStr = "server=localhost;port=3306;database=ticket_operator_db;user=mysql_admin;password=admin_pass_123;charset=utf8mb4;";
										break;
									case "cashier":
										CurrentUser.ConnStr = "server=localhost;port=3306;database=ticket_operator_db;user=mysql_cashier;password=cashier_pass_123;charset=utf8mb4;";
										break;
									case "user":
										CurrentUser.ConnStr = "server=localhost;port=3306;database=ticket_operator_db;user=mysql_user;password=user_pass_123;charset=utf8mb4;";
										break;
									default:
										CurrentUser.ConnStr = "server=localhost;port=3306;database=ticket_operator_db;user=mysql_user;password=user_pass_123;charset=utf8mb4;";
										break;
								}

								this.DialogResult = DialogResult.OK; 
								new Form1().Show();
								this.Hide();
							}
							else
							{
								MessageBox.Show("Неверный пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
								txtPassword.Clear();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка БД: " + ex.Message);
			}
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}

		private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.Hide();
			RegisterForm regForm = new RegisterForm();
			regForm.Show();
		}

		private void chkShowPasswordLog_CheckedChanged(object sender, EventArgs e)
		{
			txtPassword.PasswordChar = chkShowPasswordLog.Checked ? '\0' : '*';
		}
	}
}
