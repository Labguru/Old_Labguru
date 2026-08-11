using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
namespace DentaSoft.Admin
{
    public partial class pg_Admin_MRoleSpecialPrivilege : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_RolePrivilege = 0;
        const string pconstDataSet_Table1 = "Table1";

        //Grid New Code
        const string pconst_grdRightsInformation_Interfacename = "Interfacename";
        //const string pconst_grdRightsInformation_ShortClose = "SHORT-CLOSE";
        const string pconst_grdRightsInformation_Amendment = "Amendment";
        const string pconst_grdRightsInformation_Version = "Version";
        const string pconst_grdRightsInformation_Activate = "Activate";
        const string pconst_grdRightsInformation_Deactivate = "Deactivate";
        const string pconst_grdRightsInformation_Granted = "Granted";
        const string pconst_grdRightsInformation_ExportToExcel_SP = "EXPORT TO EXCEL SP";
        //   const string pconst_grdRightsInformation_Reverse = "Reverse";\
        const string pconst_grdRightsInformation_Hold = "Hold";
        const string pconst_grdRightsInformation_Release = "Release";
        const string pconst_grdRightsInformation_Freeze = "Freeze";
        const string pconst_grdRightsInformation_Close = "Close";
        const string pconst_grdRightsInformation_Process = "Process";
        const string pconst_grdRightsInformation_ProcessReverse = "PROCESS REVERSE";
        const string pconst_grdRightsInformation_CustomizeFinancialYear = "CUSTOMIZE FINANCIAL YEAR";

        const string pconst_grdRightsInformation_Fax = "Fax";
        const string pconst_grdRightsInformation_Discount = "Discount";
        const string pconst_grdRightsInformation_DiscountPercentage = "DISCOUNT %";

        const string pconst_grdRightsInformation_PaymentLimit = "PAYMENT LIMIT";
        const string pconst_grdRightsInformation_CompanyPenalty = "COMPANY PENALTY";
        const string pconst_grdRightsInformation_OUPenalty = "ORGANIZATION UNIT PENALTY";
        const string pconst_grdRightsInformation_Reject = "REJECT";

        //const int pconst_grdRightsInformation_colIndex_Interfacename = 0;
        //const int pconst_grdRightsInformation_colIndex_ShortClose = 1;
        //const int pconst_grdRightsInformation_colIndex_Amendment = 2;
        //const int pconst_grdRightsInformation_colIndex_Version = 3;
        //const int pconst_grdRightsInformation_colIndex_Activate = 4;
        //const int pconst_grdRightsInformation_colIndex_Deactivate = 5;
        //const int pconst_grdRightsInformation_colIndex_Granted = 6;
        //const int pconst_grdRightsInformation_colIndex_Hold = 7;
        //const int pconst_grdRightsInformation_colIndex_Release = 8;
        //const int pconst_grdRightsInformation_colIndex_Freeze = 9;
        //const int pconst_grdRightsInformation_colIndex_Close = 10;
        //const int pconst_grdRightsInformation_colIndex_Process = 11;
        //const int pconst_grdRightsInformation_colIndex_ProcessReverse = 12;
        //const int pconst_grdRightsInformation_colIndex_CustomizeFinancialYear = 13;
        //const int pconst_grdRightsInformation_colIndex_FAX = 14;
        //const int pconst_grdRightsInformation_colIndex_Discount = 15;
        //const int pconst_grdRightsInformation_colIndex_DiscountPercentage = 16;




        //New Added Code

        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;

        #endregion

        //#region Set_Grid_Value_From_DataSet//Grid New Code

        //    private void Set_Grid_Value_From_DataSet(int varRoleID, short varSoftwareSubComponentID, bool varFromClearScreen)
        //    {
        //        try
        //        {
        //            if (Search_Detail_Information(varRoleID, varSoftwareSubComponentID,  varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //            {
        //                grdRightsInformation.DataSource = (Session["Admin_RoleSpecialPrivilege_Mapping"] as DataSet);
        //                grdRightsInformation.VirtualItemCount = (Session["Admin_RoleSpecialPrivilege_Mapping"] as DataSet).Tables[0].Rows.Count;

