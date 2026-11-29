namespace TicketApp
{
	partial class SimpleNotepadForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SimpleNotepadForm));
			this.mainMenu = new System.Windows.Forms.MenuStrip();
			this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFileNew = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFileOpen = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFileSave = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFileSaveAs = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFilePageSetup = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFilePrintPreview = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFilePrint = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFileExit = new System.Windows.Forms.ToolStripMenuItem();
			this.menuEdit = new System.Windows.Forms.ToolStripMenuItem();
			this.menuEditUndo = new System.Windows.Forms.ToolStripMenuItem();
			this.menuEditRedo = new System.Windows.Forms.ToolStripMenuItem();
			this.menuEditCut = new System.Windows.Forms.ToolStripMenuItem();
			this.menuEditCopy = new System.Windows.Forms.ToolStripMenuItem();
			this.menuEditPaste = new System.Windows.Forms.ToolStripMenuItem();
			this.menuEditDelete = new System.Windows.Forms.ToolStripMenuItem();
			this.menuEditSelectAll = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormat = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormatFont = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormatColor = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormatBold = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormatItalic = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormatUnderline = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormatStrikeout = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormatAlignLeft = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormatAlignCenter = new System.Windows.Forms.ToolStripMenuItem();
			this.menuFormatAlignRight = new System.Windows.Forms.ToolStripMenuItem();
			this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
			this.menuHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
			this.menuExport = new System.Windows.Forms.ToolStripMenuItem();
			this.menuExportWord = new System.Windows.Forms.ToolStripMenuItem();
			this.menuExportExel = new System.Windows.Forms.ToolStripMenuItem();
			this.menuExportPdf = new System.Windows.Forms.ToolStripMenuItem();
			this.menuWordInterop = new System.Windows.Forms.ToolStripMenuItem();
			this.menuClipboardCopy = new System.Windows.Forms.ToolStripMenuItem();
			this.toolStrip = new System.Windows.Forms.ToolStrip();
			this.toolBtnNew = new System.Windows.Forms.ToolStripButton();
			this.toolBtnOpen = new System.Windows.Forms.ToolStripButton();
			this.toolBtnSave = new System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
			this.toolBtnCut = new System.Windows.Forms.ToolStripButton();
			this.toolBtnCopy = new System.Windows.Forms.ToolStripButton();
			this.toolBtnPaste = new System.Windows.Forms.ToolStripButton();
			this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
			this.toolBtnPreview = new System.Windows.Forms.ToolStripButton();
			this.toolBtnPrint = new System.Windows.Forms.ToolStripButton();
			this.richTextBox1 = new System.Windows.Forms.RichTextBox();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
			this.printDocument1 = new System.Drawing.Printing.PrintDocument();
			this.printDialog1 = new System.Windows.Forms.PrintDialog();
			this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
			this.pageSetupDialog1 = new System.Windows.Forms.PageSetupDialog();
			this.fontDialog1 = new System.Windows.Forms.FontDialog();
			this.colorDialog1 = new System.Windows.Forms.ColorDialog();
			this.statusStrip1 = new System.Windows.Forms.StatusStrip();
			this.statusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
			this.statusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
			this.btnOpenTickets = new System.Windows.Forms.Button();
			this.imageList1 = new System.Windows.Forms.ImageList(this.components);
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.statusLabel3 = new System.Windows.Forms.ToolStripStatusLabel();
			this.mainMenu.SuspendLayout();
			this.toolStrip.SuspendLayout();
			this.statusStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// mainMenu
			// 
			this.mainMenu.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
			this.mainMenu.ImageScalingSize = new System.Drawing.Size(28, 28);
			this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuEdit,
            this.menuFormat,
            this.menuHelp,
            this.menuExport});
			this.mainMenu.Location = new System.Drawing.Point(0, 0);
			this.mainMenu.Name = "mainMenu";
			this.mainMenu.Size = new System.Drawing.Size(1381, 42);
			this.mainMenu.TabIndex = 0;
			this.mainMenu.Text = "menuStrip1";
			// 
			// menuFile
			// 
			this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFileNew,
            this.menuFileOpen,
            this.menuFileSave,
            this.menuFileSaveAs,
            this.menuFilePageSetup,
            this.menuFilePrintPreview,
            this.menuFilePrint,
            this.menuFileExit});
			this.menuFile.Name = "menuFile";
			this.menuFile.Size = new System.Drawing.Size(80, 38);
			this.menuFile.Text = "Файл";
			this.menuFile.MouseEnter += new System.EventHandler(this.menuFile_MouseEnter);
			// 
			// menuFileNew
			// 
			this.menuFileNew.Name = "menuFileNew";
			this.menuFileNew.Size = new System.Drawing.Size(407, 40);
			this.menuFileNew.Text = "Создать";
			this.menuFileNew.Click += new System.EventHandler(this.menuFileNew_Click);
			// 
			// menuFileOpen
			// 
			this.menuFileOpen.Name = "menuFileOpen";
			this.menuFileOpen.Size = new System.Drawing.Size(407, 40);
			this.menuFileOpen.Text = "Открыть";
			this.menuFileOpen.Click += new System.EventHandler(this.menuFileOpen_Click);
			// 
			// menuFileSave
			// 
			this.menuFileSave.Name = "menuFileSave";
			this.menuFileSave.Size = new System.Drawing.Size(407, 40);
			this.menuFileSave.Text = "Сохранить";
			this.menuFileSave.Click += new System.EventHandler(this.menuFileSave_Click);
			// 
			// menuFileSaveAs
			// 
			this.menuFileSaveAs.Name = "menuFileSaveAs";
			this.menuFileSaveAs.Size = new System.Drawing.Size(407, 40);
			this.menuFileSaveAs.Text = "Сохранить как";
			this.menuFileSaveAs.Click += new System.EventHandler(this.menuFileSaveAs_Click);
			// 
			// menuFilePageSetup
			// 
			this.menuFilePageSetup.Name = "menuFilePageSetup";
			this.menuFilePageSetup.Size = new System.Drawing.Size(407, 40);
			this.menuFilePageSetup.Text = "Параметры страницы";
			this.menuFilePageSetup.Click += new System.EventHandler(this.menuFilePageSetup_Click);
			// 
			// menuFilePrintPreview
			// 
			this.menuFilePrintPreview.Name = "menuFilePrintPreview";
			this.menuFilePrintPreview.Size = new System.Drawing.Size(407, 40);
			this.menuFilePrintPreview.Text = "Предварительный просмотр";
			this.menuFilePrintPreview.Click += new System.EventHandler(this.menuFilePrintPreview_Click);
			// 
			// menuFilePrint
			// 
			this.menuFilePrint.Name = "menuFilePrint";
			this.menuFilePrint.Size = new System.Drawing.Size(407, 40);
			this.menuFilePrint.Text = "Печать";
			this.menuFilePrint.Click += new System.EventHandler(this.menuFilePrint_Click);
			// 
			// menuFileExit
			// 
			this.menuFileExit.Name = "menuFileExit";
			this.menuFileExit.Size = new System.Drawing.Size(407, 40);
			this.menuFileExit.Text = "Выход";
			this.menuFileExit.Click += new System.EventHandler(this.menuFileExit_Click);
			// 
			// menuEdit
			// 
			this.menuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuEditUndo,
            this.menuEditRedo,
            this.menuEditCut,
            this.menuEditCopy,
            this.menuEditPaste,
            this.menuEditDelete,
            this.menuEditSelectAll});
			this.menuEdit.Name = "menuEdit";
			this.menuEdit.Size = new System.Drawing.Size(101, 38);
			this.menuEdit.Text = "Правка";
			this.menuEdit.MouseEnter += new System.EventHandler(this.menuEdit_MouseEnter);
			// 
			// menuEditUndo
			// 
			this.menuEditUndo.Name = "menuEditUndo";
			this.menuEditUndo.Size = new System.Drawing.Size(251, 40);
			this.menuEditUndo.Text = "Отменить";
			this.menuEditUndo.Click += new System.EventHandler(this.menuEditUndo_Click);
			// 
			// menuEditRedo
			// 
			this.menuEditRedo.Name = "menuEditRedo";
			this.menuEditRedo.Size = new System.Drawing.Size(251, 40);
			this.menuEditRedo.Text = "Вернуть";
			this.menuEditRedo.Click += new System.EventHandler(this.menuEditRedo_Click);
			// 
			// menuEditCut
			// 
			this.menuEditCut.Name = "menuEditCut";
			this.menuEditCut.Size = new System.Drawing.Size(251, 40);
			this.menuEditCut.Text = "Вырезать";
			this.menuEditCut.Click += new System.EventHandler(this.menuEditCut_Click);
			// 
			// menuEditCopy
			// 
			this.menuEditCopy.Name = "menuEditCopy";
			this.menuEditCopy.Size = new System.Drawing.Size(251, 40);
			this.menuEditCopy.Text = "Копировать";
			this.menuEditCopy.Click += new System.EventHandler(this.menuEditCopy_Click);
			// 
			// menuEditPaste
			// 
			this.menuEditPaste.Name = "menuEditPaste";
			this.menuEditPaste.Size = new System.Drawing.Size(251, 40);
			this.menuEditPaste.Text = "Вставить";
			this.menuEditPaste.Click += new System.EventHandler(this.menuEditPaste_Click);
			// 
			// menuEditDelete
			// 
			this.menuEditDelete.Name = "menuEditDelete";
			this.menuEditDelete.Size = new System.Drawing.Size(251, 40);
			this.menuEditDelete.Text = "Удалить";
			this.menuEditDelete.Click += new System.EventHandler(this.menuEditDelete_Click);
			// 
			// menuEditSelectAll
			// 
			this.menuEditSelectAll.Name = "menuEditSelectAll";
			this.menuEditSelectAll.Size = new System.Drawing.Size(251, 40);
			this.menuEditSelectAll.Text = "Выбрать все";
			this.menuEditSelectAll.Click += new System.EventHandler(this.menuEditSelectAll_Click);
			// 
			// menuFormat
			// 
			this.menuFormat.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFormatFont,
            this.menuFormatColor,
            this.menuFormatBold,
            this.menuFormatItalic,
            this.menuFormatUnderline,
            this.menuFormatStrikeout,
            this.menuFormatAlignLeft,
            this.menuFormatAlignCenter,
            this.menuFormatAlignRight});
			this.menuFormat.Name = "menuFormat";
			this.menuFormat.Size = new System.Drawing.Size(105, 38);
			this.menuFormat.Text = "Формат";
			this.menuFormat.MouseEnter += new System.EventHandler(this.menuFormat_MouseEnter);
			// 
			// menuFormatFont
			// 
			this.menuFormatFont.Name = "menuFormatFont";
			this.menuFormatFont.Size = new System.Drawing.Size(303, 40);
			this.menuFormatFont.Text = "Шрифт";
			this.menuFormatFont.Click += new System.EventHandler(this.menuFormatFont_Click);
			// 
			// menuFormatColor
			// 
			this.menuFormatColor.Name = "menuFormatColor";
			this.menuFormatColor.Size = new System.Drawing.Size(303, 40);
			this.menuFormatColor.Text = "Цвет";
			this.menuFormatColor.Click += new System.EventHandler(this.menuFormatColor_Click);
			// 
			// menuFormatBold
			// 
			this.menuFormatBold.Name = "menuFormatBold";
			this.menuFormatBold.Size = new System.Drawing.Size(303, 40);
			this.menuFormatBold.Text = "Жирный";
			this.menuFormatBold.Click += new System.EventHandler(this.menuFormatBold_Click);
			// 
			// menuFormatItalic
			// 
			this.menuFormatItalic.Name = "menuFormatItalic";
			this.menuFormatItalic.Size = new System.Drawing.Size(303, 40);
			this.menuFormatItalic.Text = "Курсив";
			this.menuFormatItalic.Click += new System.EventHandler(this.menuFormatItalic_Click);
			// 
			// menuFormatUnderline
			// 
			this.menuFormatUnderline.Name = "menuFormatUnderline";
			this.menuFormatUnderline.Size = new System.Drawing.Size(303, 40);
			this.menuFormatUnderline.Text = "Подчеркнутый";
			this.menuFormatUnderline.Click += new System.EventHandler(this.menuFormatUnderline_Click);
			// 
			// menuFormatStrikeout
			// 
			this.menuFormatStrikeout.Name = "menuFormatStrikeout";
			this.menuFormatStrikeout.Size = new System.Drawing.Size(303, 40);
			this.menuFormatStrikeout.Text = "Зачеркнутый";
			this.menuFormatStrikeout.Click += new System.EventHandler(this.menuFormatStrikeout_Click);
			// 
			// menuFormatAlignLeft
			// 
			this.menuFormatAlignLeft.Name = "menuFormatAlignLeft";
			this.menuFormatAlignLeft.Size = new System.Drawing.Size(303, 40);
			this.menuFormatAlignLeft.Text = "По левому краю";
			this.menuFormatAlignLeft.Click += new System.EventHandler(this.menuFormatAlignLeft_Click);
			// 
			// menuFormatAlignCenter
			// 
			this.menuFormatAlignCenter.Name = "menuFormatAlignCenter";
			this.menuFormatAlignCenter.Size = new System.Drawing.Size(303, 40);
			this.menuFormatAlignCenter.Text = "По центру";
			this.menuFormatAlignCenter.Click += new System.EventHandler(this.menuFormatAlignCenter_Click);
			// 
			// menuFormatAlignRight
			// 
			this.menuFormatAlignRight.Name = "menuFormatAlignRight";
			this.menuFormatAlignRight.Size = new System.Drawing.Size(303, 40);
			this.menuFormatAlignRight.Text = "По правому краю";
			this.menuFormatAlignRight.Click += new System.EventHandler(this.menuFormatAlignRight_Click);
			// 
			// menuHelp
			// 
			this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHelpAbout});
			this.menuHelp.Name = "menuHelp";
			this.menuHelp.Size = new System.Drawing.Size(111, 38);
			this.menuHelp.Text = "Справка";
			this.menuHelp.MouseEnter += new System.EventHandler(this.menuHelp_MouseEnter);
			// 
			// menuHelpAbout
			// 
			this.menuHelpAbout.Name = "menuHelpAbout";
			this.menuHelpAbout.Size = new System.Drawing.Size(261, 40);
			this.menuHelpAbout.Text = "О программе";
			this.menuHelpAbout.Click += new System.EventHandler(this.menuHelpAbout_Click);
			// 
			// menuExport
			// 
			this.menuExport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuExportWord,
            this.menuExportExel,
            this.menuExportPdf,
            this.menuWordInterop,
            this.menuClipboardCopy});
			this.menuExport.Name = "menuExport";
			this.menuExport.Size = new System.Drawing.Size(109, 38);
			this.menuExport.Text = "Экспорт";
			// 
			// menuExportWord
			// 
			this.menuExportWord.Name = "menuExportWord";
			this.menuExportWord.Size = new System.Drawing.Size(461, 40);
			this.menuExportWord.Text = "В Word (.docx)";
			this.menuExportWord.Click += new System.EventHandler(this.menuExportWord_Click);
			// 
			// menuExportExel
			// 
			this.menuExportExel.Name = "menuExportExel";
			this.menuExportExel.Size = new System.Drawing.Size(461, 40);
			this.menuExportExel.Text = "В Excel (.xlsx)";
			this.menuExportExel.Click += new System.EventHandler(this.menuExportExel_Click);
			// 
			// menuExportPdf
			// 
			this.menuExportPdf.Name = "menuExportPdf";
			this.menuExportPdf.Size = new System.Drawing.Size(461, 40);
			this.menuExportPdf.Text = "В PDF";
			this.menuExportPdf.Click += new System.EventHandler(this.menuExportPdf_Click);
			// 
			// menuWordInterop
			// 
			this.menuWordInterop.Name = "menuWordInterop";
			this.menuWordInterop.Size = new System.Drawing.Size(461, 40);
			this.menuWordInterop.Text = "Вставить текст в Word (Interop)";
			this.menuWordInterop.Click += new System.EventHandler(this.menuWordInterop_Click);
			// 
			// menuClipboardCopy
			// 
			this.menuClipboardCopy.Name = "menuClipboardCopy";
			this.menuClipboardCopy.Size = new System.Drawing.Size(461, 40);
			this.menuClipboardCopy.Text = "Скопировать в буфер (Word/Excel)";
			this.menuClipboardCopy.Click += new System.EventHandler(this.menuClipboardCopy_Click);
			// 
			// toolStrip
			// 
			this.toolStrip.ImageScalingSize = new System.Drawing.Size(28, 28);
			this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolBtnNew,
            this.toolBtnOpen,
            this.toolBtnSave,
            this.toolStripSeparator1,
            this.toolBtnCut,
            this.toolBtnCopy,
            this.toolBtnPaste,
            this.toolStripSeparator2,
            this.toolBtnPreview,
            this.toolBtnPrint});
			this.toolStrip.Location = new System.Drawing.Point(0, 42);
			this.toolStrip.Name = "toolStrip";
			this.toolStrip.Size = new System.Drawing.Size(1381, 44);
			this.toolStrip.TabIndex = 1;
			this.toolStrip.Text = "toolStrip1";
			// 
			// toolBtnNew
			// 
			this.toolBtnNew.Image = global::TicketApp.Properties.Resources.Create;
			this.toolBtnNew.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolBtnNew.Name = "toolBtnNew";
			this.toolBtnNew.Size = new System.Drawing.Size(121, 38);
			this.toolBtnNew.Text = "Создать";
			this.toolBtnNew.Click += new System.EventHandler(this.toolBtnNew_Click);
			// 
			// toolBtnOpen
			// 
			this.toolBtnOpen.Image = global::TicketApp.Properties.Resources.Open;
			this.toolBtnOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolBtnOpen.Name = "toolBtnOpen";
			this.toolBtnOpen.Size = new System.Drawing.Size(127, 38);
			this.toolBtnOpen.Text = "Открыть";
			this.toolBtnOpen.Click += new System.EventHandler(this.toolBtnOpen_Click);
			// 
			// toolBtnSave
			// 
			this.toolBtnSave.Image = global::TicketApp.Properties.Resources.Save;
			this.toolBtnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolBtnSave.Name = "toolBtnSave";
			this.toolBtnSave.Size = new System.Drawing.Size(147, 38);
			this.toolBtnSave.Text = "Сохранить";
			this.toolBtnSave.Click += new System.EventHandler(this.toolBtnSave_Click);
			// 
			// toolStripSeparator1
			// 
			this.toolStripSeparator1.ForeColor = System.Drawing.SystemColors.ControlText;
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new System.Drawing.Size(6, 44);
			// 
			// toolBtnCut
			// 
			this.toolBtnCut.Image = global::TicketApp.Properties.Resources.cut;
			this.toolBtnCut.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolBtnCut.Name = "toolBtnCut";
			this.toolBtnCut.Size = new System.Drawing.Size(135, 38);
			this.toolBtnCut.Text = "Вырезать";
			this.toolBtnCut.Click += new System.EventHandler(this.toolBtnCut_Click);
			// 
			// toolBtnCopy
			// 
			this.toolBtnCopy.Image = global::TicketApp.Properties.Resources.copy;
			this.toolBtnCopy.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolBtnCopy.Name = "toolBtnCopy";
			this.toolBtnCopy.Size = new System.Drawing.Size(159, 38);
			this.toolBtnCopy.Text = "Копировать";
			this.toolBtnCopy.Click += new System.EventHandler(this.toolBtnCopy_Click);
			// 
			// toolBtnPaste
			// 
			this.toolBtnPaste.Image = global::TicketApp.Properties.Resources.paste;
			this.toolBtnPaste.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolBtnPaste.Name = "toolBtnPaste";
			this.toolBtnPaste.Size = new System.Drawing.Size(130, 38);
			this.toolBtnPaste.Text = "Вставить";
			this.toolBtnPaste.Click += new System.EventHandler(this.toolBtnPaste_Click);
			// 
			// toolStripSeparator2
			// 
			this.toolStripSeparator2.ForeColor = System.Drawing.SystemColors.ControlText;
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new System.Drawing.Size(6, 44);
			// 
			// toolBtnPreview
			// 
			this.toolBtnPreview.Image = global::TicketApp.Properties.Resources.view;
			this.toolBtnPreview.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolBtnPreview.Name = "toolBtnPreview";
			this.toolBtnPreview.Size = new System.Drawing.Size(188, 38);
			this.toolBtnPreview.Text = "Предпросмотр";
			this.toolBtnPreview.Click += new System.EventHandler(this.toolBtnPreview_Click);
			// 
			// toolBtnPrint
			// 
			this.toolBtnPrint.Image = global::TicketApp.Properties.Resources.print;
			this.toolBtnPrint.ImageTransparentColor = System.Drawing.Color.Magenta;
			this.toolBtnPrint.Name = "toolBtnPrint";
			this.toolBtnPrint.Size = new System.Drawing.Size(114, 38);
			this.toolBtnPrint.Text = "Печать";
			this.toolBtnPrint.Click += new System.EventHandler(this.toolBtnPrint_Click);
			// 
			// richTextBox1
			// 
			this.richTextBox1.Location = new System.Drawing.Point(0, 110);
			this.richTextBox1.Name = "richTextBox1";
			this.richTextBox1.Size = new System.Drawing.Size(1381, 659);
			this.richTextBox1.TabIndex = 2;
			this.richTextBox1.Text = "";
			this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
			// 
			// openFileDialog1
			// 
			this.openFileDialog1.FileName = "openFileDialog1";
			// 
			// printDocument1
			// 
			this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
			// 
			// printDialog1
			// 
			this.printDialog1.Document = this.printDocument1;
			this.printDialog1.UseEXDialog = true;
			// 
			// printPreviewDialog1
			// 
			this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
			this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
			this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
			this.printPreviewDialog1.Document = this.printDocument1;
			this.printPreviewDialog1.Enabled = true;
			this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
			this.printPreviewDialog1.Name = "printPreviewDialog1";
			this.printPreviewDialog1.Visible = false;
			// 
			// statusStrip1
			// 
			this.statusStrip1.ImageScalingSize = new System.Drawing.Size(28, 28);
			this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel1,
            this.statusLabel2,
            this.statusLabel3});
			this.statusStrip1.Location = new System.Drawing.Point(0, 747);
			this.statusStrip1.Name = "statusStrip1";
			this.statusStrip1.ShowItemToolTips = true;
			this.statusStrip1.Size = new System.Drawing.Size(1381, 22);
			this.statusStrip1.TabIndex = 3;
			this.statusStrip1.Text = "statusStrip1";
			// 
			// statusLabel1
			// 
			this.statusLabel1.Name = "statusLabel1";
			this.statusLabel1.Size = new System.Drawing.Size(0, 24);
			// 
			// statusLabel2
			// 
			this.statusLabel2.Name = "statusLabel2";
			this.statusLabel2.Size = new System.Drawing.Size(0, 24);
			// 
			// btnOpenTickets
			// 
			this.btnOpenTickets.Location = new System.Drawing.Point(1176, 12);
			this.btnOpenTickets.Name = "btnOpenTickets";
			this.btnOpenTickets.Size = new System.Drawing.Size(193, 30);
			this.btnOpenTickets.TabIndex = 4;
			this.btnOpenTickets.Text = "Показать билеты";
			this.btnOpenTickets.UseVisualStyleBackColor = true;
			this.btnOpenTickets.Click += new System.EventHandler(this.btnOpenTickets_Click);
			// 
			// imageList1
			// 
			this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
			this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
			this.imageList1.Images.SetKeyName(0, "Create.png");
			this.imageList1.Images.SetKeyName(1, "cut.png");
			this.imageList1.Images.SetKeyName(2, "Open.png");
			this.imageList1.Images.SetKeyName(3, "paste.png");
			this.imageList1.Images.SetKeyName(4, "print.png");
			this.imageList1.Images.SetKeyName(5, "Save.png");
			this.imageList1.Images.SetKeyName(6, "view.png");
			// 
			// timer1
			// 
			this.timer1.Enabled = true;
			this.timer1.Interval = 1000;
			this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
			// 
			// statusLabel3
			// 
			this.statusLabel3.Name = "statusLabel3";
			this.statusLabel3.Size = new System.Drawing.Size(0, 24);
			// 
			// SimpleNotepadForm
			// 
			this.ClientSize = new System.Drawing.Size(1381, 769);
			this.Controls.Add(this.btnOpenTickets);
			this.Controls.Add(this.statusStrip1);
			this.Controls.Add(this.richTextBox1);
			this.Controls.Add(this.toolStrip);
			this.Controls.Add(this.mainMenu);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MainMenuStrip = this.mainMenu;
			this.Name = "SimpleNotepadForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "SimpleNotepad";
			this.mainMenu.ResumeLayout(false);
			this.mainMenu.PerformLayout();
			this.toolStrip.ResumeLayout(false);
			this.toolStrip.PerformLayout();
			this.statusStrip1.ResumeLayout(false);
			this.statusStrip1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.MenuStrip mainMenu;
		private System.Windows.Forms.ToolStripMenuItem menuFile;
		private System.Windows.Forms.ToolStripMenuItem menuFileNew;
		private System.Windows.Forms.ToolStripMenuItem menuFileOpen;
		private System.Windows.Forms.ToolStripMenuItem menuFileSave;
		private System.Windows.Forms.ToolStripMenuItem menuFileSaveAs;
		private System.Windows.Forms.ToolStripMenuItem menuFileExit;
		private System.Windows.Forms.ToolStripMenuItem menuFormat;
		private System.Windows.Forms.ToolStripMenuItem menuFormatFont;
		private System.Windows.Forms.ToolStripMenuItem menuFormatColor;
		private System.Windows.Forms.ToolStripMenuItem menuFormatBold;
		private System.Windows.Forms.ToolStripMenuItem menuFormatItalic;
		private System.Windows.Forms.ToolStripMenuItem menuFormatUnderline;
		private System.Windows.Forms.ToolStripMenuItem menuFilePageSetup;
		private System.Windows.Forms.ToolStripMenuItem menuFilePrintPreview;
		private System.Windows.Forms.ToolStripMenuItem menuFilePrint;
		private System.Windows.Forms.ToolStripMenuItem menuEdit;
		private System.Windows.Forms.ToolStripMenuItem menuEditUndo;
		private System.Windows.Forms.ToolStripMenuItem menuEditRedo;
		private System.Windows.Forms.ToolStripMenuItem menuEditCut;
		private System.Windows.Forms.ToolStripMenuItem menuEditCopy;
		private System.Windows.Forms.ToolStripMenuItem menuEditPaste;
		private System.Windows.Forms.ToolStripMenuItem menuEditDelete;
		private System.Windows.Forms.ToolStripMenuItem menuEditSelectAll;
		private System.Windows.Forms.ToolStripMenuItem menuFormatStrikeout;
		private System.Windows.Forms.ToolStripMenuItem menuFormatAlignLeft;
		private System.Windows.Forms.ToolStripMenuItem menuFormatAlignCenter;
		private System.Windows.Forms.ToolStripMenuItem menuFormatAlignRight;
		private System.Windows.Forms.ToolStripMenuItem menuHelp;
		private System.Windows.Forms.ToolStripMenuItem menuHelpAbout;
		private System.Windows.Forms.ToolStrip toolStrip;
		private System.Windows.Forms.ToolStripButton toolBtnNew;
		private System.Windows.Forms.ToolStripButton toolBtnOpen;
		private System.Windows.Forms.ToolStripButton toolBtnSave;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
		private System.Windows.Forms.ToolStripButton toolBtnCut;
		private System.Windows.Forms.ToolStripButton toolBtnCopy;
		private System.Windows.Forms.ToolStripButton toolBtnPaste;
		private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
		private System.Windows.Forms.ToolStripButton toolBtnPreview;
		private System.Windows.Forms.ToolStripButton toolBtnPrint;
		private System.Windows.Forms.RichTextBox richTextBox1;
		private System.Windows.Forms.OpenFileDialog openFileDialog1;
		private System.Windows.Forms.SaveFileDialog saveFileDialog1;
		private System.Drawing.Printing.PrintDocument printDocument1;
		private System.Windows.Forms.PrintDialog printDialog1;
		private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
		private System.Windows.Forms.PageSetupDialog pageSetupDialog1;
		private System.Windows.Forms.FontDialog fontDialog1;
		private System.Windows.Forms.ColorDialog colorDialog1;
		private System.Windows.Forms.StatusStrip statusStrip1;
		private System.Windows.Forms.ToolStripStatusLabel statusLabel1;
		private System.Windows.Forms.ToolStripStatusLabel statusLabel2;
		private System.Windows.Forms.Button btnOpenTickets;
		private System.Windows.Forms.ToolStripMenuItem menuExport;
		private System.Windows.Forms.ToolStripMenuItem menuExportWord;
		private System.Windows.Forms.ToolStripMenuItem menuExportExel;
		private System.Windows.Forms.ToolStripMenuItem menuExportPdf;
		private System.Windows.Forms.ToolStripMenuItem menuWordInterop;
		private System.Windows.Forms.ToolStripMenuItem menuClipboardCopy;
		private System.Windows.Forms.ImageList imageList1;
		private System.Windows.Forms.Timer timer1;
		private System.Windows.Forms.ToolStripStatusLabel statusLabel3;
	}
}