using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;   // доступ к классам MySQL

namespace TicketApp
{
	public partial class Form1 : Form
	{
		string connStr = CurrentUser.ConnStr;

		DataTable fullEventsTable;
		DataTable fullSeatsTable;
		int currentEventId = 0;
		int selectedSeatId = 0;
		decimal selectedSeatPrice = 0;
		public Form1()
		{
			InitializeComponent();
			LoadCategories();
			LoadEvents();
			LoadAEvents();
			LoadACategories();
			LoadASeats();
			LoadASeatComboBoxes();
			LoadAOrders();
			LoadAPayments();
			LoadAUsers();

			txtAEventName.TextChanged += (s, ev) => ValidateInput();
			txtAEventVenue.TextChanged += (s, ev) => ValidateInput();
			txtAEventStatus.TextChanged += (s, ev) => ValidateInput();
			dtpAEventDate.ValueChanged += (s, ev) => ValidateInput();

			txtAEventStatus.KeyPress += new KeyPressEventHandler(textStatus_KeyPress);

			if (CurrentUser.Role == "user")
			{
				tabMain.TabPages.Remove(tabAdmin);
				btnOpenNotepad.Visible = false;
			}
			else if (CurrentUser.Role == "cashier")
			{
				tabAdminSub.TabPages.Remove(tabACategories);
				tabAdminSub.TabPages.Remove(tabAUsers);
				tabAdminSub.TabPages.Remove(tabAOrders);
				btnAEventDelete.Enabled = false;
				btnAEventAdd.Enabled = false;
			}
			else
			{
				tabMain.TabPages.Remove(tabBuy);
			}

			toolTip1.SetToolTip(txtSearch, "Быстрый поиск мероприятия по названию");
			toolTip1.SetToolTip(txtAEventName, "Название нового мероприятия");
			toolTip1.SetToolTip(txtAEventVenue, "Место проведения (стадион, театр и т.д.)");
			toolTip1.SetToolTip(txtAEventStatus, "Текущий статус (Анонс, Продажа открыта и т.д.)");
			toolTip1.SetToolTip(dtpAEventDate, "Дата и время проведения мероприятия");

			toolTip1.SetToolTip(btnAEventAdd, "Добавить новое мероприятие в базу");
			toolTip1.SetToolTip(btnAEventUpdate, "Сохранить изменения в выбранном мероприятии");
			toolTip1.SetToolTip(btnAEventDelete, "Удалить выбранное мероприятие (только для админа)");
			toolTip1.SetToolTip(btnOpenSettings, "Открыть профиль и настройки");
			toolTip1.SetToolTip(btnOpenNotepad, "Открыть текстовый редактор для создания отчетов");

			toolTip1.SetToolTip(trackBarPrice, "Фильтр: показывать места, цена которых не выше выбранной суммы");
			toolTip1.SetToolTip(comboCategoryFilter, "Фильтр: показывать только выбранную категорию мест (VIP, Партер и т.д.)");
			toolTip1.SetToolTip(btnResetFilters, "Сбросить все фильтры и показать все места");
			toolTip1.SetToolTip(btnBuyTicket, "Оформить заказ на выбранное место в таблице");
			toolTip1.SetToolTip(lblSelectedSeat, "Информация о выбранном вами месте");
		}

		private void LoadEvents()
		{
			Cursor = Cursors.WaitCursor;
			try
			{
				using (MySqlConnection conn = new MySqlConnection(connStr))
				{
					conn.Open();
					string sql = "SELECT event_id AS 'ID', name AS 'Название', event_datetime AS 'Дата', venue AS 'Площадка', status AS 'Статус' FROM events";
					MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);

					fullEventsTable = new DataTable();
					adapter.Fill(fullEventsTable);

					dataGridEvents.DataSource = fullEventsTable;

					if (dataGridEvents.Columns["ID"] != null)
						dataGridEvents.Columns["ID"].Visible = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка загрузки мероприятий: " + ex.Message);
			}
			finally
			{
				Cursor = Cursors.Default;
			}
		}

