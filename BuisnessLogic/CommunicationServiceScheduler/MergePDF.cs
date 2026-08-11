using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace CommunicationServiceScheduler
{
    public partial class MergePDF : Form
    {
         
        public MergePDF()
        {
            InitializeComponent();
        }

        private void MergePDF_Load(object sender, EventArgs e)
        {

            // TODO: This line of code loads data into the 'labguruDataSet_OULIst.Admin_MOrganizationUnit' table. You can move, or remove it, as needed.
            this.admin_MOrganizationUnitTableAdapter.Fill(this.labguruDataSet_OULIst.Admin_MOrganizationUnit);

        }

        private void btnGo_Click(object sender, EventArgs e)
        {
            try
            {

                if (dtpDate.Text == null)
                {
                    MessageBox.Show("Please Select Date");
                    return;
                }
                if (cmbOU.SelectedValue.ToString() == "0")
                {
                    MessageBox.Show("Please Select OU");
                    return;
                }
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                DateTime varTransactionDate = Convert.ToDateTime(dtpDate.Text);
                string varOU = cmbOU.Text;
                string Directory = serverPhysicalFilePath + varOU + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "Standard";

                DirectoryInfo di = new DirectoryInfo(Directory);
                if (di.Exists)
                {
                    FileInfo[] files = di.GetFiles("*.pdf");

                    if (files.Length == 0)
                    {
                        MessageBox.Show("No files Found for the selected date invoice");
                        return;
                    }
                    string varFileNames = "", varFinalMergeFile = "";
                    for (int i = 0; i < files.Length; i++)
                    {
                        if (files[i].Name != "Final.pdf")
                            varFileNames = varFileNames + "," + files[i].FullName;
                    }
                    if (varFileNames != "")
                    {
                        varFinalMergeFile = Directory + "\\Final.pdf";
                        MergePDFs(varFinalMergeFile, varFileNames.Substring(1));
                    }


                    MessageBox.Show("File Merged");


                }
                else
                {

                    MessageBox.Show("No files found to merge");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void MergePDFs(string outPutFilePath, string filesPath)
        {
            List<PdfReader> readerList = new List<PdfReader>();
            string[] filesPath1 = filesPath.Split(',');
            foreach (var File in filesPath1)
            {
                PdfReader pdfReader = new PdfReader(File);
                readerList.Add(pdfReader);
            }

            //Define a new output document and its size, type
            Document document = new Document(PageSize.A4, 0, 0, 0, 0);
            //Create blank output pdf file and get the stream to write on it.
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(outPutFilePath, FileMode.Create));
            document.Open();

            foreach (PdfReader reader in readerList)
            {
                for (int i = 1; i <= reader.NumberOfPages; i++)
                {
                    PdfImportedPage page = writer.GetImportedPage(reader, i);
                    document.Add(iTextSharp.text.Image.GetInstance(page));
                }
            }
            document.Close();
        }


        private void DownloadFile()
        {
            try
            {
                if (dtpDate.Text == null)
                {
                    MessageBox.Show("Please Select Date");
                    return;
                }
                if (cmbOU.SelectedValue.ToString() == "0")
                {
                    MessageBox.Show("Please Select OU");
                    return;
                }
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.CustomerInvoice);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                DateTime varTransactionDate = Convert.ToDateTime(dtpDate.Text);
                string varOU = cmbOU.Text;
                string Directory = serverPhysicalFilePath + varOU + "/" + varTransactionDate.ToString("yyyy") + "/" + varTransactionDate.ToString("MMMM") + "/" + "Standard";

                string pathDestination = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), cmbOU.Text+".pdf");
                string varFinalMergeFile = Directory + "/Final.pdf";
                File.Copy(varFinalMergeFile, pathDestination);
                MessageBox.Show("File downloaded on Desktop");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            DownloadFile();
        }
    }
}
