using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Data.SqlClient;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_MCustomer_SalesOrganization_Mapping : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MSalesOrganization = 0;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_Select = "Select";
        const string pconst_grd_OrganizationUnit = "OrganizationUnit";
        const string pconst_grd_OrganizationUnitID = "OrganizationUnitID";

        const int pconst_grd_grdSalesOrganizationMapping_ColIndex_OrganizationUnit1 = 3;
        const int pconst_grd_grdSalesOrganizationMapping_ColIndex_Company1 = 7;


        //New Added Code

        //*** Changes required if module is different
        
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;



        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //Sql_MyDataSet = (DataSet)ViewState["MCustomer_SalesOrganization_Mapping_DataSet"];
                //pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                //Grid New Code

                Search_Detail_Information(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), objLogin_Information.LoginLanguageID);
                grdSalesOrganizationMapping.VirtualItemCount = (ViewState["MCustomer_SalesOrganization_Mapping"] as DataSet).Tables[0].Rows.Count;

                grdSalesOrganizationMapping.DataSource = (DataSet)ViewState["MCustomer_SalesOrganization_Mapping"];
                grdSalesOrganizationMapping.DataBind();
                //Grid New Code


            }
            catch (Exception ex)
            {


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();


                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
                objLogin_Information = null;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["MCustomer_SalesOrganization_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvDescription.ErrorMessage = (ViewState["MCustomer_SalesOrganization_Mapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

                //$$$ If code generation setting is automatic.
                //if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                //{
                //    rqfvCode.Enabled = false;
                //}
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion


        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session[BL_Common.Common.Const_Search_Component_Session]= null;
                ViewState["MCustomer_SalesOrganization_Mapping"] = null;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    txtCode.Text = Request.QueryString["Code"].ToString();
                    txtDescription.Text = Request.QueryString["Description"].ToString();

                    imgbtnCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) + ",'" + txtCode.ID.ToString() + "')");

                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesOrganization_Mapping, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["MCustomer_SalesOrganization_Mapping_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesOrganization_Mapping, hlnkHelp);
                    //if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    //{
                    //    ViewState["AutomaticNumberingSystem"] = true;
                    //    txtCode.ReadOnly = true;
                    //    txtDescription.Focus();
                    //}
                    //else
                    //{
                    //    ViewState["AutomaticNumberingSystem"] = false;
                    //    txtCode.Focus();
                    //}

                    ViewState["DataSet_RowCounter"] = -1;

                    Set_Validator_Error_Message();


                    //Grid New Code
                    if (Request.QueryString["SSCID"] != null && Request.QueryString["ID"] != null)
                    {
                        ViewState["SSCID"] = Request.QueryString["SSCID"];
                        ViewState["ID"] = Request.QueryString["ID"];

                        Search_Detail_Information(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), objLogin_Information.LoginLanguageID);
                    }
                    else
                    {
                        ViewState["SSCID"] = BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer;
                        ViewState["ID"] = 1;

                        Search_Detail_Information(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), objLogin_Information.LoginLanguageID);
                    }

                   
                    //Grid New Code


                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        grdSalesOrganizationMapping.Columns[pconst_grd_grdSalesOrganizationMapping_ColIndex_OrganizationUnit1].Visible = false;
                        grdSalesOrganizationMapping.Columns[pconst_grd_grdSalesOrganizationMapping_ColIndex_Company1].Visible = false;
                    }
                    else
                    {
                        grdSalesOrganizationMapping.Columns[pconst_grd_grdSalesOrganizationMapping_ColIndex_OrganizationUnit1].Visible = true;
                        grdSalesOrganizationMapping.Columns[pconst_grd_grdSalesOrganizationMapping_ColIndex_Company1].Visible = true;
                    }

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["MCustomer_SalesOrganization_Mapping"] != null))
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();


                    string varSalesOrganizationIDCode = "";
                    int varError_Number = 0;
                    try
                    {

                        varError_Number = objWS_SalesDistribution.SD_MCustomer_SalesOrganization_Mapping_Insert(Convert.ToInt32(ViewState["ID"]), 0, (DataSet)ViewState["MCustomer_SalesOrganization_Mapping"]);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Set_Control_Value_From_DataSet();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString() + " " + varSalesOrganizationIDCode;
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString();
                            }
                        }
                    }
                    catch
                    {

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                    }
                    finally
                    {
                        objWS_SalesDistribution = null;

                    }
                }
            }
            else
            {

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString();

            }
        }


        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(short varSoftwareSubComponentID, int varModuleID, byte varLoginLanguageID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_MCustomer_SalesOrganization_Mapping_Search(varSoftwareSubComponentID, varModuleID);
                ViewState["MCustomer_SalesOrganization_Mapping"] = SQL_MyDataSet_Detail_Information;

                grdSalesOrganizationMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                grdSalesOrganizationMapping.DataSource = SQL_MyDataSet_Detail_Information;
                grdSalesOrganizationMapping.DataBind();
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

        #region Update_Into_Detail_DataSet
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (IsValid)
            {

                try
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MCustomer_SalesOrganization_Mapping"];

                    for (int i = 0; i < grdSalesOrganizationMapping.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdSalesOrganizationMapping.CurrentPageIndex * grdSalesOrganizationMapping.PageSize) + i][pconst_grd_Select] = (grdSalesOrganizationMapping.Items[i][pconst_grd_Select].Controls[0] as CheckBox).Checked;


                    }

                    ViewState["MCustomer_SalesOrganization_Mapping"] = SQL_MyDataSet_Detail_Information;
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

            }
            return returnVal;
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["MCustomer_SalesOrganization_Mapping"] as DataSet).Tables[0], pconst_grd_Select) == false)
            {
                BL_Common.Error_Message.ShowAlert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //lblMessage.Text = ;
                grdSalesOrganizationMapping.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList arr = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Session[BL_Common.Common.Const_Search_Component_Result_Session] != null)
            {
                string[] split = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()) == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)
                {
                    if (split[1].ToString() == txtCode.ID.ToString())
                    {
                        arr.Add(txtCode);
                        arr.Add(txtDescription);
                        arr.Add(hdfCustomerID);

                    }
                }


                BL_Common.Form_Common_Method.Get_Search_Component_Value((Session[BL_Common.Common.Const_Search_Component_Result_Session] as DataSet).Tables[0], arr, Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()));
                ViewState["ID"] = hdfCustomerID.Value;

                if (ViewState["ID"] != null && hdfCustomerID.Value != "")
                {
                    Search_Detail_Information(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), (byte)objLogin_Information.LoginLanguageID);
                }


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                hdfSoftwareSubComponentID.Value = "";
                hdfCustomerID.Value = "";
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (txtCode.Text != "")
            {
                //DataRow My_DataRow; 
                DataSet My_DataSet = new DataSet();
                //SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCode.Text.Trim(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                //hdfCustomerID.Value = My_DataRow["ID"].ToString();
                //txtCode.Text = My_DataRow["Code"].ToString();
                //txtDescription.Text = My_DataRow["Description"].ToString();


                if (hdfCustomerID.Value != "")
                {
                    ViewState["ID"] = hdfCustomerID.Value;
                    Search_Detail_Information(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), (byte)objLogin_Information.LoginLanguageID);
                }
                else
                {
                    ViewState["ID"] = 0;
                    Search_Detail_Information(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), (byte)objLogin_Information.LoginLanguageID);
                }
            }
            else
            {
                hdfCustomerID.Value = "";
                txtCode.Text = "";
                txtDescription.Text = "";

                ViewState["ID"] = 0;
                Search_Detail_Information(Convert.ToInt16(ViewState["SSCID"]), Convert.ToInt32(ViewState["ID"]), (byte)objLogin_Information.LoginLanguageID);
            }


        }

        
    }
}
