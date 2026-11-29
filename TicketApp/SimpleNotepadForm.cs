using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;
using Excel = Microsoft.Office.Interop.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace TicketApp
{
	public partial class SimpleNotepadForm : Form
	{
		private StringReader m_myReader;
		private int m_PrintPageNumber = 1;
		private bool m_DocumentChanged = false;

		public SimpleNotepadForm()
		{
			InitializeComponent();
		}

		private void menuFileNew_Click(object sender, EventArgs e)
		{
			if (m_DocumentChanged)
			{
				SaveDocumentNeededForm dialog = new SaveDocumentNeededForm();
				DialogResult result = dialog.ShowDialog();

				switch (result)
				{
					case DialogResult.Yes:
						menuFileSaveAs_Click(sender, e);
						break;
					case DialogResult.Cancel:
						return;
				}
			}
			richTextBox1.Clear();
			m_DocumentChanged = false;
			this.Text = "Безымянный - SimpleNotepad";
			statusLabel2.Text = "";
		}

		private void menuFileOpen_Click(object sender, EventArgs e)
		{
			if (m_DocumentChanged)
			{
				SaveDocumentNeededForm dialog = new SaveDocumentNeededForm();
				DialogResult result = dialog.ShowDialog();

				switch (result)
				{
					case DialogResult.Yes:
						menuFileSaveAs_Click(sender, e);
						break;
					case DialogResult.Cancel:
						return;
				}
			}

			openFileDialog1.Filter = "RTF files |*.rtf | Text files |*.txt | All files |*.*";
			if (openFileDialog1.ShowDialog() == DialogResult.OK && openFileDialog1.FileName.Length > 0)
			{
				try { richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText); }
				catch (ArgumentException) { richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.PlainText); }

				this.Text = "Файл [" + openFileDialog1.FileName + "]";
				statusLabel2.Text = "";
				m_DocumentChanged = false;
			}
		}

		private void menuFileSave_Click(object sender, EventArgs e)
		{
			if (this.Text == "Безымянный - SimpleNotepad" || !this.Text.Contains("["))
				menuFileSaveAs_Click(sender, e);
			else
			{
				string path = this.Text.Substring(this.Text.IndexOf("[") + 1, this.Text.LastIndexOf("]") - this.Text.IndexOf("[") - 1);
				richTextBox1.SaveFile(path, RichTextBoxStreamType.RichText);
				m_DocumentChanged = false;
			}
		}

		private void menuFileSaveAs_Click(object sender, EventArgs e)
		{
			saveFileDialog1.Filter = "RTF files |*.rtf | Text files |*.txt";
			saveFileDialog1.FileName = "doc1.rtf";
			if (saveFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (saveFileDialog1.FilterIndex == 1)
					richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);
				else
					richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.PlainText);
				this.Text = "Файл [" + saveFileDialog1.FileName + "]";
				m_DocumentChanged = false;
			}
		}

		private void menuFilePageSetup_Click(object sender, EventArgs e)
		{
			pageSetupDialog1.Document = printDocument1;
			pageSetupDialog1.ShowDialog();
		}

		private void menuFilePrintPreview_Click(object sender, EventArgs e)
		{
			StartPrinting();
			printPreviewDialog1.Document = printDocument1;
			printPreviewDialog1.ShowDialog();
		}

		private void menuFilePrint_Click(object sender, EventArgs e)
		{
			StartPrinting();
			printDialog1.Document = printDocument1;
			if (printDialog1.ShowDialog() == DialogResult.OK)
				printDocument1.Print();
		}

		private void StartPrinting()
		{
			m_PrintPageNumber = 1;
			string strText = this.richTextBox1.Text;
			m_myReader = new StringReader(strText);
			printDocument1.DefaultPageSettings.Margins = new Margins(100, 50, 50, 50);
			printDocument1.DocumentName = "SimpleNotepad Document";
		}

		private void menuFileExit_Click(object sender, EventArgs e)
		{
			if (m_DocumentChanged)
			{
				SaveDocumentNeededForm dialog = new SaveDocumentNeededForm();
				DialogResult result = dialog.ShowDialog();

				switch (result)
				{
					case DialogResult.Yes:
						menuFileSaveAs_Click(sender, e);
						break;
					case DialogResult.Cancel:
						return;
				}
			}
			this.Close();
		}

		private void menuEditUndo_Click(object sender, EventArgs e)
		{
			richTextBox1.Undo();
		}

		private void menuEditRedo_Click(object sender, EventArgs e)
		{
			richTextBox1.Redo();
		}

		private void menuEditCut_Click(object sender, EventArgs e)
		{
			richTextBox1.Cut();
		}

		private void menuEditCopy_Click(object sender, EventArgs e)
		{
			richTextBox1.Copy();
		}

		private void menuEditPaste_Click(object sender, EventArgs e)
		{
			richTextBox1.Paste();
		}

		private void menuEditDelete_Click(object sender, EventArgs e)
		{
			if (richTextBox1.SelectedText != "") richTextBox1.SelectedText = "";
		}

		private void menuEditSelectAll_Click(object sender, EventArgs e)
		{
			richTextBox1.SelectAll();
		}

		private void menuFormatFont_Click(object sender, EventArgs e)
		{
			if (fontDialog1.ShowDialog() == DialogResult.OK)
			{
				richTextBox1.SelectionFont = fontDialog1.Font;
				CheckMenuFontCharacterStyle();
			}
		}

		private void menuFormatColor_Click(object sender, EventArgs e)
		{
			if (colorDialog1.ShowDialog() == DialogResult.OK)
			{
				richTextBox1.SelectionColor = colorDialog1.Color;
			}
		}

		private void menuFormatBold_Click(object sender, EventArgs e) { ToggleFontStyle(FontStyle.Bold); }
		private void menuFormatItalic_Click(object sender, EventArgs e) { ToggleFontStyle(FontStyle.Italic); }
		private void menuFormatUnderline_Click(object sender, EventArgs e) { ToggleFontStyle(FontStyle.Underline); }
		private void menuFormatStrikeout_Click(object sender, EventArgs e) { ToggleFontStyle(FontStyle.Strikeout); }

		private void ToggleFontStyle(FontStyle style)
		{
			if (richTextBox1.SelectionFont != null)
			{
				System.Drawing.Font currentFont = richTextBox1.SelectionFont;
				FontStyle newStyle = currentFont.Style ^ style;
				richTextBox1.SelectionFont = new System.Drawing.Font(currentFont, newStyle);
				CheckMenuFontCharacterStyle();
			}
		}

		private void CheckMenuFontCharacterStyle()
		{
			if (richTextBox1.SelectionFont != null)
			{
				menuFormatBold.Checked = richTextBox1.SelectionFont.Bold;
				menuFormatItalic.Checked = richTextBox1.SelectionFont.Italic;
				menuFormatUnderline.Checked = richTextBox1.SelectionFont.Underline;
				menuFormatStrikeout.Checked = richTextBox1.SelectionFont.Strikeout;
			}
		}

		private void menuFormatAlignLeft_Click(object sender, EventArgs e)
		{
			richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
		}

		private void menuFormatAlignCenter_Click(object sender, EventArgs e)
		{
			richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
		}

		private void menuFormatAlignRight_Click(object sender, EventArgs e)
		{
			richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
		}

		private void menuHelpAbout_Click(object sender, EventArgs e)
		{
			HelpAboutForm dlgAbout = new HelpAboutForm();
			dlgAbout.ShowDialog(this);
		}

		private void toolBtnNew_Click(object sender, EventArgs e)
		{
			menuFileNew_Click(sender, e);
		}

		private void toolBtnOpen_Click(object sender, EventArgs e)
		{
			menuFileOpen_Click(sender, e);
		}

		private void toolBtnSave_Click(object sender, EventArgs e)
		{
			menuFileSave_Click(sender, e);
		}

		private void toolBtnCut_Click(object sender, EventArgs e)
		{
			menuEditCut_Click(sender, e);
		}

		private void toolBtnCopy_Click(object sender, EventArgs e)
		{
			menuEditCopy_Click(sender, e);
		}

		private void toolBtnPaste_Click(object sender, EventArgs e)
		{
			menuEditPaste_Click(sender, e);
		}

		private void toolBtnPreview_Click(object sender, EventArgs e)
		{
			menuFilePrintPreview_Click(sender, e);
		}

		private void toolBtnPrint_Click(object sender, EventArgs e)
		{
			menuFilePrint_Click(sender, e);
		}

		private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
		{
			try
			{
				float linesPerPage = 0;
				float yPosition = 0;
				int count = 0;
				float leftMargin = e.MarginBounds.Left;
				float topMargin = e.MarginBounds.Top + 40;
				string line = null;

				System.Drawing.Font printFont = this.richTextBox1.Font;
				System.Drawing.SolidBrush myBrush = new System.Drawing.SolidBrush(System.Drawing.Color.Black);

				e.Graphics.DrawString("Page " + m_PrintPageNumber.ToString(), printFont, myBrush, leftMargin, 50);
				e.Graphics.DrawLine(new System.Drawing.Pen(System.Drawing.Color.Black, 2), leftMargin, 70, e.MarginBounds.Right, 70);

				linesPerPage = (e.MarginBounds.Height - 40) / printFont.GetHeight(e.Graphics);

				while (count < linesPerPage && ((line = m_myReader.ReadLine()) != null))
				{
					yPosition = topMargin + (count * printFont.GetHeight(e.Graphics));
					e.Graphics.DrawString(line, printFont, myBrush, leftMargin, yPosition, new System.Drawing.StringFormat());
					count++;
				}

				e.Graphics.DrawString("SimpleNotepad by Gustova Diana", printFont, myBrush, leftMargin, e.MarginBounds.Bottom + 20);

				if (line != null)
				{
					e.HasMorePages = true;
					m_PrintPageNumber++;
				}
				else
				{
					e.HasMorePages = false;
					m_myReader.Close();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка: " + ex.Message);
			}
		}

		private void richTextBox1_TextChanged(object sender, EventArgs e)
		{
			statusLabel2.Text = "Изменено";
		}

		private void menuFile_MouseEnter(object sender, EventArgs e)
		{
			statusLabel1.Text = "Файл";
		}

		private void btnOpenTickets_Click(object sender, EventArgs e)
		{
			this.Hide();
		}

		private void menuEdit_MouseEnter(object sender, EventArgs e)
		{
			statusLabel1.Text = "Правка";
		}

		private void menuFormat_MouseEnter(object sender, EventArgs e)
		{
			statusLabel1.Text = "Формат";
		}

		private void menuHelp_MouseEnter(object sender, EventArgs e)
		{
			statusLabel1.Text = "Справка";
		}

		private void menuExportWord_Click(object sender, EventArgs e)
		{
			try
			{
				var wordApp = new Word.Application();
				wordApp.Visible = false;

				var doc = wordApp.Documents.Add();
				doc.Content.Text = richTextBox1.Text;

				SaveFileDialog sfd = new SaveFileDialog();
				sfd.Filter = "Word Document|*.docx";
				sfd.FileName = "Документ_Notepad.docx";

				if (sfd.ShowDialog() == DialogResult.OK)
				{
					doc.SaveAs2(sfd.FileName, Word.WdSaveFormat.wdFormatDocumentDefault);
					MessageBox.Show("Документ успешно сохранен в Word!");
				}

				doc.Close();
				wordApp.Quit();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка при работе с Word: " + ex.Message);
			}
		}

		private void menuExportExel_Click(object sender, EventArgs e)
		{
			try
			{
				var app = new Excel.Application();
				app.Visible = true;
				var wb = app.Workbooks.Add();
				Excel.Worksheet ws = wb.Sheets[1];

				int row = 1;
				foreach (string line in richTextBox1.Lines)
				{
					ws.Cells[row, 1] = line;
					row++;
				}

				ws.Columns.AutoFit();

				if (!Directory.Exists(@"C:\Docs\")) Directory.CreateDirectory(@"C:\Docs\");
				wb.SaveAs(@"C:\Docs\doc1.xlsx");

				MessageBox.Show("Данные экспортированы в Excel! Сохранено в C:\\Docs\\doc1.xlsx");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка Excel: " + ex.Message + "\nУбедитесь, что MS Excel установлен.");
			}
		}

		private void menuExportPdf_Click(object sender, EventArgs e)
		{
			try
			{
				if (!Directory.Exists(@"C:\Docs\")) Directory.CreateDirectory(@"C:\Docs\");
				string pdfPath = @"C:\Docs\doc1.pdf";

				Document pdf = new Document(PageSize.A4, 50, 50, 50, 50);
				PdfWriter.GetInstance(pdf, new FileStream(pdfPath, FileMode.Create));
				pdf.Open();

				BaseFont baseFont = BaseFont.CreateFont("C:\\Windows\\Fonts\\arial.ttf", BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
				iTextSharp.text.Font pdfFont = new iTextSharp.text.Font(baseFont, 12);

				foreach (string line in richTextBox1.Lines)
				{
					pdf.Add(new Paragraph(line, pdfFont));
				}
				pdf.Close();

				MessageBox.Show("PDF файл сгенерирован напрямую в C:\\Docs\\doc1.pdf");
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка iTextSharp: " + ex.Message);
			}
		}

		private void menuWordInterop_Click(object sender, EventArgs e)
		{
			try
			{
				var app = new Word.Application();
				app.Visible = true;

				Word.Document doc = app.Documents.Add();
				doc.Content.Text = richTextBox1.Text;

				if (!Directory.Exists(@"C:\Docs\")) Directory.CreateDirectory(@"C:\Docs\");

				doc.SaveAs2(@"C:\Docs\doc1.docx", Word.WdSaveFormat.wdFormatDocumentDefault);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Ошибка Word: " + ex.Message + "\nУбедитесь, что MS Word установлен.");
			}
		}

		private void menuClipboardCopy_Click(object sender, EventArgs e)
		{
			if (richTextBox1.SelectedText != "")
			{
				Clipboard.SetText(richTextBox1.SelectedText);
				MessageBox.Show("Выделенный фрагмент скопирован в буфер обмена.\nТеперь вы можете вставить его в Word или Excel с сохранением формата.");
			}
			else
			{
				MessageBox.Show("Сначала выделите текст!");
			}
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			statusLabel3.Text = "Время: " + DateTime.Now.ToString("HH:mm:ss");
		}
	}
}
