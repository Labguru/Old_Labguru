using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.LinkForms
{
    public partial class PP_MProduct_Digital_Model: System.Web.UI.Page
    {

        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdMProduct_Digital_Model_Edit = "Edit";
        const string pconst_grdMProduct_Digital_Model_Delete = "Delete";
        const string pconst_grdMProduct_Digital_Model_ModelID = "ModelID";
        const string pconst_grdMProduct_Digital_Model_ProductID = "ProductID";
        const string pconst_grdMProduct_Digital_Model_ProductCode = "ProductCode#";
        const string pconst_grdMProduct_Digital_Model_Product = "Product";
        const string pconst_grdMProduct_Digital_Model_Remark = "Remark";
        const string pconst_grdMProduct_Digital_Model_Createdby = "Createdby";
        const string pconst_grdMProduct_Digital_Model_CreationDate = "CreationDate";

        const int pconst_grdMProduct_Digital_Model_ColIndex_Edit = 0;
        const int pconst_grdMProduct_Digital_Model_ColIndex_Delete = 1;
        const int pconst_grdMProduct_Digital_Model_ColIndex_ModelID = 2;
        const int pconst_grdMProduct_Digital_Model_ColIndex_ProductID = 3;
        const int pconst_grdMProduct_Digital_Model_ColIndex_ProductCode = 4;
        const int pconst_grdMProduct_Digital_Model_ColIndex_Product = 5;
        const int pconst_grdMProduct_Digital_Model_ColIndex_Remark = 6;
        const int pconst_grdMProduct_Digital_Model_ColIndex_CreatedBy = 7;
        const int pconst_grdMProduct_Digital_Model_ColIndex_CreationDate = 8;



        #endregion

        #region grdMProduct_Digital_Model_code

        //------------------------------------------------------------------grdMProduct_Digital_Model_code----------------------------//
        protected void grdMProduct_Digital_Model_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdMProduct_Digital_Model.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdMProduct_Digital_Model, (ViewState["MProduct_Digital_Model_DataSet"] as DataSet).Tables[0], pconst_grdMProduct_Digital_Model_Edit, pconst_grdMProduct_Digital_Model_Delete, i);
                }
                ViewState["Edit_Delete_Column"] = false;
            }
        }

        protected void grdMProduct_Digital_Model_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdMProduct_Digital_Model.DataSource = (ViewState["MProduct_Digital_Model_DataSet"] as DataSet);
            }
        }

        protected void grdMProduct_Digital_Model_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMProduct_Digital_Model, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdMProduct_Digital_Model, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);




            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdMProduct_Digital_Model_Product].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdMProduct_Digital_Model_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                if ((item[pconst_grdMProduct_Digital_Model_ProductID].Controls[0] as RadNumericTextBox).Text != "" && (item[pconst_grdMProduct_Digital_Model_ProductID].Controls[0] as RadNumericTextBox).Text != "0")
                {
                    // (item[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox).Enabled = false;
                    // (item[pconst_grdMProduct_Digital_Model_ProductID].Controls[0] as RadNumericTextBox).Enabled = false;
                    (item[pconst_grdMProduct_Digital_Model_Product].Controls[0] as TextBox).Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdMProduct_Digital_Model_Product].Controls[0] as TextBox));
                }



                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdMProduct_Digital_Model, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox), (item[pconst_grdMProduct_Digital_Model_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdMProduct_Digital_Model, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox), (item[pconst_grdMProduct_Digital_Model_Remark].Controls[0] as TextBox));
                }

            }
        }

        protected void grdMProduct_Digital_Model_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
           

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
                ViewState["MProduct_Digital_Model_DataSet"] = null;
                ViewState["MProduct_Digital_Model_DataSet"] = (ViewState["MProduct_Digital_Model_DataSet"] as DataSet).Copy();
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
                        grdMProduct_Digital_Model.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MProduct_Digital_Model_DataSet"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {

                    if (grdMProduct_Digital_Model.EditItems.Count != 0 || grdMProduct_Digital_Model.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdMProduct_Digital_Model.Rebind();
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MProduct_Digital_Model_DataSet"];
                ViewState["MProduct_Digital_Model_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        void txtgrdProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;


            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
            //    (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(), false,
            //    Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdMProduct_Digital_Model_ProductCode.ToString()), out My_DataRow);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, 
              (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdMProduct_Digital_Model_ProductCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdMProduct_Digital_Model_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdMProduct_Digital_Model_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdMProduct_Digital_Model_ProductID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdMProduct_Digital_Model_Remark].Controls[0] as RadDatePicker));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox));

            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MProduct_Digital_Model_DataSet"];

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdMProduct_Digital_Model.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdMProduct_Digital_Model.ID)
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
                                if (e.Item.OwnerGridID == grdMProduct_Digital_Model.ID)
                                {
                                    DataSet_Row["Delete"] = false;
                                    DataSet_Row["Edit"] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                }
                                ViewState["MProduct_Digital_Model_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdMProduct_Digital_Model.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdMProduct_Digital_Model.ID)
                                {
                                    DataSet_Row["Edit"] = true;
                                }
                                ViewState["MProduct_Digital_Model_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdMProduct_Digital_Model.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MProduct_Digital_Model_DataSet"];
                    if (e.Item.OwnerGridID == grdMProduct_Digital_Model.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["MProduct_Digital_Model_DataSet"] = SQL_MyDataSet_Detail_Information;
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

                if (varColumnUniqueName == pconst_grdMProduct_Digital_Model_ProductCode)
                {
                    ajxmngr.Alert("Please Provide Product.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdMProduct_Digital_Model, varItemIndex, pconst_grdMProduct_Digital_Model_ProductCode, false);

                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMProduct_Digital_Model);
            }
        }

        protected void grdMProduct_Digital_Model_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdMProduct_Digital_Model_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdProductCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdMProduct_Digital_Model_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdMProduct_Digital_Model.ID);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MProduct_Digital_Model_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdMProduct_Digital_Model, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
               
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdMProduct_Digital_Model, (ViewState["MProduct_Digital_Model_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Integer, pconst_grdMProduct_Digital_Model_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdMProduct_Digital_Model_ColIndex_ProductID) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdMProduct_Digital_Model_Row"];

            ViewState["ImageButtonClicked"] = true;
            string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
            if (e1 != null && varGridSearchComponent[2] == "grdMProduct_Digital_Model")
            {
                txtgrdProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox), e);
            }

        }



        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {


                try
                {
                  
                    ViewState["Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode, txtProductCode.ID, imgbtnProductCode.ID, "", 0, "");
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    SetGrid();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }

        }

        private void SetGrid()
        {
           
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
          
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_InformationPP_MProduct_Digital_Model(Convert.ToString(hdfProductID.Value) == "" ? 0 : Convert.ToInt32(hdfProductID.Value));

            if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables.Count > 0)
            {

                ViewState["MProduct_Digital_Model_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["MProduct_Digital_Model_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdMProduct_Digital_Model.DataSource = (DataSet)ViewState["MProduct_Digital_Model_DataSet"];
                grdMProduct_Digital_Model.DataBind();
            }
            else
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdMProduct_Digital_Model);
                ViewState["MProduct_Digital_Model_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                grdMProduct_Digital_Model.DataSource = SQL_MyDataSet_Detail_Information;
                grdMProduct_Digital_Model.DataBind();

            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);


            btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_tOther_E_D);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_Customer:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdMProduct_Digital_Model.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdMProduct_Digital_Model_Row"];


                                                    if (varSearchComponent[2].ToString() == pconst_grdMProduct_Digital_Model_ProductCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_ProductID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_Product].Controls[0] as TextBox);
                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_ProductID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_ProductCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdMProduct_Digital_Model_Remark].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }

                                            }
                                            if (varSearchComponent[2].ToString() == txtProductCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfProductID);
                                                varControlArrayList.Add(txtProductCode);
                                                varControlArrayList.Add(txtProduct);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                SetGrid();
                                            }

                                        }
                                        Session["grdMProduct_Digital_Model_Row"] = null;
                                        break;
                                }
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varID = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    try
                    {

                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            varID = objWS_ProductionPlanning.Save_Detail_Information_PP_MProduct_Digital_Model(objLogin_Information.LoginUserID, (ViewState["MProduct_Digital_Model_DataSet"] as DataSet));

                            if (varID == 0)
                            {

                                SetGrid();
                                ajxmngr.Alert("Record Saved Successfully");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
                else
                {
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }

        }


        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_Customer,
            //    txtProductCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow,
            //    txtProductCode.Text.Trim(),"0","0");
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow);

            hdfProductID.Value = My_DataRow["ID"].ToString();
            txtProductCode.Text = My_DataRow["Code"].ToString();
            txtProduct.Text = My_DataRow["Description"].ToString();
            SetGrid();
            ViewState["ImageButtonClicked"] = false;
        }

        protected void imgbtnProductCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductCode_TextChanged(sender, e);
        }





 


    }
}











