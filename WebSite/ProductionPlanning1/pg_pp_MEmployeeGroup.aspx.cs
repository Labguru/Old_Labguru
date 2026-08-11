using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_pp_MEmployeeGroup : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_MEmployeeGroup = 0;
        const byte pconstDataSet_Table_PP_MEmployeeGroupDetail = 0;

        const string pconst_grdEmpGroupConfig_Edit = "Edit";
        const string pconst_grdEmpGroupConfig_Delete = "Delete";
        const string pconst_grdEmpGroupConfig_GroupDetailID = "GroupDetailID";
        const string pconst_grdEmpGroupConfig_EmployeeID = "EmployeeID";
        const string pconst_grdEmpGroupConfig_EmployeeCode = "EmployeeCode";
        const string pconst_grdEmpGroupConfig_Employee = "Employee#";
        const string pconst_grdEmpGroupConfig_Remark = "Remark";
        const string pconst_grdEmpGroupConfig_Createdby = "Createdby";
        const string pconst_grdEmpGroupConfig_CreationDate = "CreationDate";
        const string pconst_grdEmpGroupConfig_ModifyBy = "ModifyBy";
        const string pconst_grdEmpGroupConfig_ModificationDate = "ModificationDate";

        ////*** Changes required grid column index constants
        const int pconst_grdEmpGroupConfig_ColIndex_Edit = 0;
        const int pconst_grdEmpGroupConfig_ColIndex_Delete = 1;
        const int pconst_grdEmpGroupConfig_ColIndex_GroupID = 2;
        const int pconst_grdEmpGroupConfig_ColIndex_EmployeeID = 3;
        const int pconst_grdEmpGroupConfig_ColIndex_EmployeeCode = 4;
        const int pconst_grdEmpGroupConfig_ColIndex_Employee = 5;
        const int pconst_grdEmpGroupConfig_ColIndex_Remark = 6;
        const int pconst_grdEmpGroupConfig_ColIndex_Createdby = 7;
        const int pconst_grdEmpGroupConfig_ColIndex_CreationDate = 8;
        const int pconst_grdEmpGroupConfig_ColIndex_ModifyBy = 9;
        const int pconst_grdEmpGroupConfig_ColIndex_ModificationDate = 10;
        #endregion
       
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployeeGroup, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MEmployeeGroup_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                  
                   
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAttempt);
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    Set_Operation_Button();

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["GroupID"]), true);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {

                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupDiscription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                        }
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MEmployeeGroup_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MEmployeeGroup_Screen_Initial_Information"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varGroupID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet PP_MEmployeeGroup_Detail = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdEmpGroupConfig);
                if (varFromPageLoad == true && varGroupID == 0)
                {
                    PP_MEmployeeGroup_Detail = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmpGroupConfig);
                    ViewState["PP_MEmployeeGroup_Detail"] = PP_MEmployeeGroup_Detail;
                    ViewState["PP_MEmployeeGroup_Detail_Original"] = (ViewState["PP_MEmployeeGroup_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varGroupID == 0)
                {
                    (ViewState["PP_MEmployeeGroup_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_MEmployeeGroup_Detail_Original"] = (ViewState["PP_MEmployeeGroup_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varGroupID != 0)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter
                    //PP_MEmployeeGroup_Detail = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobDeliveryID);
                    PP_MEmployeeGroup_Detail = objWS_ProductionPlanning.PP_MEmployeeGroup_Search_Detail_Information(varGroupID);

                    ViewState["PP_MEmployeeGroup_Detail"] = PP_MEmployeeGroup_Detail;
                    ViewState["PP_MEmployeeGroup_Detail_Original"] = PP_MEmployeeGroup_Detail.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                PP_MEmployeeGroup_Detail = null;
            }
            return returnVal;
        }
        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varGroupID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varGroupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmpGroupConfig.DataSource = (DataSet)ViewState["PP_MEmployeeGroup_Detail"];
                    ViewState["Set_Edit_Delete_Column"] = true;
                    grdEmpGroupConfig.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                    //break;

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
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdEmpGroupConfig.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmpGroupConfig_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdEmpGroupConfig_Employee)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmpGroupConfig_EmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmpGroupConfig_EmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Employee].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    Session["grdEmpGroupConfig_Row"] = null;
                                                    if (((e1.Item as GridEditableItem)[pconst_grdEmpGroupConfig_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmpGroupConfig_EmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Employee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                           // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_ProductCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdJobDelivery_Product].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                //if (varSearchComponent[2].ToString() == pconst_grdJobDelivery_DeliveryBoyEmployee)
                                                //{
                                                //    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox);
                                                //    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployeeCode].Controls[0] as TextBox);
                                                //    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdJobDelivery_DeliveryBoyEmployee].Controls[0] as TextBox);
                                                //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                //    hdfSearchComponent.Value = "";
                                                //    Session["grdJobDelivery_Row"] = null;
                                                //}
                                                // Session["grdJobDelivery_Row"] = null;
                                            }
                                        }
                                        //if (varSearchComponent[2].ToString() == txtDeliveryBoyEMPCode.ID.ToString())
                                        //{
                                        //    //varControlArrayList.Add(hdfDeliveryBoyEMPID);
                                        //    //varControlArrayList.Add(txtDeliveryBoyEMPCode);
                                        //    //varControlArrayList.Add(txtDeliveryBoyEMP);
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //    if (hdfDeliveryBoyEMPID.Value == "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                                        //    }
                                        //}
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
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
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PP_MEmployeeGroup_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MEmployeeGroup].Rows.Count;
                    int varDeletedGroupID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MEmployeeGroup].Rows[(int)ViewState["DataSet_RowCounter"]]["GroupID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MEmployeeGroup_Delete(varDeletedGroupID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MEmployeeGroup_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                btnClear_Click(null, null);
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }


        #region Delete_From_DataSet
        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }
        #endregion


        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                ViewState["GroupID"] = (ViewState["PP_MEmployeeGroup_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["GroupID"].ToString();
                txtGroupCode.Text = (ViewState["PP_MEmployeeGroup_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["code"].ToString();
                txtGroupDiscription.Text = (ViewState["PP_MEmployeeGroup_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                hdfGroupID.Value = (ViewState["PP_MEmployeeGroup_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["GroupID"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_MEmployeeGroup_DataSet"] as DataSet).Tables[0].Rows.Count.ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["GroupID"]), false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter                
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MEmployeeGroup_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployeeGroup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", "", 0, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MEmployeeGroup_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployeeGroup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", "", 0, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MEmployeeGroup_DataSet"] = Sql_MyDataSet;
                    Session["PP_MEmployeeGroup_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                     Set_Operation_Button();
                    //set_Link_Button_Information();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MEmployeeGroup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    string varGroupCode = "";

                    try
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            //*** Screen wise changes for parameters                             
                            varError_Number = objWS_ProductionPlanning.PP_MEmployeeGroup_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployeeGroup, Convert.ToInt32(ViewState["GroupID"]), txtGroupCode.Text, txtGroupDiscription.Text, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (DataSet)ViewState["PP_MEmployeeGroup_Detail"]);
                           
                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = "Record updated successfully.";
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    btnClear_Click(null, null);
                                    //Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());

                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                            }
                        }
                        else
                        {
                            //*** Screen wise changes for parameters                             
                            varError_Number = objWS_ProductionPlanning.PP_MEmployeeGroup_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployeeGroup, txtGroupCode.Text, txtGroupDiscription.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (DataSet)ViewState["PP_MEmployeeGroup_Detail"], out varGroupCode);
                      
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                ViewState["GroupCode"] = varGroupCode;
                                btnClear_Click(null, null);
                                lblMessage.Text = "Record inserted successfully with code: " + varGroupCode;
                                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varJobDeliveryTransactionNumber;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                            }
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (ViewState["PP_MEmployeeGroup_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MEmployeeGroup_DataSet"] = Sql_MyDataSet;

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdEmpGroupConfig, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MEmployeeGroup_Detail"] as DataSet).Tables[0], pconst_grdEmpGroupConfig_ColIndex_GroupID, pconst_grdEmpGroupConfig_ColIndex_Delete, false, pconst_grdEmpGroupConfig_ColIndex_Employee) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmpGroupConfig);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #region Grid AttemptsDetailInfo

        protected void grdEmpGroupConfig_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdEmpGroupConfig.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEmpGroupConfig, (ViewState["PP_MEmployeeGroup_Detail"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdEmpGroupConfig_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmpGroupConfig.DataSource = (ViewState["PP_MEmployeeGroup_Detail"] as DataSet);
            }
        }

        protected void grdEmpGroupConfig_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Attempts(e);
            }

            if (
                      (e.CommandName == RadGrid.EditCommandName)
                   || (e.CommandName == RadGrid.UpdateCommandName)
                   || (e.CommandName == RadGrid.DeleteCommandName)
                    )
            {

                Update_Single_Row_In_Dataset_Attempts(e);
                ViewState["Set_Edit_Delete_Column"] = true;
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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdEmpGroupConfig.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdEmpGroupConfig.EditItems.Count != 0 || grdEmpGroupConfig.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet PP_MEmployeeGroup_Detail = new DataSet();
                    PP_MEmployeeGroup_Detail = (DataSet)ViewState["PP_MEmployeeGroup_Detail"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet PP_MEmployeeGroup_Detail = new DataSet();
                PP_MEmployeeGroup_Detail = (DataSet)ViewState["PP_MEmployeeGroup_Detail"];
                ViewState["PP_MEmployeeGroup_Detail"] = PP_MEmployeeGroup_Detail;
            }

        }

        protected void grdEmpGroupConfig_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmpGroupConfig, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmpGroupConfig, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //((e.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Warranty].Controls[0] as RadNumericTextBox).MinValue = 1;
                //((e.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Warranty].Controls[0] as RadNumericTextBox).MaxValue = 25;
                //((e.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Warranty].Controls[0] as RadNumericTextBox).
            }

        }

        protected void grdEmpGroupConfig_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = e.Item as GridEditableItem;

                Session["grdEmpGroupConfig_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Employee].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployee_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdEmpGroupConfig_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdEmpGroupConfig.ID);
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployeeGroup, txtGroupCode, txtGroupCode.ID, imgbtnGroupCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, hlnkHelp);
        }

        protected void txtGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployeeGroup, txtGroupCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupCode.ID, out My_DataRow);
            hdfGroupID.Value = My_DataRow["ID"].ToString();
            txtGroupCode.Text = My_DataRow["Code"].ToString();
            txtGroupDiscription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnGroupCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupCode_TextChanged(sender, e);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEmpGroupConfig_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdEmpGroupConfig_Row"];
      
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Employee].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdEmpGroupConfig_Employee].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdEmpGroupConfig_Employee.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdEmpGroupConfig_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdEmpGroupConfig_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["code"].ToString();
            (varGridEditableItem[pconst_grdEmpGroupConfig_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdEmpGroupConfig_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmpGroupConfig_EmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdEmpGroupConfig_Employee].Controls[0] as TextBox));
                }
            }
            else
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdJobDelivery_OutgoingCourierAWBNoComp].Controls[0] as TextBox));
            }
        }

        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdEmpGroupConfig_Employee)
                {
                    ajxmngr.Alert("Please Select Employee.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdEmpGroupConfig, varItemIndex, pconst_grdEmpGroupConfig_Employee);
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmpGroupConfig);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        protected void Update_Single_Row_In_Dataset_Attempts(GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet PP_MEmployeeGroup_Detail = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    PP_MEmployeeGroup_Detail = (DataSet)ViewState["PP_MEmployeeGroup_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = PP_MEmployeeGroup_Detail.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = PP_MEmployeeGroup_Detail.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(e.Item.ItemIndex, varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdEmpGroupConfig.ID)
                                {
                                    DataSet_Row[pconst_grdEmpGroupConfig_Delete] = false;
                                    DataSet_Row[pconst_grdEmpGroupConfig_GroupDetailID] = 0;
                                }

                                PP_MEmployeeGroup_Detail.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["PP_MEmployeeGroup_Detail"] = PP_MEmployeeGroup_Detail;
                                grdEmpGroupConfig.VirtualItemCount = PP_MEmployeeGroup_Detail.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row["Edit"] = true;
                                ViewState["PP_MEmployeeGroup_Detail"] = PP_MEmployeeGroup_Detail;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmpGroupConfig.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    PP_MEmployeeGroup_Detail = (DataSet)ViewState["PP_MEmployeeGroup_Detail"];
                    PP_MEmployeeGroup_Detail.Tables[0].Rows[(grdEmpGroupConfig.CurrentPageIndex * grdEmpGroupConfig.PageSize) + e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((PP_MEmployeeGroup_Detail.Tables[0].Rows[(grdEmpGroupConfig.CurrentPageIndex * grdEmpGroupConfig.PageSize) + e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(PP_MEmployeeGroup_Detail.Tables[0].Rows[(grdEmpGroupConfig.CurrentPageIndex * grdEmpGroupConfig.PageSize) + e.Item.ItemIndex]["Delete"].ToString()));
                    ViewState["PP_MEmployeeGroup_Detail"] = PP_MEmployeeGroup_Detail;
                }
            }
            catch (Exception ex)
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAttempt);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                PP_MEmployeeGroup_Detail = null;
            }
        }

        #endregion

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtGroupCode.Text = "";
            txtGroupDiscription.Text = "";
            lblRecord.Text = "";
            txtRecord.Text = "";
            lblMessage.Text = "";
            ViewState["ScreenInEditMode"] = false;
            ViewState["GroupID"] = 0;
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["GroupID"]), false);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MEmployeeGroup_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[0].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MEmployeeGroup_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[0].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[0].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        btnClear_Click(null, null);
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    btnClear_Click(null, null);
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
            }
        }

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_MEmployeeGroup_DataSet"] as DataSet) == null ? null : (ViewState["PP_MEmployeeGroup_DataSet"] as DataSet).Tables[0]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
                throw ex;
            }
        }

        #endregion

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_MEmployeeGroup_DataSet"] as DataSet).Tables[0].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCode);
            }
        }

    }
}