		private void buttonSave_Click(object sender, EventArgs e)
		{
			if (!ValidateInput()) return;
			if (string.IsNullOrWhiteSpace(txtAEventName.Text))
			{
				MessageBox.Show("Введите название мероприятия!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "INSERT INTO events (name, event_datetime, venue, status) VALUES (@name, @date, @venue, @status)";
					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@name", txtAEventName.Text);
						cmd.Parameters.AddWithValue("@date", dtpAEventDate.Value);
						cmd.Parameters.AddWithValue("@venue", txtAEventVenue.Text);
						cmd.Parameters.AddWithValue("@status", txtAEventStatus.Text);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Мероприятие успешно добавлено!", "Добавление");
				LoadAEvents();
				ClearAEventFields();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка добавления: " + ex.Message);
			}

		}

		private void buttonUpdate_Click(object sender, EventArgs e)
		{
			if (dataGridAEvents.CurrentRow == null)
			{
				MessageBox.Show("Выберите мероприятие в таблице для редактирования.", "Внимание");
				return;
			}

			if (string.IsNullOrWhiteSpace(txtAEventName.Text))
			{
				MessageBox.Show("Название не может быть пустым!", "Ошибка");
				return;
			}

			try
			{
				int id = Convert.ToInt32(dataGridAEvents.CurrentRow.Cells["ID"].Value);

				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "UPDATE events SET name=@name, event_datetime=@date, venue=@venue, status=@status WHERE event_id=@id";
					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@name", txtAEventName.Text);
						cmd.Parameters.AddWithValue("@date", dtpAEventDate.Value);
						cmd.Parameters.AddWithValue("@venue", txtAEventVenue.Text);
						cmd.Parameters.AddWithValue("@status", txtAEventStatus.Text);
						cmd.Parameters.AddWithValue("@id", id);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Данные мероприятия обновлены!", "Обновление");
				LoadAEvents();
				ClearAEventFields();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка обновления: " + ex.Message);
			}

		}

		private void buttonDelete_Click(object sender, EventArgs e)
		{
			if (dataGridAEvents.CurrentRow == null)
			{
				MessageBox.Show("Выберите строку для удаления.", "Внимание");
				return;
			}

			DialogResult result = MessageBox.Show("Удалить выбранное мероприятие? Все связанные места и заказы также будут удалены!",
												  "Подтверждение удаления",
												  MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (result == DialogResult.No) return;

			try
			{
				int id = Convert.ToInt32(dataGridAEvents.CurrentRow.Cells["ID"].Value);

				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "DELETE FROM events WHERE event_id=@id";
					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@id", id);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Мероприятие удалено.", "Удаление");
				LoadAEvents();
				ClearAEventFields();
			}
			catch (MySqlException ex)
			{
				MessageBox.Show("Ошибка удаления: " + ex.Message);
			}

		}

		private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dataGridEvents.Rows[e.RowIndex];
				txtAEventName.Text = row.Cells["Название"].Value.ToString();
				txtAEventVenue.Text = row.Cells["Площадка"].Value.ToString();
				txtAEventStatus.Text = row.Cells["Статус"].Value.ToString();

				if (DateTime.TryParse(row.Cells["Дата"].Value.ToString(), out DateTime dt))
				{
					dtpAEventDate.Value = dt;
				}
			}

		}

