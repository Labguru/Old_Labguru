using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Collections;
using System.IO;


namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_Prospect : System.Web.UI.Page
    {
        //*** Replace TM_MTicketType With the your table name
        //*** Replace WS_TicketManagement With Your Module Name
      //*** Add Form related Message In Table.

        #region Varibles_Declaration
        //*** Changes required if module is different
        const byte pconstDataSet_Table_PP_Prospect = 0;
        const string pconst_grdProspectDetailInfo_Edit = "Edit";
        const string pconst_grdProspectDetailInfo_Delete = "Delete";
        //const string pconst_grdProspectDetailInfo_ProspectID = "ProspectID";
        const string pconst_grdProspectDetailInfo_LastFollowUpDate = "LastFollowUpDate";
        const string pconst_grdProspectDetailInfo_Source = "Source#";
        const string pconst_grdProspectDetailInfo_CustomerCode = "CustomerCode#";
        const string pconst_grdProspectDetailInfo_Customer = "Customer#";
        const string pconst_grdProspectDetailInfo_OfficeCode = "OfficeCode#";
        const string pconst_grdProspectDetailInfo_Office = "Office#";
        const string pconst_grdProspectDetailInfo_FirstName = "FirstName#";
        const string pconst_grdProspectDetailInfo_LastName = "LastName#";
        const string pconst_grdProspectDetailInfo_Address1 = "Address1#";
        const string pconst_grdProspectDetailInfo_Address2 = "Address2#";
        const string pconst_grdProspectDetailInfo_Area = "Area#";
        const string pconst_grdProspectDetailInfo_City = "City#";
        const string pconst_grdProspectDetailInfo_Station = "Station#";
        const string pconst_grdProspectDetailInfo_State = "State#";
        const string pconst_grdProspectDetailInfo_Country = "Country#";
        const string pconst_grdProspectDetailInfo_Zip = "Zip#";
        const string pconst_grdProspectDetailInfo_ContactNo = "ContactNo#";
        const string pconst_grdProspectDetailInfo_EmailID = "EmailID#";
        const string pconst_grdProspectDetailInfo_Status = "Status#";
        const string pconst_grdProspectDetailInfo_PriceList = "PriceList#";




        const int pconst_grdProspectDetailInfo_ColIndex_Edit = 0;
        const int pconst_grdProspectDetailInfo_ColIndex_Delete = 1;
      //const int pconst_grdProspectDetailInfo_ColIndex_ProspectID = 2;
        const int pconst_grdProspectDetailInfo_ColIndex_Source = 2;
        const int pconst_grdProspectDetailInfo_ColIndex_CustomerCode = 3;
        const int pconst_grdProspectDetailInfo_ColIndex_Customer = 4;
        const int pconst_grdProspectDetailInfo_ColIndex_OfficeCode = 5;

        const int pconst_grdProspectDetailInfo_ColIndex_Office = 6;
        const int pconst_grdProspectDetailInf_ColIndex_FirstName = 7;

        const int pconst_grdProspectDetailInfo_ColIndex_LastName = 8;
        const int pconst_grdProspectDetailInfo_ColIndex_Address1 = 9;
        const int pconst_grdProspectDetailInfo_ColIndex_Address2 = 10;

        const int pconst_grdProspectDetailInfo_ColIndex_Area = 11;
        const int pconst_grdProspectDetailInfo_ColIndex_CityID = 12;

        const int pconst_grdProspectDetailInfo_ColIndex_City = 13;
        const int pconst_grdProspectDetailInfo_ColIndex_CityDescription = 14;
        const int pconst_grdProspectDetailInfo_ColIndex_Station = 15;
        const int pconst_grdProspectDetailInfo_ColIndex_State = 16;
        const int pconst_grdProspectDetailInfo_ColIndex_Country = 17;
        const int pconst_grdProspectDetailInfo_ColIndex_Zip = 18;
        const int pconst_grdProspectDetailInfo_ColIndex_ContactNo = 19;
        const int pconst_grdProspectDetailInfo_ColIndex_EmailID = 20;
        const int pconst_grdProspectDetailInfo_ColIndex_Status = 21;
        const int pconst_grdProspectDetailInfo_ColIndex_PriceList = 22;



        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        //int pvarDataSet_RowCounter;

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes

                grdProspectDetailInfo.MasterTableView.ClearEditItems();
                //  Set_Grid_Value_From_DataSet(true);
                (ViewState["PP_ProspectInformation_DataSet"] as DataTable).Rows.Clear();
                (ViewState["PP_ProspectInformation_DataSet"] as DataTable).AcceptChanges();
                grdProspectDetailInfo.DataSource = (ViewState["PP_ProspectInformation_DataSet"] as DataTable);
                grdProspectDetailInfo.DataBind();
                lblRecordCount.Text = "";
                txtCityDescription.Text = "";
                txtCityCode.Text = "";
                hdfCityID.Value = "";
                txtCustomerDescription.Text = "";
                txtCustomerCode.Text = "";
                hdFCustomerID.Value = "";
                cmbCustomer.SelectedIndex = 0;
               
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProspectDetailInfo);
                throw ex;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnFromCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, txtCityCode, txtCityCode.ID, imgbtnFromCityCode.ID, "", 0, "");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MProspect_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Fill_Combo();
                    //cmbStatus.DataSource = getStatusDropDown();
                    //cmbStatus.DataTextField = "Description";
                    //cmbStatus.DataValueField = "ID";
                    cmbStatus.SelectedValue = "2";//Follow up status to be populated first time.
                    //cmbStatus.DataBind();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["SetReadOnlyColumn_Prospect"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(true);
                    #region Binding Source Dropdownlist
                    DataView view = new DataView(ViewState["PP_ProspectInformation_DataSet"] as DataTable);
                    DataTable distinctValues = view.ToTable(true, "Source");

                    cmbSource.DataSource = distinctValues;
                    cmbSource.DataTextField = "Source";
                    cmbSource.DataValueField = "Source";
                    cmbSource.DataBind();
                    #endregion


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProspectDetailInfo);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProspectDetailInfo);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ProspectStatus, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ProspectCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                //DataTable datatable1 = new DataTable();
                //datatable1 = ViewState["PP_ProspectInformation_DataSet"] as DataTable;
                //if (datatable1.Rows[0].HasVersion(DataRowVersion.Original))
                //{
                //    ajxmngr.Alert("Original");
                //}
                //else
                //{
                //    ajxmngr.Alert("Row Value Changed");
                //}

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    //*** Screen wise changes for parameters

                    //varError_Number = objWS_ProductionPlanning.PP_MProspect_InsertInformation((short)objLogin_Information.LoginOrganizationUnitID, (short)objLogin_Information.LoginUserID,
                    //                          (DataTable)ViewState["PP_ProspectInformation_DataSet"]);

                    varError_Number = objWS_ProductionPlanning.PP_MProspect_UpdateInformation((short)objLogin_Information.LoginOrganizationUnitID, (short)objLogin_Information.LoginUserID, cmbSource.SelectedValue,
                                              (DataTable)ViewState["PP_ProspectInformation_DataSet"]);


                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSet(false);
                        //if ((bool)ViewState["ScreenInEditMode"] == true)
                        //{
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                        //}
                        //else
                        //{
                        //    lblMessage.Text = "Record inserted sucessfully.";
                        //}
                    }
                    //$$$ If insert into database is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //$$$ If Other than Unique Key Violation 
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProspectDetailInfo);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void grdProspectDetailInfo_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdProspectDetailInfo.Rebind();
            ViewState["ProspectDetailInfo_Edit_Row"] = true;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProspectDetailInfo);
            }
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity:
                                    {
                                        if (varSearchComponent[2] == "txtCityCode")
                                        {
                                            switch (Convert.ToInt16(varSearchComponent[1]))
                                            {

                                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity:
                                                    {//
                                                        if (varSearchComponent[2].ToString() == txtCityCode.ID.ToString())
                                                        {
                                                            varControlArrayList.Add(hdfCityID);
                                                            varControlArrayList.Add(txtCityCode);
                                                            varControlArrayList.Add(txtCityDescription);

                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                            if (hdfCityID.Value != "")
                                                            {
                                                                Set_Grid_Value_From_DataSet(false);
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCityCode);
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                                                            }
                                                        }

                                                    }
                                                    break;

                                            }
                                        }
                                        else
                                        {
                                            if (varSearchComponent_Grid[2] == grdProspectDetailInfo.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProspectDetailInfo_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdProspectDetailInfo_City)
                                                {
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox);
                                                    }
                                                }
                                            }
                                        }
                                        
                                    }
                                    break;

                            }
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {//
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdFCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdFCustomerID.Value != "")
                                            {
                                                Set_Grid_Value_From_DataSet(false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                                            }
                                        }
                                       
                                    }
                                    break;

                            }
                           
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MStation:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProspectDetailInfo.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProspectDetailInfo_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProspectDetailInfo_Station)
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox);
                                                }
                                            }
                                        }
                                    }
                                    break;

                            }

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProspectDetailInfo.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProspectDetailInfo_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProspectDetailInfo_Area)
                                            {
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_State].Controls[0] as TextBox);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_22, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox);
                                                }
                                            }
                                        }
                                    }
                                    break;

                            }






                        }
                        break;


                    }
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
          
            
            hdFCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {
                Set_Grid_Value_From_DataSet(false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }

        }
        protected void imbbtnFromCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void txtCityCode_TextChanged_new(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, txtCityCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCityCode.ID, out My_DataRow);

            hdfCityID.Value = My_DataRow["ID"].ToString();
            txtCityCode.Text = My_DataRow["Code"].ToString();
            txtCityDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {
                Set_Grid_Value_From_DataSet(false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCityCode);
            }

        }
        protected void imbbtnFromCity_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCityCode_TextChanged_new(sender, e);
        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet(true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

        }


        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            DataTable sql_MyDataTable = new DataTable();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if ((grdProspectDetailInfo.EditItems.Count != 0) || (grdProspectDetailInfo.MasterTableView.IsItemInserted == true))
                //{
                //    ajxmngr.Alert("Remove Edit mode.");
                //    grdProspectDetailInfo.Focus();
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MProspect_SearchInformation(Convert.ToInt32(cmbStatus.SelectedValue), cmbSource.SelectedValue,
                    Convert.ToString((cmbCustomer.SelectedItem.FindControl("lblSearchCustomerDescriptionCode") as Label).Text== null?"": (cmbCustomer.SelectedItem.FindControl("lblSearchCustomerDescriptionCode") as Label).Text.Trim()),Convert.ToString(txtCityDescription.Text.Trim()==null?"": txtCityDescription.Text.Trim()));

                sql_MyDataTable = SQL_MyDataSet_Detail_Information.Tables[0];
                ViewState["PP_ProspectInformation_DataSet"] = sql_MyDataTable;
                ViewState["PP_ProspectInformation_DataSet_Original"] = sql_MyDataTable.Copy();

                if ((ViewState["PP_ProspectInformation_DataSet"] as DataTable).Rows.Count == 0)
                {
                    ajxmngr.Alert("No Prospect Information Found.");
                    lblRecordCount.Text = "";
                }
                else
                {
                    lblRecordCount.Text = "No of Record(s) : " + (ViewState["PP_ProspectInformation_DataSet"] as DataTable).Rows.Count;
                }
                ViewState["SetReadOnlyColumn_Prospect"] = true;
                ViewState["ScreenInEditMode"] = true;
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

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                grdProspectDetailInfo.MasterTableView.ClearEditItems();
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProspectDetailInfo.DataSource = (ViewState["PP_ProspectInformation_DataSet"] as DataTable);
                    grdProspectDetailInfo.VirtualItemCount = (ViewState["PP_ProspectInformation_DataSet"] as DataTable).Rows.Count;
                    grdProspectDetailInfo.Rebind();
                    //grdProspectDetailInfo.DataBind();


                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
        }

        #endregion

        protected void grdProspectDetailInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProspectDetailInfo.DataSource = (ViewState["PP_ProspectInformation_DataSet"] as DataTable);
            }
        }

        protected void grdProspectDetailInfo_PreRender(object sender, EventArgs e)
        {
            //if ((bool)ViewState["SetReadOnlyColumn_Prospect"] == true)
            //{
            //    DataTable SQL_MyDataSet_Detail_Information = new DataTable();
            //    SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_ProspectInformation_DataSet"];
            //    for (int i = 0; i < grdProspectDetailInfo.Items.Count; i++)
            //    {
            //        if (grdProspectDetailInfo.Items[i]["Status#"].Text == "Lead Active")
            //        {
            //            (grdProspectDetailInfo.Items[i]["Edit"].Controls[0] as ImageButton).Enabled = false;
            //        }
            //        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProspectDetailInfo, (ViewState["PP_ProspectInformation_DataSet"] as DataTable), "Edit", "Delete", i);
            //    }
            //    ViewState["SetReadOnlyColumn_Prospect"] = false;
            //}

        }



        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataTable SQL_MyDataSet_Detail_Information = new DataTable();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_ProspectInformation_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.NewRow();
                    }
                    else
                    {
                        //DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_Prospect].Rows[e.Item.ItemIndex];

                        if (e.Item.OwnerGridID == grdProspectDetailInfo.ID)
                        {
                            //DataSet_Row = SQL_MyDataSet_Detail_Information.Rows[e.Item.ItemIndex];
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Rows[(grdProspectDetailInfo.PageSize * grdProspectDetailInfo.CurrentPageIndex) + e.Item.ItemIndex];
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
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {

                                DataSet_Row["Delete"] = false;
                                DataSet_Row["ProspectID"] = 0;
                                SQL_MyDataSet_Detail_Information.Rows.Add(DataSet_Row);

                                ViewState["PP_ProspectInformation_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdProspectDetailInfo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdProspectDetailInfo.ID)
                                {
                                    DataSet_Row[pconst_grdProspectDetailInfo_Edit] = true;
                                }
                                ViewState["PP_ProspectInformation_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_ProspectInformation_DataSet"];
                    if (e.Item.OwnerGridID == grdProspectDetailInfo.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Rows[e.Item.ItemIndex][pconst_grdProspectDetailInfo_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Rows[e.Item.ItemIndex][pconst_grdProspectDetailInfo_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Rows[e.Item.ItemIndex][pconst_grdProspectDetailInfo_Delete].ToString()));
                    }
                    ViewState["PP_ProspectInformation_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_CustomerCode)
            {
                ajxmngr.Alert("Please Provide CustomerCode.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_CustomerCode, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Customer)
            {
                ajxmngr.Alert("Please Provide Customer.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Customer, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_OfficeCode)
            {
                ajxmngr.Alert("Please Provide OfficeCode.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_OfficeCode, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Office)
            {
                ajxmngr.Alert("Please Provide Office.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Office, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_FirstName)
            {
                ajxmngr.Alert("Please Provide First Name.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_FirstName, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_LastName)
            {
                ajxmngr.Alert("Please Provide Last Name.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_LastName, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Address1)
            {
                ajxmngr.Alert("Please Provide Address 1.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Address1, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Address2)
            {
                ajxmngr.Alert("Please Provide Address 2.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Address2, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Area)
            {
                ajxmngr.Alert("Please Provide Area.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Area, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_City)
            {
                ajxmngr.Alert("Please Provide City.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_City, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Station)
            {
                ajxmngr.Alert("Please Provide Station.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Station, false);
            }

            if (varColumnUniqueName == pconst_grdProspectDetailInfo_State)
            {
                ajxmngr.Alert("Please Provide State.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_State, false);
            }

            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Country)
            {
                ajxmngr.Alert("Please Provide Country.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Country, false);
            }

            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Zip)
            {
                ajxmngr.Alert("Please Provide Zip.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Zip, false);
            }

            if (varColumnUniqueName == pconst_grdProspectDetailInfo_ContactNo)
            {
                ajxmngr.Alert("Please Provide Contact No.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_ContactNo, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_EmailID)
            {
                ajxmngr.Alert("Please Provide Email ID.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_EmailID, false);
            }
            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Status)
            {
                ajxmngr.Alert("Please Provide Status.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Status, false);
            }

            if (varColumnUniqueName == pconst_grdProspectDetailInfo_PriceList)
            {
                ajxmngr.Alert("Please Provide Price List.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_PriceList, false);
            }

            if (varColumnUniqueName == pconst_grdProspectDetailInfo_Source)
            {
                ajxmngr.Alert("Please Provide Source.");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProspectDetailInfo, varItemIndex, pconst_grdProspectDetailInfo_Source, false);
            }


        }

        protected void grdProspectDetailInfo_SortCommand(object source, GridSortCommandEventArgs e)
        {

            GridSortExpression sortExpr = new GridSortExpression();
            sortExpr.FieldName = e.SortExpression;
            string varDataSetSort = "";
            if (e.NewSortOrder == GridSortOrder.Ascending)
            {
                sortExpr.SortOrder = GridSortOrder.Ascending;
                varDataSetSort = "DESC";
            }
            else if (e.NewSortOrder == GridSortOrder.Descending)
            {
                sortExpr.SortOrder = GridSortOrder.Descending;
                varDataSetSort = "ASC";

            }
            else if (e.NewSortOrder == GridSortOrder.None)
            {
                sortExpr.SortOrder = GridSortOrder.None;
            }
            if (ViewState["PP_ProspectInformation_DataSet"] != null)
            {
                DataTable PP_ProspectInformation_DataSet = new DataTable();
                PP_ProspectInformation_DataSet = (ViewState["PP_ProspectInformation_DataSet"] as DataTable);
                PP_ProspectInformation_DataSet.DefaultView.Sort = "" + sortExpr.FieldName + " " + varDataSetSort + "";
                PP_ProspectInformation_DataSet.AcceptChanges();
                PP_ProspectInformation_DataSet = PP_ProspectInformation_DataSet.DefaultView.ToTable();
                ViewState["PP_ProspectInformation_DataSet"] = PP_ProspectInformation_DataSet;
            }

            e.Item.OwnerTableView.SortExpressions.AddSortExpression(sortExpr);
            grdProspectDetailInfo.Rebind();
        }


        protected void grdProspectDetailInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProspectDetailInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

              if ((item[pconst_grdProspectDetailInfo_Status].Controls[0] as RadComboBox).SelectedValue == "1")
                {
                    (item[pconst_grdProspectDetailInfo_Status].Controls[0] as RadComboBox).Enabled = false;
                    // (item[pconst_grdProspectDetailInfo_PriceList].Controls[0] as RadComboBox).Enabled = false;
                }

            }

        }

        private List<DropDownBindingClass> getPriceListDropDown()
        {
            List<DropDownBindingClass> objPriceList = new List<DropDownBindingClass>();
            //objPriceList.Add(new DropDownBindingClass() { ID = 1, Description = "AAA Price List" });
            //objPriceList.Add(new DropDownBindingClass() { ID = 2, Description = "Lab Standerd Price List" });
            //objPriceList.Add(new DropDownBindingClass() { ID = 3, Description = "Regular Price List" });
            DataSet returnDataSet = new DataSet();
            returnDataSet = objWS_ProductionPlanning.GetPriceList(false);

            DataTable dtTable = new DataTable();
            if (returnDataSet != null)
                dtTable = returnDataSet.Tables[0];
            objPriceList = BL_Common.Helper.DataTableToList<DropDownBindingClass>(dtTable);

            return objPriceList;
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet(false);
            //try
            //{
            //    if (cmbSource.SelectedItem.Value == "1")
            //    {
            //        foreach (GridViewRow row in this.grdProspectDetailInfo.Columns)
            //        {  
            //            TextBox tb = row.FindControl("Update") as TextBox;
            //            tb.Text = string.Empty;
            //            tb.Enabled = false;
            //        }
            //    }

            //}
            //catch (Exception ex)
            //{

            //}
        }


        protected void cmbCustomer_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbCustomer.SelectedValue != "" && cmbCustomer.SelectedIndex != 0)
            {
                Set_Grid_Value_From_DataSet(false);
            }
            else
            {
                cmbCustomer.SelectedValue = "";
                cmbCustomer.SelectedIndex = 0;
                ajxmngr.Alert("Please Select Customer");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomer);
            }
        }
        private List<DropDownBindingClass> getStatusDropDown()
        {
            List<DropDownBindingClass> objStatusList = new List<DropDownBindingClass>();
            objStatusList.Add(new DropDownBindingClass() { ID = 1, Description = "Lead Active" });
            objStatusList.Add(new DropDownBindingClass() { ID = 2, Description = "Lead Follow UP" });
            objStatusList.Add(new DropDownBindingClass() { ID = 3, Description = "Do not call" });
            return objStatusList;
        }

        protected void grdProspectDetailInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdProspectDetailInfo_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                ((e.Item as GridEditableItem)[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox).TextChanged += new EventHandler(txtCityCode_TextChanged);

                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, ((e.Item as GridEditableItem)[grdProspectDetailInfo.Columns[11].UniqueName].Controls[0] as TextBox), HttpUtility.UrlEncode(grdProspectDetailInfo.Columns[11].UniqueName.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProspectDetailInfo.ID);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, ((e.Item as GridEditableItem)[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProspectDetailInfo_City.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProspectDetailInfo.ID);

                ((e.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox).TextChanged += new EventHandler(txtStationCode_TextChanged);

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MStation, ((e.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProspectDetailInfo_Station.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProspectDetailInfo.ID);

                ((e.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox).TextChanged += new EventHandler(txtAreaCode_TextChanged);

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, ((e.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProspectDetailInfo_Area.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProspectDetailInfo.ID);


            }
        }
        protected void txtCityCode_TextChanged(object sender, EventArgs e)
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            My_DataRow = null;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity,
                (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                HttpUtility.UrlEncode(pconst_grdProspectDetailInfo_City.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox));
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtAreaCode_TextChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            My_DataRow = null;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea,
                (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                HttpUtility.UrlEncode(pconst_grdProspectDetailInfo_Area.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox).Text = My_DataRow["City"].ToString();
            (varGridEditableItem[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox).Text = My_DataRow["Station"].ToString();
            (varGridEditableItem[pconst_grdProspectDetailInfo_State].Controls[0] as TextBox).Text = My_DataRow["CustomerTerritoryCode"].ToString();

            if ((varGridEditableItem[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox));
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtStationCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            My_DataRow = null;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MStation,
                (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                HttpUtility.UrlEncode(pconst_grdProspectDetailInfo_Station.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox));
            }
            else
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem["Station"].Controls[0] as TextBox));
            }

            ViewState["SearchComponentButtonClicked"] = false;


        }

        protected void grdProspectDetailInfo_SelectedIndexChanged(object source, GridSelectCommandEventArgs e)
        {
        }

        protected void grdProspectDetailInfo_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName))
            {
                if ( grdProspectDetailInfo.Items[e.Item.ItemIndex][pconst_grdProspectDetailInfo_Status].Text == "Lead Active")  
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit Not Allowed Status Is Lead Active.");
                    return;
                }
            }

            if ((grdProspectDetailInfo.EditItems.Count != 0) && (e.CommandName == RadGrid.EditCommandName))
            {
                e.Canceled = true;
                return;
            }

            if (e.CommandName == "Edit")// CommandName of LinkButton
            {
                ViewState["ProspectIDFromItemcommand"] = "";
                GridDataItem item = (GridDataItem)e.Item;
                string value = item["ProspectID"].Text; // access the value in column using 'UniqueName' of that column   
                ViewState["ProspectIDFromItemcommand"] = value;
            }
            if (e.CommandName == "RowClick")
            {
                if ((grdProspectDetailInfo.EditItems.Count != 0) || (grdProspectDetailInfo.MasterTableView.IsItemInserted == true))
                {
                    e.Canceled = true;
                    return;
                }
                if (e.Item.IsInEditMode == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProspectDetailInfo);

                }
            }

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Enable_Edit_Delete_Column"] = true;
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
                ViewState["SetReadOnlyColumn_Prospect"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Prospect"] = true;
                        grdProspectDetailInfo.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdProspectDetailInfo.EditItems.Count != 0 || grdProspectDetailInfo.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataTable SQL_MyDataSet_Detail_Information = new DataTable();
                    SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_ProspectInformation_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataTable SQL_MyDataSet_Detail_Information = new DataTable();
                SQL_MyDataSet_Detail_Information = (DataTable)ViewState["PP_ProspectInformation_DataSet"];
                ViewState["PP_ProspectInformation_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void lnkbtnviewAttempt_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varProspectID;
            //varProspectID = Convert.ToInt32((item["ProspectID"].Controls[0] as TextBox).Text);
            varProspectID=Convert.ToInt32(ViewState["ProspectIDFromItemcommand"] == null ? 0 : ViewState["ProspectIDFromItemcommand"]);
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_ProspectAttempts(" + varProspectID + ")", true);
        }


        protected void dsProspectStatus_Init(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsProspectStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ProspectStatus);
        }

        protected void dsPriceList_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPriceList, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProspectDetailInfo_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["SearchComponentButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdProspectDetailInfo_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity))
                {
                    txtCityCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_City].Controls[0] as TextBox), e);

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MStation))
                {
                    txtStationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Station].Controls[0] as TextBox), e);

                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea))
                {
                    txtAreaCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProspectDetailInfo_Area].Controls[0] as TextBox), e);

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {

                }


            }
        }
    }

    public class StatusClass
    {
        public int Status { get; set; }
        public string StatusStr { get; set; }
    }

    [Serializable]
    public class DropDownBindingClass
    {
        public int ID { get; set; }
        public string Description { get; set; }
    }
}
