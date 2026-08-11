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
using Telerik.Web.UI.Grid;
using System.Collections;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MAssignPurchasingOrganizationToCompany : System.Web.UI.Page
    {
        //*** Replace MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_MAssignPurchasingOrganizationToCompany = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdCompanyMapping_Edit = "Edit";
        const string pconst_grdCompanyMapping_Delete = "Delete";
        const string pconst_grdCompanyMapping_PurchasingOrganizationCompanyID = "PurchasingOrganizationCompanyID";
        const string pconst_grdCompanyMapping_CompanyID = "CompanyID";
        const string pconst_grdCompanyMapping_CompanyCode = "CompanyCode@";
        const string pconst_grdCompanyMapping_Company = "Company";
        const string pconst_grdCompanyMapping_CompanyOrg = "Company1";
        const string pconst_grdCompanyMapping_PurchasingOrganizationID = "PurchasingOrganizationID#";
        const string pconst_grdCompanyMapping_PurchasingOrganizationCode = "PurchasingOrganizationCode@";
        const string pconst_grdCompanyMapping_PurchasingOrganization = "PurchasingOrganization$";
        const string pconst_grdCompanyMapping_PurchasingOrganizationTypeID = "PurchaseOrganizationTypeID";
        const string pconst_grdCompanyMapping_PurchasingOrganizationType = "PurchasingOrganizationType";
        const string pconst_grdCompanyMapping_CreatedDate = "CreationDate";

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const int pconst_grdCompanyMapping_ColIndex_Edit = 0;
        const int pconst_grdCompanyMapping_ColIndex_Delete = 1;
        const int pconst_grdCompanyMapping_ColIndex_PurchasingOrganizationCompanyID = 2;
        const int pconst_grdCompanyMapping_ColIndex_CompanyID = 3;
        const int pconst_grdCompanyMapping_ColIndex_CompanyCode = 4;
        const int pconst_grdCompanyMapping_ColIndex_Company = 5;
        const int pconst_grdCompanyMapping_ColIndex_CompanyOrg = 6;
        const int pconst_grdCompanyMapping_ColIndex_PurchasingOrganizationID = 7;
        const int pconst_grdCompanyMapping_ColIndex_PurchasingOrganizationCode = 8;
        const int pconst_grdCompanyMapping_ColIndex_PurchasingOrganization = 9;
        const int pconst_grdCompanyMapping_ColIndex_PurchaseOrganizationTypeID = 10;
        const int pconst_grdCompanyMapping_ColIndex_PurchasingOrganizationType = 11;
        const int pconst_grdCompanyMapping_ColIndex_CreatedDate = 12;

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCompanyMapping, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Check_For_Grid_Company_Mapping((ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] as DataSet).Tables[0], pconst_grdCompanyMapping_ColIndex_PurchasingOrganizationID, pconst_grdCompanyMapping_ColIndex_Delete, pconst_grdCompanyMapping_ColIndex_PurchaseOrganizationTypeID) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet Sql_MYDatatable = new DataSet();
                Sql_MYDatatable = (ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] as DataSet);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                for (int i = 0; i < Sql_MYDatatable.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToString(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdCompanyMapping_CreatedDate]) != "")
                    {
                        if (Convert.ToBoolean(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdCompanyMapping_Delete]) == true)
                        {
                            ajxmngr.Alert((ViewState["MM_MAssignPurchasingOrganizationToCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToString(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdCompanyMapping_CreatedDate]) == "")
                    {
                        if (Convert.ToInt32(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdCompanyMapping_PurchasingOrganizationTypeID]) != 0)
                        {
                            if (objWS_MaterialManagement.Check_MM_MPurchasingorganization_deactivate(Convert.ToInt32(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdCompanyMapping_PurchasingOrganizationID.Remove(pconst_grdCompanyMapping_PurchasingOrganizationID.Length - 1)])) == true)
                            {
                                ajxmngr.Alert((ViewState["MM_MAssignPurchasingOrganizationToCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyMapping, i, pconst_grdCompanyMapping_PurchasingOrganizationCode, true);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyMapping, i, pconst_grdCompanyMapping_PurchasingOrganization, true);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_MaterialManagement = null;
                objLogin_Information = null;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet()
        {
            if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                grdCompanyMapping.DataSource = (DataSet)ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"];
                grdCompanyMapping.VirtualItemCount = (ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] as DataSet).Tables[0].Rows.Count;
                grdCompanyMapping.DataBind();
            }

        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MAssignPurchasingOrganizationToCompany_Search_Detail_Information();
                ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] = SQL_MyDataSet_Detail_Information;
                ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Update_Single_Row_In_Dataset

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"];

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;
                    DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        DataSet_Row[pconst_grdCompanyMapping_Edit] = true;
                        ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] = SQL_MyDataSet_Detail_Information;
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCompanyMapping_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCompanyMapping_Delete]);
                    ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompanyMapping);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompanyMapping);
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                txtMapped.BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_BackColor_Of_MappedRow);
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MAssignPurchasingOrganizationToCompany);
                    ViewState["MM_MAssignPurchasingOrganizationToCompany_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //Grid New Code

                    {
                        // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmAssignPurchasingOrganizationToCompany);
                    }

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MAssignPurchasingOrganizationToCompany, HyperLinkScreen_Help);
                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdCompanyMapping.Columns[pconst_grdCompanyMapping_ColIndex_CompanyOrg].Visible = true;
                    }
                    else
                    {
                        grdCompanyMapping.Columns[pconst_grdCompanyMapping_ColIndex_CompanyOrg].Visible = false;
                    }
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCompanyMapping, null);

                    ViewState["ScreenInEditMode"] = false;
                    Set_Grid_Value_From_DataSet();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varError_Number = 0;

                    try
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_MaterialManagement.MM_MAssignPurchasingOrganizationToCompany_Save_Detail_Information((DataSet)ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"]);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            //Grid New Code
                            Set_Grid_Value_From_DataSet();
                            //Grid New Code
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompanyMapping);
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }

                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
                }
            }
        }

        #region GRDCompanyMApping

        protected void grdCompanyMapping_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCompanyMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCompanyMapping, (ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] as DataSet).Tables[pconstDataSet_Table_MM_MAssignPurchasingOrganizationToCompany], pconst_grdCompanyMapping_Edit, pconst_grdCompanyMapping_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdCompanyMapping, pconst_grdCompanyMapping_CreatedDate);

            for (int i = 0; i < grdCompanyMapping.Items.Count; i++)
            {
                if (ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] != null)
                {
                    if ((ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] as DataSet).Tables[0].Rows[i][pconst_grdCompanyMapping_CreatedDate].ToString() != "")
                    {
                        grdCompanyMapping.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_BackColor_Of_MappedRow);
                    }
                }
            }
        }

        protected void grdCompanyMapping_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCompanyMapping.DataSource = (DataSet)ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"];
            }
        }

        protected void grdCompanyMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["MM_MAssignPurchasingOrganizationToCompany_Row"] = e;
                //Multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPurchasingOrganization_TextChanged);
                    if (((e.Item as GridEditableItem)[pconst_grdCompanyMapping_CreatedDate].Controls[0] as TextBox).Text == "")
                    {
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyMapping_PurchasingOrganizationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCompanyMapping.ID);
                    }
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox).TextChanged += new EventHandler(txtPurchasingOrganization_TextChanged);
                    if (((e.Item as GridEditableItem)[pconst_grdCompanyMapping_CreatedDate].Controls[0] as TextBox).Text == "")
                    {
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.Two, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCompanyMapping_PurchasingOrganization.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCompanyMapping.ID);
                    }

                }


            }
        }

        protected void grdCompanyMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCompanyMapping, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCompanyMapping, e);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationType].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationType].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox));
                }


                ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_CreatedDate].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_CreatedDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdCompanyMapping, pconst_grdCompanyMapping_CreatedDate);

                if (((e.Item as GridEditableItem)[pconst_grdCompanyMapping_CreatedDate].Controls[0] as TextBox).Text != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox).ReadOnly = true;
                        ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox).Attributes.Remove("Onkeydown");
                    }
                    else
                    {
                        ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox).ReadOnly = true;
                        ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        ((e.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox).Attributes.Remove("Onkeydown");
                    }
                }
            }
        }

        protected void grdCompanyMapping_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if ((e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName))
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] = null;
                ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping"] = (ViewState["MM_MAssignPurchasingOrganizationToCompany_CompanyOrganizationUnit_Mapping_Original"] as DataSet).Copy();
            }
            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    e.Canceled = true;
                }
            }
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_MAssignPurchasingOrganizationToCompany_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtPurchasingOrganization_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtPurchasingOrganization_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdCompanyMapping_PurchasingOrganizationID)
                {
                    ajxmngr.Alert((ViewState["MM_MAssignPurchasingOrganizationToCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyMapping, varItemIndex, pconst_grdCompanyMapping_PurchasingOrganizationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyMapping, varItemIndex, pconst_grdCompanyMapping_PurchasingOrganization, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        protected void txtPurchasingOrganization_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCompanyMapping_PurchasingOrganizationCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Orgnization_Unit_Level, BL_Common.Common.Enum_SituationID.Two);
            (varGridEditableItem[pconst_grdCompanyMapping_PurchasingOrganizationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdCompanyMapping_PurchasingOrganizationTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["PurchaseOrganizationTypeID"].ToString();
            (varGridEditableItem[pconst_grdCompanyMapping_PurchasingOrganizationType].Controls[0] as TextBox).Text = My_DataRow["PurchaseOrganizationType"].ToString();
            hdfSearchComponent.Value = "";

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox));
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected bool Check_For_Grid_Company_Mapping(DataTable Grid_DataTable, int varPurchasing_Org_Index, int varDelete_Column_ColumnIndex, int varPurchasingOrgType)
        {
            DataTable Grid_DataTable_Copy = new DataTable();
            Grid_DataTable_Copy = Grid_DataTable.Copy();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varTotalColumnCount = Grid_DataTable.Columns.Count;
            for (int varLoop1 = 0; varLoop1 < Grid_DataTable.Rows.Count; varLoop1++)
            {
                for (int varLoop2 = varLoop1 + 1; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
                {
                    if (Convert.ToInt32(Grid_DataTable_Copy.Rows[varLoop2][varPurchasing_Org_Index].ToString()) == Convert.ToInt32(Grid_DataTable_Copy.Rows[varLoop1][varPurchasing_Org_Index].ToString()) && Convert.ToInt32(Grid_DataTable_Copy.Rows[varLoop2][varPurchasingOrgType].ToString()) == Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Company_Level))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyMapping, varLoop2, pconst_grdCompanyMapping_PurchasingOrganizationCode, true);
                        }
                        else
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCompanyMapping, varLoop2, pconst_grdCompanyMapping_PurchasingOrganization, true);
                        }
                        ajxmngr.Alert((ViewState["MM_MAssignPurchasingOrganizationToCompany_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                        return false;
                    }
                }
            }
            return true;
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MAssignPurchasingOrganizationToCompany);
                        hdfSearchComponent.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdCompanyMapping.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["MM_MAssignPurchasingOrganizationToCompany_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdCompanyMapping_PurchasingOrganizationCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationTypeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationType].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganizationCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdCompanyMapping_PurchasingOrganization].Controls[0] as TextBox);
                                                        }

                                                        Session["MM_MAssignPurchasingOrganizationToCompany_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["MM_MAssignPurchasingOrganizationToCompany_Row"] = null;
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    }
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

    }
}