        //                grdRightsInformation.CurrentPageIndex = 0;
        //                grdRightsInformation.DataBind();
        //                grdRightsInformation.Attributes.Add("onClick", "");
        //                ViewState["Edit_GridRow"] = true;
        //            }
        //        }
        //        catch
        //        {
        //        }
        //    }

        //#endregion

        //#region Search_Detail_Information //Grid New Code

        //    private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varRoleID, short varSoftwareSubComponentID, bool varFromClearScreen)
        //    {
        //        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
        //        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //        try
        //        {
        //            if (varFromClearScreen == true)
        //            {
        //                (Session["Admin_RoleSpecialPrivilege_Mapping"] as DataSet).Tables[0].Rows.Clear();
        //            }
        //            else
        //            {
        //                objWS_Admin = new WS_DentaSoft.WS_Admin();

        //                SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_RoleSpecialPrivilege_Search_Detail_Information(varRoleID, varSoftwareSubComponentID);
        //                Session["Admin_RoleSpecialPrivilege_Mapping"] = SQL_MyDataSet_Detail_Information;
        //            }
        //            returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //        }
        //        catch
        //        {
        //            returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }
        //        finally
        //        {
        //            SQL_MyDataSet_Detail_Information = null;
        //        }
        //        return returnVal;
        //    }

        //#endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_RoleSpecialPrivilege_Mapping"];

