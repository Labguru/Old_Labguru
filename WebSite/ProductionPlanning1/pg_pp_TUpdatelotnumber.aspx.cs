using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using Telerik.Web.UI;
using OfficeOpenXml.ConditionalFormatting;

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_pp_TUpdatelotnumber : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TComments = 0;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        const string pconst_grdTeethCouponDetail_Edit = "Edit";
        const string pconst_grdTeethCouponDetail_Delete = "Delete";
        const string pconst_grdTeethCouponDetail_AppliedCouponID = "AppliedCouponID";
        const string pconst_grdTeethCouponDetail_JobEntryID = "JobEntryID";
        const string pconst_grdTeethCouponDetail_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdTeethCouponDetail_JobEntryNo = "JobEntryNo";
        const string pconst_grdTeethCouponDetail_ProductID = "ProductID";
        const string pconst_grdTeethCouponDetail_ProductCode = "ProductCode";
        const string pconst_grdTeethCouponDetail_Product = "Product";
        const string pconst_grdTeethCouponDetail_JobDesignID = "JobDesignID";
        const string pconst_grdTeethCouponDetail_JobDesignCode = "JobDesignCode";
        const string pconst_grdTeethCouponDetail_JobDesign = "JobDesign";
        const string pconst_grdTeethCouponDetail_SelectedTeeth = "SelectedTeeth";
        const string pconst_grdTeethCouponDetail_CouponID = "CouponID";
        const string pconst_grdTeethCouponDetail_CouponDetailID = "CouponDetailID";
        const string pconst_grdTeethCouponDetail_Coupon = "Coupon";
        const string pconst_grdTeethCouponDetail_PerUnits = "PerUnits";
        const string pconst_grdTeethCouponDetail_Price = "Price";
        const string pconst_grdTeethCouponDetail_Discount = "Discount";
        const string pconst_grdTeethCouponDetail_FlatAmount = "FlatAmount";
        const string pconst_grdTeethCouponDetail_Rate = "Rate";
        const string pconst_grdTeethCouponDetail_Remark = "Remark";
        const string pconst_grdTeethCouponDetail_Createdby = "Createdby";
        const string pconst_grdTeethCouponDetail_CreationDate = "CreationDate";
        const string pconst_grdTeethCouponDetail_ModifyBy = "ModifyBy";
        const string pconst_grdTeethCouponDetail_ModificationDate = "ModificationDate";

        const int pconst_grdTeethCouponDetail_ColIndex_Edit = 0;
        const int pconst_grdTeethCouponDetail_ColIndex_Delete = 1;
        const int pconst_grdTeethCouponDetail_ColIndex_AppliedCouponID = 2;
        const int pconst_grdTeethCouponDetail_ColIndex_AppliedCoupon = 3;
        const int pconst_grdTeethCouponDetail_ColIndex_JobEntryID = 4;
        const int pconst_grdTeethCouponDetail_ColIndex_JobEntryReferenceID = 5;
        const int pconst_grdTeethCouponDetail_ColIndex_JobEntryNo = 6;
        const int pconst_grdTeethCouponDetail_ColIndex_ProductID = 7;
        const int pconst_grdTeethCouponDetail_ColIndex_ProductCode = 8;
        const int pconst_grdTeethCouponDetail_ColIndex_Product = 9;
        const int pconst_grdTeethCouponDetail_ColIndex_JobDesignID = 10;
        const int pconst_grdTeethCouponDetail_ColIndex_JobDesignCode = 11;
        const int pconst_grdTeethCouponDetail_ColIndex_JobDesign = 12;
        const int pconst_grdTeethCouponDetail_ColIndex_SelectedTeeth = 13;
        const int pconst_grdTeethCouponDetail_ColIndex_CouponID = 14;
        const int pconst_grdTeethCouponDetail_ColIndex_CouponDetailID = 15;
        const int pconst_grdTeethCouponDetail_ColIndex_Coupon = 16;
        const int pconst_grdTeethCouponDetail_ColIndex_PerUnits = 17;
        const int pconst_grdTeethCouponDetail_ColIndex_Price = 19;
        const int pconst_grdTeethCouponDetail_ColIndex_Discount = 20;
        const int pconst_grdTeethCouponDetail_ColIndex_FlatAmount = 21;
        const int pconst_grdTeethCouponDetail_ColIndex_Rate = 22;
        const int pconst_grdTeethCouponDetail_ColIndex_Remark = 23;
        const int pconst_grdTeethCouponDetail_ColIndex_Createdby = 24;
        const int pconst_grdTeethCouponDetail_ColIndex_CreationDate = 25;
        const int pconst_grdTeethCouponDetail_ColIndex_ModifyBy = 26;
        const int pconst_grdTeethCouponDetail_ColIndex_ModificationDate = 27;

        // int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_TJobEntry_AppliedCoupons = 0;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    ViewState["SoftwareSubcomponentID"] = Request.QueryString["SoftwareSubcomponentID"];
                    ViewState["GoodsReceiptID"] = Request.QueryString["GoodsReceiptID"];
                    ViewState["ReferenceID"] = Request.QueryString["ReferenceID"];
                    ViewState["ItemID"] = Request.QueryString["ItemID"];
                     
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Set_Edit_grdUpdatelotnumber"] = false;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdUpdatelotnumber);


                    ViewState["LotNumber_Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["LotNumber_Dataset_MySQLDataSet_org"] = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Copy();
                    grdUpdatelotnumber.DataSource = ViewState["LotNumber_Dataset_MySQLDataSet"];
                    grdUpdatelotnumber.DataBind();
                    btnUpdatelotnumber_Click(null, null);
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, hlnkHelp);
                    // Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {

                }
            }
        }

        //Search_Component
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Update Lot Number...
        protected void grdUpdatelotnumber_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_grdUpdatelotnumber"]) == true)
            {
                for (int i = 0; i < grdUpdatelotnumber.Items.Count; i++)
                {
                    grdUpdatelotnumber.Items[i].Edit = true;
                }
                ViewState["Set_Edit_grdUpdatelotnumber"] = false;
                grdUpdatelotnumber.Rebind();
            }
        }

        protected void grdUpdatelotnumber_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (Convert.ToInt32(ViewState["SoftwareSubcomponentID"]) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem))
                {
                    (item["SequenceNumber"].Controls[0] as RadNumericTextBox).Enabled = false;
                    (item["SequenceNumber"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;


                    (item["LotNo"].Controls[0] as TextBox).Enabled = false;
                    (item["LotNo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {

                    (item["SequenceNumber"].Controls[0] as RadNumericTextBox).Enabled = true;
                    (item["SequenceNumber"].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;


                    (item["LotNo"].Controls[0] as TextBox).Enabled = true;
                    (item["LotNo"].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }

            }


            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdUpdatelotnumber, e, BL_Common.Common.Enum_SoftwareComponent.Finance);
        }

        protected void grdUpdatelotnumber_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUpdatelotnumber.DataSource = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0];
            }
        }

        protected void btnUpdatelotnumber_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ViewState["Set_Edit_grdUpdatelotnumber"] = true;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet Dataset_MySQL_DataSet = new DataSet();
                Dataset_MySQL_DataSet = objWS_MaterialManagement.LotNumber_Barcode(
                Convert.ToInt32(ViewState["SoftwareSubcomponentID"]), Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"]), Convert.ToInt32(ViewState["ItemID"]));
                grdUpdatelotnumber.DataSource = Dataset_MySQL_DataSet;
                grdUpdatelotnumber.DataBind();
                ViewState["LotNumber_Dataset_MySQLDataSet"] = Dataset_MySQL_DataSet;

                for (int i = 0; i < Dataset_MySQL_DataSet.Tables[0].Rows.Count; i++)
                {
                    if (((Dataset_MySQL_DataSet.Tables[0].Rows[i]["LotNoExpiryDate"]).ToString() == "") ||
                        (Convert.ToDateTime((Dataset_MySQL_DataSet.Tables[0].Rows[i]["LotNoExpiryDate"])) == objLogin_Information.NullDate))
                        (Dataset_MySQL_DataSet.Tables[0].Rows[i]["LotNoExpiryDate"]) = System.DBNull.Value;

                    if (((Dataset_MySQL_DataSet.Tables[0].Rows[i]["ManufacturingDate"]).ToString() == "") ||
                       (Convert.ToDateTime((Dataset_MySQL_DataSet.Tables[0].Rows[i]["ManufacturingDate"])) == objLogin_Information.NullDate))
                        (Dataset_MySQL_DataSet.Tables[0].Rows[i]["ManufacturingDate"]) = System.DBNull.Value;
                }

                if (Dataset_MySQL_DataSet.Tables[0].Rows.Count > 0)
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUpdatelotnumber);
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdatelotNumberdetail);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        protected void btnUpdatelotNumberdetail_Click(object sender, EventArgs e)
        {
            try
            {
                if ((Update_Into_Detail_DataSet_LotNumber() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    objWS_MaterialManagement.Update_LotItemBarCode_Information((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet), 5006, Convert.ToInt32(ViewState["GoodsReceiptID"]), Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"])
                        );
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdatelotNumberdetail);
                    ajxmngr.Alert("Information update successfuly.");
                    btnUpdatelotnumber_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_LotNumber()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet(); BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet);
                for (int i = 0; i < grdUpdatelotnumber.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNo"] = (grdUpdatelotnumber.Items[i]["LotNo"].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LotNoExpiryDate"] = (grdUpdatelotnumber.Items[i]["LotNoExpiryDate"].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdUpdatelotnumber.Items[i]["LotNoExpiryDate"].Controls[0] as RadDatePicker).SelectedDate;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNumber"] = (grdUpdatelotnumber.Items[i]["SequenceNumber"].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdUpdatelotnumber.Items[i]["SequenceNumber"].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ManufacturingDate"] = (grdUpdatelotnumber.Items[i]["ManufacturingDate"].Controls[0] as RadDatePicker).SelectedDate == null ? objLogin_Information.NullDate : (grdUpdatelotnumber.Items[i]["ManufacturingDate"].Controls[0] as RadDatePicker).SelectedDate;
                    
                }
                ViewState["LotNumber_Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        #endregion

        protected void chkSetLotNumber_CheckedChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(ViewState["SoftwareSubcomponentID"]) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem))
            {
                txtLotNumber.Text = "";
                txtSequence.Text = "";
                txtLotNumber.ReadOnly = true;
                txtSequence.ReadOnly = true;
            }
            else
            {
                if (chkSetLotNumber.Checked == true)
                {
                    txtLotNumber.ReadOnly = false;
                    txtSequence.ReadOnly = false;
                    dtpSelectAll.Enabled = true;
                    dtpMfgDate.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLotNumber);
                }
                else
                {
                    txtLotNumber.ReadOnly = true;
                    txtLotNumber.Text = "";
                    txtSequence.Text = "";
                    dtpSelectAll.Enabled = false;
                    dtpSelectAll.SelectedDate = null;
                    dtpMfgDate.Enabled = false;
                    dtpMfgDate.SelectedDate = null;
                }
            }
        }

        protected void btnok_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (chkSetLotNumber.Checked == true && txtLotNumber.Text == "")
            //{
            //    ajxmngr.Alert("Please Provide Lot Number.");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLotNumber);
            //}
            //else
            //{
            for (int i = 0; i < (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows.Count; i++)
            {
                ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["LotNo"]) = txtLotNumber.Text;
                ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["SequenceNumber"]) = txtSequence.Text == "" ? "0" : txtSequence.Text;
                if (dtpSelectAll.SelectedDate != null)
                    ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["LotNoExpiryDate"]) = dtpSelectAll.SelectedDate;
                else
                    ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["LotNoExpiryDate"]) = System.DBNull.Value;
                if (dtpMfgDate.SelectedDate != null)
                    ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["ManufacturingDate"]) = dtpMfgDate.SelectedDate;
                else
                    ((ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet).Tables[0].Rows[i]["ManufacturingDate"]) = System.DBNull.Value;
            }
            grdUpdatelotnumber.DataSource = (ViewState["LotNumber_Dataset_MySQLDataSet"] as DataSet);
            grdUpdatelotnumber.DataBind();
            //}
        }
    }
}
