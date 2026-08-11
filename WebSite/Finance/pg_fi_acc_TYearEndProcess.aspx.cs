using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.Finance
{
    public partial class pg_fi_acc_TYearEndProcess : System.Web.UI.Page
    {
        //*** Replace FI_tyearendprocess With the your table name
        //*** Replace WS_Finance With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_tyearendprocess = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Finance objWS_Finance;
        int pvarDataSet_RowCounter;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvClosingFinancialYear.ErrorMessage = (Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStartingFinancialYear.ErrorMessage = (Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion


        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtClosingFinancialYearcode, txtClosingFinancialYearcode.ID, imgbtnClosingFinancialYear.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtStartingFinancialYearcode, txtStartingFinancialYearcode.ID, imgbtnStartingFinancialYear.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess, hlnkHelp);
        }

        #endregion


        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["FI_TYearEndProcess_DataSet"] as DataSet);

            try
            {



                if (dtpSFYStartdate.SelectedDate != null && dtpSFYEnddate.SelectedDate != null)
                {
                    if (Convert.ToDateTime(dtpCFYEnddate.SelectedDate).Date >= Convert.ToDateTime(dtpSFYStartdate.SelectedDate).Date)
                    {
                        ajxmngr.Alert((Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSFYStartdate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_tyearendprocess].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {



                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());



                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        protected void Set_Default_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            hdfClosingFinancialYearID.Value = objLogin_Information.LoginFinancialYearID.ToString();
            txtClosingFinancialYearcode.Text = objLogin_Information.LoginFinancialYear;
            txtClosingFinancialYear.Text = objLogin_Information.LoginFinancialYear;
            dtpCFYStartdate.SelectedDate = objLogin_Information.LoginFinYearStartingDate;
            dtpCFYEnddate.SelectedDate = objLogin_Information.LoginFinYearEndingDate;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Finance.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_TYearEndProcess_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["UsageAccountDefinationID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    Set_Default_Value();

                    //BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCompanyInformation);



                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Finance = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Finance = new WS_DentaSoft.WS_Finance();


                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        //*** Screen wise changes for parameters
                        DataSet ds = new DataSet();
                        ds = objWS_Finance.FI_ACC_TYearEnd_Process(
                            Convert.ToInt32(hdfClosingFinancialYearID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClosingFinancialYearID.Value),
                            Convert.ToInt32(hdfStartingFinancialYearID.Value == "" ? "0" : hdfStartingFinancialYearID.Value), objLogin_Information.LoginCompanyID, false, false, objLogin_Information.LoginUserID
                            );

                        //$$$ If insert into database is sucessful
                        if (ds != null)
                        {
                            if (ds.Tables.Count > 0)
                            {
                                if (ds.Tables[0].Rows.Count > 0)
                                {
                                    lblMessage.Text = ds.Tables[0].Rows[0][0].ToString();
                                }
                            }
                            else
                            {
                                lblMessage.Text = "Success !";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_Finance = null;

                    }
                }
            }
        }

        protected void imgbtnClosingFinancialYear_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtClosingFinancialYearcode_TextChanged(sender, e);
        }

        protected void txtClosingFinancialYearcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtClosingFinancialYearcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtClosingFinancialYearcode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfClosingFinancialYearID.Value = My_DataRow["ID"].ToString();
            txtClosingFinancialYearcode.Text = My_DataRow["Code"].ToString();
            txtClosingFinancialYear.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["EffectiveFrom"].ToString() == "")
            {
                dtpCFYStartdate.SelectedDate = null;
            }
            else
            {
                dtpCFYStartdate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveFrom"]);
            }

            if (My_DataRow["EffectiveTo"].ToString() == "")
            {
                dtpCFYEnddate.SelectedDate = null;
            }
            else
            {
                dtpCFYEnddate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveTo"]);
            }

            if (hdfClosingFinancialYearID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                hdfClosingFinancialYearID.Value = "";
                txtClosingFinancialYearcode.Text = "";
                txtClosingFinancialYear.Text = "";
                dtpCFYStartdate.SelectedDate = null;
                dtpCFYEnddate.SelectedDate = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClosingFinancialYearcode);
            }
        }


        protected void imgbtnStartingFinancialYear_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStartingFinancialYearcode_TextChanged(sender, e);
        }

        protected void txtStartingFinancialYearcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar, txtStartingFinancialYearcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStartingFinancialYearcode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfStartingFinancialYearID.Value = My_DataRow["ID"].ToString();
            txtStartingFinancialYearcode.Text = My_DataRow["Code"].ToString();
            txtStartingFinancialYear.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["EffectiveFrom"].ToString() == "")
            {
                dtpSFYStartdate.SelectedDate = null;
            }
            else
            {
                dtpSFYStartdate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveFrom"]);
            }

            if (My_DataRow["EffectiveTo"].ToString() == "")
            {
                dtpSFYEnddate.SelectedDate = null;
            }
            else
            {
                dtpSFYEnddate.SelectedDate = Convert.ToDateTime(My_DataRow["EffectiveTo"]);
            }

            if (hdfStartingFinancialYearID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                hdfStartingFinancialYearID.Value = "";
                txtStartingFinancialYearcode.Text = "";
                txtStartingFinancialYear.Text = "";
                dtpSFYStartdate.SelectedDate = null;
                dtpSFYEnddate.SelectedDate = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStartingFinancialYearcode);
            }

        }





        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TYearEndProcess);
                        hdfSoftwareSubComponentID.Value = "";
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCalendar:
                                        {
                                            if (varSearchComponent[2].ToString() == txtClosingFinancialYearcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfClosingFinancialYearID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtClosingFinancialYearcode);
                                                varControlArrayList.Add(txtClosingFinancialYear);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(dtpCFYStartdate);
                                                varControlArrayList.Add(dtpCFYEnddate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                if (hdfClosingFinancialYearID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    hdfClosingFinancialYearID.Value = "";
                                                    txtClosingFinancialYearcode.Text = "";
                                                    txtClosingFinancialYear.Text = "";
                                                    dtpCFYStartdate.SelectedDate = null;
                                                    dtpCFYEnddate.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClosingFinancialYearcode);
                                                }


                                            }

                                            if (varSearchComponent[2].ToString() == txtStartingFinancialYearcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfStartingFinancialYearID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtStartingFinancialYearcode);
                                                varControlArrayList.Add(txtStartingFinancialYear);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(dtpSFYStartdate);
                                                varControlArrayList.Add(dtpSFYEnddate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                if (hdfStartingFinancialYearID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    hdfStartingFinancialYearID.Value = "";
                                                    txtStartingFinancialYearcode.Text = "";
                                                    txtStartingFinancialYear.Text = "";
                                                    dtpSFYStartdate.SelectedDate = null;
                                                    dtpSFYEnddate.SelectedDate = null;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStartingFinancialYearcode);
                                                }

                                            }
                                        }
                                        break;



                                }

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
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