                for (int i = 0; i < grdRightsInformation.Items.Count; i++)
                {
                    // SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Viewscreen] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Viewscreen].Controls[0] as CheckBox).Checked;
                    //SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_ShortClose] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_ShortClose].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Amendment] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Amendment].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Version] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Version].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Activate] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Activate].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Deactivate] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Deactivate].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Granted] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Granted].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_ExportToExcel_SP] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_ExportToExcel_SP].Controls[0] as CheckBox).Checked;

                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Hold] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Hold].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Release] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Release].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Freeze] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Freeze].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Close] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Close].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Process] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Process].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_ProcessReverse] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_ProcessReverse].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_CustomizeFinancialYear] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_CustomizeFinancialYear].Controls[0] as CheckBox).Checked;

                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Fax] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Fax].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Discount] = ((grdRightsInformation.Items[i][pconst_grdRightsInformation_Discount].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdRightsInformation.Items[i][pconst_grdRightsInformation_Discount].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_DiscountPercentage] = ((grdRightsInformation.Items[i][pconst_grdRightsInformation_DiscountPercentage].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdRightsInformation.Items[i][pconst_grdRightsInformation_DiscountPercentage].Controls[0] as RadNumericTextBox).Text);

                    // new privileges 
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_CompanyPenalty] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_CompanyPenalty].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_OUPenalty] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_OUPenalty].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_Reject] = (grdRightsInformation.Items[i][pconst_grdRightsInformation_Reject].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"].ToString()].Rows[i][pconst_grdRightsInformation_PaymentLimit] = ((grdRightsInformation.Items[i][pconst_grdRightsInformation_PaymentLimit].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (grdRightsInformation.Items[i][pconst_grdRightsInformation_PaymentLimit].Controls[0] as TextBox).Text));
                    //>>>>>>>     

                }
                Session["Admin_RoleSpecialPrivilege_Mapping"] = SQL_MyDataSet_Detail_Information;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    ViewState["Edit_GridRow"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    objWS_Admin = new WS_DentaSoft.WS_Admin();


                    if (Session["Admin_RoleSpecialPrivilege_Mapping"] == null)
                    {
                        SQL_MyDataSet_Detail_Information = SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_RoleSpecialPrivilege_Search_Detail_Information(Convert.ToInt32(Request.QueryString["RoleID"]), Convert.ToInt16(Request.QueryString["SSCID"]));
                        SQL_MyDataSet_Detail_Information.Tables[0].TableName = Request["SSCID"];
                        SQL_MyDataSet_Detail_Information.Tables[1].TableName = pconstDataSet_Table1;
                        Session["Admin_RoleSpecialPrivilege_Mapping"] = SQL_MyDataSet_Detail_Information;
                    }
                    else
                    {
                        if ((Session["Admin_RoleSpecialPrivilege_Mapping"] as DataSet).Tables.Contains(Request["SSCID"]) == false)
                        {
                            SQL_MyDataSet_Detail_Information = SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_RoleSpecialPrivilege_Search_Detail_Information(Convert.ToInt32(Request.QueryString["RoleID"]), Convert.ToInt16(Request.QueryString["SSCID"]));
                            SQL_MyDataSet_Detail_Information.Tables[0].TableName = Request["SSCID"];
                            (Session["Admin_RoleSpecialPrivilege_Mapping"] as DataSet).Tables.Add(SQL_MyDataSet_Detail_Information.Tables[Request["SSCID"]].Copy());
                        }

                    }
                    grdRightsInformation.DataSource = (Session["Admin_RoleSpecialPrivilege_Mapping"] as DataSet).Tables[Request["SSCID"].ToString()];
                    grdRightsInformation.DataBind();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "CloseForm();", true);
            }
        }
        protected void btnClose_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "CloseForm();", true);
        }

        //New Added Code
        protected void grdRightsInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_GridRow"] == true)
            {
                for (int i = 0; i < grdRightsInformation.Items.Count; i++)
                {
                    grdRightsInformation.Items[i].Edit = true;
                }

                grdRightsInformation.Rebind();
                Set_Privilege_Columns();
                ViewState["Edit_GridRow"] = false;
            }
        }

        protected void grdRightsInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdRightsInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                (item[pconst_grdRightsInformation_DiscountPercentage].Controls[0] as RadNumericTextBox).MaxValue = 100;
                (item[pconst_grdRightsInformation_DiscountPercentage].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdRightsInformation_Discount].Controls[0] as RadNumericTextBox).MinValue = -1;
                (item[pconst_grdRightsInformation_Discount].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
                (item[pconst_grdRightsInformation_Discount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdRightsInformation_Discount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
                (item[pconst_grdRightsInformation_DiscountPercentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdRightsInformation_DiscountPercentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;
            }

        }

        private void Set_Privilege_Columns()
        {
            try
            {
                for (int i = 0; i < grdRightsInformation.Items.Count; i++)
                {
                    foreach (GridColumn dtColumns in grdRightsInformation.Columns)
                    {
                        if (grdRightsInformation.Items[i][dtColumns.UniqueName].Controls[0] is TextBox)
                        {
                            string str = dtColumns.UniqueName.Substring(dtColumns.UniqueName.IndexOf("_") + 1, ((dtColumns.UniqueName.Length) - (dtColumns.UniqueName.IndexOf("_") + 1)));

                            if (str == "Granted" || str == "EXPORT TO EXCEL SP")
                            {
                                if ((grdRightsInformation.Items[i][dtColumns.UniqueName].Controls[0] as TextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    grdRightsInformation.Columns[grdRightsInformation.Columns.FindByUniqueName(str).OrderIndex - 2].Visible = false;
                                }
                                else
                                {
                                    grdRightsInformation.Columns[grdRightsInformation.Columns.FindByUniqueName(str).OrderIndex - 2].Visible = true;
                                }
                            }
                            //if (str == pconst_grdRightsInformation_Discount || str == pconst_grdRightsInformation_DiscountPercentage)
                            //{
                            //    (grdRightsInformation.Items[i][str].Controls[0] as RadNumericTextBox).Visible = false;

                            //}
                            //else if ((grdRightsInformation.Items[i][str].Controls[0] is CheckBox) == true)
                            //{
                            //    (grdRightsInformation.Items[i][str].Controls[0] as CheckBox).Visible = false;
                            //}

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
