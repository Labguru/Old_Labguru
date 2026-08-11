using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TStockReceiptConfirmation : System.Web.UI.Page
    {
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceiptConfirmation);
                    ViewState["MM_TStockReceiptConfirmation_DASHBOARD"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["OrganizationMapping_Edit_Row"] = true;
                    GetDetails();
                    if (objLogin_Information.ServerDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockReceiptConfirmation), Convert.ToInt32(objLogin_Information.LoginUserID), objLogin_Information.ServerDate, objLogin_Information.FinancialYearClose) == true)
                    {
                        btnAccept.Enabled = false;
                        ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                        return;
                    }
                    else
                    {
                        if (objLogin_Information.FinancialYearClose == false)
                        {
                            btnAccept.Enabled = true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert("Error on Page Load");
                    throw ex;
                }
            }
        }

        private void GetDetails()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet ds = new DataSet();
            ds = objWS_MaterialManagement.Search_MM_TDirectStockTransfer_Dashboard(0);
            ViewState["StockReceiptConfirmationDetails"] = ds;
            grdStockReceiptConfiramtionDetails.DataSource = ds;
            grdStockReceiptConfiramtionDetails.DataBind();
          
            ViewState["OrganizationMapping_Edit_Row"] = true;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdStockReceiptConfiramtionDetails);
        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()//vivek
        {
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["StockReceiptConfirmationDetails"] as DataSet).Tables[0], "Select") == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdStockReceiptConfiramtionDetails);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion
        protected void btnAccept_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            int varError_Number = 0;
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["StockReceiptConfirmationDetails"] != null))//vivek
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)//vivek
                {
                    try
                    {
                        if ((ViewState["StockReceiptConfirmationDetails"] as DataSet) != null && (ViewState["StockReceiptConfirmationDetails"] as DataSet).Tables[0].Rows.Count > 0)
                        {
                            varError_Number = objWS_MaterialManagement.Save_MM_TDirectStockTransfer_Dashboard(1, (ViewState["StockReceiptConfirmationDetails"] as DataSet));
                            if (varError_Number == 0)
                            {
                                GetDetails();
                                txtText.Text = "";
                                lblMessage.Text = "Accept Records saved successfully.";
                                ajxmngr.Alert("Accept Records saved successfully.");
                            }

                            else
                            {
                                ajxmngr.Alert("Accept Fail");
                            }
                        }
                        else
                        {
                            ajxmngr.Alert("No Records Found");
                        }
                    }
                    catch (Exception ex)
                    {
                        varError_Number = -1;
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
                }
            }
        }

        protected void grdStockReceiptConfiramtionDetails_ToggleSelectedState(object sender, EventArgs e)//vivek
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdStockReceiptConfiramtionDetails.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdStockReceiptConfiramtionDetails.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }
        protected void grdStockReceiptConfiramtionDetails_ToggleRowSelection(object sender, EventArgs e)//vivek
        {
            if (grdStockReceiptConfiramtionDetails.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["DepartmentID"] = (grdStockReceiptConfiramtionDetails.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex]["ItemID"].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                ViewState["DepartmentID"] = grdStockReceiptConfiramtionDetails.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex]["ItemID"].Text;
            }


            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["DepartmentSelected"] = (sender as CheckBox).Checked;
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()//vivek
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                for (int i = 0; i < grdStockReceiptConfiramtionDetails.Items.Count; i++)
                {
                    (ViewState["StockReceiptConfirmationDetails"] as DataSet).Tables[0].Rows[i]["Select"] = (grdStockReceiptConfiramtionDetails.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                ViewState["StockReceiptConfirmationDetails"] = (ViewState["StockReceiptConfirmationDetails"] as DataSet);

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["StockReceiptConfirmationDetails"];

            if (txtText.Text.Trim() == "")
            {
                ajxmngr.Alert("Please Provide Transaction Number.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtText);
                return;
            }

            DataTable dt = SQL_MyDataSet_Detail_Information.Tables[0];
            dt.AsEnumerable().Where(row => row.Field<string>("TransactionNumber") == txtText.Text.Trim())
            .Select(b => b["Select"] = true)
            .ToList();
            ViewState["OrganizationMapping_Edit_Row"] = true;
            ViewState["StockReceiptConfirmationDetails"] = SQL_MyDataSet_Detail_Information;
            grdStockReceiptConfiramtionDetails.DataSource = SQL_MyDataSet_Detail_Information;
            grdStockReceiptConfiramtionDetails.DataBind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtText);
        }

        protected void grdStockReceiptConfiramtionDetails_ItemCreated(object sender, GridItemEventArgs e) // add by rupesh 19Oct2019
        {
            //Below code has been added by Rupesh on 19-10-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if (Convert.ToBoolean((ViewState["MM_TStockReceiptConfirmation_DASHBOARD"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            //End
        }
    }
}