		private void btnOpenNotepad_Click(object sender, EventArgs e)
		{
			SimpleNotepadForm notepad = new SimpleNotepadForm();
			notepad.Show();
		}

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}

		private void LoadCategories()
		{
			try
			{
				comboCategoryFilter.Items.Clear();
				comboCategoryFilter.Items.Add("Все категории");

				using (MySqlConnection conn = new MySqlConnection(connStr))
				{
					conn.Open();
					string sql = "SELECT category_name FROM categories";
					MySqlCommand cmd = new MySqlCommand(sql, conn);
					using (MySqlDataReader r = cmd.ExecuteReader())
					{
						while (r.Read())
						{
							comboCategoryFilter.Items.Add(r.GetString("category_name"));
						}
					}
				}
				comboCategoryFilter.SelectedIndex = 0;
			}
			catch (Exception ex) { MessageBox.Show("Ошибка загрузки категорий: " + ex.Message); }
		}

		private bool ValidateInput()
		{
			errorProvider1.Clear();
			bool isValid = true;

			if (string.IsNullOrWhiteSpace(txtAEventName.Text))
			{
				errorProvider1.SetError(txtAEventName, "Обязательное поле!");
				isValid = false;
			}

			if (string.IsNullOrWhiteSpace(txtAEventVenue.Text))
			{
				errorProvider1.SetError(txtAEventVenue, "Укажите площадку!");
				isValid = false;
			}

			if (dtpAEventDate.Value < DateTime.Now)
			{
				errorProvider1.SetError(dtpAEventDate, "Дата не может быть в прошлом!");
				isValid = false;
			}

			return isValid;
		}

		private void dataGridEvents_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			currentEventId = Convert.ToInt32(dataGridEvents.Rows[e.RowIndex].Cells["ID"].Value);

			LoadSeats(currentEventId);
		}

		private void LoadSeats(int eventId)
		{
			Cursor = Cursors.WaitCursor;
			progressBar1.Visible = true;
			progressBar1.Style = ProgressBarStyle.Marquee;

			fullSeatsTable = new DataTable();
			try
			{
				using (MySqlConnection conn = new MySqlConnection(connStr))
				{
					conn.Open();
					string sql = @"SELECT s.seat_id AS 'ID_Места', c.category_name AS 'Категория', 
               s.row_num AS 'Ряд', s.seat_num AS 'Место', 
               s.price AS 'Цена', s.is_sold AS 'Продано' 
               FROM seats s
               JOIN categories c ON s.category_id = c.category_id
               WHERE s.event_id = @eventId";

					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@eventId", eventId);
						MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
						adapter.Fill(fullSeatsTable);
					}
				}

				dataGridSeats.DataSource = fullSeatsTable;

				if (dataGridSeats.Columns["ID_Места"] != null)
					dataGridSeats.Columns["ID_Места"].Visible = false;

				trackBarPrice.Value = trackBarPrice.Maximum;
				lblPriceValue.Text = trackBarPrice.Value + " руб.";

				ApplySeatFilters();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка загрузки мест: " + ex.Message);
			}
			finally
			{
				progressBar1.Visible = false;
				Cursor = Cursors.Default;
			}
		}

		private void trackBarPrice_Scroll(object sender, EventArgs e)
		{
			lblPriceValue.Text = trackBarPrice.Value + " руб.";
			ApplySeatFilters();
		}

		private void ApplySeatFilters()
		{
			if (fullSeatsTable == null) return;

			DataView dv = fullSeatsTable.DefaultView;

			string filterCategory = "";
			if (comboCategoryFilter.SelectedIndex > 0)
			{
				string selectedCat = comboCategoryFilter.SelectedItem.ToString();
				filterCategory = string.Format("Категория = '{0}'", selectedCat);
			}

			string filterPrice = string.Format("Цена <= {0}", trackBarPrice.Value);

			if (!string.IsNullOrEmpty(filterCategory))
			{
				dv.RowFilter = filterCategory + " AND " + filterPrice;
			}
			else
			{
				dv.RowFilter = filterPrice;
			}

			dataGridSeats.DataSource = dv;
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			if (fullEventsTable == null) return;

			DataView dv = fullEventsTable.DefaultView;
			dv.RowFilter = string.Format("Название LIKE '%{0}%'", txtSearch.Text);
			dataGridEvents.DataSource = dv;
		}

		private void dataGridSeats_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;

			selectedSeatId = Convert.ToInt32(dataGridSeats.Rows[e.RowIndex].Cells["ID_Места"].Value);
			selectedSeatPrice = Convert.ToDecimal(dataGridSeats.Rows[e.RowIndex].Cells["Цена"].Value);

			bool isSold = Convert.ToBoolean(dataGridSeats.Rows[e.RowIndex].Cells["Продано"].Value);

			if (isSold)
			{
				lblSelectedSeat.Text = "Это место уже продано!";
				btnBuyTicket.Enabled = false;
			}
			else
			{
				string category = dataGridSeats.Rows[e.RowIndex].Cells["Категория"].Value.ToString();
				string row = dataGridSeats.Rows[e.RowIndex].Cells["Ряд"].Value.ToString();
				string seat = dataGridSeats.Rows[e.RowIndex].Cells["Место"].Value.ToString();

				lblSelectedSeat.Text = $"Выбрано: {category}, Ряд {row}, Место {seat} ({selectedSeatPrice} руб.)";
				btnBuyTicket.Enabled = true;
			}
		}

		private void btnBuySeat_Click(object sender, EventArgs e)
		{
			if (selectedSeatId == 0)
			{
				MessageBox.Show("Сначала выберите место в таблице!", "Внимание");
				return;
			}

			DialogResult result = MessageBox.Show($"Вы уверены, что хотите купить это место за {selectedSeatPrice} руб.?",
												  "Подтверждение покупки", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result == DialogResult.No) return;

			try
			{
				using (MySqlConnection conn = new MySqlConnection(connStr))
				{
					conn.Open();

					string orderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMddHHmmss");

					int userId = GetUserIdByLogin(CurrentUser.Login, conn);

					string sqlInsertOrder = @"INSERT INTO orders (order_number, user_id, event_id, seat_id, created_at, status, total_amount) 
                                      VALUES (@orderNum, @userId, @eventId, @seatId, @date, 'Оплачен', @amount)";

					using (MySqlCommand cmd = new MySqlCommand(sqlInsertOrder, conn))
					{
						cmd.Parameters.AddWithValue("@orderNum", orderNumber);
						cmd.Parameters.AddWithValue("@userId", userId);
						cmd.Parameters.AddWithValue("@eventId", currentEventId);
						cmd.Parameters.AddWithValue("@seatId", selectedSeatId);
						cmd.Parameters.AddWithValue("@date", DateTime.Now);
						cmd.Parameters.AddWithValue("@amount", selectedSeatPrice);
						cmd.ExecuteNonQuery();
					}

					string sqlUpdateSeat = "UPDATE seats SET is_sold = TRUE WHERE seat_id = @seatId";
					using (MySqlCommand cmd = new MySqlCommand(sqlUpdateSeat, conn))
					{
						cmd.Parameters.AddWithValue("@seatId", selectedSeatId);
						cmd.ExecuteNonQuery();
					}
				}

				MessageBox.Show("Билет успешно куплен!", "Покупка", MessageBoxButtons.OK, MessageBoxIcon.Information);

				LoadSeats(currentEventId);

				selectedSeatId = 0;
				btnBuyTicket.Enabled = false;
				lblSelectedSeat.Text = "Место не выбрано";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка при покупке: " + ex.Message);
			}
		}

		private int GetUserIdByLogin(string login, MySqlConnection conn)
		{
			string sql = "SELECT user_id FROM users WHERE login = @login";
			using (MySqlCommand cmd = new MySqlCommand(sql, conn))
			{
				cmd.Parameters.AddWithValue("@login", login);
				object res = cmd.ExecuteScalar();
				return res != null ? Convert.ToInt32(res) : 3;
			}
		}

		private void dataGridSeats_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (dataGridSeats.Columns[e.ColumnIndex].Name == "Продано" && e.Value != null)
			{
				bool isSold = Convert.ToBoolean(e.Value);
				if (isSold)
				{
					e.CellStyle.BackColor = Color.LightCoral;
					e.CellStyle.ForeColor = Color.DarkRed;
				}
				else
				{
					e.CellStyle.BackColor = Color.LightGreen;
				}
			}
		}

		private void comboCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
		{
			ApplySeatFilters();
		}

		private void btnResetFilters_Click(object sender, EventArgs e)
		{
			comboCategoryFilter.SelectedIndex = 0;
			trackBarPrice.Value = trackBarPrice.Maximum;
			lblPriceValue.Text = "Цена до: " + trackBarPrice.Value + " руб.";
			ApplySeatFilters();
		}

		private void btnOpenSettings_Click(object sender, EventArgs e)
		{
			SettingsForm settings = new SettingsForm();
			settings.ShowDialog(this);
		}

		private void btnReturnTicket_Click(object sender, EventArgs e)
		{
			if (selectedSeatId == 0)
			{
				MessageBox.Show("Сначала выберите место в таблице, которое хотите вернуть!", "Внимание");
				return;
			}

			bool isSold = Convert.ToBoolean(dataGridSeats.CurrentRow.Cells["Продано"].Value);
			if (!isSold)
			{
				MessageBox.Show("Это место еще не продано, возврат невозможен.", "Ошибка");
				return;
			}

			if (MessageBox.Show("Вы уверены, что хотите вернуть этот билет?", "Подтверждение возврата",
				MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				return;

			try
			{
				using (MySqlConnection conn = new MySqlConnection(connStr))
				{
					conn.Open();

					string findOrderSql = "SELECT order_id FROM orders WHERE seat_id = @seatId AND status = 'Оплачен' ORDER BY order_id DESC LIMIT 1";
					int orderId = 0;

					using (MySqlCommand cmd = new MySqlCommand(findOrderSql, conn))
					{
						cmd.Parameters.AddWithValue("@seatId", selectedSeatId);
						object result = cmd.ExecuteScalar();
						if (result != null) orderId = Convert.ToInt32(result);
					}

					if (orderId == 0)
					{
						MessageBox.Show("Не удалось найти оплаченный заказ для этого места. Возможно, он уже был возвращен.", "Ошибка");
						return;
					}

					string updateOrderSql = "UPDATE orders SET status = 'Отменен' WHERE order_id = @orderId";
					using (MySqlCommand cmd = new MySqlCommand(updateOrderSql, conn))
					{
						cmd.Parameters.AddWithValue("@orderId", orderId);
						cmd.ExecuteNonQuery();
					}

					string updatePaymentSql = "UPDATE payments SET status = 'Возврат' WHERE order_id = @orderId";
					using (MySqlCommand cmd = new MySqlCommand(updatePaymentSql, conn))
					{
						cmd.Parameters.AddWithValue("@orderId", orderId);
						cmd.ExecuteNonQuery();
					}

					string updateSeatSql = "UPDATE seats SET is_sold = FALSE WHERE seat_id = @seatId";
					using (MySqlCommand cmd = new MySqlCommand(updateSeatSql, conn))
					{
						cmd.Parameters.AddWithValue("@seatId", selectedSeatId);
						cmd.ExecuteNonQuery();
					}
				}

				MessageBox.Show("Билет успешно возвращен! Место снова доступно для покупки.", "Возврат", MessageBoxButtons.OK, MessageBoxIcon.Information);

				LoadSeats(currentEventId);

				selectedSeatId = 0;
				btnBuyTicket.Enabled = false;
				btnReturnTicket.Enabled = false;
				lblSelectedSeat.Text = "Место не выбрано";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка при возврате билета: " + ex.Message);
			}
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из текущего аккаунта?",
										  "Смена пользователя",
										  MessageBoxButtons.YesNo,
										  MessageBoxIcon.Question);
			if (result == DialogResult.No) return;

			CurrentUser.Login = null;
			CurrentUser.Role = null;
			CurrentUser.FullName = null;
			CurrentUser.ConnStr = "server=localhost;port=3306;database=ticket_operator_db;user=root;password=3927;charset=utf8mb4;";

			Application.Restart();
		}

		private void textStatus_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)Keys.Back)
			{
				e.Handled = true;
			}
		}

		private void LoadAEvents()
		{
			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "SELECT event_id AS 'ID', name AS 'Название', event_datetime AS 'Дата', venue AS 'Площадка', status AS 'Статус' FROM events";
					MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
					DataTable dt = new DataTable();
					adapter.Fill(dt);

					dataGridAEvents.DataSource = dt;

					if (dataGridAEvents.Columns["ID"] != null)
						dataGridAEvents.Columns["ID"].Visible = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка загрузки мероприятий: " + ex.Message);
			}
		}

		private void dataGridAEvents_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dataGridAEvents.Rows[e.RowIndex];

				txtAEventName.Text = row.Cells["Название"].Value.ToString();
				txtAEventVenue.Text = row.Cells["Площадка"].Value.ToString();
				txtAEventStatus.Text = row.Cells["Статус"].Value.ToString();

				if (DateTime.TryParse(row.Cells["Дата"].Value.ToString(), out DateTime dt))
				{
					dtpAEventDate.Value = dt;
				}
			}
		}

		private void ClearAEventFields()
		{
			txtAEventName.Clear();
			txtAEventVenue.Clear();
			txtAEventStatus.Clear();
			dtpAEventDate.Value = DateTime.Now;
			dataGridAEvents.ClearSelection();
		}

		private void LoadACategories()
		{
			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "SELECT category_id AS 'ID', category_name AS 'Название' FROM categories";
					MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
					DataTable dt = new DataTable();
					adapter.Fill(dt);

					dataGridACategories.DataSource = dt;

					if (dataGridACategories.Columns["ID"] != null)
						dataGridACategories.Columns["ID"].Visible = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка загрузки категорий: " + ex.Message);
			}
		}

		private void btnACategoryAdd_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtACategoryName.Text))
			{
				MessageBox.Show("Введите название категории!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "INSERT INTO categories (category_name) VALUES (@name)";
					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@name", txtACategoryName.Text.Trim());
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Категория успешно добавлена!", "Добавление");
				LoadACategories();
				LoadCategories();
				txtACategoryName.Clear();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка добавления: " + ex.Message);
			}
		}

		private void btnACategoryUpdate_Click(object sender, EventArgs e)
		{
			if (dataGridACategories.CurrentRow == null)
			{
				MessageBox.Show("Выберите категорию в таблице для редактирования.", "Внимание");
				return;
			}

			if (string.IsNullOrWhiteSpace(txtACategoryName.Text))
			{
				MessageBox.Show("Название не может быть пустым!", "Ошибка");
				return;
			}

			try
			{
				int id = Convert.ToInt32(dataGridACategories.CurrentRow.Cells["ID"].Value);

				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "UPDATE categories SET category_name=@name WHERE category_id=@id";
					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@name", txtACategoryName.Text.Trim());
						cmd.Parameters.AddWithValue("@id", id);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Категория успешно обновлена!", "Обновление");
				LoadACategories();
				LoadCategories();
				txtACategoryName.Clear();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка обновления: " + ex.Message);
			}
		}

		private void btnACategoryDelete_Click(object sender, EventArgs e)
		{
			if (dataGridACategories.CurrentRow == null)
			{
				MessageBox.Show("Выберите строку для удаления.", "Внимание");
				return;
			}

			DialogResult result = MessageBox.Show("Удалить выбранную категорию? Места с этой категорией останутся, но потеряют привязку.",
												  "Подтверждение удаления",
												  MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (result == DialogResult.No) return;

			try
			{
				int id = Convert.ToInt32(dataGridACategories.CurrentRow.Cells["ID"].Value);

				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "DELETE FROM categories WHERE category_id=@id";
					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@id", id);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Категория удалена.", "Удаление");
				LoadACategories();
				LoadCategories();
				txtACategoryName.Clear();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка удаления: " + ex.Message);
			}
		}

		private void dataGridACategories_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dataGridACategories.Rows[e.RowIndex];
				txtACategoryName.Text = row.Cells["Название"].Value.ToString();
			}
		}

		private void LoadASeatComboBoxes()
		{
			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();

					string sqlEvents = "SELECT event_id, name FROM events";
					MySqlDataAdapter daEvents = new MySqlDataAdapter(sqlEvents, conn);
					DataTable dtEvents = new DataTable();
					daEvents.Fill(dtEvents);

					comboASeatEvent.DataSource = dtEvents;
					comboASeatEvent.DisplayMember = "name";
					comboASeatEvent.ValueMember = "event_id";

					string sqlCats = "SELECT category_id, category_name FROM categories";
					MySqlDataAdapter daCats = new MySqlDataAdapter(sqlCats, conn);
					DataTable dtCats = new DataTable();
					daCats.Fill(dtCats);

					comboASeatCategory.DataSource = dtCats;
					comboASeatCategory.DisplayMember = "category_name";
					comboASeatCategory.ValueMember = "category_id";
				}
			}
			catch (Exception ex) { MessageBox.Show("Ошибка загрузки списков: " + ex.Message); }
		}

		private void LoadASeats()
		{
			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = @"SELECT s.seat_id AS 'ID', e.name AS 'Мероприятие', 
                           c.category_name AS 'Категория', s.row_num AS 'Ряд', 
                           s.seat_num AS 'Место', s.price AS 'Цена', 
                           s.is_sold AS 'Продано'
                           FROM seats s
                           JOIN events e ON s.event_id = e.event_id
                           JOIN categories c ON s.category_id = c.category_id";

					MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
					DataTable dt = new DataTable();
					adapter.Fill(dt);

					dataGridASeats.DataSource = dt;

					if (dataGridASeats.Columns["ID"] != null)
						dataGridASeats.Columns["ID"].Visible = false;
				}
			}
			catch (Exception ex) { MessageBox.Show("Ошибка загрузки мест: " + ex.Message); }
		}

		private void btnASeatAdd_Click(object sender, EventArgs e)
		{
			if (comboASeatEvent.SelectedValue == null || comboASeatCategory.SelectedValue == null)
			{
				MessageBox.Show("Выберите мероприятие и категорию!", "Ошибка");
				return;
			}

			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = @"INSERT INTO seats (event_id, category_id, row_num, seat_num, price, is_sold) 
                           VALUES (@eventId, @catId, @row, @num, @price, FALSE)";

					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@eventId", comboASeatEvent.SelectedValue);
						cmd.Parameters.AddWithValue("@catId", comboASeatCategory.SelectedValue);
						cmd.Parameters.AddWithValue("@row", numASeatRow.Value);
						cmd.Parameters.AddWithValue("@num", numASeatNum.Value);
						cmd.Parameters.AddWithValue("@price", numASeatPrice.Value);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Место добавлено!", "Добавление");
				LoadASeats();
			}
			catch (Exception ex) { MessageBox.Show("Ошибка добавления: " + ex.Message); }
		}

		private void btnASeatUpdate_Click(object sender, EventArgs e)
		{
			if (dataGridASeats.CurrentRow == null)
			{
				MessageBox.Show("Выберите место в таблице.", "Внимание");
				return;
			}

			try
			{
				int id = Convert.ToInt32(dataGridASeats.CurrentRow.Cells["ID"].Value);

				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = @"UPDATE seats SET event_id=@eventId, category_id=@catId, 
                           row_num=@row, seat_num=@num, price=@price 
                           WHERE seat_id=@id";

					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@eventId", comboASeatEvent.SelectedValue);
						cmd.Parameters.AddWithValue("@catId", comboASeatCategory.SelectedValue);
						cmd.Parameters.AddWithValue("@row", numASeatRow.Value);
						cmd.Parameters.AddWithValue("@num", numASeatNum.Value);
						cmd.Parameters.AddWithValue("@price", numASeatPrice.Value);
						cmd.Parameters.AddWithValue("@id", id);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Данные места обновлены!", "Обновление");
				LoadASeats();
			}
			catch (Exception ex) { MessageBox.Show("Ошибка обновления: " + ex.Message); }
		}

		private void btnASeatDelete_Click(object sender, EventArgs e)
		{
			if (dataGridASeats.CurrentRow == null) return;

			bool isSold = Convert.ToBoolean(dataGridASeats.CurrentRow.Cells["Продано"].Value);
			if (isSold)
			{
				MessageBox.Show("Нельзя удалить место, на которое уже куплен билет!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (MessageBox.Show("Удалить это место?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.No) return;

			try
			{
				int id = Convert.ToInt32(dataGridASeats.CurrentRow.Cells["ID"].Value);

				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "DELETE FROM seats WHERE seat_id=@id";
					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@id", id);
						cmd.ExecuteNonQuery();
					}
				}
				LoadASeats();
			}
			catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
		}

		private void dataGridASeats_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow row = dataGridASeats.Rows[e.RowIndex];

				numASeatRow.Value = Convert.ToDecimal(row.Cells["Ряд"].Value);
				numASeatNum.Value = Convert.ToDecimal(row.Cells["Место"].Value);
				numASeatPrice.Value = Convert.ToDecimal(row.Cells["Цена"].Value);
			}
		}

		private void LoadAOrders(string searchTerm = "")
		{
			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();

					string sql = @"SELECT o.order_id AS 'ID', o.order_number AS 'Номер', 
                           u.full_name AS 'Пользователь', e.name AS 'Мероприятие', 
                           s.row_num AS 'Ряд', s.seat_num AS 'Место',
                           o.created_at AS 'Дата', o.status AS 'Статус', 
                           o.total_amount AS 'Сумма'
                           FROM orders o
                           JOIN users u ON o.user_id = u.user_id
                           JOIN events e ON o.event_id = e.event_id
                           JOIN seats s ON o.seat_id = s.seat_id
                           WHERE o.order_number LIKE @search
                           ORDER BY o.created_at DESC";

					MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
					adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

					DataTable dt = new DataTable();
					adapter.Fill(dt);

					dataGridAOrders.DataSource = dt;

					if (dataGridAOrders.Columns["ID"] != null)
						dataGridAOrders.Columns["ID"].Visible = false;
				}
			}
			catch (Exception ex) { MessageBox.Show("Ошибка загрузки заказов: " + ex.Message); }
		}

		private void btnAOrderSearch_Click(object sender, EventArgs e)
		{
			LoadAOrders(txtAOrderSearch.Text.Trim());
		}

		private void btnAOrderCancel_Click(object sender, EventArgs e)
		{
			if (dataGridAOrders.CurrentRow == null)
			{
				MessageBox.Show("Выберите заказ в таблице.", "Внимание");
				return;
			}

			string currentStatus = dataGridAOrders.CurrentRow.Cells["Статус"].Value.ToString();
			if (currentStatus == "Отменен")
			{
				MessageBox.Show("Этот заказ уже отменен.", "Ошибка");
				return;
			}

			DialogResult result = MessageBox.Show("Вы уверены, что хотите отменить этот заказ и вернуть билет в продажу?",
												  "Отмена заказа",
												  MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (result == DialogResult.No) return;

			try
			{
				int orderId = Convert.ToInt32(dataGridAOrders.CurrentRow.Cells["ID"].Value);

				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();

					int seatId = 0;
					string sqlGetSeat = "SELECT seat_id FROM orders WHERE order_id = @orderId";
					using (MySqlCommand cmd = new MySqlCommand(sqlGetSeat, conn))
					{
						cmd.Parameters.AddWithValue("@orderId", orderId);
						seatId = Convert.ToInt32(cmd.ExecuteScalar());
					}

					string sqlOrder = "UPDATE orders SET status = 'Отменен' WHERE order_id = @orderId";
					using (MySqlCommand cmd = new MySqlCommand(sqlOrder, conn))
					{
						cmd.Parameters.AddWithValue("@orderId", orderId);
						cmd.ExecuteNonQuery();
					}

					string sqlPayment = "UPDATE payments SET status = 'Возврат' WHERE order_id = @orderId";
					using (MySqlCommand cmd = new MySqlCommand(sqlPayment, conn))
					{
						cmd.Parameters.AddWithValue("@orderId", orderId);
						cmd.ExecuteNonQuery();
					}

					if (seatId > 0)
					{
						string sqlSeat = "UPDATE seats SET is_sold = FALSE WHERE seat_id = @seatId";
						using (MySqlCommand cmd = new MySqlCommand(sqlSeat, conn))
						{
							cmd.Parameters.AddWithValue("@seatId", seatId);
							cmd.ExecuteNonQuery();
						}
					}
				}

				MessageBox.Show("Заказ отменен, билет возвращен в продажу.", "Отмена");
				LoadAOrders();
			}
			catch (Exception ex) { MessageBox.Show("Ошибка отмены заказа: " + ex.Message); }
		}

		private void LoadAPayments(string searchTerm = "")
		{
			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();

					string sql = @"SELECT p.payment_id AS 'ID', p.order_id AS 'ID_Заказа', 
                           o.order_number AS 'Номер заказа', p.amount AS 'Сумма', 
                           p.payment_date AS 'Дата', p.payment_method AS 'Способ', 
                           p.status AS 'Статус'
                           FROM payments p
                           JOIN orders o ON p.order_id = o.order_id
                           WHERE CAST(p.order_id AS CHAR) LIKE @search OR o.order_number LIKE @search
                           ORDER BY p.payment_date DESC";

					MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
					adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

					DataTable dt = new DataTable();
					adapter.Fill(dt);

					dataGridAPayments.DataSource = dt;

					if (dataGridAPayments.Columns["ID"] != null)
						dataGridAPayments.Columns["ID"].Visible = false;
					if (dataGridAPayments.Columns["ID_Заказа"] != null)
						dataGridAPayments.Columns["ID_Заказа"].Visible = false;
				}
			}
			catch (Exception ex) { MessageBox.Show("Ошибка загрузки оплат: " + ex.Message); }
		}

		private void btnAPaymentSearch_Click(object sender, EventArgs e)
		{
			LoadAPayments(txtAPaymentSearch.Text.Trim());
		}

		private void btnAPaymentRefresh_Click(object sender, EventArgs e)
		{
			txtAPaymentSearch.Clear();
			LoadAPayments();
		}

		private void btnAPaymentUpdateStatus_Click(object sender, EventArgs e)
		{
			if (dataGridAPayments.CurrentRow == null)
			{
				MessageBox.Show("Выберите оплату в таблице.", "Внимание");
				return;
			}

			if (comboAPaymentStatus.SelectedItem == null)
			{
				MessageBox.Show("Выберите новый статус из выпадающего списка.", "Ошибка");
				return;
			}

			string newStatus = comboAPaymentStatus.SelectedItem.ToString();
			int paymentId = Convert.ToInt32(dataGridAPayments.CurrentRow.Cells["ID"].Value);

			if (MessageBox.Show($"Изменить статус оплаты на «{newStatus}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				return;

			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "UPDATE payments SET status = @status WHERE payment_id = @id";

					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@status", newStatus);
						cmd.Parameters.AddWithValue("@id", paymentId);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Статус оплаты успешно изменен!", "Обновление");
				LoadAPayments(); 
			}
			catch (Exception ex) { MessageBox.Show("Ошибка изменения статуса: " + ex.Message); }
		}

		private void dataGridAPayments_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				string currentStatus = dataGridAPayments.Rows[e.RowIndex].Cells["Статус"].Value.ToString();

				if (comboAPaymentStatus.Items.Contains(currentStatus))
				{
					comboAPaymentStatus.SelectedItem = currentStatus;
				}
			}
		}

		private void LoadAUsers(string searchTerm = "")
		{
			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();

					string sql = @"SELECT user_id AS 'ID', login AS 'Логин', 
                           full_name AS 'ФИО', role AS 'Роль'
                           FROM users
                           WHERE login LIKE @search OR full_name LIKE @search
                           ORDER BY user_id";

					MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
					adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

					DataTable dt = new DataTable();
					adapter.Fill(dt);

					dataGridAUsers.DataSource = dt;

					if (dataGridAUsers.Columns["ID"] != null)
						dataGridAUsers.Columns["ID"].Visible = false;
				}
			}
			catch (Exception ex) { MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message); }
		}

		private void btnAUserSearch_Click(object sender, EventArgs e)
		{
			LoadAUsers(txtAUserSearch.Text.Trim());
		}

		private void btnAUserRefresh_Click(object sender, EventArgs e)
		{
			txtAUserSearch.Clear();
			LoadAUsers();
		}

		private void btnAUserChangeRole_Click(object sender, EventArgs e)
		{
			if (dataGridAUsers.CurrentRow == null)
			{
				MessageBox.Show("Выберите пользователя в таблице.", "Внимание");
				return;
			}

			if (comboAUserRole.SelectedItem == null)
			{
				MessageBox.Show("Выберите новую роль из выпадающего списка.", "Ошибка");
				return;
			}

			string newRole = comboAUserRole.SelectedItem.ToString();
			int userId = Convert.ToInt32(dataGridAUsers.CurrentRow.Cells["ID"].Value);
			string userLogin = dataGridAUsers.CurrentRow.Cells["Логин"].Value.ToString();

			if (userLogin == CurrentUser.Login && newRole != "admin")
			{
				MessageBox.Show("Вы не можете изменить свою собственную роль!", "Ошибка");
				return;
			}

			if (MessageBox.Show($"Сменить роль пользователя {userLogin} на «{newRole}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				return;

			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "UPDATE users SET role = @role WHERE user_id = @id";

					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@role", newRole);
						cmd.Parameters.AddWithValue("@id", userId);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Роль успешно изменена!", "Изменение");
				LoadAUsers();
			}
			catch (Exception ex) { MessageBox.Show("Ошибка изменения роли: " + ex.Message); }
		}

		private void btnAUserDelete_Click(object sender, EventArgs e)
		{
			if (dataGridAUsers.CurrentRow == null) return;

			int userId = Convert.ToInt32(dataGridAUsers.CurrentRow.Cells["ID"].Value);
			string userLogin = dataGridAUsers.CurrentRow.Cells["Логин"].Value.ToString();

			if (userLogin == CurrentUser.Login)
			{
				MessageBox.Show("Вы не можете удалить свой собственный аккаунт!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (MessageBox.Show($"Удалить пользователя {userLogin}? Все его заказы также будут удалены!",
								"Подтверждение удаления",
								MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
				return;

			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();
					string sql = "DELETE FROM users WHERE user_id = @id";

					using (MySqlCommand cmd = new MySqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@id", userId);
						cmd.ExecuteNonQuery();
					}
				}
				MessageBox.Show("Пользователь удален.", "Удаление");
				LoadAUsers();
			}
			catch (MySqlException ex)
			{
				if (ex.Number == 1451)
					MessageBox.Show("Невозможно удалить пользователя, так как у него есть активные заказы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				else
					MessageBox.Show("Ошибка базы данных: " + ex.Message);
			}
		}

		private void dataGridAUsers_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				string currentRole = dataGridAUsers.Rows[e.RowIndex].Cells["Роль"].Value.ToString();

				if (comboAUserRole.Items.Contains(currentRole))
				{
					comboAUserRole.SelectedItem = currentRole;
				}
			}
		}

		private void btnAOrderDelete_Click(object sender, EventArgs e)
		{
			if (dataGridAOrders.CurrentRow == null) return;

			int orderId = Convert.ToInt32(dataGridAOrders.CurrentRow.Cells["ID"].Value);
			string orderNum = dataGridAOrders.CurrentRow.Cells["Номер"].Value.ToString();

			if (MessageBox.Show($"Удалить заказ {orderNum} навсегда? Место снова станет свободным.",
								"Удаление заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
				return;

			try
			{
				using (MySqlConnection conn = new MySqlConnection(CurrentUser.ConnStr))
				{
					conn.Open();

					int seatId = 0;
					string sqlGetSeat = "SELECT seat_id FROM orders WHERE order_id = @id";
					using (MySqlCommand cmd = new MySqlCommand(sqlGetSeat, conn))
					{
						cmd.Parameters.AddWithValue("@id", orderId);
						object res = cmd.ExecuteScalar();
						if (res != null) seatId = Convert.ToInt32(res);
					}

					string sqlDel = "DELETE FROM orders WHERE order_id = @id";
					using (MySqlCommand cmd = new MySqlCommand(sqlDel, conn))
					{
						cmd.Parameters.AddWithValue("@id", orderId);
						cmd.ExecuteNonQuery();
					}

					if (seatId > 0)
					{
						string sqlSeat = "UPDATE seats SET is_sold = FALSE WHERE seat_id = @seatId";
						using (MySqlCommand cmd = new MySqlCommand(sqlSeat, conn))
						{
							cmd.Parameters.AddWithValue("@seatId", seatId);
							cmd.ExecuteNonQuery();
						}
					}
				}
				MessageBox.Show("Заказ удален, место освобождено.", "Удаление");
				LoadAOrders();
			}
			catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
		}

		private void dataGridAUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (dataGridAUsers.Columns[e.ColumnIndex].Name == "ФИО" && e.Value != null)
			{
				e.Value = CaesarCipher.Decrypt(e.Value.ToString());
			}
		}
	}
}
