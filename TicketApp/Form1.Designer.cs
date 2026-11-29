namespace TicketApp
{
	partial class Form1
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

		#region Код, автоматически созданный конструктором форм Windows

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
			this.dataGridEvents = new System.Windows.Forms.DataGridView();
			this.panelTop = new System.Windows.Forms.Panel();
			this.label8 = new System.Windows.Forms.Label();
			this.txtSearch = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.btnOpenSettings = new System.Windows.Forms.Button();
			this.panelEvents = new System.Windows.Forms.Panel();
			this.txtAEventName = new System.Windows.Forms.TextBox();
			this.txtAEventVenue = new System.Windows.Forms.TextBox();
			this.txtAEventStatus = new System.Windows.Forms.TextBox();
			this.dtpAEventDate = new System.Windows.Forms.DateTimePicker();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.btnAEventAdd = new System.Windows.Forms.Button();
			this.btnAEventUpdate = new System.Windows.Forms.Button();
			this.btnAEventDelete = new System.Windows.Forms.Button();
			this.panelMiddle = new System.Windows.Forms.Panel();
			this.btnReturnTicket = new System.Windows.Forms.Button();
			this.btnResetFilters = new System.Windows.Forms.Button();
			this.lblSelectedSeat = new System.Windows.Forms.Label();
			this.btnBuyTicket = new System.Windows.Forms.Button();
			this.progressBar1 = new System.Windows.Forms.ProgressBar();
			this.lblPriceValue = new System.Windows.Forms.Label();
			this.trackBarPrice = new System.Windows.Forms.TrackBar();
			this.label1 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.comboCategoryFilter = new System.Windows.Forms.ComboBox();
			this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.tabMain = new System.Windows.Forms.TabControl();
			this.tabBuy = new System.Windows.Forms.TabPage();
			this.dataGridSeats = new System.Windows.Forms.DataGridView();
			this.tabAdmin = new System.Windows.Forms.TabPage();
			this.tabAdminSub = new System.Windows.Forms.TabControl();
			this.tabAEvents = new System.Windows.Forms.TabPage();
			this.dataGridAEvents = new System.Windows.Forms.DataGridView();
			this.tabACategories = new System.Windows.Forms.TabPage();
			this.panelCategories = new System.Windows.Forms.Panel();
			this.txtACategoryName = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.btnACategoryAdd = new System.Windows.Forms.Button();
			this.btnACategoryUpdate = new System.Windows.Forms.Button();
			this.btnACategoryDelete = new System.Windows.Forms.Button();
			this.dataGridACategories = new System.Windows.Forms.DataGridView();
			this.tabASeats = new System.Windows.Forms.TabPage();
			this.dataGridASeats = new System.Windows.Forms.DataGridView();
			this.panelASeats = new System.Windows.Forms.Panel();
			this.label16 = new System.Windows.Forms.Label();
			this.numASeatPrice = new System.Windows.Forms.NumericUpDown();
			this.numASeatNum = new System.Windows.Forms.NumericUpDown();
			this.label15 = new System.Windows.Forms.Label();
			this.numASeatRow = new System.Windows.Forms.NumericUpDown();
			this.comboASeatCategory = new System.Windows.Forms.ComboBox();
			this.comboASeatEvent = new System.Windows.Forms.ComboBox();
			this.label12 = new System.Windows.Forms.Label();
			this.label13 = new System.Windows.Forms.Label();
			this.label14 = new System.Windows.Forms.Label();
			this.btnASeatAdd = new System.Windows.Forms.Button();
			this.btnASeatUpdate = new System.Windows.Forms.Button();
			this.btnASeatDelete = new System.Windows.Forms.Button();
			this.tabAOrders = new System.Windows.Forms.TabPage();
			this.panelAOrders = new System.Windows.Forms.Panel();
			this.btnAOrderDelete = new System.Windows.Forms.Button();
			this.txtAOrderSearch = new System.Windows.Forms.TextBox();
			this.label17 = new System.Windows.Forms.Label();
			this.btnAOrderSearch = new System.Windows.Forms.Button();
			this.btnAOrderRefresh = new System.Windows.Forms.Button();
			this.btnAOrderCancel = new System.Windows.Forms.Button();
			this.dataGridAOrders = new System.Windows.Forms.DataGridView();
			this.tabAPayments = new System.Windows.Forms.TabPage();
			this.dataGridAPayments = new System.Windows.Forms.DataGridView();
			this.panelAPayments = new System.Windows.Forms.Panel();
			this.comboAPaymentStatus = new System.Windows.Forms.ComboBox();
			this.label19 = new System.Windows.Forms.Label();
			this.txtAPaymentSearch = new System.Windows.Forms.TextBox();
			this.label18 = new System.Windows.Forms.Label();
			this.btnAPaymentSearch = new System.Windows.Forms.Button();
			this.btnAPaymentRefresh = new System.Windows.Forms.Button();
			this.btnAPaymentUpdateStatus = new System.Windows.Forms.Button();
			this.tabAUsers = new System.Windows.Forms.TabPage();
			this.dataGridAUsers = new System.Windows.Forms.DataGridView();
			this.panelAUsers = new System.Windows.Forms.Panel();
			this.btnAUserDelete = new System.Windows.Forms.Button();
			this.comboAUserRole = new System.Windows.Forms.ComboBox();
			this.label9 = new System.Windows.Forms.Label();
			this.txtAUserSearch = new System.Windows.Forms.TextBox();
			this.label10 = new System.Windows.Forms.Label();
			this.btnAUserSearch = new System.Windows.Forms.Button();
			this.btnAUserRefresh = new System.Windows.Forms.Button();
			this.btnAUserChangeRole = new System.Windows.Forms.Button();
			this.btnLogout = new System.Windows.Forms.Button();
			this.btnOpenNotepad = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dataGridEvents)).BeginInit();
			this.panelTop.SuspendLayout();
			this.panelEvents.SuspendLayout();
			this.panelMiddle.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.trackBarPrice)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
			this.tabMain.SuspendLayout();
			this.tabBuy.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridSeats)).BeginInit();
			this.tabAdmin.SuspendLayout();
			this.tabAdminSub.SuspendLayout();
			this.tabAEvents.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridAEvents)).BeginInit();
			this.tabACategories.SuspendLayout();
			this.panelCategories.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridACategories)).BeginInit();
			this.tabASeats.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridASeats)).BeginInit();
			this.panelASeats.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numASeatPrice)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numASeatNum)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numASeatRow)).BeginInit();
			this.tabAOrders.SuspendLayout();
			this.panelAOrders.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridAOrders)).BeginInit();
			this.tabAPayments.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridAPayments)).BeginInit();
			this.panelAPayments.SuspendLayout();
			this.tabAUsers.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridAUsers)).BeginInit();
			this.panelAUsers.SuspendLayout();
			this.SuspendLayout();
			// 
			// dataGridEvents
			// 
			this.dataGridEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridEvents.BackgroundColor = System.Drawing.Color.White;
			this.dataGridEvents.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.dataGridEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridEvents.Location = new System.Drawing.Point(-4, 119);
			this.dataGridEvents.Name = "dataGridEvents";
			this.dataGridEvents.RowHeadersWidth = 51;
			this.dataGridEvents.RowTemplate.Height = 24;
			this.dataGridEvents.Size = new System.Drawing.Size(982, 254);
			this.dataGridEvents.TabIndex = 0;
			this.dataGridEvents.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridEvents_CellClick);
			this.dataGridEvents.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellContentClick);
			// 
			// panelTop
			// 
			this.panelTop.BackColor = System.Drawing.Color.MistyRose;
			this.panelTop.Controls.Add(this.label8);
			this.panelTop.Controls.Add(this.txtSearch);
			this.panelTop.Controls.Add(this.label2);
			this.panelTop.Location = new System.Drawing.Point(0, 3);
			this.panelTop.Name = "panelTop";
			this.panelTop.Size = new System.Drawing.Size(982, 122);
			this.panelTop.TabIndex = 0;
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(22, 12);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(74, 25);
			this.label8.TabIndex = 19;
			this.label8.Text = "Поиск:";
			// 
			// txtSearch
			// 
			this.txtSearch.Location = new System.Drawing.Point(78, 12);
			this.txtSearch.Name = "txtSearch";
			this.txtSearch.Size = new System.Drawing.Size(200, 29);
			this.txtSearch.TabIndex = 18;
			this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(22, 60);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(284, 30);
			this.label2.TabIndex = 15;
			this.label2.Text = "Мероприятия (выберите):";
			// 
			// btnOpenSettings
			// 
			this.btnOpenSettings.Location = new System.Drawing.Point(22, 12);
			this.btnOpenSettings.Name = "btnOpenSettings";
			this.btnOpenSettings.Size = new System.Drawing.Size(200, 35);
			this.btnOpenSettings.TabIndex = 20;
			this.btnOpenSettings.Text = "Профиль и настройки";
			this.btnOpenSettings.UseVisualStyleBackColor = true;
			this.btnOpenSettings.Click += new System.EventHandler(this.btnOpenSettings_Click);
			// 
			// panelEvents
			// 
			this.panelEvents.BackColor = System.Drawing.Color.MistyRose;
			this.panelEvents.Controls.Add(this.txtAEventName);
			this.panelEvents.Controls.Add(this.txtAEventVenue);
			this.panelEvents.Controls.Add(this.txtAEventStatus);
			this.panelEvents.Controls.Add(this.dtpAEventDate);
			this.panelEvents.Controls.Add(this.label4);
			this.panelEvents.Controls.Add(this.label5);
			this.panelEvents.Controls.Add(this.label6);
			this.panelEvents.Controls.Add(this.btnAEventAdd);
			this.panelEvents.Controls.Add(this.btnAEventUpdate);
			this.panelEvents.Controls.Add(this.btnAEventDelete);
			this.panelEvents.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelEvents.Location = new System.Drawing.Point(3, 3);
			this.panelEvents.Name = "panelEvents";
			this.panelEvents.Size = new System.Drawing.Size(954, 100);
			this.panelEvents.TabIndex = 21;
			// 
			// txtAEventName
			// 
			this.txtAEventName.Location = new System.Drawing.Point(22, 72);
			this.txtAEventName.Name = "txtAEventName";
			this.txtAEventName.Size = new System.Drawing.Size(150, 29);
			this.txtAEventName.TabIndex = 1;
			// 
			// txtAEventVenue
			// 
			this.txtAEventVenue.Location = new System.Drawing.Point(192, 72);
			this.txtAEventVenue.Name = "txtAEventVenue";
			this.txtAEventVenue.Size = new System.Drawing.Size(150, 29);
			this.txtAEventVenue.TabIndex = 2;
			// 
			// txtAEventStatus
			// 
			this.txtAEventStatus.Location = new System.Drawing.Point(362, 72);
			this.txtAEventStatus.Name = "txtAEventStatus";
			this.txtAEventStatus.Size = new System.Drawing.Size(150, 29);
			this.txtAEventStatus.TabIndex = 3;
			// 
			// dtpAEventDate
			// 
			this.dtpAEventDate.Location = new System.Drawing.Point(532, 72);
			this.dtpAEventDate.Name = "dtpAEventDate";
			this.dtpAEventDate.Size = new System.Drawing.Size(150, 29);
			this.dtpAEventDate.TabIndex = 4;
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(22, 52);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(99, 25);
			this.label4.TabIndex = 5;
			this.label4.Text = "Название";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(192, 52);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(108, 25);
			this.label5.TabIndex = 6;
			this.label5.Text = "Площадка";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(362, 52);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(78, 25);
			this.label6.TabIndex = 7;
			this.label6.Text = "Статус";
			// 
			// btnAEventAdd
			// 
			this.btnAEventAdd.Location = new System.Drawing.Point(22, 12);
			this.btnAEventAdd.Name = "btnAEventAdd";
			this.btnAEventAdd.Size = new System.Drawing.Size(120, 30);
			this.btnAEventAdd.TabIndex = 9;
			this.btnAEventAdd.Text = "Добавить";
			this.btnAEventAdd.UseVisualStyleBackColor = true;
			this.btnAEventAdd.Click += new System.EventHandler(this.buttonSave_Click);
			// 
			// btnAEventUpdate
			// 
			this.btnAEventUpdate.Location = new System.Drawing.Point(152, 12);
			this.btnAEventUpdate.Name = "btnAEventUpdate";
			this.btnAEventUpdate.Size = new System.Drawing.Size(120, 30);
			this.btnAEventUpdate.TabIndex = 10;
			this.btnAEventUpdate.Text = "Обновить";
			this.btnAEventUpdate.UseVisualStyleBackColor = true;
			this.btnAEventUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
			// 
			// btnAEventDelete
			// 
			this.btnAEventDelete.Location = new System.Drawing.Point(282, 12);
			this.btnAEventDelete.Name = "btnAEventDelete";
			this.btnAEventDelete.Size = new System.Drawing.Size(120, 30);
			this.btnAEventDelete.TabIndex = 11;
			this.btnAEventDelete.Text = "Удалить";
			this.btnAEventDelete.UseVisualStyleBackColor = true;
			this.btnAEventDelete.Click += new System.EventHandler(this.buttonDelete_Click);
			// 
			// panelMiddle
			// 
			this.panelMiddle.BackColor = System.Drawing.Color.WhiteSmoke;
			this.panelMiddle.Controls.Add(this.btnReturnTicket);
			this.panelMiddle.Controls.Add(this.btnResetFilters);
			this.panelMiddle.Controls.Add(this.lblSelectedSeat);
			this.panelMiddle.Controls.Add(this.btnBuyTicket);
			this.panelMiddle.Controls.Add(this.progressBar1);
			this.panelMiddle.Controls.Add(this.lblPriceValue);
			this.panelMiddle.Controls.Add(this.trackBarPrice);
			this.panelMiddle.Controls.Add(this.label1);
			this.panelMiddle.Controls.Add(this.label7);
			this.panelMiddle.Controls.Add(this.comboCategoryFilter);
			this.panelMiddle.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.panelMiddle.Location = new System.Drawing.Point(3, 557);
			this.panelMiddle.Name = "panelMiddle";
			this.panelMiddle.Size = new System.Drawing.Size(968, 130);
			this.panelMiddle.TabIndex = 1;
			// 
			// btnReturnTicket
			// 
			this.btnReturnTicket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
			this.btnReturnTicket.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnReturnTicket.Location = new System.Drawing.Point(780, 60);
			this.btnReturnTicket.Name = "btnReturnTicket";
			this.btnReturnTicket.Size = new System.Drawing.Size(175, 45);
			this.btnReturnTicket.TabIndex = 18;
			this.btnReturnTicket.Text = "Вернуть билет";
			this.btnReturnTicket.UseVisualStyleBackColor = false;
			this.btnReturnTicket.Click += new System.EventHandler(this.btnReturnTicket_Click);
			// 
			// btnResetFilters
			// 
			this.btnResetFilters.Location = new System.Drawing.Point(360, 65);
			this.btnResetFilters.Name = "btnResetFilters";
			this.btnResetFilters.Size = new System.Drawing.Size(150, 35);
			this.btnResetFilters.TabIndex = 17;
			this.btnResetFilters.Text = "Сбросить фильтры";
			this.btnResetFilters.UseVisualStyleBackColor = true;
			this.btnResetFilters.Click += new System.EventHandler(this.btnResetFilters_Click);
			// 
			// lblSelectedSeat
			// 
			this.lblSelectedSeat.AutoSize = true;
			this.lblSelectedSeat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.lblSelectedSeat.Location = new System.Drawing.Point(600, 30);
			this.lblSelectedSeat.Name = "lblSelectedSeat";
			this.lblSelectedSeat.Size = new System.Drawing.Size(205, 30);
			this.lblSelectedSeat.TabIndex = 16;
			this.lblSelectedSeat.Text = "Место не выбрано";
			// 
			// btnBuyTicket
			// 
			this.btnBuyTicket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
			this.btnBuyTicket.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.btnBuyTicket.Location = new System.Drawing.Point(600, 60);
			this.btnBuyTicket.Name = "btnBuyTicket";
			this.btnBuyTicket.Size = new System.Drawing.Size(175, 45);
			this.btnBuyTicket.TabIndex = 15;
			this.btnBuyTicket.Text = "Купить билет";
			this.btnBuyTicket.UseVisualStyleBackColor = false;
			this.btnBuyTicket.Click += new System.EventHandler(this.btnBuySeat_Click);
			// 
			// progressBar1
			// 
			this.progressBar1.Location = new System.Drawing.Point(750, 30);
			this.progressBar1.Name = "progressBar1";
			this.progressBar1.Size = new System.Drawing.Size(200, 20);
			this.progressBar1.TabIndex = 5;
			this.progressBar1.Visible = false;
			// 
			// lblPriceValue
			// 
			this.lblPriceValue.AutoSize = true;
			this.lblPriceValue.Location = new System.Drawing.Point(220, 30);
			this.lblPriceValue.Name = "lblPriceValue";
			this.lblPriceValue.Size = new System.Drawing.Size(64, 25);
			this.lblPriceValue.TabIndex = 4;
			this.lblPriceValue.Text = "0 руб.";
			// 
			// trackBarPrice
			// 
			this.trackBarPrice.Location = new System.Drawing.Point(15, 50);
			this.trackBarPrice.Maximum = 10000;
			this.trackBarPrice.Name = "trackBarPrice";
			this.trackBarPrice.Size = new System.Drawing.Size(250, 80);
			this.trackBarPrice.TabIndex = 3;
			this.trackBarPrice.TickFrequency = 1000;
			this.trackBarPrice.Scroll += new System.EventHandler(this.trackBarPrice_Scroll);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(360, 10);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(109, 25);
			this.label1.TabIndex = 14;
			this.label1.Text = "Категория";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(15, 25);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(92, 25);
			this.label7.TabIndex = 2;
			this.label7.Text = "Цена до:";
			// 
			// comboCategoryFilter
			// 
			this.comboCategoryFilter.FormattingEnabled = true;
			this.comboCategoryFilter.Location = new System.Drawing.Point(360, 30);
			this.comboCategoryFilter.Name = "comboCategoryFilter";
			this.comboCategoryFilter.Size = new System.Drawing.Size(150, 32);
			this.comboCategoryFilter.TabIndex = 13;
			this.comboCategoryFilter.SelectedIndexChanged += new System.EventHandler(this.comboCategoryFilter_SelectedIndexChanged);
			// 
			// errorProvider1
			// 
			this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink;
			this.errorProvider1.ContainerControl = this;
			// 
			// tabMain
			// 
			this.tabMain.Controls.Add(this.tabBuy);
			this.tabMain.Controls.Add(this.tabAdmin);
			this.tabMain.Location = new System.Drawing.Point(0, 53);
			this.tabMain.Name = "tabMain";
			this.tabMain.SelectedIndex = 0;
			this.tabMain.Size = new System.Drawing.Size(982, 727);
			this.tabMain.TabIndex = 13;
			// 
			// tabBuy
			// 
			this.tabBuy.Controls.Add(this.dataGridEvents);
			this.tabBuy.Controls.Add(this.dataGridSeats);
			this.tabBuy.Controls.Add(this.panelMiddle);
			this.tabBuy.Controls.Add(this.panelTop);
			this.tabBuy.Location = new System.Drawing.Point(4, 33);
			this.tabBuy.Name = "tabBuy";
			this.tabBuy.Padding = new System.Windows.Forms.Padding(3);
			this.tabBuy.Size = new System.Drawing.Size(974, 690);
			this.tabBuy.TabIndex = 0;
			this.tabBuy.Text = "Афиша и покупка";
			this.tabBuy.UseVisualStyleBackColor = true;
			// 
			// dataGridSeats
			// 
			this.dataGridSeats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridSeats.BackgroundColor = System.Drawing.Color.White;
			this.dataGridSeats.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.dataGridSeats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridSeats.Location = new System.Drawing.Point(-4, 368);
			this.dataGridSeats.Name = "dataGridSeats";
			this.dataGridSeats.RowHeadersWidth = 51;
			this.dataGridSeats.RowTemplate.Height = 24;
			this.dataGridSeats.Size = new System.Drawing.Size(982, 183);
			this.dataGridSeats.TabIndex = 17;
			this.dataGridSeats.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridSeats_CellClick);
			this.dataGridSeats.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridSeats_CellFormatting);
			// 
			// tabAdmin
			// 
			this.tabAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
			this.tabAdmin.Controls.Add(this.tabAdminSub);
			this.tabAdmin.Location = new System.Drawing.Point(4, 33);
			this.tabAdmin.Name = "tabAdmin";
			this.tabAdmin.Padding = new System.Windows.Forms.Padding(3);
			this.tabAdmin.Size = new System.Drawing.Size(974, 690);
			this.tabAdmin.TabIndex = 1;
			this.tabAdmin.Text = "Управление данными";
			// 
			// tabAdminSub
			// 
			this.tabAdminSub.Controls.Add(this.tabAEvents);
			this.tabAdminSub.Controls.Add(this.tabACategories);
			this.tabAdminSub.Controls.Add(this.tabASeats);
			this.tabAdminSub.Controls.Add(this.tabAOrders);
			this.tabAdminSub.Controls.Add(this.tabAPayments);
			this.tabAdminSub.Controls.Add(this.tabAUsers);
			this.tabAdminSub.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.tabAdminSub.Location = new System.Drawing.Point(3, -7);
			this.tabAdminSub.Name = "tabAdminSub";
			this.tabAdminSub.SelectedIndex = 0;
			this.tabAdminSub.Size = new System.Drawing.Size(968, 694);
			this.tabAdminSub.TabIndex = 20;
			// 
			// tabAEvents
			// 
			this.tabAEvents.Controls.Add(this.dataGridAEvents);
			this.tabAEvents.Controls.Add(this.panelEvents);
			this.tabAEvents.Location = new System.Drawing.Point(4, 33);
			this.tabAEvents.Name = "tabAEvents";
			this.tabAEvents.Padding = new System.Windows.Forms.Padding(3);
			this.tabAEvents.Size = new System.Drawing.Size(960, 657);
			this.tabAEvents.TabIndex = 0;
			this.tabAEvents.Text = "Мероприятия";
			this.tabAEvents.UseVisualStyleBackColor = true;
			// 
			// dataGridAEvents
			// 
			this.dataGridAEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridAEvents.BackgroundColor = System.Drawing.Color.White;
			this.dataGridAEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridAEvents.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dataGridAEvents.Location = new System.Drawing.Point(3, 109);
			this.dataGridAEvents.Name = "dataGridAEvents";
			this.dataGridAEvents.ReadOnly = true;
			this.dataGridAEvents.RowHeadersWidth = 72;
			this.dataGridAEvents.RowTemplate.Height = 31;
			this.dataGridAEvents.Size = new System.Drawing.Size(954, 545);
			this.dataGridAEvents.TabIndex = 22;
			this.dataGridAEvents.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridAEvents_CellClick);
			// 
			// tabACategories
			// 
			this.tabACategories.Controls.Add(this.panelCategories);
			this.tabACategories.Controls.Add(this.dataGridACategories);
			this.tabACategories.Location = new System.Drawing.Point(4, 33);
			this.tabACategories.Name = "tabACategories";
			this.tabACategories.Padding = new System.Windows.Forms.Padding(3);
			this.tabACategories.Size = new System.Drawing.Size(960, 657);
			this.tabACategories.TabIndex = 1;
			this.tabACategories.Text = "Категории";
			this.tabACategories.UseVisualStyleBackColor = true;
			// 
			// panelCategories
			// 
			this.panelCategories.BackColor = System.Drawing.Color.MistyRose;
			this.panelCategories.Controls.Add(this.txtACategoryName);
			this.panelCategories.Controls.Add(this.label3);
			this.panelCategories.Controls.Add(this.btnACategoryAdd);
			this.panelCategories.Controls.Add(this.btnACategoryUpdate);
			this.panelCategories.Controls.Add(this.btnACategoryDelete);
			this.panelCategories.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelCategories.Location = new System.Drawing.Point(3, 3);
			this.panelCategories.Name = "panelCategories";
			this.panelCategories.Size = new System.Drawing.Size(954, 100);
			this.panelCategories.TabIndex = 22;
			// 
			// txtACategoryName
			// 
			this.txtACategoryName.Location = new System.Drawing.Point(22, 72);
			this.txtACategoryName.Name = "txtACategoryName";
			this.txtACategoryName.Size = new System.Drawing.Size(250, 29);
			this.txtACategoryName.TabIndex = 1;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(22, 52);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(199, 25);
			this.label3.TabIndex = 5;
			this.label3.Text = "Название категории";
			// 
			// btnACategoryAdd
			// 
			this.btnACategoryAdd.Location = new System.Drawing.Point(22, 12);
			this.btnACategoryAdd.Name = "btnACategoryAdd";
			this.btnACategoryAdd.Size = new System.Drawing.Size(120, 30);
			this.btnACategoryAdd.TabIndex = 9;
			this.btnACategoryAdd.Text = "Добавить";
			this.btnACategoryAdd.UseVisualStyleBackColor = true;
			this.btnACategoryAdd.Click += new System.EventHandler(this.btnACategoryAdd_Click);
			// 
			// btnACategoryUpdate
			// 
			this.btnACategoryUpdate.Location = new System.Drawing.Point(152, 12);
			this.btnACategoryUpdate.Name = "btnACategoryUpdate";
			this.btnACategoryUpdate.Size = new System.Drawing.Size(120, 30);
			this.btnACategoryUpdate.TabIndex = 10;
			this.btnACategoryUpdate.Text = "Обновить";
			this.btnACategoryUpdate.UseVisualStyleBackColor = true;
			this.btnACategoryUpdate.Click += new System.EventHandler(this.btnACategoryUpdate_Click);
			// 
			// btnACategoryDelete
			// 
			this.btnACategoryDelete.Location = new System.Drawing.Point(282, 12);
			this.btnACategoryDelete.Name = "btnACategoryDelete";
			this.btnACategoryDelete.Size = new System.Drawing.Size(120, 30);
			this.btnACategoryDelete.TabIndex = 11;
			this.btnACategoryDelete.Text = "Удалить";
			this.btnACategoryDelete.UseVisualStyleBackColor = true;
			this.btnACategoryDelete.Click += new System.EventHandler(this.btnACategoryDelete_Click);
			// 
			// dataGridACategories
			// 
			this.dataGridACategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridACategories.BackgroundColor = System.Drawing.Color.White;
			this.dataGridACategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridACategories.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dataGridACategories.Location = new System.Drawing.Point(3, 109);
			this.dataGridACategories.Name = "dataGridACategories";
			this.dataGridACategories.ReadOnly = true;
			this.dataGridACategories.RowHeadersWidth = 72;
			this.dataGridACategories.RowTemplate.Height = 31;
			this.dataGridACategories.Size = new System.Drawing.Size(954, 545);
			this.dataGridACategories.TabIndex = 0;
			this.dataGridACategories.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridACategories_CellClick);
			// 
			// tabASeats
			// 
			this.tabASeats.Controls.Add(this.dataGridASeats);
			this.tabASeats.Controls.Add(this.panelASeats);
			this.tabASeats.Location = new System.Drawing.Point(4, 33);
			this.tabASeats.Name = "tabASeats";
			this.tabASeats.Size = new System.Drawing.Size(960, 657);
			this.tabASeats.TabIndex = 5;
			this.tabASeats.Text = "Места";
			this.tabASeats.UseVisualStyleBackColor = true;
			// 
			// dataGridASeats
			// 
			this.dataGridASeats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridASeats.BackgroundColor = System.Drawing.Color.White;
			this.dataGridASeats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridASeats.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dataGridASeats.Location = new System.Drawing.Point(0, 106);
			this.dataGridASeats.Name = "dataGridASeats";
			this.dataGridASeats.ReadOnly = true;
			this.dataGridASeats.RowHeadersWidth = 72;
			this.dataGridASeats.RowTemplate.Height = 31;
			this.dataGridASeats.Size = new System.Drawing.Size(960, 551);
			this.dataGridASeats.TabIndex = 23;
			this.dataGridASeats.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridASeats_CellClick);
			// 
			// panelASeats
			// 
			this.panelASeats.BackColor = System.Drawing.Color.MistyRose;
			this.panelASeats.Controls.Add(this.label16);
			this.panelASeats.Controls.Add(this.numASeatPrice);
			this.panelASeats.Controls.Add(this.numASeatNum);
			this.panelASeats.Controls.Add(this.label15);
			this.panelASeats.Controls.Add(this.numASeatRow);
			this.panelASeats.Controls.Add(this.comboASeatCategory);
			this.panelASeats.Controls.Add(this.comboASeatEvent);
			this.panelASeats.Controls.Add(this.label12);
			this.panelASeats.Controls.Add(this.label13);
			this.panelASeats.Controls.Add(this.label14);
			this.panelASeats.Controls.Add(this.btnASeatAdd);
			this.panelASeats.Controls.Add(this.btnASeatUpdate);
			this.panelASeats.Controls.Add(this.btnASeatDelete);
			this.panelASeats.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelASeats.Location = new System.Drawing.Point(0, 0);
			this.panelASeats.Name = "panelASeats";
			this.panelASeats.Size = new System.Drawing.Size(960, 100);
			this.panelASeats.TabIndex = 22;
			// 
			// label16
			// 
			this.label16.AutoSize = true;
			this.label16.Location = new System.Drawing.Point(642, 52);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(114, 25);
			this.label16.TabIndex = 18;
			this.label16.Text = "Цена (руб):";
			// 
			// numASeatPrice
			// 
			this.numASeatPrice.DecimalPlaces = 2;
			this.numASeatPrice.Location = new System.Drawing.Point(642, 72);
			this.numASeatPrice.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
			this.numASeatPrice.Name = "numASeatPrice";
			this.numASeatPrice.Size = new System.Drawing.Size(120, 29);
			this.numASeatPrice.TabIndex = 17;
			// 
			// numASeatNum
			// 
			this.numASeatNum.Location = new System.Drawing.Point(502, 72);
			this.numASeatNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
			this.numASeatNum.Name = "numASeatNum";
			this.numASeatNum.Size = new System.Drawing.Size(120, 29);
			this.numASeatNum.TabIndex = 16;
			this.numASeatNum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
			// 
			// label15
			// 
			this.label15.AutoSize = true;
			this.label15.Location = new System.Drawing.Point(502, 52);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(140, 25);
			this.label15.TabIndex = 15;
			this.label15.Text = "Номер места";
			// 
			// numASeatRow
			// 
			this.numASeatRow.Location = new System.Drawing.Point(362, 72);
			this.numASeatRow.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
			this.numASeatRow.Name = "numASeatRow";
			this.numASeatRow.Size = new System.Drawing.Size(120, 29);
			this.numASeatRow.TabIndex = 14;
			this.numASeatRow.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
			// 
			// comboASeatCategory
			// 
			this.comboASeatCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboASeatCategory.FormattingEnabled = true;
			this.comboASeatCategory.Location = new System.Drawing.Point(192, 72);
			this.comboASeatCategory.Name = "comboASeatCategory";
			this.comboASeatCategory.Size = new System.Drawing.Size(150, 32);
			this.comboASeatCategory.TabIndex = 13;
			// 
			// comboASeatEvent
			// 
			this.comboASeatEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboASeatEvent.FormattingEnabled = true;
			this.comboASeatEvent.Location = new System.Drawing.Point(22, 72);
			this.comboASeatEvent.Name = "comboASeatEvent";
			this.comboASeatEvent.Size = new System.Drawing.Size(150, 32);
			this.comboASeatEvent.TabIndex = 12;
			// 
			// label12
			// 
			this.label12.AutoSize = true;
			this.label12.Location = new System.Drawing.Point(22, 52);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(139, 25);
			this.label12.TabIndex = 5;
			this.label12.Text = "Мероприятие";
			// 
			// label13
			// 
			this.label13.AutoSize = true;
			this.label13.Location = new System.Drawing.Point(192, 52);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(109, 25);
			this.label13.TabIndex = 6;
			this.label13.Text = "Категория";
			// 
			// label14
			// 
			this.label14.AutoSize = true;
			this.label14.Location = new System.Drawing.Point(362, 52);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(47, 25);
			this.label14.TabIndex = 7;
			this.label14.Text = "Ряд";
			// 
			// btnASeatAdd
			// 
			this.btnASeatAdd.Location = new System.Drawing.Point(22, 12);
			this.btnASeatAdd.Name = "btnASeatAdd";
			this.btnASeatAdd.Size = new System.Drawing.Size(120, 30);
			this.btnASeatAdd.TabIndex = 9;
			this.btnASeatAdd.Text = "Добавить";
			this.btnASeatAdd.UseVisualStyleBackColor = true;
			this.btnASeatAdd.Click += new System.EventHandler(this.btnASeatAdd_Click);
			// 
			// btnASeatUpdate
			// 
			this.btnASeatUpdate.Location = new System.Drawing.Point(152, 12);
			this.btnASeatUpdate.Name = "btnASeatUpdate";
			this.btnASeatUpdate.Size = new System.Drawing.Size(120, 30);
			this.btnASeatUpdate.TabIndex = 10;
			this.btnASeatUpdate.Text = "Обновить";
			this.btnASeatUpdate.UseVisualStyleBackColor = true;
			this.btnASeatUpdate.Click += new System.EventHandler(this.btnASeatUpdate_Click);
			// 
			// btnASeatDelete
			// 
			this.btnASeatDelete.Location = new System.Drawing.Point(282, 12);
			this.btnASeatDelete.Name = "btnASeatDelete";
			this.btnASeatDelete.Size = new System.Drawing.Size(120, 30);
			this.btnASeatDelete.TabIndex = 11;
			this.btnASeatDelete.Text = "Удалить";
			this.btnASeatDelete.UseVisualStyleBackColor = true;
			this.btnASeatDelete.Click += new System.EventHandler(this.btnASeatDelete_Click);
			// 
			// tabAOrders
			// 
			this.tabAOrders.Controls.Add(this.panelAOrders);
			this.tabAOrders.Controls.Add(this.dataGridAOrders);
			this.tabAOrders.Location = new System.Drawing.Point(4, 33);
			this.tabAOrders.Name = "tabAOrders";
			this.tabAOrders.Size = new System.Drawing.Size(960, 657);
			this.tabAOrders.TabIndex = 3;
			this.tabAOrders.Text = "Заказы";
			this.tabAOrders.UseVisualStyleBackColor = true;
			// 
			// panelAOrders
			// 
			this.panelAOrders.BackColor = System.Drawing.Color.MistyRose;
			this.panelAOrders.Controls.Add(this.btnAOrderDelete);
			this.panelAOrders.Controls.Add(this.txtAOrderSearch);
			this.panelAOrders.Controls.Add(this.label17);
			this.panelAOrders.Controls.Add(this.btnAOrderSearch);
			this.panelAOrders.Controls.Add(this.btnAOrderRefresh);
			this.panelAOrders.Controls.Add(this.btnAOrderCancel);
			this.panelAOrders.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelAOrders.Location = new System.Drawing.Point(0, 0);
			this.panelAOrders.Name = "panelAOrders";
			this.panelAOrders.Size = new System.Drawing.Size(960, 100);
			this.panelAOrders.TabIndex = 25;
			// 
			// btnAOrderDelete
			// 
			this.btnAOrderDelete.Location = new System.Drawing.Point(383, 12);
			this.btnAOrderDelete.Name = "btnAOrderDelete";
			this.btnAOrderDelete.Size = new System.Drawing.Size(150, 30);
			this.btnAOrderDelete.TabIndex = 12;
			this.btnAOrderDelete.Text = "Удалить заказ";
			this.btnAOrderDelete.UseVisualStyleBackColor = true;
			this.btnAOrderDelete.Click += new System.EventHandler(this.btnAOrderDelete_Click);
			// 
			// txtAOrderSearch
			// 
			this.txtAOrderSearch.Location = new System.Drawing.Point(22, 72);
			this.txtAOrderSearch.Name = "txtAOrderSearch";
			this.txtAOrderSearch.Size = new System.Drawing.Size(200, 29);
			this.txtAOrderSearch.TabIndex = 1;
			// 
			// label17
			// 
			this.label17.AutoSize = true;
			this.label17.Location = new System.Drawing.Point(22, 52);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(176, 25);
			this.label17.TabIndex = 5;
			this.label17.Text = "Поиск по номеру:";
			// 
			// btnAOrderSearch
			// 
			this.btnAOrderSearch.Location = new System.Drawing.Point(250, 68);
			this.btnAOrderSearch.Name = "btnAOrderSearch";
			this.btnAOrderSearch.Size = new System.Drawing.Size(120, 29);
			this.btnAOrderSearch.TabIndex = 9;
			this.btnAOrderSearch.Text = "Найти";
			this.btnAOrderSearch.UseVisualStyleBackColor = true;
			this.btnAOrderSearch.Click += new System.EventHandler(this.btnAOrderSearch_Click);
			// 
			// btnAOrderRefresh
			// 
			this.btnAOrderRefresh.Location = new System.Drawing.Point(22, 12);
			this.btnAOrderRefresh.Name = "btnAOrderRefresh";
			this.btnAOrderRefresh.Size = new System.Drawing.Size(150, 30);
			this.btnAOrderRefresh.TabIndex = 10;
			this.btnAOrderRefresh.Text = "Обновить список";
			this.btnAOrderRefresh.UseVisualStyleBackColor = true;
			// 
			// btnAOrderCancel
			// 
			this.btnAOrderCancel.Location = new System.Drawing.Point(200, 12);
			this.btnAOrderCancel.Name = "btnAOrderCancel";
			this.btnAOrderCancel.Size = new System.Drawing.Size(150, 30);
			this.btnAOrderCancel.TabIndex = 11;
			this.btnAOrderCancel.Text = "Отменить заказ";
			this.btnAOrderCancel.UseVisualStyleBackColor = true;
			this.btnAOrderCancel.Click += new System.EventHandler(this.btnAOrderCancel_Click);
			// 
			// dataGridAOrders
			// 
			this.dataGridAOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridAOrders.BackgroundColor = System.Drawing.Color.White;
			this.dataGridAOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridAOrders.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dataGridAOrders.Location = new System.Drawing.Point(0, 106);
			this.dataGridAOrders.Name = "dataGridAOrders";
			this.dataGridAOrders.ReadOnly = true;
			this.dataGridAOrders.RowHeadersWidth = 72;
			this.dataGridAOrders.RowTemplate.Height = 31;
			this.dataGridAOrders.Size = new System.Drawing.Size(960, 551);
			this.dataGridAOrders.TabIndex = 24;
			// 
			// tabAPayments
			// 
			this.tabAPayments.Controls.Add(this.dataGridAPayments);
			this.tabAPayments.Controls.Add(this.panelAPayments);
			this.tabAPayments.Location = new System.Drawing.Point(4, 33);
			this.tabAPayments.Name = "tabAPayments";
			this.tabAPayments.Size = new System.Drawing.Size(960, 657);
			this.tabAPayments.TabIndex = 4;
			this.tabAPayments.Text = "Оплаты";
			this.tabAPayments.UseVisualStyleBackColor = true;
			// 
			// dataGridAPayments
			// 
			this.dataGridAPayments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridAPayments.BackgroundColor = System.Drawing.Color.White;
			this.dataGridAPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridAPayments.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dataGridAPayments.Location = new System.Drawing.Point(0, 106);
			this.dataGridAPayments.Name = "dataGridAPayments";
			this.dataGridAPayments.ReadOnly = true;
			this.dataGridAPayments.RowHeadersWidth = 72;
			this.dataGridAPayments.RowTemplate.Height = 31;
			this.dataGridAPayments.Size = new System.Drawing.Size(960, 551);
			this.dataGridAPayments.TabIndex = 27;
			this.dataGridAPayments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridAPayments_CellClick);
			// 
			// panelAPayments
			// 
			this.panelAPayments.BackColor = System.Drawing.Color.MistyRose;
			this.panelAPayments.Controls.Add(this.comboAPaymentStatus);
			this.panelAPayments.Controls.Add(this.label19);
			this.panelAPayments.Controls.Add(this.txtAPaymentSearch);
			this.panelAPayments.Controls.Add(this.label18);
			this.panelAPayments.Controls.Add(this.btnAPaymentSearch);
			this.panelAPayments.Controls.Add(this.btnAPaymentRefresh);
			this.panelAPayments.Controls.Add(this.btnAPaymentUpdateStatus);
			this.panelAPayments.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelAPayments.Location = new System.Drawing.Point(0, 0);
			this.panelAPayments.Name = "panelAPayments";
			this.panelAPayments.Size = new System.Drawing.Size(960, 100);
			this.panelAPayments.TabIndex = 26;
			// 
			// comboAPaymentStatus
			// 
			this.comboAPaymentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboAPaymentStatus.FormattingEnabled = true;
			this.comboAPaymentStatus.Items.AddRange(new object[] {
            "Успешно",
            "Ожидает",
            "Возврат",
            "Отмена",
            "Ошибка"});
			this.comboAPaymentStatus.Location = new System.Drawing.Point(400, 72);
			this.comboAPaymentStatus.Name = "comboAPaymentStatus";
			this.comboAPaymentStatus.Size = new System.Drawing.Size(160, 32);
			this.comboAPaymentStatus.TabIndex = 13;
			// 
			// label19
			// 
			this.label19.AutoSize = true;
			this.label19.Location = new System.Drawing.Point(400, 52);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(389, 25);
			this.label19.TabIndex = 12;
			this.label19.Text = "Изменить статус выбранной оплаты на:";
			// 
			// txtAPaymentSearch
			// 
			this.txtAPaymentSearch.Location = new System.Drawing.Point(22, 72);
			this.txtAPaymentSearch.Name = "txtAPaymentSearch";
			this.txtAPaymentSearch.Size = new System.Drawing.Size(200, 29);
			this.txtAPaymentSearch.TabIndex = 1;
			// 
			// label18
			// 
			this.label18.AutoSize = true;
			this.label18.Location = new System.Drawing.Point(22, 52);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(192, 25);
			this.label18.TabIndex = 5;
			this.label18.Text = "Поиск по ID заказа:";
			// 
			// btnAPaymentSearch
			// 
			this.btnAPaymentSearch.Location = new System.Drawing.Point(250, 68);
			this.btnAPaymentSearch.Name = "btnAPaymentSearch";
			this.btnAPaymentSearch.Size = new System.Drawing.Size(120, 29);
			this.btnAPaymentSearch.TabIndex = 9;
			this.btnAPaymentSearch.Text = "Найти";
			this.btnAPaymentSearch.UseVisualStyleBackColor = true;
			this.btnAPaymentSearch.Click += new System.EventHandler(this.btnAPaymentSearch_Click);
			// 
			// btnAPaymentRefresh
			// 
			this.btnAPaymentRefresh.Location = new System.Drawing.Point(22, 12);
			this.btnAPaymentRefresh.Name = "btnAPaymentRefresh";
			this.btnAPaymentRefresh.Size = new System.Drawing.Size(120, 30);
			this.btnAPaymentRefresh.TabIndex = 10;
			this.btnAPaymentRefresh.Text = "Показать все";
			this.btnAPaymentRefresh.UseVisualStyleBackColor = true;
			this.btnAPaymentRefresh.Click += new System.EventHandler(this.btnAPaymentRefresh_Click);
			// 
			// btnAPaymentUpdateStatus
			// 
			this.btnAPaymentUpdateStatus.Location = new System.Drawing.Point(590, 68);
			this.btnAPaymentUpdateStatus.Name = "btnAPaymentUpdateStatus";
			this.btnAPaymentUpdateStatus.Size = new System.Drawing.Size(150, 29);
			this.btnAPaymentUpdateStatus.TabIndex = 11;
			this.btnAPaymentUpdateStatus.Text = "Сменить статус";
			this.btnAPaymentUpdateStatus.UseVisualStyleBackColor = true;
			this.btnAPaymentUpdateStatus.Click += new System.EventHandler(this.btnAPaymentUpdateStatus_Click);
			// 
			// tabAUsers
			// 
			this.tabAUsers.Controls.Add(this.dataGridAUsers);
			this.tabAUsers.Controls.Add(this.panelAUsers);
			this.tabAUsers.Location = new System.Drawing.Point(4, 33);
			this.tabAUsers.Name = "tabAUsers";
			this.tabAUsers.Size = new System.Drawing.Size(960, 657);
			this.tabAUsers.TabIndex = 2;
			this.tabAUsers.Text = "Пользователи";
			this.tabAUsers.UseVisualStyleBackColor = true;
			// 
			// dataGridAUsers
			// 
			this.dataGridAUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridAUsers.BackgroundColor = System.Drawing.Color.White;
			this.dataGridAUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridAUsers.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.dataGridAUsers.Location = new System.Drawing.Point(0, 106);
			this.dataGridAUsers.Name = "dataGridAUsers";
			this.dataGridAUsers.ReadOnly = true;
			this.dataGridAUsers.RowHeadersWidth = 72;
			this.dataGridAUsers.RowTemplate.Height = 31;
			this.dataGridAUsers.Size = new System.Drawing.Size(960, 551);
			this.dataGridAUsers.TabIndex = 28;
			this.dataGridAUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridAUsers_CellClick);
			this.dataGridAUsers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridAUsers_CellFormatting);
			// 
			// panelAUsers
			// 
			this.panelAUsers.BackColor = System.Drawing.Color.MistyRose;
			this.panelAUsers.Controls.Add(this.btnAUserDelete);
			this.panelAUsers.Controls.Add(this.comboAUserRole);
			this.panelAUsers.Controls.Add(this.label9);
			this.panelAUsers.Controls.Add(this.txtAUserSearch);
			this.panelAUsers.Controls.Add(this.label10);
			this.panelAUsers.Controls.Add(this.btnAUserSearch);
			this.panelAUsers.Controls.Add(this.btnAUserRefresh);
			this.panelAUsers.Controls.Add(this.btnAUserChangeRole);
			this.panelAUsers.Dock = System.Windows.Forms.DockStyle.Top;
			this.panelAUsers.Location = new System.Drawing.Point(0, 0);
			this.panelAUsers.Name = "panelAUsers";
			this.panelAUsers.Size = new System.Drawing.Size(960, 100);
			this.panelAUsers.TabIndex = 27;
			// 
			// btnAUserDelete
			// 
			this.btnAUserDelete.Location = new System.Drawing.Point(152, 12);
			this.btnAUserDelete.Name = "btnAUserDelete";
			this.btnAUserDelete.Size = new System.Drawing.Size(120, 30);
			this.btnAUserDelete.TabIndex = 14;
			this.btnAUserDelete.Text = "Удалить";
			this.btnAUserDelete.UseVisualStyleBackColor = true;
			this.btnAUserDelete.Click += new System.EventHandler(this.btnAUserDelete_Click);
			// 
			// comboAUserRole
			// 
			this.comboAUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboAUserRole.FormattingEnabled = true;
			this.comboAUserRole.Items.AddRange(new object[] {
            "admin",
            "cashier",
            "user"});
			this.comboAUserRole.Location = new System.Drawing.Point(400, 72);
			this.comboAUserRole.Name = "comboAUserRole";
			this.comboAUserRole.Size = new System.Drawing.Size(160, 32);
			this.comboAUserRole.TabIndex = 13;
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(400, 52);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(122, 25);
			this.label9.TabIndex = 12;
			this.label9.Text = "Новая роль:";
			// 
			// txtAUserSearch
			// 
			this.txtAUserSearch.Location = new System.Drawing.Point(22, 72);
			this.txtAUserSearch.Name = "txtAUserSearch";
			this.txtAUserSearch.Size = new System.Drawing.Size(200, 29);
			this.txtAUserSearch.TabIndex = 1;
			// 
			// label10
			// 
			this.label10.AutoSize = true;
			this.label10.Location = new System.Drawing.Point(22, 52);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(222, 25);
			this.label10.TabIndex = 5;
			this.label10.Text = "Поиск по логину/ФИО:";
			// 
			// btnAUserSearch
			// 
			this.btnAUserSearch.Location = new System.Drawing.Point(250, 68);
			this.btnAUserSearch.Name = "btnAUserSearch";
			this.btnAUserSearch.Size = new System.Drawing.Size(120, 29);
			this.btnAUserSearch.TabIndex = 9;
			this.btnAUserSearch.Text = "Найти";
			this.btnAUserSearch.UseVisualStyleBackColor = true;
			this.btnAUserSearch.Click += new System.EventHandler(this.btnAUserSearch_Click);
			// 
			// btnAUserRefresh
			// 
			this.btnAUserRefresh.Location = new System.Drawing.Point(22, 12);
			this.btnAUserRefresh.Name = "btnAUserRefresh";
			this.btnAUserRefresh.Size = new System.Drawing.Size(120, 30);
			this.btnAUserRefresh.TabIndex = 10;
			this.btnAUserRefresh.Text = "Показать все";
			this.btnAUserRefresh.UseVisualStyleBackColor = true;
			this.btnAUserRefresh.Click += new System.EventHandler(this.btnAUserRefresh_Click);
			// 
			// btnAUserChangeRole
			// 
			this.btnAUserChangeRole.Location = new System.Drawing.Point(590, 68);
			this.btnAUserChangeRole.Name = "btnAUserChangeRole";
			this.btnAUserChangeRole.Size = new System.Drawing.Size(150, 29);
			this.btnAUserChangeRole.TabIndex = 11;
			this.btnAUserChangeRole.Text = "Сменить роль";
			this.btnAUserChangeRole.UseVisualStyleBackColor = true;
			this.btnAUserChangeRole.Click += new System.EventHandler(this.btnAUserChangeRole_Click);
			// 
			// btnLogout
			// 
			this.btnLogout.Location = new System.Drawing.Point(757, 12);
			this.btnLogout.Name = "btnLogout";
			this.btnLogout.Size = new System.Drawing.Size(205, 35);
			this.btnLogout.TabIndex = 21;
			this.btnLogout.Text = "Сменить пользователя";
			this.btnLogout.UseVisualStyleBackColor = true;
			this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
			// 
			// btnOpenNotepad
			// 
			this.btnOpenNotepad.Location = new System.Drawing.Point(230, 12);
			this.btnOpenNotepad.Name = "btnOpenNotepad";
			this.btnOpenNotepad.Size = new System.Drawing.Size(120, 35);
			this.btnOpenNotepad.TabIndex = 21;
			this.btnOpenNotepad.Text = "Блокнот";
			this.btnOpenNotepad.UseVisualStyleBackColor = true;
			this.btnOpenNotepad.Click += new System.EventHandler(this.btnOpenNotepad_Click);
			// 
			// Form1
			// 
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(0)))), ((int)(((byte)(60)))));
			this.ClientSize = new System.Drawing.Size(982, 780);
			this.Controls.Add(this.btnOpenNotepad);
			this.Controls.Add(this.btnLogout);
			this.Controls.Add(this.btnOpenSettings);
			this.Controls.Add(this.tabMain);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.Name = "Form1";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Билетный оператор";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
			((System.ComponentModel.ISupportInitialize)(this.dataGridEvents)).EndInit();
			this.panelTop.ResumeLayout(false);
			this.panelTop.PerformLayout();
			this.panelEvents.ResumeLayout(false);
			this.panelEvents.PerformLayout();
			this.panelMiddle.ResumeLayout(false);
			this.panelMiddle.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.trackBarPrice)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
			this.tabMain.ResumeLayout(false);
			this.tabBuy.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGridSeats)).EndInit();
			this.tabAdmin.ResumeLayout(false);
			this.tabAdminSub.ResumeLayout(false);
			this.tabAEvents.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGridAEvents)).EndInit();
			this.tabACategories.ResumeLayout(false);
			this.panelCategories.ResumeLayout(false);
			this.panelCategories.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridACategories)).EndInit();
			this.tabASeats.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGridASeats)).EndInit();
			this.panelASeats.ResumeLayout(false);
			this.panelASeats.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.numASeatPrice)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numASeatNum)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numASeatRow)).EndInit();
			this.tabAOrders.ResumeLayout(false);
			this.panelAOrders.ResumeLayout(false);
			this.panelAOrders.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridAOrders)).EndInit();
			this.tabAPayments.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGridAPayments)).EndInit();
			this.panelAPayments.ResumeLayout(false);
			this.panelAPayments.PerformLayout();
			this.tabAUsers.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGridAUsers)).EndInit();
			this.panelAUsers.ResumeLayout(false);
			this.panelAUsers.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.DataGridView dataGridEvents;
		private System.Windows.Forms.Panel panelTop;
		private System.Windows.Forms.TextBox txtAEventName;
		private System.Windows.Forms.TextBox txtAEventVenue;
		private System.Windows.Forms.TextBox txtAEventStatus;
		private System.Windows.Forms.DateTimePicker dtpAEventDate;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Button btnAEventAdd;
		private System.Windows.Forms.Button btnAEventUpdate;
		private System.Windows.Forms.Button btnAEventDelete;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Panel panelMiddle;
		private System.Windows.Forms.Button btnResetFilters;
		private System.Windows.Forms.Label lblSelectedSeat;
		private System.Windows.Forms.Button btnBuyTicket;
		private System.Windows.Forms.ProgressBar progressBar1;
		private System.Windows.Forms.Label lblPriceValue;
		private System.Windows.Forms.TrackBar trackBarPrice;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.ComboBox comboCategoryFilter;
		private System.Windows.Forms.ErrorProvider errorProvider1;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.TextBox txtSearch;
		private System.Windows.Forms.Button btnOpenSettings;
		private System.Windows.Forms.ToolTip toolTip1;
		private System.Windows.Forms.Panel panelEvents;
		private System.Windows.Forms.TabControl tabMain;
		private System.Windows.Forms.TabPage tabAdmin;
		private System.Windows.Forms.TabPage tabBuy;
		private System.Windows.Forms.Button btnReturnTicket;
		private System.Windows.Forms.Button btnLogout;
		private System.Windows.Forms.TabControl tabAdminSub;
		private System.Windows.Forms.TabPage tabAEvents;
		private System.Windows.Forms.TabPage tabACategories;
		private System.Windows.Forms.TabPage tabAUsers;
		private System.Windows.Forms.TabPage tabAOrders;
		private System.Windows.Forms.DataGridView dataGridSeats;
		private System.Windows.Forms.DataGridView dataGridACategories;
		private System.Windows.Forms.Button btnOpenNotepad;
		private System.Windows.Forms.Panel panelCategories;
		private System.Windows.Forms.TextBox txtACategoryName;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button btnACategoryAdd;
		private System.Windows.Forms.Button btnACategoryUpdate;
		private System.Windows.Forms.Button btnACategoryDelete;
		private System.Windows.Forms.TabPage tabASeats;
		private System.Windows.Forms.TabPage tabAPayments;
		private System.Windows.Forms.DataGridView dataGridAEvents;
		private System.Windows.Forms.Panel panelASeats;
		private System.Windows.Forms.ComboBox comboASeatEvent;
		private System.Windows.Forms.Label label12;
		private System.Windows.Forms.Label label13;
		private System.Windows.Forms.Label label14;
		private System.Windows.Forms.Button btnASeatAdd;
		private System.Windows.Forms.Button btnASeatUpdate;
		private System.Windows.Forms.Button btnASeatDelete;
		private System.Windows.Forms.NumericUpDown numASeatNum;
		private System.Windows.Forms.Label label15;
		private System.Windows.Forms.NumericUpDown numASeatRow;
		private System.Windows.Forms.ComboBox comboASeatCategory;
		private System.Windows.Forms.Label label16;
		private System.Windows.Forms.NumericUpDown numASeatPrice;
		private System.Windows.Forms.DataGridView dataGridASeats;
		private System.Windows.Forms.Panel panelAOrders;
		private System.Windows.Forms.TextBox txtAOrderSearch;
		private System.Windows.Forms.Label label17;
		private System.Windows.Forms.Button btnAOrderSearch;
		private System.Windows.Forms.Button btnAOrderRefresh;
		private System.Windows.Forms.Button btnAOrderCancel;
		private System.Windows.Forms.DataGridView dataGridAOrders;
		private System.Windows.Forms.DataGridView dataGridAPayments;
		private System.Windows.Forms.Panel panelAPayments;
		private System.Windows.Forms.TextBox txtAPaymentSearch;
		private System.Windows.Forms.Label label18;
		private System.Windows.Forms.Button btnAPaymentSearch;
		private System.Windows.Forms.Button btnAPaymentRefresh;
		private System.Windows.Forms.Button btnAPaymentUpdateStatus;
		private System.Windows.Forms.ComboBox comboAPaymentStatus;
		private System.Windows.Forms.Label label19;
		private System.Windows.Forms.DataGridView dataGridAUsers;
		private System.Windows.Forms.Panel panelAUsers;
		private System.Windows.Forms.Button btnAUserDelete;
		private System.Windows.Forms.ComboBox comboAUserRole;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.TextBox txtAUserSearch;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Button btnAUserSearch;
		private System.Windows.Forms.Button btnAUserRefresh;
		private System.Windows.Forms.Button btnAUserChangeRole;
		private System.Windows.Forms.Button btnAOrderDelete;
	}
}