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
    public partial class pg_general_ULanguageSettingForAddCont : System.Web.UI.Page
    {
        #region Varibles_Declaration

            //Grid New Code
            //*** Changes required grid column uniquename constants
            const string pconst_grdLanguageInfo_Language = "Language";
            const string pconst_grdLanguageInfo_AttributeCode = "AttributeCode";
            const string pconst_grdLanguageInfo_Attribute = "Attribute";
            const string pconst_grdLanguageInfo_CharValue = "CharValue";
            const string pconst_grdLanguageInfo_LanguageID = "LanguageID";
            
            //*** Changes required grid column index constants
            const int pconst_grdLanguageInfo_ColIndex_Language = 0;
            const int pconst_grdLanguageInfo_ColIndex_AttributeCode = 1;
            const int pconst_grdLanguageInfo_ColIndex_Attribute = 2;
            const int pconst_grdLanguageInfo_ColIndex_CharValue = 3;
            const int pconst_grdLanguageInfo_ColIndex_LanguageID = 4;
            
        #endregion

        #region Search_Detail_Information //Grid New Code

            private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
                (
                    short varSoftwareSubcomponentID,
                    int varModuleID,
                    int varModuleReferenceID
                )
            {
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.MultiLanguage.Search_Other_Language_Information_AddressContact(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, varSoftwareSubcomponentID, varModuleID, varModuleReferenceID);
                    Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Request["SoftwareSubComponentID"]] = SQL_MyDataSet_Detail_Information.Copy();

                    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                catch
                {
                    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                finally
                {
                    SQL_MyDataSet_Detail_Information = null;
                }
                return returnVal;
            }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

            private void Set_Grid_Value_From_DataSet(short SoftwareSubComponentID, int ModuleID, int varModuleReferenceID)
            {
                try
                {
                    if (Search_Detail_Information(SoftwareSubComponentID, ModuleID, varModuleReferenceID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        grdLanguageInfo.DataSource = (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Request["SoftwareSubComponentID"]] as DataSet).Tables[0].Select("InfoTypeID=" + Convert.ToByte(Request["InfotypeID"]) + "and ClassAttributeID= " + Convert.ToInt32(Request["AttributeID"]));
                        grdLanguageInfo.VirtualItemCount = (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Request["SoftwareSubComponentID"]] as DataSet).Tables[0].Select("InfoTypeID=" + Convert.ToByte(Request["InfotypeID"]) + "and ClassAttributeID= " + Convert.ToInt32(Request["AttributeID"])).Length;
                        grdLanguageInfo.CurrentPageIndex = 0;
                        grdLanguageInfo.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

            private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
            {
                try
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Request["SoftwareSubComponentID"]] as DataSet);

                    DataRow[] SQL_MyDataRow;
                    SQL_MyDataRow = SQL_MyDataSet_Detail_Information.Tables[0].Select("InfoTypeID=" + Convert.ToByte(Request["InfotypeID"]) + "and ClassAttributeID= " + Convert.ToInt32(Request["AttributeID"]) + "and SoftwaresubcomponentID= " + Convert.ToInt16(Request["SoftwareSubComponentID"]));

                    for (int i = 0; i < SQL_MyDataRow.Length; i++)
                    {
                        if (grdLanguageInfo.Items[i].IsInEditMode == true)
                        {
                            SQL_MyDataRow[i][pconst_grdLanguageInfo_CharValue] = (grdLanguageInfo.Items[i][pconst_grdLanguageInfo_CharValue].Controls[0] as TextBox).Text;
                        }
                    }
                    SQL_MyDataSet_Detail_Information.AcceptChanges();
                    Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Request["SoftwareSubComponentID"]] = SQL_MyDataSet_Detail_Information;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    ViewState["SetReadOnlyColumn"] = true;

                    if (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Request["SoftwareSubComponentID"]] != null)
                    {
                        grdLanguageInfo.DataSource = (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Request["SoftwareSubComponentID"]] as DataSet).Tables[0].Select("InfoTypeID=" + Convert.ToByte(Request["InfotypeID"]) + "and ClassAttributeID= " + Convert.ToInt32(Request["AttributeID"]));
                        grdLanguageInfo.VirtualItemCount = (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Request["SoftwareSubComponentID"]] as DataSet).Tables[0].Rows.Count;
                        grdLanguageInfo.CurrentPageIndex = 0;
                        grdLanguageInfo.Rebind();
                    }
                    else
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt16(Request["SoftwareSubComponentID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["SoftwareSubComponentID"]), Convert.ToInt32(Request["ModuleID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleID"]), Convert.ToInt32(Request["ModuleReferenceID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Request["ModuleReferenceID"]));
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdLanguageInfo_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn"] == true)
            {
                for (int i = 0; i < grdLanguageInfo.Items.Count; i++)
                {
                    grdLanguageInfo.Items[i].Edit = true;
                }                
                grdLanguageInfo.Rebind();
                ViewState["SetReadOnlyColumn"] = false;
            }
        }

        //Grid New Code
        protected void grdLanguageInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLanguageInfo.DataSource = (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Request["SoftwareSubComponentID"]] as DataSet).Tables[0].Select("InfoTypeID=" + Convert.ToByte(Request["InfotypeID"]) + "and ClassAttributeID= " + Convert.ToInt32(Request["AttributeID"]) + "and SoftwaresubcomponentID= " + Convert.ToInt32(Request["SoftwareSubComponentID"]));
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
            ViewState["SetReadOnlyColumn"] = true;
            Update_Into_Detail_DataSet();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            Update_Into_Detail_DataSet();
        }
    }
}
