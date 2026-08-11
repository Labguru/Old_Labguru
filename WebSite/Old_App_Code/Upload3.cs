using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.SessionState;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.IO;


namespace DentaSoft.Old_App_Code
{
    public class Upload3 : IHttpHandler, IRequiresSessionState
    {
        public static string varUploadIdentity = "";
        public Upload3()
        {
        }

        #region "IHttpHandler Members"

        public bool IsReusable
        {
            get { return true; }
        }

        public void ProcessRequest(HttpContext context)
        {
            if (context.Request.Files.Count > 0)
            {
                //Start...Srinivas                       
                string varFormName = Convert.ToString(context.Session["PageNameForUploadFiles"]);
                string varPageID = Convert.ToString(context.Session["PageID"]);
                //End...Srinivas
                string uploadPath = "";
                uploadPath = context.Server.MapPath(context.Request.ApplicationPath + "/Repository");

                // get the applications path             

                for (int j = 0; j <= context.Request.Files.Count - 1; j++)
                {
                    // loop through all the uploaded files 
                    // get the current file 
                    HttpPostedFile uploadFile = context.Request.Files[j];
                    // if there was a file uploded 

                    //Start...Srinivas  Below if condition commented and added if-else condition
                    //if (uploadFile.ContentLength > 0)
                    //{                  
                    //    uploadFile.SaveAs(Path.Combine(uploadPath, uploadFile.FileName));                   
                    //}
                    if (uploadFile.ContentLength > 0)
                    {
                        //Start...Srinivas- if condition added
                        if ((varFormName).ToUpper() == ("pg_pp_MJobDelivery").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pp_TCustomerInvoice_ClientService").ToUpper()
                            || (varFormName).ToUpper() == ("pg_hr_TEmployeeAdvance").ToUpper()
                            || (varFormName).ToUpper() == ("pg_hr_MLoanSetUpNew").ToUpper()
                            || (varFormName).ToUpper() == ("pg_hr_Ttds").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pp_MEmployee").ToUpper()
                            || (varFormName).ToUpper() == ("pg_mm_TGoodsReceipt").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pm_acc_TSundryPayment").ToUpper()
                            || (varFormName).ToUpper() == ("pg_rm_acc_TCustomerAdvanceReceipt").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pm_acc_TSupplierAdvance").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pm_acc_TSupplierDirectInvoice").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pm_acc_TSupplierDebitCreditNote").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pm_acc_TSupplierDebitCreditNoteWOInvoice").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pm_acc_TSupplierAdjustmentVoucher").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pm_acc_TInvoicePayment").ToUpper()
                            || (varFormName).ToUpper() == ("pg_pm_acc_TSundryPayment_Bulk").ToUpper()
                            || (varFormName).ToUpper() == ("pg_rm_acc_TCustomerReceipt").ToUpper()
                            || (varFormName).ToUpper() == ("pg_rm_acc_TCustomerDebitCreditNote").ToUpper()
                            || (varFormName).ToUpper() == ("pg_rm_acc_TCustomerDebitCreditNoteWOInvoice").ToUpper()
                            || (varFormName).ToUpper() == ("pg_rm_acc_TCustomerDirectInvoice").ToUpper()
                            || (varFormName).ToUpper() == ("pg_rm_acc_TInvoiceReceipt").ToUpper()
                            || (varFormName).ToUpper() == ("pg_rm_acc_TInvoiceReceiptBulk").ToUpper()
                            || (varFormName).ToUpper() == ("pg_rm_acc_TSundryReceipt").ToUpper()
                            || (varFormName).ToUpper() == ("pg_rm_acc_TCustomerCreditNote_HSN").ToUpper()
                            )
                        {
                            uploadPath = context.Server.MapPath(context.Request.ApplicationPath + "/RepositoryNew");
                            uploadFile.SaveAs(Path.Combine(uploadPath, varFormName + "_" + varPageID + "_" + uploadFile.FileName));
                        }
                        else if ((varFormName).ToUpper() == ("pg_pp_MUploadScanDocument_New").ToUpper())
                        {
                            uploadPath = context.Server.MapPath(context.Request.ApplicationPath + "/Repository/Rx");
                            uploadFile.SaveAs(Path.Combine(uploadPath, uploadFile.FileName));
                        }
                        else if ((varFormName).ToUpper() == ("pg_DM_MDocument_Upload").ToUpper())
                        {
                            uploadPath = context.Server.MapPath(context.Request.ApplicationPath + "/Repository/DM");
                            uploadFile.SaveAs(Path.Combine(uploadPath, uploadFile.FileName));
                        }
                        else if ((varFormName).ToUpper() == ("pg_tm_TTicketRegister").ToUpper())
                        {
                            uploadPath = context.Server.MapPath(context.Request.ApplicationPath + "/Repository/Query");
                            uploadFile.SaveAs(Path.Combine(uploadPath, uploadFile.FileName));
                        }
                        else if ((varFormName).ToUpper() == ("pg_tm_ViewAttachments").ToUpper())
                        {
                            uploadPath = context.Server.MapPath(context.Request.ApplicationPath + "/Repository/Query_F");
                            uploadFile.SaveAs(Path.Combine(uploadPath, uploadFile.FileName));
                        }
                        else
                        {
                            uploadFile.SaveAs(Path.Combine(uploadPath, uploadFile.FileName));
                        }
                        //End...Srinivas
                    }

                }

            }
            // Used as a fix for a bug in mac flash player that makes the 
            // onComplete event not fire 
            HttpContext.Current.Response.Write(" ");
        }

        #endregion
    }
}