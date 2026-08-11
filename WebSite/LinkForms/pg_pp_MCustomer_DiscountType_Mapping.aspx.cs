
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

namespace DentaSoft.LinkForms
{
    public partial class pg_pp_MCustomer_DiscountType_Mapping : System.Web.UI.Page
    {
        //Rupesh test1
        #region Varibles_Declaration

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const byte pconstDataSet_Table_PP_MCustomer_Discount_Mapping = 0;

        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_Edit = "Edit";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_Delete = "Delete";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_IsDeactivate = "IsDeactivate";

        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscountID = "ProductDiscountID";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductID = "ProductID#";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode = "ProductCode";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_Product = "Product";
        //const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_ParentPriceListID = "ParentPriceListID#";
        //const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceListCode = "PriceListCode";
        //const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceList = "PriceList";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount = "ProductDiscount#";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate = "FromDate#";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_ToDate = "ToDate#";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_Remark = "Remark";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_Createdby = "Createdby";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_CreationDate = "CreationDate";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_Modificationby = "Modificationby";
        const string pconst_grdCustomer_ProductDiscountTypeMappingDetail_ModificationDate = "ModificationDate";

        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_Edit = 0;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_Delete = 1;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_IsDeactivate = 2;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_ProductDiscountID = 3;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_ProductID = 4;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_ProductCode = 5;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_Product = 6;

        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_ProductDiscount = 7;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_FromDate = 8;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_ToDate = 9;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_Createdby = 10;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_CreationDate = 11;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_Modificationby = 12;
        const int pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_ModificationDate = 13;




      

        const string pconst_grdCustomer_DiscountTypeMapping_Edit = "Edit";
        const string pconst_grdCustomer_DiscountTypeMapping_Delete = "Delete";
        const string pconst_grdCustomer_DiscountTypeMapping_IsDeactivate = "IsDeactivate";
        const string pconst_grdCustomer_DiscountTypeMapping_DiscountTypeMappingID = "DiscountTypeMappingID";
        const string pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID = "DiscountTypeID#";
        const string pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID_new = "DiscountTypeID";

        const string pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount = "CustomerDiscount"; 
        const string pconst_grdCustomer_DiscountTypeMapping_FromDate = "FromDate#";
        const string pconst_grdCustomer_DiscountTypeMapping_ToDate = "ToDate#";

        const string pconst_grdCustomer_DiscountTypeMapping_Remark = "Remark";
        const string pconst_grdCustomer_DiscountTypeMapping_Createdby = "Createdby";
        const string pconst_grdCustomer_DiscountTypeMapping_CreationDate = "CreationDate";
        const string pconst_grdCustomer_DiscountTypeMapping_Modificationby = "Modificationby";
        const string pconst_grdCustomer_DiscountTypeMapping_ModificationDate = "ModificationDate";

        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_Edit = 0;
        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_Delete = 1;
        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_IsDeactivate = 2;

        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_DiscountTypeMappingID = 3;
        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_DiscountTypeID = 4;
        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_CustomerDiscount = 5;

        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_FromDate = 6;

        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_ToDate = 7;
        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_Createdby = 8;
        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_CreationDate = 9;
        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_Modificationby = 10;
        const int pconst_grdCustomer_DiscountTypeMapping_ColIndex_ModificationDate = 11;


        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DateTime varOldFromDate = objLogin_Information.NullDate;
            DateTime varFromDate = objLogin_Information.NullDate;
            DateTime varToDate = objLogin_Information.NullDate;
            int varCustomerDiscountID = 0;

