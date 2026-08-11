using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;

namespace DentaSoft.General
{
    public partial class pg_general_ULanguageSetting : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_LanguageInfoDetail = 0;

        //*** Changes required if module is different
     
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdLanguageInfo_Language = "Language";
        const string pconst_grdLanguageInfo_Description = "Description";
        const string pconst_grdLanguageInfo_Remark = "Remark";
        const string pconst_grdLanguageInfo_ReferenceEntryNumber = "ReferenceEntryNumber";
        const string pconst_grdLanguageInfo_ContactPerson = "ContactPerson";
        const string pconst_grdLanguageInfo_Payee = "Payee";
        const string pconst_grdLanguageInfo_Remitter = "Remitter";
        const string pconst_grdLanguageInfo_InstrumentNumber = "InstrumentNumber";
        const string pconst_grdLanguageInfo_MICRNumber = "MICRNumber";
        const string pconst_grdLanguageInfo_BankName = "BankName";
        const string pconst_grdLanguageInfo_LanguageID = "LanguageID";

        const string pconst_grdLanguageInfo_Detail_Language = "Language";
        const string pconst_grdLanguageInfo_Detail_ModuleDetailID = "ModuleDetailID";
        const string pconst_grdLanguageInfo_Detail_SerialNo = "ModuleSerialNo";
        const string pconst_grdLanguageInfo_Detail_LanguageID = "LanguageID";
        const string pconst_grdLanguageInfo_Detail_Description = "Description";
        const string pconst_grdLanguageInfo_Detail_Remark = "Remark";
        const string pconst_grdLanguageInfo_Detail_SupplierItemNumber = "SupplierItemNumber";
        const string pconst_grdLanguageInfo_Detail_SupplierItemName = "SupplierItemName";
        const string pconst_grdLanguageInfo_Detail_SupplierGroup = "SupplierGroup";
        const string pconst_grdLanguageInfo_Detail_SupplierSubRange = "SupplierSubRange";

        #endregion

