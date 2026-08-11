using System;
using System.Web.UI;
using System.Data;
using Telerik.Web.UI;
using System.Collections;
using System.Web.UI.WebControls;

namespace DentaSoft.LinkForms
{
    public partial class pg_PP_MEmployee_Configuration : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        WS_MetaCube.WS_HR objWS_HR;


        
        

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDeliveryZone, txtDeliveryZoneCode, txtDeliveryZoneCode.ID, imgbtnDeliveryZone.ID, "", 0, "");
        }
        #endregion 


        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SQL_MyDataSet_Detail_Information = objWS_HR.Employee_Config(Convert.ToInt32(ViewState["EmployeeID"].ToString() == "" ? "0" : ViewState["EmployeeID"]));
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            ViewState["ConfigurationID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConfigurationID"].ToString();
                            hdfDeliveryZoneID.Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryZoneID"].ToString();
                            txtDeliveryZoneCode.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ZoneCode"].ToString();
                            txtDeliveryZone.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Zone"].ToString();
                            cmbTechOrNonTech.SelectedValue = cmbTechOrNonTech.Items.FindItemByText(Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TechOrNonTech"])).Value;
                            cmbTargetOrNotTarget.SelectedValue = cmbTargetOrNotTarget.Items.FindItemByText(Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetOrNotTarget"])).Value;
                            cmbSaturdayOff.Items.Clear();
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSaturdayOff, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_SaturdayOff, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                            //cmbSaturdayOff.Items.Remove(0);
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                            PAgeFill(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Saturday_Off"].ToString());
                            cmbSalesHierarchy.SelectedValue = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesLevelID"]);

                        }

                        ViewState["PP_MEmployee_Configuration"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_MEmployee_Configuration_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        ViewState["PP_MEmployee_Configuration"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_MEmployee_Configuration_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        ajxmngr.Alert("No Record Found.");
                    }
                }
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


        public void PAgeFill(string page)
        {
            string[] arrays = page.Split(',');
            for (int i = 0; i < arrays.Length; i++)
            {
                for (int j = 0; j < cmbSaturdayOff.Items.Count; j++)
                {
                    if ((cmbSaturdayOff.Items[j].FindControl("lblSaturdayOff") as Label).Text == arrays[i].ToString())
                    {
                        (cmbSaturdayOff.Items[j].FindControl("chkSaturdayOff") as CheckBox).Checked = true;
                    }
                }
            }
        }

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        
        protected void imgbtnDeliveryZone_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCodeHeader_TextChanged(sender, e);
        }
        protected void txtEmployeeCodeHeader_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDeliveryZone, txtDeliveryZoneCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryZoneCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false; 

            hdfDeliveryZoneID.Value = My_DataRow["ID"].ToString();
            txtDeliveryZoneCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryZone.Text = My_DataRow["Description"].ToString();

            if (hdfDeliveryZoneID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryZoneCode);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    ViewState["EmployeeID"] = 0;
                    ViewState["ConfigurationID"] = 0;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSaturdayOff, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_SaturdayOff, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSalesHierarchy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_SalesHierarchy, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfCurEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtCurEmployeeCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtCurEmployee.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        Set_Grid_Value_From_DataSet(true, true);
                    }
                    else
                    {
                        Set_Grid_Value_From_DataSet(true, true);
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryZoneCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
             
                objWS_HR = new WS_MetaCube.WS_HR();

                //string varUOMGroupCode;
                int varError_Number = 0;

                try
                {
                    int varConfigurationID = Convert.ToInt32(ViewState["ConfigurationID"].ToString() == "" ? "0" : ViewState["ConfigurationID"]);
                    int varEmployeeID = Convert.ToInt32(ViewState["EmployeeID"].ToString() == "" ? "0" : ViewState["EmployeeID"]);
                    int varOldEmployeeID = Convert.ToInt32(hdfDeliveryZoneID.Value == "" ? "0" : hdfDeliveryZoneID.Value);

                    string varTechOrNonTech = Convert.ToString(cmbTechOrNonTech.SelectedItem.Text);
                    string varTargetOrNotTarget = Convert.ToString(cmbTargetOrNotTarget.SelectedItem.Text);

                    if (varTechOrNonTech != "" && varTargetOrNotTarget == "")
                    {
                        ajxmngr.Alert("Please Select Target or Not Target Based");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTargetOrNotTarget);
                        return;
                    }

                    if (varTechOrNonTech == "" && varTargetOrNotTarget != "")
                    {
                        ajxmngr.Alert("Please Select Technicial or Non Technician Based");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTargetOrNotTarget);
                        return;
                    }

                string varSaturdayOff = "";
                string varSaturdayOffText = "";
                int varSelectedSaturdayOffCount = 0;

                for (int i = 0; i < cmbSaturdayOff.Items.Count; i++)
                {
                    if ((cmbSaturdayOff.Items[i].FindControl("chkSaturdayOff") as CheckBox).Checked == true)
                    {
                        varSaturdayOff = varSaturdayOff + "," + (cmbSaturdayOff.Items[i].FindControl("lblSaturdayOff") as Label).Text;
                        varSaturdayOffText = (cmbSaturdayOff.Items[i].FindControl("lblSaturdayOff") as Label).Text;
                        varSelectedSaturdayOffCount++;
                    }
                }
                ViewState["SaturdayOff"] = varSaturdayOff;
                int varSalesLevelID = Convert.ToInt32(cmbSalesHierarchy.SelectedValue);

                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.EmployeeConfiguration(varConfigurationID, varEmployeeID, varOldEmployeeID, varTechOrNonTech, varTargetOrNotTarget, varSaturdayOff, varSalesLevelID);

                if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        Set_Grid_Value_From_DataSet(false, false);
                    }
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
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_HR = null;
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeRejoin);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDeliveryZone:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDeliveryZoneCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDeliveryZoneID);
                                                varControlArrayList.Add(txtDeliveryZoneCode);
                                                varControlArrayList.Add(txtDeliveryZone);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfDeliveryZoneID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryZoneCode);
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}
