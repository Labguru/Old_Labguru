
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.HR
{
    public partial class pg_HR_MDeclaration_FormDetails : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.
        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_HR_MDeclaration_Form"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                if (Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value) == 0)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion



        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCodeHeader_TextChanged(sender, e);
        }
        protected void txtEmployeeCodeHeader_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
            (byte)BL_Common.Common.Enum_SituationID.Thirteen, 0, 0, objLogin_Information.LoginOrganizationUnitID,objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
          );

            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();


            if (hdfEmployeeID.Value != "")
            {
                string varErrorMsg = "";
                varErrorMsg = new BL_Common.Form_Common_Method().Check_PP_MEmployee_Validation(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), 0);
                if (varErrorMsg != "")
                {
                    ajxmngr.Alert(varErrorMsg);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    Clear_Page_Control();
                    return;
                }
                ViewState["EmployeeID"] = hdfEmployeeID.Value;
                btnGetdetail_Click(null, null);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLifeInsurancPremium);
            }
            else
            {
                txtLifeInsurancPremium.Text = "";
                txtPubilcProvidentFund.Text = "";
                txtOtherSectionsunderChapterVIA.Text = "";
                txtConveyanceallowance.Text = "";
                txtMedicalAllowance.Text = "";
                txtLeaveTravelallowance.Text = "";
                txtStandardallowance.Text = "";
                txtHRAExemption.Text = "";
                txtIncomefromhouseproperty.Text = "";
                txtIncomefrombusinessandprofession.Text = "";
                txtIncomefromcapitalgain.Text = "";
                txtIncomefromothersource.Text = "";
                cmbCalendar.Enabled = true;
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                txtHousingLoanPrincipal.Text = "";
                txtTuitionFee.Text = "";
                txtOtherInvestment80C.Text = "";
                txtMedicalInsurancePremiumPaid.Text = "";
                ViewState["EmployeeID"] = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                try
                {

                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MDeclaration_Form, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["HR_MDeclaration_Form_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["EmployeeID"] = 0;
                    ViewState["FinancialYearID"] = 0;
                    ViewState["DataSet_RowCounter"] = -1;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);
                    cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                    objLogin_Information = null;
                }
            }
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDeclaration_Form);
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

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {

                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployee);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "")
                                                {
                                                    string varErrorMsg = "";
                                                    varErrorMsg = new BL_Common.Form_Common_Method().Check_PP_MEmployee_Validation(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), 0);
                                                    if (varErrorMsg != "")
                                                    {
                                                        ajxmngr.Alert(varErrorMsg);
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                        Clear_Page_Control();
                                                        return;
                                                    }
                                                    ViewState["EmployeeID"] = hdfEmployeeID.Value;
                                                    btnGetdetail_Click(null, null);
                                                }
                                                else
                                                {
                                                    ViewState["EmployeeID"] = 0;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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
        }



        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }




        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    try
                    {
                        objWS_HR = new WS_MetaCube.WS_HR();
                        int varID = 0;
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            varID = objWS_HR.Update_Detail_Information_Declaration_Form(
                                    Convert.ToInt32(cmbCalendar.SelectedValue), Convert.ToInt32(ViewState["EmployeeID"]),
                                    objLogin_Information.LoginUserID,
                                    Convert.ToDecimal(txtLifeInsurancPremium.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLifeInsurancPremium.Text),
                                    Convert.ToDecimal(txtPubilcProvidentFund.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPubilcProvidentFund.Text),
                                    Convert.ToDecimal(txtOtherSectionsunderChapterVIA.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOtherSectionsunderChapterVIA.Text),
                                    Convert.ToDecimal(txtConveyanceallowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConveyanceallowance.Text),
                                    Convert.ToDecimal(txtMedicalAllowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMedicalAllowance.Text),
                                    Convert.ToDecimal(txtLeaveTravelallowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLeaveTravelallowance.Text),
                                    Convert.ToDecimal(txtStandardallowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStandardallowance.Text),
                                    Convert.ToDecimal(txtIncomefromhouseproperty.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIncomefromhouseproperty.Text),
                                    Convert.ToDecimal(txtIncomefrombusinessandprofession.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIncomefrombusinessandprofession.Text),
                                    Convert.ToDecimal(txtIncomefromcapitalgain.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIncomefromcapitalgain.Text),
                                    Convert.ToDecimal(txtIncomefromothersource.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIncomefromothersource.Text),
                                    Convert.ToDecimal(txtHousingLoanPrincipal.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtHousingLoanPrincipal.Text),
                                    Convert.ToDecimal(txtTuitionFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTuitionFee.Text),
                                    Convert.ToDecimal(txtOtherInvestment80C.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOtherInvestment80C.Text),
                                    Convert.ToDecimal(txtMedicalInsurancePremiumPaid.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMedicalInsurancePremiumPaid.Text),
                                    Convert.ToDecimal(txtHRAExemption.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtHRAExemption.Text));
                            if (varID == 0)
                            {
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    ajxmngr.Alert("Record updated successfully");
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                        }
                        else
                        {
                            varID = objWS_HR.Save_Detail_Information_Declaration_Form(
                                    Convert.ToInt32(cmbCalendar.SelectedValue), Convert.ToInt32(ViewState["EmployeeID"]),
                                    objLogin_Information.LoginUserID,
                                    Convert.ToDecimal(txtLifeInsurancPremium.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLifeInsurancPremium.Text),
                                    Convert.ToDecimal(txtPubilcProvidentFund.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPubilcProvidentFund.Text),
                                    Convert.ToDecimal(txtOtherSectionsunderChapterVIA.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOtherSectionsunderChapterVIA.Text),
                                    Convert.ToDecimal(txtConveyanceallowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConveyanceallowance.Text),
                                    Convert.ToDecimal(txtMedicalAllowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMedicalAllowance.Text),
                                    Convert.ToDecimal(txtLeaveTravelallowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtLeaveTravelallowance.Text),
                                    Convert.ToDecimal(txtStandardallowance.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStandardallowance.Text),
                                    Convert.ToDecimal(txtIncomefromhouseproperty.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIncomefromhouseproperty.Text),
                                    Convert.ToDecimal(txtIncomefrombusinessandprofession.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIncomefrombusinessandprofession.Text),
                                    Convert.ToDecimal(txtIncomefromcapitalgain.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIncomefromcapitalgain.Text),
                                    Convert.ToDecimal(txtIncomefromothersource.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtIncomefromothersource.Text),
                                    Convert.ToDecimal(txtHousingLoanPrincipal.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtHousingLoanPrincipal.Text),
                                    Convert.ToDecimal(txtTuitionFee.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTuitionFee.Text),
                                    Convert.ToDecimal(txtOtherInvestment80C.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOtherInvestment80C.Text),
                                    Convert.ToDecimal(txtMedicalInsurancePremiumPaid.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMedicalInsurancePremiumPaid.Text),
                                    Convert.ToDecimal(txtHRAExemption.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtHRAExemption.Text));
                            if (varID == 0)
                            {
                                btnGetdetail_Click(null, null);
                                cmbCalendar.Enabled = false;
                                ajxmngr.Alert("Record Saved Successfully");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                            }
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }
        }

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                //pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                ViewState["EmployeeID"] = (ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["EmployeeID"].ToString();
                ViewState["CalendarID"] = (ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["CalendarID"].ToString();
                txtLifeInsurancPremium.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["LifeInsurancPremium"]), 2).ToString();

                txtPubilcProvidentFund.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["PubilcProvidentFund"]), 2).ToString();
                txtOtherSectionsunderChapterVIA.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["OtherSectionsunderChapterVIA"]), 2).ToString();
                txtConveyanceallowance.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["Conveyanceallowance"]), 2).ToString();
                txtMedicalAllowance.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["MedicalAllowance"]), 2).ToString();
                txtLeaveTravelallowance.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["LeaveTravelallowance"]), 2).ToString();
                txtStandardallowance.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["Standardallowance"]), 2).ToString();
                txtIncomefromhouseproperty.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["Incomefromhouseproperty"]), 2).ToString();
                txtIncomefrombusinessandprofession.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["Incomefrombusinessandprofession"]), 2).ToString();
                txtIncomefromcapitalgain.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["Incomefromcapitalgain"]), 2).ToString();
                txtIncomefromothersource.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["Incomefromothersource"]), 2).ToString();
                txtHousingLoanPrincipal.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["HousingLoanPrincipal"]), 2).ToString();
                txtTuitionFee.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["TuitionFee"]), 2).ToString();
                txtOtherInvestment80C.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["OtherInvestment80C"]), 2).ToString();
                txtMedicalInsurancePremiumPaid.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["MedicalInsurancePremiumPaid"]), 2).ToString();
                txtHRAExemption.Text = Math.Round(Convert.ToDecimal((ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["HRAExemption"]), 2).ToString();

                lblCreatedBy.Text = (ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["HR_MDeclarationDataSet"] as DataSet).Tables[0].Rows[0]["ModificationDate"].ToString());


                cmbCalendar.Enabled = false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_MDeclarationDataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[0].Rows[0]["LifeInsurancPremium"] = txtLifeInsurancPremium.Text;
                Sql_MyDataSet.Tables[0].Rows[0]["PubilcProvidentFund"] = txtPubilcProvidentFund.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["OtherSectionsunderChapterVIA"] = txtOtherSectionsunderChapterVIA.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["Conveyanceallowance"] = txtConveyanceallowance.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["MedicalAllowance"] = txtMedicalAllowance.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["LeaveTravelallowance"] = txtLeaveTravelallowance.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["Standardallowance"] = txtStandardallowance.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["Incomefromhouseproperty"] = txtIncomefromhouseproperty.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["Incomefrombusinessandprofession"] = txtIncomefrombusinessandprofession.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["Incomefromcapitalgain"] = txtIncomefromcapitalgain.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["Incomefromothersource"] = txtIncomefromothersource.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["HousingLoanPrincipal"] = txtHousingLoanPrincipal.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["TuitionFee"] = txtTuitionFee.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["OtherInvestment80C"] = txtOtherInvestment80C.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["MedicalInsurancePremiumPaid"] = txtMedicalInsurancePremiumPaid.Text.Trim();
                Sql_MyDataSet.Tables[0].Rows[0]["HRAExemption"] = txtHRAExemption.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                ViewState["HR_MDeclarationDataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion


        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                ViewState["ScreenInEditMode"] = false;
                cmbCalendar.Enabled = true;
                txtLifeInsurancPremium.Text = "";
                txtPubilcProvidentFund.Text = "";
                txtOtherSectionsunderChapterVIA.Text = "";
                txtConveyanceallowance.Text = "";
                txtMedicalAllowance.Text = "";
                txtLeaveTravelallowance.Text = "";
                txtStandardallowance.Text = "";
                txtIncomefromhouseproperty.Text = "";
                txtIncomefrombusinessandprofession.Text = "";
                txtIncomefromcapitalgain.Text = "";
                txtIncomefromothersource.Text = "";
                txtHousingLoanPrincipal.Text = "";
                txtTuitionFee.Text = "";
                txtOtherInvestment80C.Text = "";
                txtMedicalInsurancePremiumPaid.Text = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                txtHRAExemption.Text = "";
                ViewState["DataSet_RowCounter"] = -1;

                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                hdfEmployeeID.Value = "";
                ViewState["hr_HR_MDeclaration_Form"] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion 
        protected void btnGetdetail_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                objWS_HR = new WS_MetaCube.WS_HR();

                SQL_MyDataSet_Detail_Information = objWS_HR.Search(
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToInt32(cmbCalendar.SelectedValue)
                    );

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                {

                    ViewState["HR_MDeclarationDataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["ScreenInEditMode"] = true;
                    Set_Control_Value_From_DataSet();
                    Session["HR_MDeclarationDataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    ViewState["HR_MDeclarationDataSet"] = SQL_MyDataSet_Detail_Information;
                    //btnClear_Click(null, null);
                    Session["HR_MDeclarationDataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    txtLifeInsurancPremium.Text = "";
                    txtPubilcProvidentFund.Text = "";
                    txtOtherSectionsunderChapterVIA.Text = "";
                    txtConveyanceallowance.Text = "";
                    txtMedicalAllowance.Text = "";
                    txtLeaveTravelallowance.Text = "";
                    txtStandardallowance.Text = "";
                    txtHRAExemption.Text = "";
                    txtIncomefromhouseproperty.Text = "";
                    txtIncomefrombusinessandprofession.Text = "";
                    txtIncomefromcapitalgain.Text = "";
                    txtIncomefromothersource.Text = "";
                    txtHousingLoanPrincipal.Text = "";
                    txtTuitionFee.Text = "";
                    txtOtherInvestment80C.Text = "";
                    txtMedicalInsurancePremiumPaid.Text = "";
                    cmbCalendar.Enabled = true;
                    lblCreatedBy.Text = "";
                    lblCreationDate.Text = "";
                    lblModificationDate.Text = "";
                    lblModifyBy.Text = "";
                    ajxmngr.Alert("No Declaration Form Found for selected Financial Year and Employee.");
                }
            }
            catch (Exception de)
            {
                ajxmngr.Alert(de.Message);
            }
        }
    }
}
