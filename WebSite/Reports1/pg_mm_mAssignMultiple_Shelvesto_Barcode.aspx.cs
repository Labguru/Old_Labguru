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
    public partial class pg_mm_mAssignMultiple_Shelvesto_Barcode : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_MCityGroup = 0;
        const byte pconstDataSet_Table_PP_MCityGroupDetail = 0;

        const string pconst_grdAssignMultipleShalves_Edit = "Edit";
        const string pconst_grdAssignMultipleShalves_Delete = "Delete";
        const string pconst_grdAssignMultipleShalves_BarcodeshelvesID = "BarcodeshelvesID";
        const string pconst_grdAssignMultipleShalves_Units = "Units#";
        const string pconst_grdAssignMultipleShalves_ShalvesID = "ShelvesID#";
        const string pconst_grdAssignMultipleShalves_Remark = "Remark";
        const string pconst_grdAssignMultipleShalves_Createdby = "Createdby";
        const string pconst_grdAssignMultipleShalves_CreationDate = "CreationDate";
        const string pconst_grdAssignMultipleShalves_ModifyBy = "ModifyBy";
        const string pconst_grdAssignMultipleShalves_ModificationDate = "ModificationDate";

        ////*** Changes required grid column index constants
        const int pconst_grdAssignMultipleShalves_ColIndex_Edit = 0;
        const int pconst_grdAssignMultipleShalves_ColIndex_Delete = 1;
        const int pconst_grdAssignMultipleShalves_ColIndex_BarcodeshelvesID = 2;
        const int pconst_grdAssignMultipleShalves_ColIndex_Units = 3;
        const int pconst_grdAssignMultipleShalves_ColIndex_ShalvesID = 4;
        const int pconst_grdAssignMultipleShalves_ColIndex_City_Name = 5;
        const int pconst_grdAssignMultipleShalves_ColIndex_Remark = 6;
        const int pconst_grdAssignMultipleShalves_ColIndex_Createdby = 7;
        const int pconst_grdAssignMultipleShalves_ColIndex_CreationDate = 8;
        const int pconst_grdAssignMultipleShalves_ColIndex_ModifyBy = 9;
        const int pconst_grdAssignMultipleShalves_ColIndex_ModificationDate = 10;
        #endregion

        protected void dsShelves_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsShelves, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.MM_MStorageSection_New, Convert.ToInt32(Session["PageOUID"]), 0);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    ViewState["BarcodeNo"] = Request.QueryString["BarcodeNo"];
                    ViewState["BarcodeID"] = Request.QueryString["BarcodeID"];
                    ViewState["BarcodeDetailID"] = Request.QueryString["BarcodeDetailID"];
                    Session["OrganizationUnitID"] = Request.QueryString["OrganizationUnitID"];
                    ViewState["UnAssignUnits"] = Request.QueryString["UnAssignUnits"];
                    Session["PageOUID"] = Request.QueryString["PageOUID"];
                    txtUnits.Text = ViewState["UnAssignUnits"].ToString();
                    ViewState["PP_MCityGroup_Screen_Initial_Information"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["BarcodeshelvesID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAssignMultipleShalves);
                    ViewState["MM_MAssignMultipleShalvesDetail"] = SQL_MyDataSet_Detail_Information;
                    grdAssignMultipleShalves.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAssignMultipleShalves.DataBind();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();                   
                    bool varIsExist = false;
                    varIsExist = new BL_Common.Form_Common_Method().fn_check_ShelvesExist
                            (
                            Convert.ToString(ViewState["BarcodeNo"]),
                            Convert.ToInt32(ViewState["BarcodeID"]),
                            Convert.ToInt32(ViewState["BarcodeDetailID"]),
                            Convert.ToInt32(Session["OrganizationUnitID"])
                            );
                    if (varIsExist)
                    {
                        ajxmngr.Alert("Shelves already Assign for this " + Convert.ToString(ViewState["BarcodeNo"]) + " kindly Get Detail on Main Page.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignMultipleShalves);
                        btnSave.Enabled = false;
                    }
                    else
                    {
                        btnSave.Enabled = true;
                    }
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
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = ViewState["MM_MAssignMultipleShalvesDetail"] as DataSet;
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssignMultipleShalves, false) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignMultipleShalves);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_MAssignMultipleShalvesDetail"] as DataSet).Tables[0], "Units", pconst_grdAssignMultipleShalves_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignMultipleShalves);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAssignMultipleShalves, (ViewState["MM_MAssignMultipleShalvesDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAssignMultipleShalves_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAssignMultipleShalves_ColIndex_ShalvesID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignMultipleShalves);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataTable table;
                table = SQL_MyDataSet_Detail_Information.Tables[0];
                object sumObject;
                sumObject = table.Compute("Sum(Units)", "Delete=false");
                if (Convert.ToDecimal(sumObject) != Convert.ToDecimal(txtUnits.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtUnits.Text)))
                {
                    ajxmngr.Alert("Total Of Units And Assigned Units Should be Equal");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignMultipleShalves);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((ViewState["MM_MAssignMultipleShalvesDetail"] as DataSet).Tables[0].Rows.Count <= 1)
                {
                    ajxmngr.Alert("Atleast two Shelves Required For multiple shelves assign to barcode");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignMultipleShalves);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varError_Number = 0;
                    try
                    {
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        varError_Number = objWS_ProductionPlanning.AssignMultiple_Save_Update
                        ((DataSet)ViewState["MM_MAssignMultipleShalvesDetail"], Convert.ToString(ViewState["BarcodeNo"]), Convert.ToInt32(ViewState["BarcodeID"]),
                        Convert.ToInt32(ViewState["BarcodeDetailID"]), Convert.ToInt32(Session["OrganizationUnitID"]), Convert.ToInt32(ViewState["UnAssignUnits"]), objLogin_Information.LoginUserID);

                        if (varError_Number == 0)
                        {
                            lblMessage.Text = ("Record Save Successfully");
                            ajxmngr.Alert("Record Save Successfully");
                            btnSave.Enabled = false;
                            //(ViewState["MM_MAssignMultipleShalvesDetail"] as DataSet).Tables[0].Rows.Clear();
                            //grdAssignMultipleShalves.DataSource = (ViewState["MM_MAssignMultipleShalvesDetail"] as DataSet).Tables[0];
                            //grdAssignMultipleShalves.VirtualItemCount = (ViewState["MM_MAssignMultipleShalvesDetail"] as DataSet).Tables[0].Rows.Count;
                            //grdAssignMultipleShalves.CurrentPageIndex = 0;
                            //grdAssignMultipleShalves.Rebind();
                        }
                    }
                    catch (Exception ex)
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;

                    }
                }
            }
        }
        protected void grdAssignMultipleShalves_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdAssignMultipleShalves.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAssignMultipleShalves, (ViewState["MM_MAssignMultipleShalvesDetail"] as DataSet).Tables[pconstDataSet_Table_PP_MCityGroupDetail], pconst_grdAssignMultipleShalves_Edit, pconst_grdAssignMultipleShalves_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdAssignMultipleShalves, pconst_grdAssignMultipleShalves_CreationDate, pconst_grdAssignMultipleShalves_ModificationDate);
        }


        //Grid New Code
        protected void grdAssignMultipleShalves_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssignMultipleShalves.DataSource = (DataSet)ViewState["MM_MAssignMultipleShalvesDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAssignMultipleShalves_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssignMultipleShalves, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssignMultipleShalves, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdAssignMultipleShalves_Units].Controls[0] as RadNumericTextBox));

                (item[pconst_grdAssignMultipleShalves_ShalvesID].Controls[0] as RadComboBox).Filter = RadComboBoxFilter.Contains;

                (item[pconst_grdAssignMultipleShalves_Units].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                (item[pconst_grdAssignMultipleShalves_Units].Controls[0] as RadNumericTextBox).MinValue = 1;
            }
        }

        //Grid New Code

        protected void grdAssignMultipleShalves_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = e.Item as GridEditableItem;

                Session["grdAssignMultipleShalves_Row"] = e;
            }
        }

        //Grid New Code
        protected void grdAssignMultipleShalves_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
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
                ViewState["MM_MAssignMultipleShalvesDetail"] = null;
                ViewState["MM_MAssignMultipleShalvesDetail"] = (ViewState["MM_MAssignMultipleShalvesDetail_Original"] as DataSet).Copy();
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
                }

                if ((e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (grdAssignMultipleShalves.EditItems.Count != 0 || (grdAssignMultipleShalves.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }

            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAssignMultipleShalves_ShalvesID)
                {
                    ajxmngr.Alert("Please Select Shelves.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAssignMultipleShalves, varItemIndex, pconst_grdAssignMultipleShalves_ShalvesID);
                }
                if (varColumnUniqueName == pconst_grdAssignMultipleShalves_Units)
                {
                    ajxmngr.Alert("Please Provide Units.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAssignMultipleShalves, varItemIndex, pconst_grdAssignMultipleShalves_Units);
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignMultipleShalves);
                ajxmngr.Alert(ex.Message);
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MAssignMultipleShalvesDetail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCityGroupDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCityGroupDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdAssignMultipleShalves_Delete] = false;
                                DataSet_Row[pconst_grdAssignMultipleShalves_BarcodeshelvesID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCityGroupDetail].Rows.Add(DataSet_Row);

                                ViewState["MM_MAssignMultipleShalvesDetail"] = SQL_MyDataSet_Detail_Information;
                                grdAssignMultipleShalves.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCityGroupDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAssignMultipleShalves_Edit] = true;
                                ViewState["MM_MAssignMultipleShalvesDetail"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAssignMultipleShalves.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MAssignMultipleShalvesDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCityGroupDetail].Rows[e.Item.ItemIndex][pconst_grdAssignMultipleShalves_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCityGroupDetail].Rows[e.Item.ItemIndex][pconst_grdAssignMultipleShalves_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCityGroupDetail].Rows[e.Item.ItemIndex][pconst_grdAssignMultipleShalves_Delete].ToString()));
                    ViewState["MM_MAssignMultipleShalvesDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            //Exit
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
    }
}
