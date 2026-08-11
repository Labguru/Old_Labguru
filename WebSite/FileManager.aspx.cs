using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using BL_Common;
using System.IO;
using System.Data.OleDb;

namespace DentaSoft
{
    public partial class FileManager : System.Web.UI.Page
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran;
        protected void Page_Load(object sender, EventArgs e)
        {
            //  DataSet ds = new DataSet();
            // ds = new BL_Common.Form_Common_Method().Get_CustomerInvoice_Summary(6, 2, 0);

        }

        protected void btnMoveToFolder_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet dsAttachments = GetAllAttachments();
                Document_FilesDTO documentFilesDTO = new Document_FilesDTO();
                if (dsAttachments != null && dsAttachments.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsAttachments.Tables[0].Rows.Count; i++)
                    {
                        lblCount.Text = dsAttachments.Tables[0].Rows.Count + " / " + (i + 1).ToString();

                        documentFilesDTO = new Document_FilesDTO();
                        byte[] imageBytes = (byte[])dsAttachments.Tables[0].Rows[i]["FileContent"];
                        string FileNames = Convert.ToString(dsAttachments.Tables[0].Rows[i]["FileName"]);
                        string FileName = FileNames.Substring(0, FileNames.LastIndexOf('.'));
                        string FileType = Convert.ToString(dsAttachments.Tables[0].Rows[i]["FileType"]);
                        string FolderPath;
                        DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.RX);
                        if (dsServerPath != null)
                        {
                            FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                            //string CurrentMonth = DateTime.Now.ToString("MMMM");
                            //string CurrentYear = DateTime.Now.ToString("yyyy");
                            string CurrentMonth = Convert.ToDateTime(dsAttachments.Tables[0].Rows[i]["CreationDate"]).ToString("MMMM");
                            string CurrentYear = Convert.ToDateTime(dsAttachments.Tables[0].Rows[i]["CreationDate"]).ToString("yyyy");

                            FolderPath = FolderPath + CurrentYear + "/" + CurrentMonth + "/";

                            documentFilesDTO.FolderId = (int)BL_Common.Common.Enum_FolderID.RX;
                            documentFilesDTO.StatusID = 1;
                            documentFilesDTO.VersionNumber = 1;
                            documentFilesDTO.TransactionNumber = Convert.ToString(dsAttachments.Tables[0].Rows[i]["TransactionNumber"]);
                            documentFilesDTO.FileSize = imageBytes.Length.ToString();// Convert.ToString(dsAttachments.Tables[0].Rows[i]["FileSize"]);
                            documentFilesDTO.FileType = FileType;
                            documentFilesDTO.FileName = FileName;
                            documentFilesDTO.CreatedBy = "ADMIN";
                            documentFilesDTO.LastUpdatedBy = "ADMIN";
                            documentFilesDTO.PhysicalFilePath = FolderPath + "";
                            documentFilesDTO.UploadedFileName = FileNames;
                            documentFilesDTO.PublishOn = Convert.ToDateTime(dsAttachments.Tables[0].Rows[i]["CreationDate"]);
                            if (imageBytes != null)
                            {
                                System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;
                                if (!System.IO.Directory.Exists(FolderPath))
                                {
                                    System.IO.Directory.CreateDirectory(FolderPath);
                                }
                                using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                                {
                                    if (FileType.ToUpper() == "GIF" ||
                                        FileType.ToUpper() == "PNG" ||
                                        FileType.ToUpper() == "JPG" ||
                                        FileType.ToUpper() == "JPEG")
                                    {
                                        if (FileType.ToUpper().Equals("JPG") || FileType.ToUpper().Equals("JPEG"))
                                            format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                        if (FileType.ToUpper().Equals("PNG"))
                                            format = System.Drawing.Imaging.ImageFormat.Png;
                                        if (FileType.ToUpper().Equals("GIF"))
                                            format = System.Drawing.Imaging.ImageFormat.Gif;

                                        System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
                                        if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                            img.Save(FolderPath + FileName + "." + FileType, format);
                                    }
                                    else
                                    {
                                        if (FileType.ToUpper().Equals("PDF"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                            {
                                                byte[] wordContent = imageBytes;

                                                var tmpFile = FolderPath + FileName + "." + FileType;
                                                var tmpFileStream = File.OpenWrite(tmpFile);
                                                tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                                tmpFileStream.Close();
                                            }
                                        }
                                        if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                    }
                                }
                                //Save the image detail to document_files table.
                                SaveDocumentFile(documentFilesDTO);
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        private DataSet GetAllAttachments()
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //  SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_TM_TTicketRegister_Attachments";
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_RX";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Transactionnumber", varTransactionnumber);

                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            return returnDataSet;
        }

        private void SaveDocumentFile(Document_FilesDTO documentFiles)
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_Document_Files";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
                SQL_MyCommand.Connection.Open();

                SQL_MyCommand.Parameters.AddWithValue("@DocumentID", documentFiles.DocumentID);
                SQL_MyCommand.Parameters.AddWithValue("@VersionNumber", documentFiles.VersionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@FolderId", documentFiles.FolderId);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", documentFiles.StatusID);
                SQL_MyCommand.Parameters.AddWithValue("@Description", documentFiles.Description);
                SQL_MyCommand.Parameters.AddWithValue("@Createdby", documentFiles.CreatedBy);
                SQL_MyCommand.Parameters.AddWithValue("@LastUpdatedBy", documentFiles.LastUpdatedBy);
                SQL_MyCommand.Parameters.AddWithValue("@PublishOn", (documentFiles.PublishOn != DateTime.MinValue) ? documentFiles.PublishOn : (object)DBNull.Value);
                SQL_MyCommand.Parameters.AddWithValue("@ExpirationOn", (documentFiles.ExpirationOn != DateTime.MinValue) ? documentFiles.ExpirationOn : (object)DBNull.Value);
                SQL_MyCommand.Parameters.AddWithValue("@RelatedVersionID", documentFiles.RelatedVersionID);
                SQL_MyCommand.Parameters.AddWithValue("@FileName", documentFiles.FileName);
                SQL_MyCommand.Parameters.AddWithValue("@UploadedFileName", documentFiles.UploadedFileName);
                SQL_MyCommand.Parameters.AddWithValue("@FileSize", documentFiles.FileSize);
                SQL_MyCommand.Parameters.AddWithValue("@FileType", documentFiles.FileType);
                SQL_MyCommand.Parameters.AddWithValue("@VirtualFilePath", documentFiles.VirtualFilePath);
                SQL_MyCommand.Parameters.AddWithValue("@PhysicalFilePath", documentFiles.PhysicalFilePath);
                SQL_MyCommand.Parameters.AddWithValue("@Transactionnumber", documentFiles.TransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EmailAttachmentsID", "00000000-0000-0000-0000-000000000000");

                SQL_MyCommand.ExecuteNonQuery();
            }
            catch
            {
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
            }
        }