        #region Search_Detail_Information_Header_Language //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Header_Language(System.Web.SessionState.HttpSessionState Session)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Header_Language = new DataSet();
            
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Header_Language = BL_Common.MultiLanguage.Search(Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(Request["ModuleID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleID"]), Convert.ToInt32(Request["ModuleReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleReferenceID"]));
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] = SQL_MyDataSet_Header_Language.Copy();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Header_Language = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Header_Language//Grid New Code

        private void Set_Grid_Value_From_DataSet_Header_Language()
        {
            try
            {
                if (Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] == null)
                {
                    if (Search_Detail_Information_Header_Language(Session) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        grdLanguageInfo.DataSource = (Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] as DataSet);
                        grdLanguageInfo.VirtualItemCount = (Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] as DataSet).Tables[0].Rows.Count;
                        grdLanguageInfo.CurrentPageIndex = 0;
                        grdLanguageInfo.DataBind();
                    }
                }
                else
                {
                    grdLanguageInfo.DataSource = (Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] as DataSet);
                    grdLanguageInfo.VirtualItemCount = (Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] as DataSet).Tables[0].Rows.Count;
                    grdLanguageInfo.CurrentPageIndex = 0;
                    grdLanguageInfo.DataBind();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_Detail_Language //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Detail_Language()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Language = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Detail_Language = BL_Common.MultiLanguage.SearchDetail(
                    Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), 
                    //Convert.ToInt16(Request["SoftwareSubComponentFunction"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentFunction"]),
                    objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 
                    Convert.ToInt32(Request["ModuleID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleID"]), 
                    Convert.ToInt32(Request["ModuleReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleReferenceID"])
                    );
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] = SQL_MyDataSet_Detail_Language.Copy();
                UpdateSerialNo();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Language = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Detail_Language//Grid New Code

        private void Set_Grid_Value_From_DataSet_Detail_Language()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] == null)
                {
                    if (Search_Detail_Information_Detail_Language() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        grdLanguageInfo_Detail.DataSource = (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet).Tables[pconstDataSet_Table_LanguageInfoDetail];//.Select("ModuleDetailID_Old=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["ModuleSerialNo"]));
                        grdLanguageInfo_Detail.VirtualItemCount = (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet).Tables[pconstDataSet_Table_LanguageInfoDetail].Rows.Count;//.Select("ModuleDetailID_Old=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["ModuleSerialNo"])).Length;
                        grdLanguageInfo_Detail.CurrentPageIndex = 0;
                        grdLanguageInfo_Detail.DataBind();
                    }
                }
                else
                {
                    if (Check_Serial_Number_Wise_Data_Exists())
                    {
                        grdLanguageInfo_Detail.DataSource = (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet).Tables[pconstDataSet_Table_LanguageInfoDetail].Select("ModuleDetailID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["ModuleSerialNo"]));
                        grdLanguageInfo_Detail.VirtualItemCount = (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet).Tables[pconstDataSet_Table_LanguageInfoDetail].Select("ModuleDetailID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["ModuleSerialNo"])).Length;
                        grdLanguageInfo_Detail.CurrentPageIndex = 0;
                        grdLanguageInfo_Detail.DataBind();
                    }
                    else
                    {
                        grdLanguageInfo_Detail.DataSource = BL_Common.MultiLanguage.SearchDetail(
                            //Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]),
                            0, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 
                            Convert.ToInt32(Request["ModuleID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleID"]), 
                            Convert.ToInt32(Request["ModuleReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleReferenceID"])
                            );
                        grdLanguageInfo_Detail.VirtualItemCount = (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet).Tables[pconstDataSet_Table_LanguageInfoDetail].Rows.Count;//.Select("ModuleDetailID_Old=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["ModuleSerialNo"])).Length;
                        grdLanguageInfo_Detail.CurrentPageIndex = 0;
                        grdLanguageInfo_Detail.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        private void UpdateSerialNo()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet);
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLanguageInfo_Detail_SerialNo] = ViewState["ModuleSerialNo"];
                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdLanguageInfo_Detail_ModuleDetailID] = 0;
            }
            SQL_MyDataSet_Detail_Information.AcceptChanges();

            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] = SQL_MyDataSet_Detail_Information;
        }

        //private bool Check_For_Information_Exists()
        //{
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    SQL_MyDataSet_Detail_Information = (Session[Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] ] as DataSet);
        //    if (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_LanguageInfoDetail].Select("ModuleDetailID_Old=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["ModuleSerialNo"])).Length > 0)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        private bool Check_Serial_Number_Wise_Data_Exists()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet);
            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_LanguageInfoDetail].Select("ModuleDetailID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["ModuleSerialNo"]));
            if (dr.Length > 0)
            {
                if (dr[0][pconst_grdLanguageInfo_Detail_SerialNo].ToString() == ViewState["ModuleSerialNo"].ToString() && dr[0][pconst_grdLanguageInfo_Detail_ModuleDetailID].ToString() == ViewState["ModuleID"].ToString())
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            else
            {
                return false;
            }

        }

        #region Update_Into_Detail_DataSet_Header_Language //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Header_Language()
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] as DataSet);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (grdLanguageInfo.Items[i].IsInEditMode == true)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdLanguageInfo.CurrentPageIndex * grdLanguageInfo.PageSize) + i][pconst_grdLanguageInfo_Description] = (grdLanguageInfo.Items[i][pconst_grdLanguageInfo_Description].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdLanguageInfo.CurrentPageIndex * grdLanguageInfo.PageSize) + i][pconst_grdLanguageInfo_Remark] = (grdLanguageInfo.Items[i][pconst_grdLanguageInfo_Remark].Controls[0] as TextBox).Text;
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdLanguageInfo.CurrentPageIndex * grdLanguageInfo.PageSize) + i][pconst_grdLanguageInfo_ReferenceEntryNumber] = (grdLanguageInfo.Items[i][pconst_grdLanguageInfo_ReferenceEntryNumber].Controls[0] as TextBox).Text;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdLanguageInfo.CurrentPageIndex * grdLanguageInfo.PageSize) + i][pconst_grdLanguageInfo_Payee] = (grdLanguageInfo.Items[i][pconst_grdLanguageInfo_Payee].Controls[0] as TextBox).Text;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdLanguageInfo.CurrentPageIndex * grdLanguageInfo.PageSize) + i][pconst_grdLanguageInfo_Remitter] = (grdLanguageInfo.Items[i][pconst_grdLanguageInfo_Remitter].Controls[0] as TextBox).Text;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdLanguageInfo.CurrentPageIndex * grdLanguageInfo.PageSize) + i][pconst_grdLanguageInfo_InstrumentNumber] = (grdLanguageInfo.Items[i][pconst_grdLanguageInfo_InstrumentNumber].Controls[0] as TextBox).Text;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdLanguageInfo.CurrentPageIndex * grdLanguageInfo.PageSize) + i][pconst_grdLanguageInfo_MICRNumber] = (grdLanguageInfo.Items[i][pconst_grdLanguageInfo_MICRNumber].Controls[0] as TextBox).Text;
                        //SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdLanguageInfo.CurrentPageIndex * grdLanguageInfo.PageSize) + i][pconst_grdLanguageInfo_BankName] = (grdLanguageInfo.Items[i][pconst_grdLanguageInfo_BankName].Controls[0] as TextBox).Text;
                    }
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] = SQL_MyDataSet_Detail_Information;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch 
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Update_Into_Detail_DataSet_Detail_Language //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Detail_Language()
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet);

                if (Check_Serial_Number_Wise_Data_Exists())
                {
                    DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_LanguageInfoDetail].Select("ModuleDetailID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["ModuleSerialNo"]));

                    for (int i = 0; i < dr.Length; i++)
                    {
                        if (grdLanguageInfo_Detail.Items[i].IsInEditMode == true)
                        {
                            dr[(grdLanguageInfo_Detail.CurrentPageIndex * grdLanguageInfo_Detail.PageSize) + i][pconst_grdLanguageInfo_Detail_Description] = (grdLanguageInfo_Detail.Items[i][pconst_grdLanguageInfo_Detail_Description].Controls[0] as TextBox).Text;
                            dr[(grdLanguageInfo_Detail.CurrentPageIndex * grdLanguageInfo_Detail.PageSize) + i][pconst_grdLanguageInfo_Detail_Remark] = (grdLanguageInfo_Detail.Items[i][pconst_grdLanguageInfo_Detail_Remark].Controls[0] as TextBox).Text;
                            dr[(grdLanguageInfo_Detail.CurrentPageIndex * grdLanguageInfo_Detail.PageSize) + i][pconst_grdLanguageInfo_Detail_SupplierItemNumber] = (grdLanguageInfo_Detail.Items[i][pconst_grdLanguageInfo_Detail_SupplierItemNumber].Controls[0] as TextBox).Text;
                            dr[(grdLanguageInfo_Detail.CurrentPageIndex * grdLanguageInfo_Detail.PageSize) + i][pconst_grdLanguageInfo_Detail_SupplierItemName] = (grdLanguageInfo_Detail.Items[i][pconst_grdLanguageInfo_Detail_SupplierItemName].Controls[0] as TextBox).Text;
                            dr[(grdLanguageInfo_Detail.CurrentPageIndex * grdLanguageInfo_Detail.PageSize) + i][pconst_grdLanguageInfo_Detail_SupplierGroup] = (grdLanguageInfo_Detail.Items[i][pconst_grdLanguageInfo_Detail_SupplierGroup].Controls[0] as TextBox).Text;
                            dr[(grdLanguageInfo_Detail.CurrentPageIndex * grdLanguageInfo_Detail.PageSize) + i][pconst_grdLanguageInfo_Detail_SupplierSubRange] = (grdLanguageInfo_Detail.Items[i][pconst_grdLanguageInfo_Detail_SupplierSubRange].Controls[0] as TextBox).Text;
                            dr[(grdLanguageInfo_Detail.CurrentPageIndex * grdLanguageInfo_Detail.PageSize) + i][pconst_grdLanguageInfo_Detail_SerialNo] = ViewState["ModuleSerialNo"];
                            dr[(grdLanguageInfo_Detail.CurrentPageIndex * grdLanguageInfo_Detail.PageSize) + i][pconst_grdLanguageInfo_Detail_ModuleDetailID] = ViewState["ModuleID"];
                        }
                    }

                }
                else
                {
                    DataRow dr_NewRow;
                    // Insert new row..........
                    for (int j = 0; j < grdLanguageInfo_Detail.Items.Count; j++)
                    {
                        dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        dr_NewRow[pconst_grdLanguageInfo_Detail_LanguageID] = (grdLanguageInfo_Detail.Items[j][pconst_grdLanguageInfo_Detail_LanguageID].Controls[0] as TextBox).Text;
                        dr_NewRow[pconst_grdLanguageInfo_Detail_Language] = (grdLanguageInfo_Detail.Items[j][pconst_grdLanguageInfo_Detail_Language].Controls[0] as TextBox).Text;
                        dr_NewRow[pconst_grdLanguageInfo_Detail_Description] = (grdLanguageInfo_Detail.Items[j][pconst_grdLanguageInfo_Detail_Description].Controls[0] as TextBox).Text;
                        dr_NewRow[pconst_grdLanguageInfo_Detail_Remark] = (grdLanguageInfo_Detail.Items[j][pconst_grdLanguageInfo_Detail_Remark].Controls[0] as TextBox).Text;
                        dr_NewRow[pconst_grdLanguageInfo_Detail_SupplierItemNumber] = (grdLanguageInfo_Detail.Items[j][pconst_grdLanguageInfo_Detail_SupplierItemNumber].Controls[0] as TextBox).Text;
                        dr_NewRow[pconst_grdLanguageInfo_Detail_SupplierItemName] = (grdLanguageInfo_Detail.Items[j][pconst_grdLanguageInfo_Detail_SupplierItemName].Controls[0] as TextBox).Text;
                        dr_NewRow[pconst_grdLanguageInfo_Detail_SupplierGroup] = (grdLanguageInfo_Detail.Items[j][pconst_grdLanguageInfo_Detail_SupplierGroup].Controls[0] as TextBox).Text;
                        dr_NewRow[pconst_grdLanguageInfo_Detail_SupplierSubRange] = (grdLanguageInfo_Detail.Items[j][pconst_grdLanguageInfo_Detail_SupplierSubRange].Controls[0] as TextBox).Text;
                        dr_NewRow[pconst_grdLanguageInfo_Detail_SerialNo] = ViewState["ModuleSerialNo"];
                        dr_NewRow[pconst_grdLanguageInfo_Detail_ModuleDetailID] = ViewState["ModuleID"];
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr_NewRow);
                    }
                }

                SQL_MyDataSet_Detail_Information.AcceptChanges();

                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] = SQL_MyDataSet_Detail_Information;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["Set_Row_Editable"] = true;
                if (Convert.ToBoolean(Request["IsHeader"]) == true)
                {
                    grdLanguageInfo.Visible = true;
                    BL_Common.MultiLanguage.Set_Grid_Column_Required_Properties(
                        grdLanguageInfo, 
                        Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), 
                        true 
                        );
                    Set_Grid_Value_From_DataSet_Header_Language();
                }
                else
                {
                    grdLanguageInfo_Detail.Visible = true;
                    BL_Common.MultiLanguage.Set_Grid_Column_Required_Properties(
                        grdLanguageInfo_Detail, 
                        Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), 
                        false
                        //Convert.ToByte(Request["SoftwareSubComponentFunction"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentFunction"])
                        );

                    ViewState["ModuleID"] = Request["ModuleID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleID"];
                    ViewState["ModuleSerialNo"] = Request["ModuleSerialNo"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleSerialNo"];
                    Set_Grid_Value_From_DataSet_Detail_Language();
                }
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdLanguageInfo_PreRender(object source, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((bool)ViewState["Set_Row_Editable"] == true)
            {
                for (int i = 0; i < grdLanguageInfo.Items.Count; i++)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        grdLanguageInfo.Items[i].Edit = true;
                    }
                    else if (Convert.ToByte(grdLanguageInfo.Items[i][pconst_grdLanguageInfo_LanguageID].Text) == objLogin_Information.OrganizationLanguageID)
                    {
                        grdLanguageInfo.Items[i].Edit = true;
                    }
                }
                grdLanguageInfo.DataBind();
                ViewState["Set_Row_Editable"] = false;
            }
        }

        //Grid New Code
        protected void grdLanguageInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLanguageInfo.DataSource = (Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] as DataSet);
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdLanguageInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdLanguageInfo, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
        }

        protected void grdLanguageInfo_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet_Header_Language();
            ViewState["Set_Row_Editable"] = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToBoolean(Request["IsHeader"]) == true)
            {
                Update_Into_Detail_DataSet_Header_Language();
                //BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, 
                //    ajxmngr,
                //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Request["SoftwareSubComponentID"]] as DataSet, 
                //    (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], 
                //    Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), 
                //    Convert.ToInt32(Request["ModuleID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleID"]), 
                //    Convert.ToInt32(Request["ModuleReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleReferenceID"])
                //    //Convert.ToByte(Request["SoftwareSubComponentFunction"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentFunction"])
                //    );
            }
            else
            {
                Update_Into_Detail_DataSet_Detail_Language();
                BL_Common.MultiLanguage.Other_Language_Saving_ValidationDetail(Session, 
                    ajxmngr,
                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet, 
                    (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], 
                    Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), 
                    Convert.ToInt32(Request["ModuleID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleID"]), 
                    Convert.ToInt32(Request["ModuleReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleReferenceID"])
                    //Convert.ToByte(Request["SoftwareSubComponentFunction"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentFunction"])
                    );
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdLanguageInfo_Detail_PreRender(object source, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((bool)ViewState["Set_Row_Editable"] == true)
            {
                for (int i = 0; i < grdLanguageInfo_Detail.Items.Count; i++)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        grdLanguageInfo_Detail.Items[i].Edit = true;
                    }
                    else if (Convert.ToByte(grdLanguageInfo_Detail.Items[i][pconst_grdLanguageInfo_Detail_LanguageID].Text) == objLogin_Information.OrganizationLanguageID)
                    {
                        grdLanguageInfo_Detail.Items[i].Edit = true;
                    }
                }
                grdLanguageInfo_Detail.DataBind();
                ViewState["Set_Row_Editable"] = false;
            }
        }

        //Grid New Code
        protected void grdLanguageInfo_Detail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLanguageInfo_Detail.DataSource = (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(Request["SoftwareSubComponentID"]) + Convert.ToByte(Request["SoftwareSubComponentFunction"])] as DataSet).Tables[pconstDataSet_Table_LanguageInfoDetail].Select("ModuleDetailID=" + Convert.ToInt32(ViewState["ModuleID"]) + " and ModuleSerialNo = " + Convert.ToInt32(ViewState["ModuleSerialNo"]));
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdLanguageInfo_Detail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdLanguageInfo_Detail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
        }

        protected void grdLanguageInfo_Detail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet_Detail_Language();
            UpdateSerialNo();
            ViewState["Set_Row_Editable"] = true;
        }
    }
}