           if (Convert.ToInt32(ViewState["DiscountID"]) == 2)
            {
                try
                {
                    DataSet SQL_MyDataSet_Detail_Information;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["ProductDiscountTypeMappingDetail"];

                    int varProductDiscountID = 0;


                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {

                        int maxvarProductDiscountID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Compute("max([ProductDiscountID])", string.Empty));
                        var res = from row in SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable()
                                  where row.Field<bool>("Delete") == true
                                  select row;


                        foreach (DataRow row in res)
                        {

                            varFromDate = row.Field<DateTime>("FromDate");
                            varToDate = row.Field<DateTime>("ToDate");
                            varProductDiscountID = row.Field<int>("ProductDiscountID");

                            if (maxvarProductDiscountID != varCustomerDiscountID)
                            {
                                ajxmngr.Alert("Allow To Delete Last Record Only.");
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            string ValidationMessage = new BL_Common.Form_Common_Method().fn_CustomerDiscount_Valiadtion
                                       (Convert.ToInt32(ViewState["CustomerID"]), varFromDate, varToDate, 2, 0);

                            if (ValidationMessage != "")
                            {
                                //e.Canceled = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                        }

                        //if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdCustomer_ProductDiscountTypeMappingDetail, false) == false)
                        //{
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                        //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["ProductDiscountTypeMappingDetail"] as DataSet).Tables[0], pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode, pconst_grdCustomer_ProductDiscountTypeMappingDetail_Delete, false) == false)
                        //{
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCustomer_ProductDiscountTypeMappingDetail, (ViewState["ProductDiscountTypeMappingDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                            pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_IsDeactivate,pconst_grdCustomer_ProductDiscountTypeMappingDetail_ColIndex_ProductID) == false)
                        {
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                        //DateTime varOldFromDate = objLogin_Information.NullDate;
                        //DateTime varFromDate = objLogin_Information.NullDate;
                        int varProductID = 0;


                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                           

                            if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) >
                           Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]))
                            {

                                ajxmngr.Alert("To Date shound not be less than From Date");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_ToDate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                            }
                         //   if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) <
                         //Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]))
                         //   {

                         //       ajxmngr.Alert("To Date shound not be less than From Date");
                         //       BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_ToDate, true);
                         //       return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                         //   }


                            if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscount"]) > 100)
                            {
                                //(DS_ProductDiscountTypeMappingDetail.Tables[0].Rows[i]["ProductDiscount"] as TextBox).Text = "";
                                //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount].Controls[0] as TextBox).Enabled = false;
                                ajxmngr.Alert("Product Discount Should not more than 100 ");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            varOldFromDate = varFromDate;
                            varFromDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"].ToString());
                            varToDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"].ToString());


                            DateTime varselectedFromDate = DateTime.ParseExact(ViewState["selectedFromDate"].ToString(), "dd-MM-yyyy", null);
                            DateTime varselectedToDate = DateTime.ParseExact(ViewState["selectedToDate"].ToString(), "dd-MM-yyyy", null);

                            //if (varselectedFromDate < varFromDate && varselectedToDate > varToDate)
                            //if (varselectedFromDate > varFromDate) R
                            //if (varselectedFromDate > varFromDate && varselectedToDate < varToDate)
                            if (varselectedFromDate.Date > varFromDate.Date)
                            {
                                ajxmngr.Alert("Please Provide  From Date Between Selected Row Date Range");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            if (varselectedToDate.Date < varToDate.Date)
                            {
                                ajxmngr.Alert("Please Provide  From Date Between Selected Row Date Range");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }



                            varProductID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"].ToString());

                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"].ToString() != "")
                            {


                                DataTable dt = SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.ToTable(true, "ProductID");

                                //for (int k = 0; k < dt.Rows.Count; k++)
                                //{
                                //    var List = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = '" + varProductID.ToString() + "'").ToList();
                                //}

                                var List = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = '" + varProductID.ToString() + "'").ToList();
                                for (int r = 0; r < List.Count(); r++)
                                {
                                    //List

                                    // int Count= dt.Select("ToDate > '" + varFromDate.ToShortDateString() + "'").ToList().Count();
                                    //if (Count > 0)
                                    //{
                                    //    ajxmngr.Alert("Cannot provide From Date Date Less than Previous From Date Date records.");
                                    //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //}
                                }

                            }



                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"].ToString() != "")
                            {
                                //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountID"].ToString() == "0" && varFromDate.Date < objLogin_Information.ServerDate.Date)
                                //{
                                //    ajxmngr.Alert("From Date Cannot be less than Server Date");
                                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //}
                                //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountID"].ToString() != "0" && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true
                                //    && varFromDate.Date < objLogin_Information.ServerDate.Date
                                //    && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"].ToString()) == "")
                                //{
                                //    ajxmngr.Alert(" From Date Cannot be less than Server Date");
                                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //}
                            }
                            else
                            {
                                ajxmngr.Alert("Please Provide  From Date");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountID"]) == 0 && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomer_ProductDiscountTypeMappingDetail_Delete].ToString()) == false)
                            {
                                //DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductDiscountID <> 0  and  FromDate > '" + varFromDate.ToShortDateString() + "'");
                                //if (dr != null && dr.Length > 0)
                                //{
                                //    ajxmngr.Alert("Cannot provide From Date Date Less than Previous From Date Date records.");
                                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //}
                            }
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountID"]) != 0 &&
                                Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomer_ProductDiscountTypeMappingDetail_Edit].ToString()) == true
                              )
                            {
                                //DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Edit = 'false'   and  ToDate > '" + varFromDate.ToShortDateString() + "'");
                                //if (dr != null && dr.Length > 0)
                                //{
                                //    ajxmngr.Alert("Cannot provide From Date Date Less than Previous From Date Date records.");
                                //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                //}
                            }
                            //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) != System.DBNull.Value && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomer_ProductDiscountTypeMappingDetail_Delete].ToString()) == true)
                            //{
                            //    ajxmngr.Alert("Cannot Delete Previous Record.");
                            //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}




                            //if (i != 0 && varFromDate.Date < varOldFromDate.Date)
                            //{
                            //    ajxmngr.Alert(" From Date Sequence in a grid is not proper.");
                            //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, true);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}
                            string ValidationMessage = new BL_Common.Form_Common_Method().Fn_CheckDiscountPercentage_Product
                                (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]),
                                Convert.ToDouble(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscount"]));
                            if (ValidationMessage != "")
                            {
                                ajxmngr.Alert(ValidationMessage);
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, i, pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                catch (Exception es)
                {
                    ajxmngr.Alert(es.Message);
                }
                finally
                {
                    objLogin_Information = null;
                }

            }
            else if (Convert.ToInt32(ViewState["DiscountID"]) == 3)
            {
                DateTime dt = new DateTime();
                string ValidationMessage = new BL_Common.Form_Common_Method().fn_CustomerDiscount_Valiadtion
                           (Convert.ToInt32(ViewState["CustomerID"]), dt, dt, 2, 0);

                if (ValidationMessage != "")
                {
                    ajxmngr.Alert(ValidationMessage);
                    txtCustomer.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }





            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion  
        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
               if (Convert.ToInt32(ViewState["DiscountID"]) == 2)
                {
                    if (varFromPageLoad == true)
                    {
                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomer_ProductDiscountTypeMappingDetail);
                        ViewState["ProductDiscountTypeMappingDetail"] = SQL_MyDataSet_Detail_Information;
                        Session["PP_ProductDiscountTypeMappingDetail_Orignal"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else if (varFromClearScreen == true)
                    {
                        (ViewState["ProductDiscountTypeMappingDetail"] as DataSet).Tables[0].Rows.Clear();
                        Session["PP_ProductDiscountTypeMappingDetail_Orignal"] = (ViewState["ProductDiscountTypeMappingDetail"] as DataSet).Copy();
                    }
                    else
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Customer_Search_Discount_Information(Convert.ToInt32(ViewState["CustomerID"]),
                                                        Convert.ToInt32(ViewState["DiscountTypeMappingID"].ToString()==""?"0": ViewState["DiscountTypeMappingID"]),
                                                        Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value),
                                                        Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), chkshowcurrent.Checked);

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                        {
                            ViewState["ProductDiscountTypeMappingDetail"] = SQL_MyDataSet_Detail_Information;
                            Session["PP_ProductDiscountTypeMappingDetail_Orignal"] = SQL_MyDataSet_Detail_Information.Copy();
                        }
                        else
                        {
                            ViewState["ProductDiscountTypeMappingDetail"] = SQL_MyDataSet_Detail_Information;
                            Session["PP_ProductDiscountTypeMappingDetail_Orignal"] = SQL_MyDataSet_Detail_Information.Copy();
                            ajxmngr.Alert("No Record Found.");
                        }
                    }
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, bool varFromClearScreen)
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

              if (Convert.ToInt32(ViewState["DiscountID"]) == 2)
                    {
                        BL_Common.Grid_Common_Function.Clear_Grid(grdCustomer_ProductDiscountTypeMappingDetail);
                        grdCustomer_ProductDiscountTypeMappingDetail.DataSource = (DataSet)ViewState["ProductDiscountTypeMappingDetail"];
                        grdCustomer_ProductDiscountTypeMappingDetail.DataBind();
                        Sql_MyDataSet = (DataSet)ViewState["ProductDiscountTypeMappingDetail"];
                        if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                        {
                            lblCreatedBy.Text = "";
                            lblModifyBy.Text = "";
                            lblCreationDate.Text = "";
                            lblModificationDate.Text = "";
                        }
                        else
                        {

                            lblCreatedBy.Text = Sql_MyDataSet.Tables[0].Rows[0]["Createdby"].ToString();
                            lblModifyBy.Text = Sql_MyDataSet.Tables[0].Rows[0]["ModifyBy"].ToString();
                            lblCreationDate.Text = Sql_MyDataSet.Tables[0].Rows[0]["CreationDate"].ToString();
                            lblModificationDate.Text = Sql_MyDataSet.Tables[0].Rows[0]["ModificationDate"].ToString();

                        }
                        if (((DataSet)ViewState["ProductDiscountTypeMappingDetail"] != null) && ((ViewState["ProductDiscountTypeMappingDetail"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)ViewState["ProductDiscountTypeMappingDetail"]).IsInitialized != false))
                        {
                            ViewState["ScreenInEditMode"] = true;
                        }
                        else
                        {
                            ViewState["ScreenInEditMode"] = false;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Clear_Page_Control
        private void Clear_Page_Control()
        {
            try
            {
                txtProductCode.Text = "";
                hdfProductID.Value = "";
                txtProduct.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Grid_Common_Function.Clear_Grid(grdCustomer_ProductDiscountTypeMappingDetail);
                Set_Grid_Value_From_DataSet(false, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {

            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {

                    divCustomer_ProductDiscountTypeMappingDetail.Visible = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    dtpStartingDate.SelectedDate = DateTime.Now.AddDays(-30).Date;
                    dtpEndingDate.SelectedDate = DateTime.Now.Date;
                    ViewState["CustomerID"] = 0;
                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["CustomerID"] = Request.QueryString["ModuleID"];
                        hdfCustomerID.Value = Request.QueryString["ModuleID"];
                        txtCustomerCode.Text = Request.QueryString["Code"];
                        txtCustomer.Text = Request.QueryString["Description"];
                        //Set_Grid_Value_From_DataSet(false, false);
                        Set_Grid_Value_From_DataSetDiscountType(false, false);
                    }
                    else
                    {
                        //  Set_Grid_Value_From_DataSet(true, false);
                        Set_Grid_Value_From_DataSetDiscountType(true, false);
                    }
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode, txtProductCode.ID, imgbtnProductCode.ID, "", 0, "");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomer_ProductDiscountTypeMappingDetail, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception d)
                {
                    ajxmngr.Alert(d.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                try
                {
                  if (Convert.ToInt32(ViewState["DiscountID"]) == 2)
                    {
                        varError_Number = objWS_ProductionPlanning.Save_CustomerDiscount_Detail_Information((ViewState["ProductDiscountTypeMappingDetail"] as DataSet), Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(ViewState["DiscountTypeMappingID"]), 2);
                    }
                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        ajxmngr.Alert("Record saved successfully");
                        Set_Grid_Value_From_DataSet(false, false);
                    }
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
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
                    objWS_ProductionPlanning = null;
                }
            }
        }





        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        // Customer Discount start 
        protected void grdCustomer_ProductDiscountTypeMappingDetail_PreRender(object source, EventArgs e)
        {

            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdCustomer_ProductDiscountTypeMappingDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCustomer_ProductDiscountTypeMappingDetail, (ViewState["ProductDiscountTypeMappingDetail"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Discount_Mapping], pconst_grdCustomer_ProductDiscountTypeMappingDetail_Edit, pconst_grdCustomer_ProductDiscountTypeMappingDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        protected void grdCustomer_ProductDiscountTypeMappingDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomer_ProductDiscountTypeMappingDetail.DataSource = (DataSet)ViewState["ProductDiscountTypeMappingDetail"];
            }
        }
        protected void grdCustomer_ProductDiscountTypeMappingDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomer_ProductDiscountTypeMappingDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomer_ProductDiscountTypeMappingDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                
                (item["FromDate#"].Controls[0] as RadDatePicker).SelectedDate = DateTime.ParseExact(ViewState["selectedFromDate"].ToString(), "dd-MM-yyyy", null);
                (item["ToDate#"].Controls[0] as RadDatePicker).SelectedDate = DateTime.ParseExact(ViewState["selectedToDate"].ToString(), "dd-MM-yyyy", null);
                //(item["FromDate#"].Controls[0] as RadDatePicker).Enabled = false;
                //(item["ToDate#"].Controls[0] as RadDatePicker).Enabled = false;


                RadNumericTextBox varProductDiscountID = (RadNumericTextBox)item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscountID].Controls[0];
                if (varProductDiscountID.Text != "" && varProductDiscountID.Text != "0")
                {




                    //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox).Enabled = false;
                    //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount].Controls[0] as TextBox).Enabled = false;
                    //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                    //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_Product].Controls[0] as TextBox).Enabled = false;
                    //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate].Controls[0] as RadDatePicker).Enabled = false;
                    //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate].Controls[0] as RadDatePicker).BorderStyle = BorderStyle.None;
                }



                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["ProductDiscountTypeMappingDetail"];
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    DateTime Todate;
                    int maxvarProductDiscountID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Compute("max([ProductDiscountID])", string.Empty));
                    var List = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductDiscountID = '" + maxvarProductDiscountID.ToString() + "'").ToList();

                    Todate = Convert.ToDateTime(List[0].ItemArray[8]);


                    if (Convert.ToBoolean(ViewState["IsEdit_ProductDiscount"]) == false)
                    {
                        //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 1)
                        //{
                        //    (item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate].Controls[0] as RadDatePicker).SelectedDate =
                        //  Todate.AddDays(1);
                        //}
                        //else if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count >= 2)
                        //{
                        //    (item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate].Controls[0] as RadDatePicker).SelectedDate =
                        //   Todate.AddDays(1);
                        //}

                    }


                }

                //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceList].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceList].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox), (item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_Remark].Controls[0] as TextBox));
            }
        }

        protected void grdCustomer_ProductDiscountTypeMappingDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                Session["EmployeeInformation"] = e;
                ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdProductCode_TextChanged);

                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["ProductDiscountTypeMappingDetail"];
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count >= 1)
                {
                    //if (Convert.ToBoolean(ViewState["IsUpdate_ProductDiscount"]) == false)
                    //{
                    //    ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate].Controls[0] as RadDatePicker).Enabled = false;
                    //    ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate].Controls[0] as RadDatePicker).BorderStyle = BorderStyle.None;
                    //}
                }

                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomer_ProductDiscountTypeMappingDetail.ID);

                //((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomer_ProductDiscountTypeMappingDetail.ID);
            }
        }

        protected void grdCustomer_ProductDiscountTypeMappingDetail_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (ViewState["ProductDiscountTypeMappingDetail"] != null)
            {
                DateTime varFromDate;
                DateTime varToDate;

                DataSet DS_ProductDiscountTypeMappingDetail = (ViewState["ProductDiscountTypeMappingDetail"] as DataSet);
                if (DS_ProductDiscountTypeMappingDetail.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < DS_ProductDiscountTypeMappingDetail.Tables[0].Rows.Count; i++)
                    {
                        //if (Convert.ToDateTime(DS_ProductDiscountTypeMappingDetail.Tables[0].Rows[i]["FromDate"]) >
                        //    Convert.ToDateTime(DS_ProductDiscountTypeMappingDetail.Tables[0].Rows[i]["ToDate"]))
                        //{
                        //    //DS_Customer_Discount_Mapping.Tables[0].Rows[i]["FromDate"] = "";
                        //    //DS_Customer_Discount_Mapping.Tables[0].Rows[i]["ToDate"] = "";
                        //    DS_ProductDiscountTypeMappingDetail.Tables[0].Rows[i].Delete();
                        //    DS_ProductDiscountTypeMappingDetail.Tables[0].AcceptChanges();

                        //    ViewState["ProductDiscountTypeMappingDetail"] = DS_ProductDiscountTypeMappingDetail;
                        //    ajxmngr.Alert("To Date shound not be less than From Date");
                        //    return;
                        //}
                        //if (Convert.ToDecimal(DS_ProductDiscountTypeMappingDetail.Tables[0].Rows[i]["ProductDiscount"]) > 100)
                        //{
                        //    //(DS_ProductDiscountTypeMappingDetail.Tables[0].Rows[i]["ProductDiscount"] as TextBox).Text = "";
                        //    //(item[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount].Controls[0] as TextBox).Enabled = false;
                        //    ajxmngr.Alert("Product Discount Should not more than 100 ");
                        //    return;
                        //}
                    }

                    //if (e.CommandName == RadGrid.DeleteCommandName)
                    //{
                    //    DataRow lastRow = DS_Customer_Discount_Mapping.Tables[0].Rows[DS_Customer_Discount_Mapping.Tables[0].Rows.Count - 1];
                    //    varFromDate = Convert.ToDateTime(lastRow["FromDate"]);
                    //    varToDate = Convert.ToDateTime(lastRow["ToDate"]);
                    //    bool isLastRecordDelete = Convert.ToBoolean(lastRow["Delete"]);

                    //    if (!isLastRecordDelete)
                    //    {
                    //        e.Canceled = true;
                    //        ajxmngr.Alert("Allow To Delete Last Record Only.");
                    //        return;
                    //    }

                    //    string ValidationMessage = new BL_Common.Form_Common_Method().fn_CustomerDiscount_Valiadtion
                    //               (Convert.ToInt32(ViewState["CustomerID"]), varFromDate, varToDate, 2, 0);

                    //    if (ValidationMessage != "")
                    //    {
                    //        e.Canceled = true;
                    //        ajxmngr.Alert(ValidationMessage);
                    //        return;

                    //    }
                    //}






                    if ((e.CommandName == RadGrid.DeleteCommandName))
                    {
                        if ((grdCustomer_ProductDiscountTypeMappingDetail.Items[e.Item.ItemIndex][pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscountID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdCustomer_ProductDiscountTypeMappingDetail.Items[e.Item.ItemIndex][pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscountID].Text != pconst_grdBlankSpace)
                                 && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                        {
                            e.Canceled = true;
                            ajxmngr.Alert("Delete Not Allowed.");
                            return;
                        }
                    }
                    //if (e.CommandName == RadGrid.UpdateCommandName || e.CommandName == RadGrid.EditCommandName)
                    if (e.CommandName == RadGrid.EditCommandName)
                    {
                        var res = from row in DS_ProductDiscountTypeMappingDetail.Tables[0].AsEnumerable()
                                  where row.Field<bool>("Edit") == true &&
                                  row.Field<int>("ProductDiscountID") == 0
                                  select row;

                        //foreach (DataRow row in res)
                        //{
                        //    varFromDate = row.Field<DateTime>("FromDate");
                        //    varToDate = row.Field<DateTime>("ToDate");

                        //    string ValidationMessage = new BL_Common.Form_Common_Method().fn_CustomerDiscount_Valiadtion
                        //            (Convert.ToInt32(ViewState["CustomerID"]), varFromDate, varToDate, 2, 0);

                        //    if (ValidationMessage != "")
                        //    {
                        //        e.Canceled = true;
                        //        ajxmngr.Alert(ValidationMessage);
                        //        return;

                        //    }
                        //}


                    }


                }
            }



            if (e.CommandName == RadGrid.EditCommandName)
            {

                ViewState["IsEdit_ProductDiscount"] = true;
            }
            if (e.CommandName == RadGrid.UpdateCommandName)
            {

                ViewState["IsUpdate_ProductDiscount"] = true;
            }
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
                ViewState["ProductDiscountTypeMappingDetail"] = null;
                ViewState["ProductDiscountTypeMappingDetail"] = (Session["PP_ProductDiscountTypeMappingDetail_Orignal"] as DataSet).Copy();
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

                //TEST Rupesh
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdCustomer_ProductDiscountTypeMappingDetail.EditItems.Count != 0 || grdCustomer_ProductDiscountTypeMappingDetail.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }

            if (e.CommandName == RadGrid.CancelCommandName)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["ProductDiscountTypeMappingDetail"];
                ViewState["ProductDiscountTypeMappingDetail"] = SQL_MyDataSet_Detail_Information;
            }
            //}
            //}
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if (varColumnUniqueName == pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductID)
                {
                    ajxmngr.Alert("Please Provide Product");
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, varItemIndex, pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, varItemIndex, pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount)
                {
                    ajxmngr.Alert("Please Provide  Product Discount");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, varItemIndex, pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount, false);
                }
                if (varColumnUniqueName == pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate)
                {
                    ajxmngr.Alert("Please Provide  From Date");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, varItemIndex, pconst_grdCustomer_ProductDiscountTypeMappingDetail_FromDate, false);
                }

                if (varColumnUniqueName == pconst_grdCustomer_ProductDiscountTypeMappingDetail_ToDate)
                {
                    ajxmngr.Alert("Please Provide  To  Date");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_ProductDiscountTypeMappingDetail, varItemIndex, pconst_grdCustomer_ProductDiscountTypeMappingDetail_ToDate, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["ProductDiscountTypeMappingDetail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {



                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdCustomer_ProductDiscountTypeMappingDetail_Delete] = false;
                            DataSet_Row[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscountID] = 0;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            ViewState["ProductDiscountTypeMappingDetail"] = SQL_MyDataSet_Detail_Information;
                            grdCustomer_ProductDiscountTypeMappingDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdCustomer_ProductDiscountTypeMappingDetail_Edit] = true;
                            ViewState["ProductDiscountTypeMappingDetail"] = SQL_MyDataSet_Detail_Information;
                        }


                        //if (e.Canceled == false)
                        //{

                        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCustomer_ProductDiscountTypeMappingDetail.Items.Count + " );", true);
                        //}
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["ProductDiscountTypeMappingDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomer_ProductDiscountTypeMappingDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomer_ProductDiscountTypeMappingDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomer_ProductDiscountTypeMappingDetail_Delete].ToString()));
                    ViewState["ProductDiscountTypeMappingDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ss)
            {
                ajxmngr.Alert(ss.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void imgbtnProductCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductCode_TextChanged(sender, e);
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct,
                txtProductCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value), txtProductCode.Text.Trim(), "", 0,
                0, false, 0, true);

            hdfProductID.Value = My_DataRow["ID"].ToString();
            txtProductCode.Text = My_DataRow["Code"].ToString();
            txtProduct.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
            }
        }
        protected void txtgrdProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(),
                false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                HttpUtility.UrlEncode(pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomer_ProductDiscountTypeMappingDetail_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ProductID"] = 0;
            ViewState["ProductID"] = (varGridEditableItem[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductID].Controls[0] as RadNumericTextBox).Text;
            ViewState["SearchComponentButtonClicked"] = false;

        }



        protected void grdCustomer_DiscountTypeMapping_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdCustomer_DiscountTypeMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCustomer_DiscountTypeMapping, (ViewState["DiscountType_Mapping"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Discount_Mapping], pconst_grdCustomer_DiscountTypeMapping_Edit, pconst_grdCustomer_DiscountTypeMapping_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }
        protected void grdCustomer_DiscountTypeMapping_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomer_DiscountTypeMapping.DataSource = (DataSet)ViewState["DiscountType_Mapping"];
            }
        }
        protected void grdCustomer_DiscountTypeMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomer_DiscountTypeMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomer_DiscountTypeMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //if (e.Item.IsInEditMode)

            //GridDataItem gridRow = (GridDataItem)e.Item;
            //int varDiscountTypeMappingID = Convert.ToInt32(gridRow.GetDataKeyValue("DiscountTypeMappingID").ToString());
            //string DiscountTypeMappingID_sring = gridRow["DiscountTypeMappingID"].Text;

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Controls[0] as RadComboBox).SelectedValue = "2";
                (item[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Controls[0] as RadComboBox).Enabled = false;
                RadNumericTextBox varDiscountTypeMappingID = (RadNumericTextBox)item[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID_new].Controls[0];
               
                //if (varDiscountTypeMappingID.Text != "" && varDiscountTypeMappingID.Text != "1")
                //{
                //    (item[pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount].Controls[0] as RadNumericTextBox).Text = "0.00";
                //    (item[pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount].Controls[0] as RadNumericTextBox).Enabled = false;
                    

                //}
                //else
                //{
                //    (item[pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount].Controls[0] as RadNumericTextBox).Enabled = true;
                    
                //}


                //RadNumericTextBox varDiscountTypeMappingID = (RadNumericTextBox)item[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeMappingID].Controls[0];
                //if (varDiscountTypeMappingID.Text != "" && varDiscountTypeMappingID.Text != "0")
                //{
                //    (item[pconst_grdCustomer_DiscountTypeMapping_FromDate].Controls[0] as RadDatePicker).Enabled = false;
                //    (item[pconst_grdCustomer_DiscountTypeMapping_FromDate].Controls[0] as RadDatePicker).BorderStyle = BorderStyle.None;

                //    (item[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Controls[0] as RadComboBox).Enabled = false;
                //    (item[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;
                //}


                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DiscountType_Mapping"];
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    DateTime Todate;
                    int maxvarDiscountTypeMappingID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Compute("max([DiscountTypeMappingID])", string.Empty));
                    var List = SQL_MyDataSet_Detail_Information.Tables[0].Select("DiscountTypeMappingID = '" + maxvarDiscountTypeMappingID.ToString() + "'").ToList();

                    Todate = Convert.ToDateTime(List[0].ItemArray[6]);



                    var varToDate = from p in SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable()
                                    where p.Field<int>("DiscountTypeMappingID") == maxvarDiscountTypeMappingID
                                    select new
                                    {
                                        ToDate = p.Field<DateTime>("ToDate")

                                    };


                    var DiscountListrow = (from p in SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable()
                                           where p.Field<int>("DiscountTypeMappingID") == maxvarDiscountTypeMappingID
                                           select e).ToList();

                   // (item[pconst_grdCustomer_DiscountTypeMapping_FromDate].Controls[0] as RadDatePicker).SelectedDate =
                   //Convert.ToDateTime(Todate).AddDays(1);

                    if (Convert.ToBoolean(ViewState["IsEdit"]) == false)
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 1)
                        {
                            (item[pconst_grdCustomer_DiscountTypeMapping_FromDate].Controls[0] as RadDatePicker).SelectedDate =
                          Todate.AddDays(1);
                        }
                        else if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count >= 2)
                        {
                            (item[pconst_grdCustomer_DiscountTypeMapping_FromDate].Controls[0] as RadDatePicker).SelectedDate =
                          Todate.AddDays(1);
                        }

                    }

                }



                //(item[pconst_grdCustomer_DiscountTypeMapping_TypeID].Controls[0] as RadComboBox).Enabled = false;
                //(item[pconst_grdCustomer_DiscountTypeMapping_TypeID].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;


                //(item[pconst_grdCustomer_DiscountTypeMapping_ToDate].Controls[0] as RadDateTimePicker).Enabled = false;
                //(item[pconst_grdCustomer_DiscountTypeMapping_ToDate].Controls[0] as RadDateTimePicker).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomer_DiscountTypeMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Controls[0] as RadComboBox), (item[pconst_grdCustomer_DiscountTypeMapping_Remark].Controls[0] as TextBox));
            }
        }
        protected void grdCustomer_DiscountTypeMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(Type_SelectedIndexChanged);


                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DiscountType_Mapping"];

                //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count >= 1)
                //{
                //    if (Convert.ToBoolean(ViewState["IsUpdate"]) == false)
                //    {
                //        ((e.Item as GridEditableItem)[pconst_grdCustomer_DiscountTypeMapping_FromDate].Controls[0] as RadDatePicker).Enabled = false;
                //        ((e.Item as GridEditableItem)[pconst_grdCustomer_DiscountTypeMapping_FromDate].Controls[0] as RadDatePicker).BorderStyle = BorderStyle.None;
                //    }

                //}
                //Session["EmployeeInformation"] = e;
                //((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdProductCode_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomer_ProductDiscountTypeMappingDetail.ID);

                //((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, ((e.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomer_ProductDiscountTypeMappingDetail_PriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomer_ProductDiscountTypeMappingDetail.ID);
            }


        }
        protected void Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;

            if ((sender as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as RadComboBox));
            }
            else
            {
                if((sender as RadComboBox).SelectedValue=="1") //Customer Wise Product Selected
                {
                   
                    (item[pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount].Controls[0] as RadNumericTextBox).Enabled = true;
                }
                else
                {
                    (item[pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount].Controls[0] as RadNumericTextBox).Text = "0.00";
                    (item[pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount].Controls[0] as RadNumericTextBox).Enabled = false;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdCustomer_DiscountTypeMapping_FromDate].Controls[0] as RadDateTimePicker));
            }

        }

        protected void grdCustomer_DiscountTypeMapping_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (ViewState["DiscountType_Mapping"] != null)
            {



                DataSet DS_DiscountType_Mapping = (ViewState["DiscountType_Mapping"] as DataSet);

                var List = DS_DiscountType_Mapping.Tables[0].Select("DiscountTypeMappingID = '" + "0" + "'").ToList();
                //if (List.Count > 1)
                //{
                //    e.Canceled = true;
                //    ajxmngr.Alert("Allow To Save One Record At a time.");
                //    return;
                //}

                if (DS_DiscountType_Mapping.Tables[0].Rows.Count > 0)
                {

                    //for (int i = 0; i < DS_DiscountType_Mapping.Tables[0].Rows.Count; i++)
                    //{
                    //    if (Convert.ToDateTime(DS_DiscountType_Mapping.Tables[0].Rows[i]["FromDate"]) >
                    //        Convert.ToDateTime(DS_DiscountType_Mapping.Tables[0].Rows[i]["ToDate"]))
                    //    {
                    //        //DS_DiscountType_Mapping.Tables[0].Rows[i]["FromDate"] = "";
                    //        //DS_DiscountType_Mapping.Tables[0].Rows[i]["ToDate"] = "";
                    //        DS_DiscountType_Mapping.Tables[0].Rows[i].Delete();
                    //        DS_DiscountType_Mapping.Tables[0].AcceptChanges();
                    //        ViewState["DiscountType_Mapping"] = DS_DiscountType_Mapping;
                    //        ajxmngr.Alert("To Date shound not be less than From Date");
                    //        return;
                    //    }



                    //}




                    if (e.CommandName == RadGrid.DeleteCommandName)
                    {

                        //if(DS_DiscountType_Mapping.Tables[0].Rows.Count >1)
                        //{ 
                        //    DataRow lastRow = DS_DiscountType_Mapping.Tables[0].Rows[DS_DiscountType_Mapping.Tables[0].Rows.Count - 1];
                        //    DateTime varFromDate = Convert.ToDateTime(lastRow["FromDate"]);
                        //    DateTime varToDate = Convert.ToDateTime(lastRow["ToDate"]);
                        //    int varDiscountTypeID = Convert.ToInt32(lastRow["DiscountTypeID"]);
                        //    bool  isLastRecordDelete= Convert.ToBoolean(lastRow["Delete"]);

                        //    if(!isLastRecordDelete)
                        //    {
                        //        e.Canceled = true;
                        //        ajxmngr.Alert("Allow To Delete Last Record Only.");
                        //        return;
                        //    }

                        //    string ValidationMessage = new BL_Common.Form_Common_Method().fn_CustomerDiscount_Valiadtion
                        //               (Convert.ToInt32(ViewState["CustomerID"]), varFromDate, varToDate, 2, varDiscountTypeID);

                        //    if (ValidationMessage != "")
                        //    {
                        //        e.Canceled = true;
                        //        ajxmngr.Alert(ValidationMessage);
                        //        return;

                        //    }
                        //}
                    }

                    if (e.CommandName == RadGrid.EditCommandName)
                    {
                        var res = from row in DS_DiscountType_Mapping.Tables[0].AsEnumerable()
                                  where (row.Field<bool>("Edit") == true) &&
                                  row.Field<int>("DiscountTypeMappingID") == 0
                                  select row;

                        foreach (DataRow row in res)
                        {
                            DateTime varFromDate = row.Field<DateTime>("FromDate");
                            DateTime varToDate = row.Field<DateTime>("ToDate");

                            string ValidationMessage = new BL_Common.Form_Common_Method().fn_CustomerDiscount_Valiadtion
                                    (Convert.ToInt32(ViewState["CustomerID"]), varFromDate, varToDate, 2, 0);

                            if (ValidationMessage != "")
                            {
                                e.Canceled = true;
                                ajxmngr.Alert(ValidationMessage);
                                return;

                            }
                        }



                        //GridDataItem dataItem = e.Item as GridDataItem;
                        //DateTime varFormDate = Convert.ToDateTime(dataItem[pconst_grdCustomer_DiscountTypeMapping_FromDate].Text);
                        //DateTime varToDate = Convert.ToDateTime(dataItem[pconst_grdCustomer_DiscountTypeMapping_FromDate].Text);


                    }
                }
            }

            if ((e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdCustomer_DiscountTypeMapping.Items[e.Item.ItemIndex][pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdCustomer_DiscountTypeMapping.Items[e.Item.ItemIndex][pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Text != pconst_grdBlankSpace)
                         && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Delete Not Allowed.");
                    return;
                }
            }
            //switch (e.CommandName)
            //{
            //    case "RowClick":
            //        GridDataItem dataItem = e.Item as GridDataItem;

            //        string DiscountType = dataItem["DiscountTypeID#"].Text;

            //        if (DiscountType != "Customer - Wise")
            //        {
            //            dataItem["CustomerDiscount#"].Controls[0].Visible = false;
            //        }
            //        else
            //        {
            //            dataItem["CustomerDiscount#"].Controls[0].Visible = true;
            //        }
            //        //Response.Redirect("~/Detail.aspx?id=" + dataItem["ColumnUniqueName"].Text);
            //        break;
            //    default:
            //        break;
            //}




            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_DiscountType(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["DiscountType_Mapping"] = null;
                ViewState["DiscountType_Mapping"] = (Session["DiscountType_Mapping_Original"] as DataSet).Copy();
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

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdCustomer_DiscountTypeMapping.EditItems.Count != 0 || grdCustomer_DiscountTypeMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }

            if (e.CommandName == RadGrid.EditCommandName)
            {

                ViewState["IsEdit"] = true;
            }
            if (e.CommandName == RadGrid.UpdateCommandName)
            {

                ViewState["IsUpdate"] = true;
            }

            if (e.CommandName == RadGrid.CancelCommandName)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DiscountType_Mapping"];
                ViewState["DiscountType_Mapping"] = SQL_MyDataSet_Detail_Information;
            }
        }
        private void Display_Message_For_Compulsary_Column_DiscountType(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

               

                if (varColumnUniqueName == pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID)
                {
                    ajxmngr.Alert("Please Select Discount Type");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, varItemIndex, pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID, false);

                }
                if (varColumnUniqueName == pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount)
                {
                    ajxmngr.Alert("Please Provide Customer Discount");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, varItemIndex, pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID, false);

                }

                if (varColumnUniqueName == pconst_grdCustomer_DiscountTypeMapping_FromDate)
                {
                    ajxmngr.Alert("Please Provide  From Date");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, varItemIndex, pconst_grdCustomer_DiscountTypeMapping_FromDate, false);
                }

                if (varColumnUniqueName == pconst_grdCustomer_DiscountTypeMapping_ToDate)
                {
                    ajxmngr.Alert("Please Provide  To  Date");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, varItemIndex, pconst_grdCustomer_DiscountTypeMapping_ToDate, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }
        private void Update_Single_Row_In_Dataset_DiscountType(GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DiscountType_Mapping"];
                    int count = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        count = 0;
                    }
                    else
                    {
                        count = count + 1;
                    }

                    //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    //{

                    //    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeID"]) == 2)
                    //    {
                    //        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"] = "0.00";
                    //    }
                    //}

                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column_DiscountType(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {

                        if (e.Item.OwnerTableView.IsItemInserted)
                        {
                            DataSet_Row[pconst_grdCustomer_DiscountTypeMapping_Edit] = false;
                            DataSet_Row[pconst_grdCustomer_DiscountTypeMapping_Delete] = false;
                            //DataSet_Row[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeMappingID] = count;
                            DataSet_Row[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeMappingID] = 0;

                            SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            ViewState["DiscountType_Mapping"] = SQL_MyDataSet_Detail_Information;
                            grdCustomer_DiscountTypeMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        }
                        else
                        {
                            DataSet_Row[pconst_grdCustomer_DiscountTypeMapping_Edit] = true;
                            ViewState["DiscountType_Mapping"] = SQL_MyDataSet_Detail_Information;
                        }


                        //if (e.Canceled == false)
                        //{

                        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCustomer_DiscountTypeMapping.Items.Count + " );", true);
                        //}
                    }
                }
                //else
                //{
                //    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DiscountType_Mapping"];
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomer_DiscountTypeMappingDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomer_DiscountTypeMappingDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdCustomer_DiscountTypeMappingDetail_Delete].ToString()));
                //    ViewState["DiscountType_Mapping"] = SQL_MyDataSet_Detail_Information;
                //}
            }
            catch (Exception ss)
            {
                ajxmngr.Alert(ss.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        protected void btnSaveDiscountType_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Saving_ValidationDiscountType() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                try
                {
                    varError_Number = objWS_ProductionPlanning.Save_CustomerDiscount_Type_Information((ViewState["DiscountType_Mapping"] as DataSet), Convert.ToInt32(ViewState["CustomerID"]), 0);

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSetDiscountType(false, false);
                        Set_Grid_Value_From_DataSet(false, false);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        ajxmngr.Alert("Record saved successfully");
                       
                    }
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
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
                    objWS_ProductionPlanning = null;
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_ValidationDiscountType()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DateTime varOldFromDate = objLogin_Information.NullDate;
            DateTime varFromDate = objLogin_Information.NullDate;
            DateTime varToDate = objLogin_Information.NullDate;
            int varDiscountTypeID = 0;
            int varDiscountTypeMappingID = 0;


            try
            {

                DataSet SQL_MyDataSet_Detail_Information;
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["DiscountType_Mapping"];

                DataSet SQL_MyDataSet_Detail_Information_Bkp;
                SQL_MyDataSet_Detail_Information_Bkp = (DataSet)ViewState["DiscountType_Mapping_Bkp"];
                int bkpCount = SQL_MyDataSet_Detail_Information_Bkp.Tables[0].Rows.Count;
                //DataSet dbset = SQL_MyDataSet_Detail_Information;
                if (bkpCount == 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Columns.Count; j++)
                        {
                            if (j == 3)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][j] = 0;
                            }
                        }
                    }
                }
                else
                {
                    //for (int i = bkpCount; i < SQL_MyDataSet_Detail_Information_Bkp.Tables[0].Rows.Count; i++)
                    //{
                    for (int k = bkpCount; k < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; k++)
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Columns.Count; i++)
                        {
                            if (i == 3)
                            {
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows[k][i] = 0;
                            }
                        }
                    }
                    //}
                }





                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Columns.Count; j++)
                //    {
                //        if (j == 2)
                //        {
                //            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][j] = 0;
                //        }
                //    }
                //}


                //Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 1)
                   {

                    DateTime varFromDateNew = objLogin_Information.NullDate;
                    DateTime varToDateNew = objLogin_Information.NullDate;

                    //int DataExists = SQL_MyDataSet_Detail_Information.Tables["0"].AsEnumerable()
                    //    .Count(r => r.Field<int>("DiacountTypeMappingID") != 0);

                    var res = from row in SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable()
                              where row.Field<bool>("IsDeactivate") == false &&
                              row.Field<int>("DiscountTypeMappingID") == 0
                              select row;

                    foreach (DataRow row in res)
                    {
                        varFromDateNew = row.Field<DateTime>("FromDate");
                        varToDateNew = row.Field<DateTime>("ToDate");
                    }
                    SQL_MyDataSet_Detail_Information.Tables[0].DefaultView.RowFilter = "IsDeactivate = 'false'";
                    DataTable dt = (SQL_MyDataSet_Detail_Information.Tables[0].DefaultView).ToTable();

                    dt.DefaultView.RowFilter = "DiscountTypeMappingID <> 0";
                    DataTable dt1 = (dt.DefaultView).ToTable();

                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        var fromdate = Convert.ToDateTime(dt.Rows[i]["FromDate"]);
                        var todate = Convert.ToDateTime(dt.Rows[i]["ToDate"]);
                        bool Deactive = Convert.ToBoolean(dt.Rows[i]["IsDeactivate"]);
                        int MappID = Convert.ToInt32(dt.Rows[i]["DiscountTypeMappingID"]);


                        if ((fromdate <= varFromDateNew && todate >= varFromDateNew))// && (Deactive==false) && (MappID != 0)) //rupesh04April2022
                        {
                            ajxmngr.Alert("Check date sequence not proper.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, i, pconst_grdCustomer_DiscountTypeMapping_ToDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                        //if ((fromdate < varToDateNew) && (varToDateNew > todate)) //&& (Deactive == false) && (MappID != 0))
                        //{
                        //    ajxmngr.Alert("To Date shound not be less than From Date.");
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, i, pconst_grdCustomer_DiscountTypeMapping_ToDate, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        //}

                        //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeID"]) == 1
                        //&& (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) == 0
                        //|| Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) == ""
                        // || Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) == null))
                        //{
                        //    ajxmngr.Alert("Please Provide Customer Discount");
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, i, pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                    }

                }



                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) >
                            Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]))
                        {
                            ajxmngr.Alert("To Date shound not be less than From Date.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, i, pconst_grdCustomer_DiscountTypeMapping_ToDate, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                        if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) > 100)
                        {
                            ajxmngr.Alert("Discount Should be more than 100 % not allow.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, i, pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }



                    }

                    int maxvarDiscountTypeMappingID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Compute("max([DiscountTypeMappingID])", string.Empty));
                    var res = from row in SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable()
                              where row.Field<bool>("Delete") == true
                              select row;


                    foreach (DataRow row in res)
                    {

                        varFromDate = row.Field<DateTime>("FromDate");
                        varToDate = row.Field<DateTime>("ToDate");
                        varDiscountTypeMappingID = row.Field<int>("DiscountTypeMappingID");
                        varDiscountTypeID = row.Field<int>("DiscountTypeID");
                        if (maxvarDiscountTypeMappingID != varDiscountTypeMappingID)
                        {
                            ajxmngr.Alert("Allow To Delete Last Record Only.");
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        string ValidationMessage = new BL_Common.Form_Common_Method().fn_CustomerDiscount_Valiadtion
                                   (Convert.ToInt32(ViewState["CustomerID"]), varFromDate, varToDate, 2, varDiscountTypeID);

                        if (ValidationMessage != "")
                        {
                            //e.Canceled = true;
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                    }


                }



                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdCustomer_DiscountTypeMapping, (ViewState["DiscountType_Mapping"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdCustomer_DiscountTypeMapping_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                        pconst_grdCustomer_DiscountTypeMapping_ColIndex_DiscountTypeID, pconst_grdCustomer_DiscountTypeMapping_ColIndex_FromDate) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeID"]) == 1
                        && (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) == 0
                        || Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) == ""
                         || Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) == null))
                    {
                        ajxmngr.Alert("Please Provide Customer Discount");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, i, pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeID"]) == 1
                       && (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) == 0
                       || Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) == ""
                        || Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]) == null))
                    {
                        ajxmngr.Alert("Please Provide Customer Discount");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCustomer_DiscountTypeMapping, i, pconst_grdCustomer_DiscountTypeMapping_CustomerDiscount, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }

            catch (Exception es)
            {
                ajxmngr.Alert(es.Message);
            }
            finally
            {
                objLogin_Information = null;
            }








            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }




        private void Set_Grid_Value_From_DataSetDiscountType(bool varFromPageLoad, bool varFromClearScreen)
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                if (Search_Detail_Information_DiscountType(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    // if (rblistDiscounttype.SelectedIndex == 1)
                    //  {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdCustomer_DiscountTypeMapping);
                    grdCustomer_DiscountTypeMapping.DataSource = (DataSet)ViewState["DiscountType_Mapping"];
                    grdCustomer_DiscountTypeMapping.DataBind();
                    Sql_MyDataSet = (DataSet)ViewState["DiscountType_Mapping"];
                    if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                    {
                        lblCreatedBy.Text = "";
                        lblModifyBy.Text = "";
                        lblCreationDate.Text = "";
                        lblModificationDate.Text = "";
                    }
                    else
                    {

                        lblCreatedBy.Text = Sql_MyDataSet.Tables[0].Rows[0]["Createdby"].ToString();
                        lblModifyBy.Text = Sql_MyDataSet.Tables[0].Rows[0]["ModifyBy"].ToString();
                        lblCreationDate.Text = Sql_MyDataSet.Tables[0].Rows[0]["CreationDate"].ToString();
                        lblModificationDate.Text = Sql_MyDataSet.Tables[0].Rows[0]["ModificationDate"].ToString();

                    }


                    if (((DataSet)ViewState["DiscountType_Mapping"] != null) && ((ViewState["DiscountType_Mapping"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)ViewState["DiscountType_Mapping"]).IsInitialized != false))
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                    }
                    //}
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_DiscountType(bool varFromPageLoad, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {


                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomer_DiscountTypeMapping);
                    ViewState["DiscountType_Mapping"] = SQL_MyDataSet_Detail_Information;
                    Session["DiscountType_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    ViewState["DiscountType_Mapping_Bkp"] = SQL_MyDataSet_Detail_Information;
                }
                else if (varFromClearScreen == true)
                {
                    (ViewState["DiscountType_Mapping"] as DataSet).Tables[0].Rows.Clear();
                    Session["DiscountType_Mapping_Original"] = (ViewState["DiscountType_Mapping"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Customer_Search_DiscountType_Information(Convert.ToInt32(ViewState["CustomerID"]),
                                                    Convert.ToInt32(hdfProductID.Value==""?"0": hdfProductID.Value),
                                                    Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), chkshowcurrent.Checked);

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        ViewState["DiscountType_Mapping"] = SQL_MyDataSet_Detail_Information;
                        Session["DiscountType_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        ViewState["DiscountType_Mapping_Bkp"] = SQL_MyDataSet_Detail_Information;
                    }
                    else
                    {
                        ViewState["DiscountType_Mapping"] = SQL_MyDataSet_Detail_Information;
                        Session["DiscountType_Mapping_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        ViewState["DiscountType_Mapping_Bkp"] = SQL_MyDataSet_Detail_Information;
                        ajxmngr.Alert("No Record Found.");
                    }
                }


                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        //Discount Type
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                    {
                                        if (varSearchComponent[2].ToString() == txtProductCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProductID);
                                            varControlArrayList.Add(txtProductCode);
                                            varControlArrayList.Add(txtProduct);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfProductID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdCustomer_ProductDiscountTypeMappingDetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                                                if (varSearchComponent[2].ToString() == pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_Product].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox).Text != "")
                                                    {
                                                        ViewState["ProductID"] = 0;
                                                        ViewState["ProductID"] = ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductID].Controls[0] as RadNumericTextBox).Text;
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductDiscount].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox));
                                                    }
                                                }
                                                Session["EmployeeInformation"] = null;
                                            }
                                        }
                                    }
                                    break;

                            }
                        }
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];
                    txtgrdProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomer_ProductDiscountTypeMappingDetail_ProductCode].Controls[0] as TextBox), e);
                }


            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpStartingDate.SelectedDate == null || dtpEndingDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Date Range");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                    return;
                }
                Set_Grid_Value_From_DataSet(false, false);
            }
            catch (Exception x)
            {
                ajxmngr.Alert(x.Message);
                throw;
            }
        }

        //protected void rblistDiscounttype_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    DataSet Sql_MyDataSet = new DataSet();
        //    Sql_MyDataSet = (DataSet)ViewState["DiscountType_Mapping"];



        //    DataTable dt = Sql_MyDataSet.Tables[0].DefaultView.ToTable(true, "TypeID");

        //    //for (int k = 0; k < dt.Rows.Count; k++)
        //    //{
        //    //    var List = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = '" + varProductID.ToString() + "'").ToList();
        //    //}




        //    if (rblistDiscounttype.SelectedIndex == 1)
        //    {
        //        int rblistDiscounttypeID = Convert.ToInt32(rblistDiscounttype.SelectedIndex) + 1;
        //        var rblist = Sql_MyDataSet.Tables[0].Select("TypeID = '" + rblistDiscounttypeID.ToString() + "'").ToList();
        //        if(rblist.Count() > 0)
        //        {
        //            divCustomer_ProductDiscountTypeMappingDetail.Visible = true;
        //            divCustomer_DiscountTypeMappingDetail.Visible = false;
        //            DivProductAndBill.Visible = false;
        //            Set_Grid_Value_From_DataSet(false, false);
        //        }
        //        else
        //        {
        //            ajxmngr.Alert("Please Fill Discount Type ProductWise Entry .");
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
        //            return;

        //        }


        //        //grdCustomer_ProductDiscountTypeMappingDetail.Visible = true;


        //    }
        //    else if (rblistDiscounttype.SelectedIndex == 0)
        //    {
        //        int rblistDiscounttypeID = Convert.ToInt32(rblistDiscounttype.SelectedIndex) + 1;
        //        var rblist = Sql_MyDataSet.Tables[0].Select("TypeID = '" + rblistDiscounttypeID.ToString() + "'").ToList();

        //        if (rblist.Count() > 0)
        //        {
        //            divCustomer_DiscountTypeMappingDetail.Visible = true;
        //            divCustomer_ProductDiscountTypeMappingDetail.Visible = false;
        //            DivProductAndBill.Visible = false;
        //            Set_Grid_Value_From_DataSet(false, false);
        //        }
        //        else
        //        {
        //            ajxmngr.Alert("Please Fill Discount Type CustomerWise Entry .");
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
        //            return;

        //        }
        //        // grdCustomer_ProductDiscountTypeMappingDetail.Visible = false;

        //    }
        //    else if (rblistDiscounttype.SelectedIndex == 2)
        //    {
        //        int rblistDiscounttypeID = Convert.ToInt32(rblistDiscounttype.SelectedIndex) + 1;
        //        var rblist = Sql_MyDataSet.Tables[0].Select("TypeID = '" + rblistDiscounttypeID.ToString() + "'").ToList();

        //        if (rblist.Count() > 0)
        //        {
        //            divCustomer_DiscountTypeMappingDetail.Visible = false;
        //            divCustomer_ProductDiscountTypeMappingDetail.Visible = false;
        //            DivProductAndBill.Visible = true;
        //        }
        //        else
        //        {
        //            ajxmngr.Alert("Please Fill Discount Type ProductAndCustomerWise Entry .");
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
        //            return;

        //        }
        //    }



        //    //}
        //}

        protected void dsType_Init(object sender, EventArgs e)
        {
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInternalRedo_Row"];

            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_DiscountType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID].Controls[0] as RadComboBox));
            }
        }

        protected void grdCustomer_DiscountTypeMapping_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (((RadGrid)sender).SelectedItems.Count > 0) 
            {
                ViewState["DiscountID"] = "";
                ViewState["DiscountTypeMappingID"] = "";
                ViewState["selectedFromDate"] = "";
                ViewState["selectedToDate"] = "";


                string DiscountTypeMappingID = ((GridDataItem)((RadGrid)sender).SelectedItems[0])[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeMappingID].Text.Trim();
                
                string DiscountID = ((GridDataItem)((RadGrid)sender).SelectedItems[0])[pconst_grdCustomer_DiscountTypeMapping_DiscountTypeID_new].Text.Trim();
                string FromDate = ((GridDataItem)((RadGrid)sender).SelectedItems[0])[pconst_grdCustomer_DiscountTypeMapping_FromDate].Text.Trim();
                string ToDate = ((GridDataItem)((RadGrid)sender).SelectedItems[0])[pconst_grdCustomer_DiscountTypeMapping_ToDate].Text.Trim();
                bool IsDeactivate = Convert.ToBoolean(((System.Web.UI.WebControls.CheckBox)((GridDataItem)((RadGrid)sender).SelectedItems[0])[pconst_grdCustomer_DiscountTypeMapping_IsDeactivate].Controls[0]).Checked);





                ViewState["DiscountID"] = DiscountID;
                ViewState["selectedFromDate"] = FromDate;
                ViewState["selectedToDate"] = ToDate;
                ViewState["DiscountTypeMappingID"] = DiscountTypeMappingID;
                if (DiscountID== "&nbsp;")
                {
                    ViewState["DiscountID"] = "0";
                }
                if (DiscountTypeMappingID == "&nbsp;")
                {
                    ViewState["DiscountTypeMappingID"] = "0";
                }
                //if(IsDeactivate)
                //{
                //    ajxmngr.Alert("Kindly Check Customer Discount Selected in Deactivate ");
                //    divCustomer_ProductDiscountTypeMappingDetail.Visible = false;//Product
                //    DivProductAndBill.Visible = false;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomer_DiscountTypeMapping);
                //}
                //else
                //{
                    ShowGrid(Convert.ToInt32(ViewState["DiscountID"]), Convert.ToInt32(ViewState["DiscountTypeMappingID"]));
                //}
                


            }
        }

        //if (e.Item is GridCommandItem)
        //{
        //    hdfFixedColumnText1.Value = pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode + "," + pconst_grdAccountDefinationInformation_GeneralLedgerAccount + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
        //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_ACC_MUsageAccountDefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
        //}

        public void ShowGrid(int DiscountTypeID,int DiscountTypeMappingID)
        {
            if (DiscountTypeID == 2) //ProductWise
            {
                ProductWiseDiscount.Visible = true;
                ProductWiseDiscount.Text = "From Date" + "  " + ViewState["selectedFromDate"].ToString() + "To Date" + "  " + ViewState["selectedToDate"].ToString();
                divCustomer_ProductDiscountTypeMappingDetail.Visible = true;//Product
                DivProductAndBill.Visible = false;
                Set_Grid_Value_From_DataSet(false, false);

            }
            else
            {
                divCustomer_ProductDiscountTypeMappingDetail.Visible = false;//Product
                DivProductAndBill.Visible = false;
            }

          
           

        }

        protected void rblistDiscounttype_SelectedIndexChanged(object sender, EventArgs e)
        {




            //}
        }
    }
}