        private void ImportData()
        {
            try
            {


                string sql = "select [CID],[GtNo],[EmpID],[CardID],[dt],[empname],[location] from trans where cast(dt as date) = cast(getdate() - 1 as date) and ErrDesc = 'Successful' ";

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = sql;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["netxsConnectionString"].ToString());

                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Close();
                }
                SQL_MyCommand.Connection.Open();

                SqlDataReader reader;
                reader = SQL_MyCommand.ExecuteReader();
                List<Attendance> objAtt = new List<Attendance>();
                while (reader.Read())
                {
                    objAtt.Add(new Attendance()
                    {
                        CID = Convert.ToInt32(reader["CID"]),
                        GtNo = Convert.ToInt32(reader["GtNo"]),
                        EmpID = reader["EmpID"].ToString(),
                        CardID = reader["CardID"].ToString(),
                        dt = Convert.ToDateTime(reader["dt"]),
                        Empname = reader["Empname"].ToString(),
                        location = reader["location"].ToString(),
                    });
                }

                reader.Close();
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }

                SaveAttendanceToLabguru(objAtt);
            }
            catch { throw; }
        }

        private void SaveAttendanceToLabguru(List<Attendance> objAtt)
        {
            try
            {
                for (int i = 0; i < objAtt.Count; i++)
                {

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_insert_PP_MEmployee_Biometric";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Close();
                    }
                    SQL_MyCommand.Connection.Open();

                    SQL_MyCommand.Parameters.AddWithValue("@CID", objAtt[i].CID);
                    SQL_MyCommand.Parameters.AddWithValue("@GtNo", objAtt[i].GtNo);
                    SQL_MyCommand.Parameters.AddWithValue("@EmpID", objAtt[i].EmpID);
                    SQL_MyCommand.Parameters.AddWithValue("@CardID", objAtt[i].CardID);
                    SQL_MyCommand.Parameters.AddWithValue("@dt", objAtt[i].dt);
                    SQL_MyCommand.Parameters.AddWithValue("@Empname", objAtt[i].Empname);
                    SQL_MyCommand.Parameters.AddWithValue("@location", objAtt[i].location);

                    SQL_MyCommand.ExecuteNonQuery();
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Close();
                    }
                }
            }
            catch
            {
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }
        //Start...Added by srinivas
        private void SaveAttendanceToLabguru()
        {
            try
            {
                
                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_insert_PP_MEmployee_Biometric";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Close();
                    }
                    SQL_MyCommand.Connection.Open();
                  
                    SQL_MyCommand.ExecuteNonQuery();
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Close();
                    }
               
            }
            catch
            {
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }
        //End...Added by srinivas
        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                //ImportData();
                SaveAttendanceToLabguru();//Srinivas
            }
            catch
            {
                throw;
            }
        }
    }

}
