using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_PP_MSalesZone : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MSalesZone = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdSalesZoneMapping_Edit = "Edit";
        const string pconst_grdSalesZoneMapping_Delete = "Delete";
        const string pconst_grdSalesZoneMapping_SalesZoneDetailID = "SalesZoneDetailID";
        const string pconst_grdSalesZoneMapping_SalesZoneID = "SalesZoneID";
        const string pconst_grdSalesZoneMapping_EmployeeID = "EmployeeID";
        const string pconst_grdSalesZoneMapping_EmployeeCode = "EmployeeCode#";
        const string pconst_grdSalesZoneMapping_Employee = "Employee";
        const string pconst_grdSalesZoneMapping_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdSalesZoneMapping_EffectiveTo = "EffectiveTo";
        const string pconst_grdSalesZoneMapping_NewEffectiveFrom = "NewEffectiveFrom";
        const string pconst_grdSalesZoneMapping_Remark = "Remark";
        const string pconst_grdSalesZoneMapping_Createdby = "Createdby";
        const string pconst_grdSalesZoneMapping_CreationDate = "CreationDate";
        const string pconst_grdSalesZoneMapping_ModifyBy = "ModifyBy";
        const string pconst_grdSalesZoneMapping_ModificationDate = "ModificationDate";




        const int pconst_grdSalesZoneMapping_ColIndex_Edit = 0;
        const int pconst_grdSalesZoneMapping_ColIndex_Delete = 1;
        const int pconst_grdSalesZoneMapping_ColIndex_SalesZoneDetailID = 2;
        const int pconst_grdSalesZoneMapping_ColIndex_SalesZoneID = 3;
        const int pconst_grdSalesZoneMapping_ColIndex_EmployeeID = 4;
        const int pconst_grdSalesZoneMapping_ColIndex_EmployeeCode = 5;
        const int pconst_grdSalesZoneMapping_ColIndex_Employee = 6;
        const int pconst_grdSalesZoneMapping_ColIndex_EffectiveFrom = 7;
        const int pconst_grdSalesZoneMapping_ColIndex_EffectiveTo = 8;
        const int pconst_grdSalesZoneMapping_ColIndex_NewEffectiveFrom = 9;
        const int pconst_grdSalesZoneMapping_ColIndex_Remark = 10;
        const int pconst_grdSalesZoneMapping_ColIndex_CreatedBy = 8;
        const int pconst_grdSalesZoneMapping_ColIndex_CreationDate = 9;
        const int pconst_grdSalesZoneMapping_ColIndex_ModifyBy = 10;
        const int pconst_grdSalesZoneMapping_ColIndex_ModificationDate = 11;




        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["PP_MSalesZone_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MSalesZone_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_MSalesZone_DataSet"] as DataSet) == null ? null : (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MSalesZone_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MSalesZone_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion


        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                ViewState["SalesZoneID"] = 0;
                //*** Screen wise changes
                txtCode.Text = (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                chkIsDeactivate.Checked = Convert.ToBoolean((ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["IsDeactivate"].ToString());

                ViewState["SalesZoneID"] = (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["SalesZoneID"].ToString();
                lblCreatedBy.Text = (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();


                Set_Grid_Value_From_DataSet(Convert.ToInt32((ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["SalesZoneID"]), false);

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows.Count.ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PP_MSalesZone_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["IsDeactivate"] = chkIsDeactivate.Checked;


                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MSalesZone_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";
                txtCode.ReadOnly = false;
                txtDescription.ReadOnly = false;
                txtRemark.Text = "";
                chkIsDeactivate.Checked = false;
                chkIsDeactivate.Enabled = false;
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                ViewState["SalesZoneID"] = 0;
                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MSalesZone_DataAdapter"] = null;
                ViewState["PP_MSalesZone_DataSet"] = null;
                DataSet Sql_MyDataSet = new DataSet();

                Sql_MyDataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalesZoneMapping);
                ViewState["SalesZoneMapping_DataSet"] = Sql_MyDataSet.Copy();
                (ViewState["SalesZoneMapping_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdSalesZoneMapping.DataSource = Sql_MyDataSet;
                grdSalesZoneMapping.DataBind();

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if (((bool)ViewState["AutomaticNumberingSystem"]) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone, hlnkHelp);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MSalesZone_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["SalesZoneID"] = 0;
                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["Edit_Delete_Column"] = true;

                    chkIsDeactivate.Enabled = false;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {

                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);

                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    Set_Grid_Value_From_DataSet(0, true);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        private void Set_Grid_Value_From_DataSet(int varSalesZoneID, bool varFromPageLoad)
        {
            try
            {
                if ((Search_Detail_Information(varSalesZoneID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) || (Search_Detail_Information(varSalesZoneID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful))
                {
                    //BL_Common.Grid_Common_Function.Clear_Grid(grdSalesZoneMapping);
                    grdSalesZoneMapping.DataSource = (DataSet)ViewState["SalesZoneMapping_DataSet"];
                    grdSalesZoneMapping.DataBind();
                }



            }
            catch (Exception EX)
            {
                ajxmngr.Alert(EX.Message);
            }
        }


        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varSalesZoneID,
                bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalesZoneMapping);
                    ViewState["SalesZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["SalesZoneMapping_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    (ViewState["SalesZoneMapping_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdSalesZoneMapping.DataSource = SQL_MyDataSet_Detail_Information;
                    grdSalesZoneMapping.DataBind();
                }
                else
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_MSalesZone_Mapping(varSalesZoneID);

                    ViewState["SalesZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["SalesZoneMapping_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalesZoneMapping);
            }
            finally
            {
                objWS_ProductionPlanning = null;

            }
            return returnVal;
        }

        #endregion



        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                string varSalesZoneCode;
                int varSalesZoneID;
                int varError_Number = 0;


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MSalesZone_Update(
                                Convert.ToInt32((ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows[pvarDataSet_RowCounter]["SalesZoneID"].ToString()), txtCode.Text.Trim(), txtDescription.Text.Trim(), objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (ViewState["SalesZoneMapping_DataSet"] as DataSet), chkIsDeactivate.Checked);

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {

                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }

                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then insert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MSalesZone_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (ViewState["SalesZoneMapping_DataSet"] as DataSet), out varSalesZoneCode, out varSalesZoneID);
                            ViewState["varSalesZoneID"] = varSalesZoneID;
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {


                                Clear_Page_Control();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varSalesZoneCode;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());


                                }
                                if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());


                                }

                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());

                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchReasult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchReasult = objWS_ProductionPlanning.PP_MSalesZone_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchReasult = objWS_ProductionPlanning.PP_MSalesZone_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchReasult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MSalesZone_DataSet"] = Sql_MyDataSet;
                    Session["PP_MSalesZone_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    chkIsDeactivate.Enabled = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();


                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    chkIsDeactivate.Enabled = false;

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string varSalesZoneCode;
            int varSalesZoneID;
            int varError_Number = 0;



            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                DataSet Sql_MyDataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();


                try
                {

                    Sql_MyDataSet = (DataSet)ViewState["PP_MSalesZone_DataSet"];
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SalesZoneMapping_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows.Count;
                    int varDeletedSalesZoneID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows[(int)ViewState["DataSet_RowCounter"]]["SalesZoneID"].ToString());
                    string varIsExist = "";
                    varIsExist = objWS_ProductionPlanning.fn_check_SalesZoneExist(varDeletedSalesZoneID, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate);
                    if (varIsExist != "")
                    {
                        ajxmngr.Alert(varIsExist);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        return;
                    }

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MSalesZone_Delete(varDeletedSalesZoneID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MSalesZone_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());

                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MSalesZone_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MSalesZone_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSalesZone].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_MSalesZone_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSalesZone].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            //Exit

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

                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {

                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSalesZone:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if ((txtCode.Text != "") && (txtDescription.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);

                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSalesZoneMapping.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalesZoneMapping_Row"];


                                                if (varSearchComponent[2].ToString() == pconst_grdSalesZoneMapping_EmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                    hdfSoftwareSubComponentID.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                                        //string varIsExist = "";
                                                        //varIsExist = objWS_ProductionPlanning.fn_check_SalesZoneExist(0, Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text), 1,
                                                        //    Convert.ToDateTime(((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker).SelectedDate),
                                                        //    Convert.ToDateTime(((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate)
                                                        //    );
                                                        //if (varIsExist != "")
                                                        //{
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox).Text = "";
                                                        //    ((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox).Text = "";
                                                        //    ajxmngr.Alert(varIsExist);
                                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox));
                                                        //    return;
                                                        //}
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker));
                                                    }
                                                }

                                            }


                                        }

                                    }
                                    break;
                                    Session["grdSalesZoneMapping_Row"] = null;
                            }

                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;

            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }



        #region Varibles_grd

        protected void grdSalesZoneMapping_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSalesZoneMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSalesZoneMapping, (ViewState["SalesZoneMapping_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void grdSalesZoneMapping_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalesZoneMapping.DataSource = (ViewState["SalesZoneMapping_DataSet"] as DataSet);
            }
        }

        protected void grdSalesZoneMapping_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalesZoneMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalesZoneMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);




            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text = hdfEmployeeID.Value;
                //(item[pconst_grdEmployeeInformation_EmployeeCode].Controls[0] as TextBox).Text = txtEmployeeCode.Text;
                //(item[pconst_grdEmployeeInformation_Employee].Controls[0] as TextBox).Text = txtEmployee.Text;
                if ((item[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox).Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox));
                }

                if ((item[pconst_grdSalesZoneMapping_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate != null && (item[pconst_grdSalesZoneMapping_SalesZoneDetailID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    (item[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox).Enabled = false;
                    (item[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox).Enabled = false;

                    (item[pconst_grdSalesZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = false;
                    (item[pconst_grdSalesZoneMapping_Remark].Controls[0] as TextBox).Enabled = false;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as TextBox));
                }
                else
                {
                    (item[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox).Enabled = true;
                    (item[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox).Enabled = true;

                    (item[pconst_grdSalesZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker).Enabled = true;
                    (item[pconst_grdSalesZoneMapping_Remark].Controls[0] as TextBox).Enabled = true;
                }


                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalesZoneMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdSalesZoneMapping_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalesZoneMapping, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox), (item[pconst_grdSalesZoneMapping_Remark].Controls[0] as TextBox));
                }

            }
        }

        protected void grdSalesZoneMapping_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            //if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            //{
            //    if ((grdSalesZoneMapping.Items[e.Item.ItemIndex][pconst_grdSalesZoneMapping_SalesZoneDetailID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdSalesZoneMapping.Items[e.Item.ItemIndex][pconst_grdSalesZoneMapping_SalesZoneDetailID].Text != pconst_grdBlankSpace)
            //             && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
            //    {
            //        e.Canceled = true;
            //        ajxmngr.Alert("Edit/Delete Not Allowed.");
            //        return;
            //    }
            //}

            hdfSearchComponent.Value = "";

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["SalesZoneMapping_DataSet"] = null;
                ViewState["SalesZoneMapping_DataSet"] = (ViewState["SalesZoneMapping_DataSet"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Edit_Delete_Column"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Edit_Delete_Column"] = true;
                        grdSalesZoneMapping.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SalesZoneMapping_DataSet"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdSalesZoneMapping.EditItems.Count != 0 || grdSalesZoneMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdSalesZoneMapping.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SalesZoneMapping_DataSet"];
                ViewState["SalesZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        void txtgrdEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalesZoneMapping_EmployeeCode.ToString()), out My_DataRow,
             (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
             );  //---For Sales Person
            (varGridEditableItem[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                //objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //string varIsExist = "";
                //varIsExist = objWS_ProductionPlanning.fn_check_SalesZoneExist(0, Convert.ToInt32((varGridEditableItem[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text), 1,
                //            Convert.ToDateTime((varGridEditableItem[pconst_grdSalesZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (varGridEditableItem[pconst_grdSalesZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker).SelectedDate),
                //            Convert.ToDateTime((varGridEditableItem[pconst_grdSalesZoneMapping_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (varGridEditableItem[pconst_grdSalesZoneMapping_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate));


                //if (varIsExist != "")
                //{
                //    (varGridEditableItem[pconst_grdSalesZoneMapping_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                //    (varGridEditableItem[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox).Text = "";
                //    (varGridEditableItem[pconst_grdSalesZoneMapping_Employee].Controls[0] as TextBox).Text = "";
                //    ajxmngr.Alert(varIsExist);
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox));
                //    return;
                //}
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalesZoneMapping_EffectiveFrom].Controls[0] as RadDatePicker));
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox));

            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                string varIsExist = "";
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SalesZoneMapping_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdSalesZoneMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdSalesZoneMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdSalesZoneMapping.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["Edit"] = false;

                                    varIsExist = objWS_ProductionPlanning.fn_check_SalesZoneExist(Convert.ToInt32(ViewState["SalesZoneID"]), Convert.ToInt32(DataSet_Row.ItemArray[4]), 1,
                                            Convert.ToDateTime(DataSet_Row.ItemArray[7] == null ? objLogin_Information.NullDate : DataSet_Row.ItemArray[7]),
                                            Convert.ToDateTime(DataSet_Row.ItemArray[8].ToString() == "" ? objLogin_Information.NullDate : DataSet_Row.ItemArray[8]));

                                    if (varIsExist != "")
                                    {
                                        ajxmngr.Alert(varIsExist);
                                        e.Canceled = true;
                                        ViewState["SalesZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                                        return;
                                    }
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                    }
                                }
                                ViewState["SalesZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdSalesZoneMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdSalesZoneMapping.ID)
                                {

                                    varIsExist = objWS_ProductionPlanning.fn_check_SalesZoneExist(Convert.ToInt32(ViewState["SalesZoneID"]), Convert.ToInt32(DataSet_Row.ItemArray[4]), 1,
                                            Convert.ToDateTime(DataSet_Row.ItemArray[7] == null ? objLogin_Information.NullDate : DataSet_Row.ItemArray[7]),
                                            Convert.ToDateTime(DataSet_Row.ItemArray[8].ToString() == "" ? objLogin_Information.NullDate : DataSet_Row.ItemArray[8]));

                                    if (varIsExist != "")
                                    {
                                        ajxmngr.Alert(varIsExist);
                                        e.Canceled = true;
                                        ViewState["SalesZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                                        return;
                                    }
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["SalesZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSalesZoneMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SalesZoneMapping_DataSet"];
                    if (e.Item.OwnerGridID == grdSalesZoneMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["SalesZoneMapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {

                if (varColumnUniqueName == pconst_grdSalesZoneMapping_EffectiveFrom)
                {
                    ajxmngr.Alert("Please Provide EffectiveFrom Date.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesZoneMapping, varItemIndex, pconst_grdSalesZoneMapping_EffectiveFrom, false);

                }
                if (varColumnUniqueName == pconst_grdSalesZoneMapping_EmployeeCode)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesZoneMapping, varItemIndex, pconst_grdSalesZoneMapping_EmployeeCode, false);

                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalesZoneMapping);
            }
        }

        protected void grdSalesZoneMapping_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSalesZoneMapping_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalesZoneMapping_EmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalesZoneMapping.ID);
            }
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SalesZoneMapping_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSalesZoneMapping, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["SalesZoneMapping_DataSet"] as DataSet).Tables[0], "Remark", "Delete", false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalesZoneMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdSalesZoneMapping, (ViewState["SalesZoneMapping_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Date, pconst_grdSalesZoneMapping_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSalesZoneMapping_ColIndex_EffectiveFrom) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //

                DateTime varOldEffectiveFrom = objLogin_Information.NullDate;
                DateTime varEffectiveFrom = objLogin_Information.NullDate;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {


                    varOldEffectiveFrom = varEffectiveFrom;
                    varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());
                    //varEffectiveTo = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString());

                    string varIsExist = "";
                    varIsExist = objWS_ProductionPlanning.fn_check_SalesZoneExist(Convert.ToInt32(ViewState["SalesZoneID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]), 1,
                                            Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"] == null ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]),
                                            Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString() == "" ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));

                    if (varIsExist != "")
                    {
                        ajxmngr.Alert(varIsExist);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful; ;
                    }

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString() != "")
                    {

                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSalesZoneMapping_SalesZoneDetailID].ToString() == "0" && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date)
                        //{
                        //    ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesZoneMapping, i, pconst_grdSalesZoneMapping_EffectiveFrom, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                        //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSalesZoneMapping_SalesZoneDetailID].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true
                        //    && varEffectiveFrom.Date < objLogin_Information.ServerDate.Date
                        //    && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                        //{
                        //    ajxmngr.Alert("Effective From Date Cannot be less than Server Date");
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesZoneMapping, i, pconst_grdSalesZoneMapping_EffectiveFrom, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                    }
                    else
                    {
                        ajxmngr.Alert("Please Provide Effective From Date");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesZoneMapping, i, pconst_grdSalesZoneMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSalesZoneMapping_SalesZoneDetailID]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSalesZoneMapping_Delete].ToString()) == false)
                    {

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("SalesZoneDetailID <> 0  and  EffectiveFrom > '" + varEffectiveFrom.ToShortDateString() + "'");

                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesZoneMapping, i, pconst_grdSalesZoneMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSalesZoneMapping_SalesZoneDetailID]) != 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSalesZoneMapping_Edit].ToString()) == true)
                    {
                        //DateTime varEffectiveFrom = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"].ToString());

                        DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'  and  EffectiveTo > '" + varEffectiveFrom.ToShortDateString() + "'");
                        // BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeAdvance, i, pconst_grdEmployeeAdvance_RequestDate, true);
                        if (dr != null && dr.Length > 0)
                        {
                            ajxmngr.Alert("Cannot provide EffectiveFrom Date Less than Previous EffectiveFrom Date records.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesZoneMapping, i, pconst_grdSalesZoneMapping_EffectiveFrom, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSalesZoneMapping_Delete].ToString()) == true)
                    {
                        ajxmngr.Alert("Cannot Delete Previous Record.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesZoneMapping, i, pconst_grdSalesZoneMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (i != 0 && varEffectiveFrom.Date < varOldEffectiveFrom.Date)
                    {

                        ajxmngr.Alert("Effective FromDate Sequence in a grid is not proper.");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesZoneMapping, i, pconst_grdSalesZoneMapping_EffectiveFrom, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalesZoneMapping_Row"];

            ViewState["ImageButtonClicked"] = true;
            string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
            if (e1 != null && varGridSearchComponent[2] == "grdSalesZoneMapping")
            {
                txtgrdEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalesZoneMapping_EmployeeCode].Controls[0] as TextBox), e);
            }

        }


    }
}