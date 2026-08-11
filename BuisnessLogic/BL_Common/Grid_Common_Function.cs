using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using Telerik.Web.UI;
using System.Collections;
using System.Globalization;
using System.Web;


namespace BL_Common
{
    public class Grid_Common_Function
    {
        const string pconst_ExchangeRate = "ExchangeRate";
        const string pconst_ExchangeRate_Comp = "ExchangeRate#";

        #region Check_Compulsory_column_And_Add_New_Row

        public static void Check_Compulsory_column_And_Add_New_Row(GridCommandEventArgs e, DataRow DataSet_Row, out string varCompulsary_Column_UniqueName)
        {
            varCompulsary_Column_UniqueName = "";

            string varDataSet_Column = "";
            string pconst_CreationDate = "CreationDate";
            string pconst_ModificationDate = "ModificationDate";
            string pconst_BankDate = "BankDate";
            string pconst_TransactionDate = "TransactionDate";
            string pconst_GRINVDate = "GRINVDate";
            string pconst_RefDocDate = "RefDocDate";
            string pconst_DisposalDate = "DisposalDate";
            string pconst_ExpiryDate = "ExpiryDate";
            //string pconst_EffectiveFrom = "EffectiveFrom";
            //$$$ If row is in edit mode
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem editedItem = e.Item as GridEditableItem;
                GridEditManager editMan = editedItem.EditManager;

                foreach (GridColumn column in e.Item.OwnerTableView.RenderColumns)
                {
                    //$$$ If Column of a row is editable column
                    if (column is IGridEditableColumn)
                    {
                        IGridEditableColumn editableCol = (column as IGridEditableColumn);

                        //$$$ If Column is in edit mode
                        if (editableCol.IsEditable)
                        {
                            IGridColumnEditor editor = editMan.GetColumnEditor(editableCol);

                            string editorText = "";
                            object editorValue = null;

                            if (editor is GridDropDownColumnEditor)
                            {
                                editorText = (editor as GridDropDownColumnEditor).SelectedText + "; " +
                                 (editor as GridDropDownColumnEditor).SelectedValue;
                                editorValue = (editor as GridDropDownColumnEditor).SelectedValue;

                                if (column.UniqueName.Contains("#") && (editorValue == null || Convert.ToString(editorValue) == "" || editorValue.ToString() == "0"))
                                {
                                    varCompulsary_Column_UniqueName = column.UniqueName;
                                    return;
                                }
                            }

                            else if (editor is GridBoolColumnEditor)
                            {
                                editorText = (editor as GridBoolColumnEditor).Value.ToString();
                                editorValue = (editor as GridBoolColumnEditor).Value;
                            }

                            else if (editor is GridDateTimeColumnEditor)
                            {
                                editorText = (editor as GridDateTimeColumnEditor).Text.ToString();
                                editorValue = (editor as GridDateTimeColumnEditor).Text;
                                //editorValue = Convert.ToDateTime((editor as GridDateTimeColumnEditor).Text).ToShortDateString();

                                if ((editorValue == null || editorValue.ToString() == ""))
                                {
                                    if (column.UniqueName.Contains("#"))
                                    //&& (!column.UniqueName.Contains("##")
                                    {
                                        varCompulsary_Column_UniqueName = column.UniqueName;
                                        return;
                                    }
                                    else
                                    {
                                        editorValue = DBNull.Value;
                                        //editorValue = objLogin_Information.NullDate; 
                                    }
                                }
                            }

                            else if (editor is GridNumericColumnEditor)
                            {
                                editorText = (editor as GridNumericColumnEditor).Text;
                                editorValue = (editor as GridNumericColumnEditor).Text == "" ? "0" : (editor as GridNumericColumnEditor).Text;

                                if (column.UniqueName.Contains("#") && (editorValue == null || editorValue.ToString() == "0"))
                                {
                                    varCompulsary_Column_UniqueName = column.UniqueName;
                                    return;
                                }
                            }

                            else if (editor is GridBinaryImageColumn)
                            {
                                editorText = (editor as GridBinaryImageColumn).DataField;
                                editorValue = (editor as GridBinaryImageColumn).DataField == "" ? "0" : (editor as GridBinaryImageColumn).DataField;

                                if (column.UniqueName.Contains("#") && (editorValue == System.DBNull.Value))
                                {
                                    varCompulsary_Column_UniqueName = column.UniqueName;
                                    return;
                                }
                            }

                            else if (editor is GridTextColumnEditor)
                            {
                                editorText = (editor as GridTextColumnEditor).Text;
                                editorValue = (editor as GridTextColumnEditor).Text;

                                if (column.UniqueName.Contains("#") && (editorValue == null || editorValue.ToString().Trim() == "") && (!column.UniqueName.Contains("##")))
                                {
                                    varCompulsary_Column_UniqueName = column.UniqueName;
                                    return;
                                }
                            }

                            try
                            {
                                if (column.UniqueName.Contains("#"))
                                {
                                    varDataSet_Column = column.UniqueName.Remove(column.UniqueName.IndexOf("#"));
                                }
                                else if (column.UniqueName.Contains("@"))
                                {
                                    varDataSet_Column = column.UniqueName.Remove(column.UniqueName.IndexOf("@"));
                                }
                                else if (column.UniqueName.Contains("$"))
                                {
                                    varDataSet_Column = column.UniqueName.Remove(column.UniqueName.IndexOf("$"));
                                }
                                else
                                {
                                    varDataSet_Column = column.UniqueName;
                                }
                                if (varDataSet_Column != pconst_CreationDate && varDataSet_Column != pconst_ModificationDate && varDataSet_Column != pconst_BankDate && varDataSet_Column != pconst_TransactionDate && varDataSet_Column != pconst_GRINVDate && varDataSet_Column != pconst_RefDocDate && varDataSet_Column != pconst_DisposalDate && varDataSet_Column != pconst_ExpiryDate)// && varDataSet_Column != pconst_EffectiveFrom)
                                {
                                    if ((varDataSet_Column == "AdjustmentAmount" || varDataSet_Column == "ActualCost" || varDataSet_Column == "AdjustmentStock" || varDataSet_Column == "ActualStockCost" || varDataSet_Column == "ActualStock" ||
                                         varDataSet_Column == "Rate" || varDataSet_Column == "Amount" || varDataSet_Column == "BalanceUnits" || varDataSet_Column == "TotalReleaseUnits" ||
                                         varDataSet_Column == "SerialNo" || varDataSet_Column == "ReceivedUnits" ||
                                           varDataSet_Column == "ClassManagementID" || varDataSet_Column == "MaxRate" ||
                                         varDataSet_Column == "NetAmount" ||
                                         varDataSet_Column == "RefDocUnits" ||
                                         varDataSet_Column == "RefDocBalanceUnits" ||
                                         varDataSet_Column == "RejectedUnits" ||
                                         varDataSet_Column == "ConsumptionReturn" ||
                                         varDataSet_Column == "MaintenanceCost" ||
                                         varDataSet_Column == "ShipmentTolerence" ||
                                         varDataSet_Column == "CumulativeDepericiationAmount" ||
                                         varDataSet_Column == "PresentDays" ||
                                         varDataSet_Column == "AbsentDays" ||
                                         varDataSet_Column == "Salary" ||
                                          varDataSet_Column == "ShiftOT" ||
                                          varDataSet_Column == "ShiftDeduction" ||
                                         varDataSet_Column == "Earning" ||
                                         varDataSet_Column == "Deduction" ||
                                         varDataSet_Column == "SaleCommission" ||
                                         varDataSet_Column == "Penalty" ||
                                         varDataSet_Column == "VacationAllowenceAmount" ||
                                         varDataSet_Column == "AirTicketAmount" ||
                                          varDataSet_Column == "ExtraEarning" ||
                                          varDataSet_Column == "ExtraDeduction" ||
                                          varDataSet_Column == "SeperationAmount" ||
                                          varDataSet_Column == "EmployeeNetPayableAmount" ||
                                          varDataSet_Column == "AdhocCost" ||
                                          varDataSet_Column == "NetSaleRate" ||
                                         varDataSet_Column == "CompareRate" ||
                                         varDataSet_Column == "PenaltyAmount" ||
                                        varDataSet_Column == "CumulativeDepreciationAmount" ||
                                       varDataSet_Column == "BusinessUsePercentage" ||
                                       varDataSet_Column == "RequirementID" ||
                                        varDataSet_Column == "AmendmentNo" ||
                                        varDataSet_Column == "PickUID" ||
                                        varDataSet_Column == "MonthlySummaryID" ||
                                        varDataSet_Column == "Percentage" ||
                                        varDataSet_Column == "OUWarehouseCurrentStock" ||
                                        varDataSet_Column == "CurrentStock" ||
                                        varDataSet_Column == "UpdateRate" ||
                                        varDataSet_Column == "Discount" ||
                                        varDataSet_Column == "Isreturned" ||
                                        varDataSet_Column == "Maximum" ||
                                        varDataSet_Column == "Minimum" ||
                                        varDataSet_Column == "FixedRate" ||
                                        varDataSet_Column == "BaseAmount" ||
                                        varDataSet_Column == "ForMonth" ||
                                        varDataSet_Column == "ForYear" ||
                                        varDataSet_Column == "Tenure" ||
                                        varDataSet_Column == "RefDocID"
                                    || varDataSet_Column == "CostPrice"
                                    || varDataSet_Column == "OpeningValue"
                                    || varDataSet_Column == "ParentPriceListID"
                                    || varDataSet_Column == "PackingSize"
                                    )
                                     && Convert.ToString(editorValue) == "")
                                    {
                                        editorValue = "0";
                                    }
                                    if (editorValue == null && (varDataSet_Column == "Attempt" || varDataSet_Column == "viewAttachment"))
                                    {
                                        editorValue = DataSet_Row[varDataSet_Column];
                                    }

                                    DataSet_Row[varDataSet_Column] = editorValue;
                                }
                            }
                            catch (Exception ex)
                            {
                                e.Canceled = true;
                                throw ex;
                            }
                        }
                    }
                }
            }
        }



        public static bool Check_For_Grid_Information_Selected(DataTable Grid_DataTable, string varSelect_Column_Unique_Name)
        {
            for (int i = 0; i < Grid_DataTable.Rows.Count; i++)
            {
                if ((bool)Grid_DataTable.Rows[i][varSelect_Column_Unique_Name] == true)
                {
                    return true;
                }
            }
            return false;
        }

        //Check_For_Grid_Sufficient_Row_Information
        //Check_For_Grid_Compulsary_Column_Information


        //Check_For_Grid_Sufficient_Row_Information
        //Check_For_Grid_Compulsary_Column_Information
        public static bool Check_For_Grid_Sufficient_Row_Information(DataTable Grid_DataTable, string varCompulsary_Column_Unique_Name, string varDelete_Column_Unique_Name, bool varIgnoreDeleteCol)
        {
            int varDeleteColumnCount = 0;

            if (Grid_DataTable.Rows.Count == 0)
            {
                return false;
            }
            if (varIgnoreDeleteCol == false)
            {
                for (int i = 0; i < Grid_DataTable.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(Grid_DataTable.Rows[i][varDelete_Column_Unique_Name]) == true)
                    {
                        varDeleteColumnCount++;
                    }
                    if (varDeleteColumnCount == Grid_DataTable.Rows.Count)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public static bool Check_For_Grid_Repeated_Row_Information(RadAjaxManager ajxmngr, RadGrid rdGrid, DataTable DataTable_Common_Error_Msg_Session, DataTable Grid_DataTable, int varExcludeID_ColumnIndex, int varDelete_Column_ColumnIndex, bool varIgnoreDeleteCol, params int[] arrArg_ColIndex)
        {
            DataTable Grid_DataTable_Copy = new DataTable();
            Grid_DataTable_Copy = Grid_DataTable.Copy();

            int varTotalColumnCount = Grid_DataTable.Columns.Count;
            int varMatchedColumnCount;
            int varArrayCounter;

            if (arrArg_ColIndex.GetUpperBound(0) == -1)
            {
                if (varIgnoreDeleteCol)
                {
                    for (int varLoop1 = 0; varLoop1 < Grid_DataTable.Rows.Count; varLoop1++)
                    {
                        for (int varLoop2 = varLoop1 + 1; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
                        {
                            varMatchedColumnCount = 0;
                            for (int varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++)
                            {
                                if (varColumnLoop != varExcludeID_ColumnIndex)
                                {
                                    if (Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString() == Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString())
                                    {
                                        varMatchedColumnCount++;
                                    }
                                    if (varMatchedColumnCount == varTotalColumnCount)
                                    {
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
                //Consider delete column
                else
                {
                    for (int varLoop1 = 0; varLoop1 < Grid_DataTable.Rows.Count; varLoop1++)
                    {
                        for (int varLoop2 = varLoop1 + 1; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
                        {
                            varMatchedColumnCount = 0;
                            for (int varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++)
                            {
                                if (varColumnLoop != varExcludeID_ColumnIndex)
                                {
                                    if (varColumnLoop == varDelete_Column_ColumnIndex)
                                    {
                                        if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString()) == true)
                                        {
                                            break;
                                        }
                                    }

                                    if (varColumnLoop == varDelete_Column_ColumnIndex)
                                    {
                                        if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString()) == true)
                                        {
                                            break;
                                        }
                                    }

                                    if (Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString() == Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString())
                                    {
                                        varMatchedColumnCount++;
                                    }

                                    if (varMatchedColumnCount == varTotalColumnCount)
                                    {
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                if (varIgnoreDeleteCol)
                {
                    for (int varLoop1 = 0; varLoop1 < Grid_DataTable.Rows.Count; varLoop1++)
                    {
                        for (int varLoop2 = varLoop1 + 1; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
                        {
                            varMatchedColumnCount = 0;
                            varArrayCounter = 0;

                            for (int varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++)
                            {
                                if ((varColumnLoop != varExcludeID_ColumnIndex) && (varArrayCounter + 1 <= arrArg_ColIndex.Length))
                                {
                                    if (varColumnLoop == arrArg_ColIndex[varArrayCounter])
                                    {
                                        varArrayCounter++;
                                        if (Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString() == Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString())
                                        {
                                            varMatchedColumnCount++;
                                        }
                                        if (varMatchedColumnCount == arrArg_ColIndex.Length)
                                        {
                                            return false;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                //Consider delete column
                else
                {
                    for (int varLoop1 = 0; varLoop1 < Grid_DataTable.Rows.Count; varLoop1++)
                    {
                        for (int varLoop2 = varLoop1 + 1; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
                        {
                            varMatchedColumnCount = 0;
                            varArrayCounter = 0;

                            for (int varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++)
                            {
                                if ((varColumnLoop != varExcludeID_ColumnIndex) && (varArrayCounter + 1 <= arrArg_ColIndex.Length))
                                {
                                    if (varColumnLoop == varDelete_Column_ColumnIndex)
                                    {
                                        if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString()) == true)
                                        {
                                            break;
                                        }
                                    }

                                    if (varColumnLoop == varDelete_Column_ColumnIndex)
                                    {
                                        if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString()) == true)
                                        {
                                            break;
                                        }
                                    }

                                    if (varColumnLoop == arrArg_ColIndex[varArrayCounter])
                                    {
                                        varArrayCounter++;

                                        if (Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString() == Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString())
                                        {
                                            varMatchedColumnCount++;
                                        }

                                        //if (varMatchedColumnCount == arrArg_ColIndex.Length)
                                        //{
                                        //    return false;
                                        //}
                                        if (varMatchedColumnCount == arrArg_ColIndex.Length)
                                        {
                                            rdGrid.MasterTableView.ItemStyle.BackColor = System.Drawing.Color.White;
                                            rdGrid.Items[varLoop1].BackColor = System.Drawing.Color.Tan;
                                            rdGrid.Items[varLoop2].BackColor = System.Drawing.Color.Tan;
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + (varLoop1 + 1) + " & " + (varLoop2 + 1));
                                            return false;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }
        public static bool Check_For_Grid_Repeated_Row_Information_New(RadGrid rdGrid, DataTable Grid_DataTable, BL_Common.Common.Enum_Column_DataType enumColumn_DataType, int varDelete_Column_ColumnIndex, bool varIgnoreDeleteCol, bool varIngnoreBlankInformation, RadAjaxManager ajxmngr, DataTable DataTable_Common_Error_Msg_Session, params int[] arrArg_ColIndex)
        {
            DataTable Grid_DataTable_Copy = new DataTable();
            Grid_DataTable_Copy = Grid_DataTable.Copy();

            int varTotalColumnCount = Grid_DataTable.Columns.Count;
            int varMatchedColumnCount;
            int varArrayCounter;

            for (int varLoop1 = 0; varLoop1 < Grid_DataTable.Rows.Count; varLoop1++)
            {
                for (int varLoop2 = varLoop1 + 1; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
                {
                    varMatchedColumnCount = 0;
                    varArrayCounter = 0;

                    for (int varColumnLoop = 0; varColumnLoop < varTotalColumnCount; varColumnLoop++)
                    {
                        if ((varArrayCounter + 1 <= arrArg_ColIndex.Length))
                        {
                            if (varIgnoreDeleteCol == false)
                            {
                                if (varColumnLoop == varDelete_Column_ColumnIndex)
                                {
                                    if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString()) == true)
                                    {
                                        break;
                                    }
                                }
                                if (varColumnLoop == varDelete_Column_ColumnIndex)
                                {
                                    if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString()) == true)
                                    {
                                        break;
                                    }
                                }
                            }
                            if (varColumnLoop == arrArg_ColIndex[varArrayCounter])
                            {
                                if (varIngnoreBlankInformation == true)
                                {
                                    if (Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString() == "")
                                    {
                                        break;
                                    }
                                }
                                varArrayCounter++;
                                switch (enumColumn_DataType)
                                {
                                    case Common.Enum_Column_DataType.String:
                                        if (Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop].ToString() == Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop].ToString())
                                        {
                                            varMatchedColumnCount++;
                                        }
                                        break;
                                    case Common.Enum_Column_DataType.Date:
                                        if (Convert.ToDateTime(Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop]) == Convert.ToDateTime(Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop]))
                                        {
                                            varMatchedColumnCount++;
                                        }
                                        break;
                                    case Common.Enum_Column_DataType.Decimal:
                                        if (Convert.ToDecimal(Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop]) == Convert.ToDecimal(Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop]))
                                        {
                                            varMatchedColumnCount++;
                                        }
                                        break;
                                    case Common.Enum_Column_DataType.Integer:
                                        if (Convert.ToInt32(Grid_DataTable_Copy.Rows[varLoop1][varColumnLoop]) == Convert.ToInt32(Grid_DataTable_Copy.Rows[varLoop2][varColumnLoop]))
                                        {
                                            varMatchedColumnCount++;
                                        }
                                        break;
                                }
                                if (varMatchedColumnCount == arrArg_ColIndex.Length)
                                {
                                    //rdGrid.MasterTableView.ItemStyle.BackColor = System.Drawing.Color.White;
                                    //rdGrid.Items[varLoop1].BackColor = System.Drawing.Color.Tan;
                                    //rdGrid.Items[varLoop2].BackColor = System.Drawing.Color.Tan;
                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + (varLoop1 + 1) + " & " + (varLoop2 + 1));
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }

        #region Set_ReceiptMode
        public static void Set_ReceiptMode(GridEditableItem varGridEditableItem, byte varReceiptRouteID, string varReceiptModeColumnName)
        {
            RadComboBox cmbReceiptMode = varGridEditableItem[varReceiptModeColumnName].Controls[0] as RadComboBox;

            foreach (RadComboBoxItem itm in cmbReceiptMode.Items)
            {
                itm.Visible = false;
            }

            if (varReceiptRouteID == 0)
            {
                cmbReceiptMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            else
            {
                foreach (RadComboBoxItem itm in cmbReceiptMode.Items)
                {
                    switch (varReceiptRouteID)
                    {
                        case (byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash:
                            {
                                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash).ToString())
                                {
                                    itm.Visible = true;
                                }
                                else
                                {
                                    itm.Visible = false;
                                }

                                if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    itm.Visible = true;
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank:
                            {
                                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque).ToString()
                                    || itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft).ToString()
                                        || itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit).ToString()

                               )
                                {
                                    itm.Visible = true;
                                }
                                else
                                {
                                    itm.Visible = false;
                                }

                                if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    itm.Visible = true;
                                }
                            }
                            break;

                    }
                }
            }
        }
        #endregion
        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CheckForGridValue(DataSet SQL_MyDataSet_Detail_Information, DataTable SQL_MyDataTable_Error_Messages, byte btIncrementalCol1, byte btIncrementalCol2, Boolean blSeriesCanStartWithZero, Boolean blSeriesCanEndWithZero, out int pcont_error_row, out int pcont_error_field)
        {
            string pconst_grd_Delete = "Delete";
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Delete]) == false)
                    {
                        //check for compulsory column not req as it is already given in below conditions and directly checking for this condition 
                        //makes use of startwithzero and endwithzero boolean useless hence commented. nishant
                        //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol1]) == 0 || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol2]) == 0)
                        //{
                        //    // lblMessage.Text = "Please Provide Quantity.";
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol1]) == 0)
                        {
                            if (i + 1 < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count)
                            {
                                if (blSeriesCanStartWithZero == false)
                                {
                                    //lblMessage.Text = "series can't start with zero";
                                    BL_Common.Error_Message.ShowAlert(SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SlabStartCannotBeZero]["Description"].ToString());
                                    pcont_error_row = i;
                                    pcont_error_field = btIncrementalCol1;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                        }
                        else
                        {
                            if (i != 0)
                            {
                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol1]) <= Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i - 1][btIncrementalCol2]))
                                {
                                    // lblMessage.Text = "series must be in progressive order";
                                    BL_Common.Error_Message.ShowAlert(SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SlabMustBeProgressive]["Description"].ToString());
                                    pcont_error_row = i;
                                    pcont_error_field = btIncrementalCol1;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        //if second col is zero
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol2]) == 0)
                        {
                            if (i + 1 < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count)
                            {
                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i + 1][btIncrementalCol1]) != 0)
                                {
                                    //lblMessage.Text = "Zero is not allowed within series as ending number.";
                                    BL_Common.Error_Message.ShowAlert(SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SlabEndCannotBeZero]["Description"].ToString());
                                    pcont_error_row = i;
                                    pcont_error_field = btIncrementalCol2;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                                else
                                {
                                    if (blSeriesCanEndWithZero == false)
                                    {
                                        // lblMessage.Text = "Zero is not allowed as ending number in series.";
                                        BL_Common.Error_Message.ShowAlert(SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SlabEndCannotBeZero]["Description"].ToString());
                                        pcont_error_row = i;
                                        pcont_error_field = btIncrementalCol2;
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                            }
                            else
                            {
                                if (blSeriesCanEndWithZero == false)
                                {
                                    // lblMessage.Text = "Zero is not allowed as ending number in series.";
                                    BL_Common.Error_Message.ShowAlert(SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SlabEndCannotBeZero]["Description"].ToString());
                                    pcont_error_row = i;
                                    pcont_error_field = btIncrementalCol2;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                        }

                        //ending range must be greater than starting range
                        if (blSeriesCanEndWithZero == false)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol1]) >= Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol2]))
                            {
                                //lblMessage.Text = "Starting number can not be greater than ending number in series";
                                BL_Common.Error_Message.ShowAlert(SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SlabStartMustBeGreater]["Description"].ToString());
                                pcont_error_row = i;
                                pcont_error_field = btIncrementalCol1;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else
                        {
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == i)
                            {
                                ////if upper limit greater thn lower limit and it is last row and its value is not zero, where zero is allowed throw error
                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol1]) >= Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol2]) && Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol2]) != 0)
                                {
                                    //lblMessage.Text = "Starting number can not be greater than ending number in series";
                                    BL_Common.Error_Message.ShowAlert(SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SlabStartMustBeGreater]["Description"].ToString());
                                    pcont_error_row = i;
                                    pcont_error_field = btIncrementalCol2;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else
                            {
                                ////if upper limit greater thn lower limit and it is not last row, where zero is allowed throw error -- to be checked nishant
                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol1]) >= Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol2]))
                                {
                                    pcont_error_row = i;
                                    pcont_error_field = btIncrementalCol1;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            }
                        }
                    }
                }
            }
            catch
            {
                BL_Common.Error_Message.ShowAlert((SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString()));
            }
            finally
            {

            }
            pcont_error_row = 0;
            pcont_error_field = 0;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        #region Create_EmptyDataset_OnPageLoad

        public static DataSet Create_EmptyDataset_OnPageLoad(RadGrid grdRadGrid)
        {
            DataSet SQL_MY_InitialDataSet = new DataSet();
            try
            {
                DataTable SQL_MY_InitialDataTabel = new DataTable();
                for (int i = 0; i < grdRadGrid.MasterTableView.Columns.Count; i++)
                {
                    DataColumn My_DataColumn = new DataColumn();
                    if (grdRadGrid.MasterTableView.Columns[i].UniqueName.Contains("#"))
                    {
                        My_DataColumn.ColumnName = grdRadGrid.MasterTableView.Columns[i].UniqueName.Remove(grdRadGrid.MasterTableView.Columns[i].UniqueName.IndexOf("#"));
                    }
                    else if (grdRadGrid.MasterTableView.Columns[i].UniqueName.Contains("@"))
                    {
                        My_DataColumn.ColumnName = grdRadGrid.MasterTableView.Columns[i].UniqueName.Remove(grdRadGrid.MasterTableView.Columns[i].UniqueName.IndexOf("@"));
                    }
                    else if (grdRadGrid.MasterTableView.Columns[i].UniqueName.Contains("$"))
                    {
                        My_DataColumn.ColumnName = grdRadGrid.MasterTableView.Columns[i].UniqueName.Remove(grdRadGrid.MasterTableView.Columns[i].UniqueName.IndexOf("$"));
                    }
                    else
                    {
                        My_DataColumn.ColumnName = grdRadGrid.MasterTableView.Columns[i].UniqueName.Trim();
                    }
                    My_DataColumn.DataType = grdRadGrid.MasterTableView.Columns[i].DataType;
                    SQL_MY_InitialDataTabel.Columns.Add(My_DataColumn);
                }
                SQL_MY_InitialDataSet.Tables.Add(SQL_MY_InitialDataTabel);
            }
            catch (Exception ex)
            {
                SQL_MY_InitialDataSet = null;
                throw ex;
            }
            return SQL_MY_InitialDataSet;
        }

        #endregion

        public static void Set_Serial_Number(DataTable SQL_MyDataTable, string varEditColumn_UniqueName, string varDeleteColumn_UniqueName, string varSerialNumberColumn_UniqueName, params object[] arrArgument)
        {
            Int16 varSerialNo = 1;
            if (arrArgument.GetUpperBound(0) == -1)
            {
                for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataTable.Rows[i][varDeleteColumn_UniqueName]) == false)
                    {
                        SQL_MyDataTable.Rows[i][varSerialNumberColumn_UniqueName] = varSerialNo.ToString();
                        SQL_MyDataTable.Rows[i][varEditColumn_UniqueName] = true;
                        varSerialNo++;
                    }
                    else
                    {
                        SQL_MyDataTable.Rows[i][varSerialNumberColumn_UniqueName] = 0.ToString();
                    }
                }
            }
            else
            {
                DataRow[] My_DataRow;
                My_DataRow = SQL_MyDataTable.Select("AttributeSerialNo = " + Convert.ToInt32(arrArgument[0].ToString() == "" ? "0" : arrArgument[0].ToString()));

                for (int i = 0; i < My_DataRow.Length; i++)
                {
                    if (Convert.ToBoolean(My_DataRow[i][varDeleteColumn_UniqueName]) == false)
                    {
                        My_DataRow[i][varSerialNumberColumn_UniqueName] = varSerialNo.ToString();
                        My_DataRow[i][varEditColumn_UniqueName] = true;
                        varSerialNo++;
                    }
                    else
                    {
                        My_DataRow[i][varSerialNumberColumn_UniqueName] = 0.ToString();
                    }
                }

            }

        }


        #region CheckForGridValue

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CheckForGridValue(RadGrid rdgrid, RadAjaxManager ajxmngr, DataSet SQL_MyDataSet_Detail_Information, byte btIncrementalCol1, byte btIncrementalCol2, Boolean blSeriesCanStartWithZero, Boolean blSeriesCanEndWithZero, string varIncrementalCol1, string varIncrementalCol2)
        {
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol1]) == 0)
                    {
                        if (i + 1 < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count)
                        {
                            if (blSeriesCanStartWithZero == false)
                            {
                                Set_Focus(ajxmngr, rdgrid, i, varIncrementalCol1);
                                //lblMessage.Text = "series can't start with zero";
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                    }
                    else
                    {
                        if (i != 0)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol1]) <= Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i - 1][btIncrementalCol2]))
                            {
                                Set_Focus(ajxmngr, rdgrid, i, varIncrementalCol1);
                                // lblMessage.Text = "series must be in progressive order";
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    //if second col is zero
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol2]) == 0)
                    {
                        if (i + 1 < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count)
                        {
                            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i + 1][btIncrementalCol1]) != 0)
                            {
                                Set_Focus(ajxmngr, rdgrid, i, varIncrementalCol2);
                                //lblMessage.Text = "Zero is not allowed within series as ending number.";
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else
                            {
                                if (blSeriesCanEndWithZero == false)
                                {
                                    Set_Focus(ajxmngr, rdgrid, i, varIncrementalCol2);
                                    // lblMessage.Text = "Zero is not allowed as ending number in series.";
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                        else
                        {
                            if (blSeriesCanEndWithZero == false)
                            {
                                Set_Focus(ajxmngr, rdgrid, i, varIncrementalCol2);
                                // lblMessage.Text = "Zero is not allowed as ending number in series.";
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                    }

                    //ending range must be greater than starting range
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol1]) >= Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][btIncrementalCol2]))
                    {
                        Set_Focus(ajxmngr, rdgrid, i, varIncrementalCol1);
                        //lblMessage.Text = "Starting number can not be greater than ending number in series";
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch
            {
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }
        #endregion

        #region Check_For_Grid_Date_Information_With_Repeated_Column

        public static bool Check_For_Grid_Date_Information_With_Repeated_Column(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, RadGrid rdGrid, DataTable grid_Data_Table, int varEffective_From_Date_Col_index, string varEffective_From_Date_Col_Unique_Name, int varEffective_To_Date_Col_index, string varEffective_To_Date_Col_Unique_Name, int varDelete_Column_ColumnIndex, bool varIgnoreDeleteCol, DataTable DataTable_Common_Error_Msg_Session, params int[] arrArgument_Consider_Repeated_ColIndex)
        {
            int varCountEqualCol = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            // to ignore delete col
            if (varIgnoreDeleteCol == true)
            {
                for (int OuterRowIndex = 0; OuterRowIndex < grid_Data_Table.Rows.Count; OuterRowIndex++)
                {
                    varCountEqualCol = 0;

                    // check Effective To Date should not be less than or Equal to Effective From Date
                    if (Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]) < objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]) > objLogin_Information.LoginFinYearEndingDate)
                    {
                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                        //ajxmngr.Alert("Starting Date Should be between login financial year ");
                        Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                        return false;
                    }
                    if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                    {
                        if (Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                        {
                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_To_Date_ValidRange]["Description"].ToString());
                            //ajxmngr.Alert("ending Date cannot be less than staring date");
                            Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Date_Col_Unique_Name);
                            return false;
                        }
                    }
                    if (grid_Data_Table.Rows.Count > 1)
                    {
                        for (int InnerRowIndex = OuterRowIndex + 1; InnerRowIndex < grid_Data_Table.Rows.Count; InnerRowIndex++)
                        {
                            if (arrArgument_Consider_Repeated_ColIndex.GetUpperBound(0) == -1)
                            {
                                if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                                {
                                    if ((grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] == DBNull.Value) && (Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index])))
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                        //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                        Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                                        return false;
                                    }
                                }
                                else
                                {
                                    if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] == DBNull.Value)
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                        //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                        Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                                        return false;
                                    }
                                }
                                if (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) < objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) > objLogin_Information.LoginFinYearEndingDate)
                                {
                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_FinancialYearRange]["Description"].ToString());
                                    //ajxmngr.Alert("Starting Date Should be between login financial year ");
                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                    return false;
                                }
                                if ((grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] == DBNull.Value) && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index])))
                                {
                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_Slab_Fail]["Description"].ToString());
                                    //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                    return false;
                                }
                                if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                                {
                                    if (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]))
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_To_Date_ValidRange]["Description"].ToString());
                                        //ajxmngr.Alert("ending Date cannot be less than staring date");
                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Date_Col_Unique_Name);
                                        return false;
                                    }
                                    if (
                                            (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) >= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                                        && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]))
                                        )
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_Slab_Fail]["Description"].ToString());
                                        //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                        return false;
                                    }
                                    if (
                                            (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) >= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                                        && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]))
                                        )
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                        //ajxmngr.Alert("ending Date should be grater than previous row ending date");
                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Date_Col_Unique_Name);
                                        return false;
                                    }
                                }
                            }
                            else
                            {
                                for (int ColIndex = 0; ColIndex < arrArgument_Consider_Repeated_ColIndex.Length; ColIndex++)
                                {
                                    if (grid_Data_Table.Rows[OuterRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString() == grid_Data_Table.Rows[InnerRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString())
                                    {
                                        varCountEqualCol++;
                                    }
                                }
                                if (varCountEqualCol == arrArgument_Consider_Repeated_ColIndex.Length)
                                {
                                    if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                                    {
                                        if ((grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] == DBNull.Value) && (Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index])))
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                            //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                            Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                                            return false;
                                        }
                                    }
                                    else
                                    {
                                        if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] == DBNull.Value)
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                            //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                            Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                                            return false;
                                        }
                                    }
                                    if (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) < objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) > objLogin_Information.LoginFinYearEndingDate)
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                                        //ajxmngr.Alert("Starting Date Should be between login financial year ");
                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                        return false;
                                    }
                                    if ((grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] == DBNull.Value) && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index])))
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_Slab_Fail]["Description"].ToString());
                                        //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                        return false;
                                    }
                                    if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                                    {
                                        if (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]))
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_To_Date_ValidRange]["Description"].ToString());
                                            //ajxmngr.Alert("ending Date cannot be less than staring date");
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Date_Col_Unique_Name);//Effective To Date should be greater than Effective From 
                                            return false;
                                        }
                                        if (
                                                (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) >= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                                            && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]))
                                            )
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_Slab_Fail]["Description"].ToString());
                                            //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                            return false;
                                        }
                                        if (
                                                (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) >= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                                            && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]))
                                            )
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                            //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Date_Col_Unique_Name);
                                            return false;
                                        }
                                    }
                                    varCountEqualCol = 0;
                                }
                                else
                                {
                                    varCountEqualCol = 0;
                                }
                            }
                        }// Inner For
                    }
                }
            }
            else
            {
                for (int OuterRowIndex = 0; OuterRowIndex < grid_Data_Table.Rows.Count; OuterRowIndex++)
                {
                    varCountEqualCol = 0;
                    if (Convert.ToBoolean(grid_Data_Table.Rows[OuterRowIndex][varDelete_Column_ColumnIndex]) == false)
                    {
                        // check Effective To Date should not be less than or Equal to Effective From Date
                        if (Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]) < objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]) > objLogin_Information.LoginFinYearEndingDate)
                        {
                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                            //ajxmngr.Alert("Starting Date Should be between login financial year ");
                            Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                            return false;
                        }
                        if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                        {
                            if (Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                            {
                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_To_Date_ValidRange]["Description"].ToString());
                                //ajxmngr.Alert("ending Date cannot be less than staring date");
                                Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Date_Col_Unique_Name);
                                return false;
                            }
                        }
                        if (grid_Data_Table.Rows.Count > 1)
                        {
                            for (int InnerRowIndex = OuterRowIndex + 1; InnerRowIndex < grid_Data_Table.Rows.Count; InnerRowIndex++)
                            {
                                if (Convert.ToBoolean(grid_Data_Table.Rows[InnerRowIndex][varDelete_Column_ColumnIndex]) == false)
                                {
                                    if (arrArgument_Consider_Repeated_ColIndex.GetUpperBound(0) == -1)
                                    {
                                        if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                                        {
                                            if ((grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] == DBNull.Value) && (Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index])))
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                                //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                                Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] == DBNull.Value)
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                                //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                                Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                                                return false;
                                            }
                                        }
                                        if (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) < objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) > objLogin_Information.LoginFinYearEndingDate)
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_FinancialYearRange]["Description"].ToString());
                                            //ajxmngr.Alert("Starting Date Should be between login financial year ");
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                            return false;
                                        }
                                        if ((grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] == DBNull.Value) && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index])))
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_Slab_Fail]["Description"].ToString());
                                            //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                            return false;
                                        }
                                        if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                                        {
                                            if (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]))
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_To_Date_ValidRange]["Description"].ToString());
                                                //ajxmngr.Alert("ending Date cannot be less than staring date");
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Date_Col_Unique_Name);
                                                return false;
                                            }
                                            if (
                                                    (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) >= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                                                && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]))
                                                )
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_Slab_Fail]["Description"].ToString());
                                                //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                                return false;
                                            }
                                            if (
                                                    (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) >= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                                                && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]))
                                                )
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                                //ajxmngr.Alert("ending Date should be grater than previous row ending date");
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Date_Col_Unique_Name);
                                                return false;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        for (int ColIndex = 0; ColIndex < arrArgument_Consider_Repeated_ColIndex.Length; ColIndex++)
                                        {
                                            if (grid_Data_Table.Rows[OuterRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString() == grid_Data_Table.Rows[InnerRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString())
                                            {
                                                varCountEqualCol++;
                                            }
                                        }
                                        if (varCountEqualCol == arrArgument_Consider_Repeated_ColIndex.Length)
                                        {
                                            if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                                            {
                                                if ((grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] == DBNull.Value) && (Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index])))
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                                    //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                                    Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                                                    return false;
                                                }
                                            }
                                            else
                                            {
                                                if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index] == DBNull.Value)
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                                    //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                                    Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Date_Col_Unique_Name);
                                                    return false;
                                                }
                                            }
                                            if (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) < objLogin_Information.LoginFinYearStartingDate || Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) > objLogin_Information.LoginFinYearEndingDate)
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                                                //ajxmngr.Alert("Starting Date Should be between login financial year ");
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                                return false;
                                            }
                                            if ((grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] == DBNull.Value) && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index])))
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_Slab_Fail]["Description"].ToString());
                                                //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                                return false;
                                            }
                                            if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index] != DBNull.Value)
                                            {
                                                if (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]))
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_To_Date_ValidRange]["Description"].ToString());
                                                    //ajxmngr.Alert("ending Date cannot be less than staring date");
                                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Date_Col_Unique_Name);//Effective To Date should be greater than Effective From 
                                                    return false;
                                                }
                                                if (
                                                        (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) >= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                                                    && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]))
                                                    )
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_From_Date_Slab_Fail]["Description"].ToString());
                                                    //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Date_Col_Unique_Name);
                                                    return false;
                                                }
                                                if (
                                                        (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) >= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Date_Col_index]))
                                                    && (Convert.ToDateTime(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Date_Col_index]) <= Convert.ToDateTime(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Date_Col_index]))
                                                    )
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_To_Date_Slab_Fail]["Description"].ToString());
                                                    //ajxmngr.Alert("staring Date should be grater than previous row ending date");
                                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Date_Col_Unique_Name);
                                                    return false;
                                                }
                                            }
                                            varCountEqualCol = 0;
                                        }
                                        else
                                        {
                                            varCountEqualCol = 0;
                                        }
                                    }
                                }
                            }// Inner For
                        }
                    }
                }
            }
            return true;
        }

        #endregion


        public static void Set_Focus(RadAjaxManager ajxmngr, RadGrid rdGrid, int varRowIndex, string varColumn_UniqueName)
        {
            if (rdGrid.MasterTableView.IsItemInserted == true)
            {
                //rdGrid.Focus();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdGrid);
                GridEditableItem gi = rdGrid.MasterTableView.GetInsertItem();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (gi[varColumn_UniqueName].Controls[0]));
                //gi[varColumn_UniqueName].Controls[0].Focus();
            }
            else
            {
                rdGrid.Items[varRowIndex].Edit = true;
                rdGrid.Rebind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdGrid);
                //rdGrid.Focus();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (rdGrid.Items[varRowIndex][varColumn_UniqueName].Controls[0]));
                //rdGrid.Items[varRowIndex][varColumn_UniqueName].Controls[0].Focus();
            }
        }

        public static void Set_Grid_Label_Convention(RadGrid grdRadGrid)
        {
            foreach (GridColumn grdColumn in grdRadGrid.Columns)
            {
                if (grdColumn.UniqueName.Contains("#"))
                {
                    grdColumn.HeaderStyle.Font.Bold = true;
                }
                if (grdColumn is GridBoundColumn)
                {
                    if ((grdColumn as GridBoundColumn).ReadOnly == true)
                    {
                        grdColumn.HeaderStyle.Font.Italic = true;

                    }
                }
            }
        }

        public static void Set_Grid_Column_TabIndex(RadGrid grdRadGrid, GridItemEventArgs e, Common.Enum_SoftwareComponent enumSoftwareComponent)
        {
            if (e != null)
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;
                    Int16 varCounter = 1;
                    foreach (GridColumn grColumn in grdRadGrid.Columns)
                    {
                        if (grColumn is GridEditableColumn)
                        {
                            if (grColumn.UniqueName.Contains("$") == false && grColumn.Visible == true)
                            {
                                if (item[grColumn].Controls[0] is TextBox)
                                {
                                    (item[grColumn].Controls[0] as TextBox).TabIndex = varCounter;
                                }
                                else if (item[grColumn].Controls[0] is RadNumericTextBox)
                                {
                                    (item[grColumn].Controls[0] as RadNumericTextBox).TabIndex = varCounter;
                                }
                                else if (item[grColumn].Controls[0] is RadDatePicker)
                                {
                                    (item[grColumn].Controls[0] as RadDatePicker).TabIndex = varCounter;
                                }
                                else if (item[grColumn].Controls[0] is RadComboBox)
                                {
                                    (item[grColumn].Controls[0] as RadComboBox).TabIndex = varCounter;
                                }
                                else if (item[grColumn].Controls[0] is CheckBox)
                                {
                                    (item[grColumn].Controls[0] as CheckBox).TabIndex = varCounter;
                                }
                                else if (item[grColumn].Controls[0] is RadComboBox)
                                {
                                    (item[grColumn].Controls[0] as RadComboBox).TabIndex = varCounter;
                                }

                                if (grColumn.UniqueName == "CreatedBy")
                                {
                                    (item["Edit"].Controls[0] as ImageButton).TabIndex = varCounter;
                                    return;
                                }
                                varCounter++;
                            }


                        }
                    }
                }
            }
        }

        public static void Set_Grid_Column_Width(RadGrid grdRadGrid, GridItemEventArgs e, Common.Enum_SoftwareComponent enumSoftwareComponent)
        {
            if (e != null)
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    GridEditableItem item = (GridEditableItem)e.Item;

                    foreach (GridColumn grColumn in grdRadGrid.Columns)
                    {
                        if (grColumn is GridEditableColumn)
                        {
                            if (item[grColumn].Controls[0] is TextBox)
                            {
                                (item[grColumn].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                                (item[grColumn].Controls[0] as TextBox).AutoCompleteType = AutoCompleteType.Disabled;
                                //(item[grColumn].Controls[0] as TextBox).Skin = "Logistic_Text";
                            }
                            else if (item[grColumn].Controls[0] is RadComboBox)
                            {
                                (item[grColumn].Controls[0] as RadComboBox).EnableEmbeddedSkins = false;
                                if (
                                    enumSoftwareComponent == Common.Enum_SoftwareComponent.Finance
                                )
                                {
                                    (item[grColumn].Controls[0] as RadComboBox).Skin = "PagesSkin";
                                }

                                if (
                                    enumSoftwareComponent == Common.Enum_SoftwareComponent.Administrator
                                )
                                {
                                    (item[grColumn].Controls[0] as RadComboBox).Skin = "PagesSkin";
                                }
                                if (
                                   enumSoftwareComponent == Common.Enum_SoftwareComponent.Material_Management
                               )
                                {
                                    (item[grColumn].Controls[0] as RadComboBox).Skin = "LogisticSkin";
                                }

                                if (
                                    enumSoftwareComponent == Common.Enum_SoftwareComponent.Sales_Distribution
                                )
                                {
                                    (item[grColumn].Controls[0] as RadComboBox).Skin = "SalesDistributionSkin";
                                }

                                (item[grColumn].Controls[0] as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                            }
                            else if (item[grColumn].Controls[0] is RadNumericTextBox)
                            {
                                (item[grColumn].Controls[0] as RadNumericTextBox).EnableEmbeddedSkins = false;
                                if (
                                     enumSoftwareComponent == Common.Enum_SoftwareComponent.Finance
                                )
                                {
                                    (item[grColumn].Controls[0] as RadNumericTextBox).Skin = "PagesSkin";
                                }

                                if (
                                    enumSoftwareComponent == Common.Enum_SoftwareComponent.Administrator
                                )
                                {
                                    (item[grColumn].Controls[0] as RadNumericTextBox).Skin = "PagesSkin";
                                }
                                if (
                                    enumSoftwareComponent == Common.Enum_SoftwareComponent.Production_Planning


                                )
                                {
                                    (item[grColumn].Controls[0] as RadNumericTextBox).Skin = "PagesSkin";
                                }

                                if (enumSoftwareComponent == Common.Enum_SoftwareComponent.HR)
                                {
                                    (item[grColumn].Controls[0] as RadNumericTextBox).Skin = "HRSkin";
                                }
                                if (
                                   enumSoftwareComponent == Common.Enum_SoftwareComponent.Material_Management
                               )
                                {
                                    (item[grColumn].Controls[0] as RadNumericTextBox).Skin = "LogisticSkin";
                                }

                                if (
                                  enumSoftwareComponent == Common.Enum_SoftwareComponent.Sales_Distribution
                              )
                                {
                                    (item[grColumn].Controls[0] as RadNumericTextBox).Skin = "SalesDistributionSkin";
                                }

                                (item[grColumn].Controls[0] as RadNumericTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                                (item[grColumn].Controls[0] as RadNumericTextBox).EnabledStyle.HorizontalAlign = HorizontalAlign.Right;
                            }
                            else if (item[grColumn].Controls[0] is RadDatePicker)
                            {
                                //(item[grColumn].Controls[0] as RadDatePicker).SkinID = "DatasoftSkin_DTP_DT";
                                (item[grColumn].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                                (item[grColumn].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";
                                (item[grColumn].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                            }
                            else if (item[grColumn].Controls[0] is RadTimePicker)
                            {

                                (item[grColumn].Controls[0] as RadTimePicker).DateInput.DateFormat = "hh:mm:ss tt";
                                (item[grColumn].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "hh:mm:ss tt";
                                (item[grColumn].Controls[0] as RadTimePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                            }
                            else if (item[grColumn].Controls[0] is RadDateTimePicker)
                            {
                                (item[grColumn].Controls[0] as RadDateTimePicker).DateInput.DateFormat = "dd-MM-yyyy hh:mm:ss tt";
                                (item[grColumn].Controls[0] as RadDateTimePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy hh:mm:ss tt";
                                (item[grColumn].Controls[0] as RadDateTimePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                            }
                        }
                    }
                }
            }
        }

        public static void Set_Grid_Column_For_MultiLanguage(System.Web.SessionState.HttpSessionState Session, RadGrid grdRadGrid, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((objLogin_Information.MultiLanguageSupported == true))
            {
                foreach (GridColumn grdColumn in grdRadGrid.Columns)
                {
                    if (grdColumn.UniqueName.Contains("$") == true)
                    {
                        grdColumn.HeaderStyle.Font.Italic = true;
                        if (e != null)
                        {
                            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                            {
                                GridEditableItem item = (GridEditableItem)e.Item;
                                (item[grdColumn].Controls[0] as TextBox).ReadOnly = true;
                                (item[grdColumn].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                            }
                        }
                    }

                }
            }
            else
            {
                foreach (GridColumn grdColumn in grdRadGrid.Columns)
                {
                    if (grdColumn.UniqueName.Contains("@") == true)
                    {
                        grdColumn.Visible = false;
                    }
                    if (grdColumn.UniqueName.Contains("$") == true)
                    {
                        grdColumn.HeaderStyle.Font.Bold = true;
                    }
                }
            }
        }

        #region Set_Edit_Delete_Column

        public static void Set_Edit_Delete_Column(RadGrid grdRadGrid, DataTable SQL_MyDataTable_Detail_Information, string varEdit_ColumnUniqueName, string varDelete_Column_UniqueName, int varItemIndex)
        {
            grdRadGrid.Items[varItemIndex][varEdit_ColumnUniqueName].Enabled = Convert.ToBoolean(SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString());
            grdRadGrid.Items[varItemIndex][varEdit_ColumnUniqueName].Enabled = !Convert.ToBoolean((SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString()));
            if (Convert.ToBoolean((SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataTable_Detail_Information.Rows[(grdRadGrid.CurrentPageIndex * grdRadGrid.PageSize) + varItemIndex][varDelete_Column_UniqueName].ToString())) == true)
            {
                (grdRadGrid.Items[varItemIndex][varEdit_ColumnUniqueName].Controls[0] as ImageButton).ImageUrl = "../Image/False.JPG";
                (grdRadGrid.Items[varItemIndex][varDelete_Column_UniqueName].Controls[0] as ImageButton).ImageUrl = "../Image/True.jpg";
            }
            else
            {
                (grdRadGrid.Items[varItemIndex][varDelete_Column_UniqueName].Controls[0] as ImageButton).ImageUrl = "../Image/False.JPG";
            }
        }


        #endregion

        #region Combo_Fill_For_Grid

        public static void Combo_Fill_For_Grid(System.Web.SessionState.HttpSessionState Session, SqlDataSource ds, Common.Enum_SoftwareComponent enumSoftwareComponent, Common.Enum_SoftwareSubComponent enumSoftwareSubComponent, params object[] arrArgument)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            switch (enumSoftwareComponent)
            {

                case Common.Enum_SoftwareComponent.Auto_Tables:
                    switch (enumSoftwareSubComponent)
                    {

                        case Common.Enum_SoftwareSubComponent.HR_TAdhocIncentive:
                            ds.SelectCommand = "usp_list_HR_TIncentiveVerify";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Auto_common_RoleID;
                            Parameter Auto_common_SoftwareSubComponentID;
                            Parameter Auto_common_ParentIncentiveTypeID;
                            Parameter Auto_common_SituationID;


                            Auto_common_RoleID = new Parameter("RoleID", TypeCode.Int32, Convert.ToInt32(arrArgument[0]).ToString());
                            Auto_common_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToInt16(arrArgument[1]).ToString());
                            Auto_common_ParentIncentiveTypeID = new Parameter("ParentIncentiveTypeID", TypeCode.Int32, Convert.ToInt32(arrArgument[2]).ToString());
                            Auto_common_SituationID = new Parameter("SituationID", TypeCode.Int32, Convert.ToInt32(arrArgument[3]).ToString());


                            ds.SelectParameters.Add(Auto_common_RoleID);
                            ds.SelectParameters.Add(Auto_common_SoftwareSubComponentID);
                            ds.SelectParameters.Add(Auto_common_ParentIncentiveTypeID);
                            ds.SelectParameters.Add(Auto_common_SituationID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_Common_Bonus_Type:
                            ds.SelectCommand = "usp_list_Auto_common_BonusType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Auto_common_BonusType_LoginLanguageID;
                            Parameter Auto_common_BonusType_DisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Auto_common_BonusType_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Auto_common_BonusType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                            }
                            else
                            {
                                Auto_common_BonusType_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToInt16(arrArgument[1]).ToString());
                                Auto_common_BonusType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[2]).ToString());

                            }

                            ds.SelectParameters.Add(Auto_common_BonusType_LoginLanguageID);
                            ds.SelectParameters.Add(Auto_common_BonusType_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_List_PP_TCustomerInvoice:
                            ds.SelectCommand = "usp_Auto_list_PP_TCustomerInvoice";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Auto_list_PP_TCustomerInvoice_PartyID;
                            Parameter Auto_list_PP_TCustomerInvoice_ReferenceID;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Auto_list_PP_TCustomerInvoice_PartyID = new Parameter("PartyID", TypeCode.Int32, "0");
                                Auto_list_PP_TCustomerInvoice_ReferenceID = new Parameter("ReferenceID", TypeCode.Int32, objLogin_Information.LoginReferenceID.ToString());
                            }
                            else
                            {
                                Auto_list_PP_TCustomerInvoice_PartyID = new Parameter("PartyID", TypeCode.Int32, Convert.ToInt32(arrArgument[1]).ToString());
                                Auto_list_PP_TCustomerInvoice_ReferenceID = new Parameter("ReferenceID", TypeCode.Int32, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(Auto_list_PP_TCustomerInvoice_PartyID);
                            ds.SelectParameters.Add(Auto_list_PP_TCustomerInvoice_ReferenceID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM:
                            ds.SelectCommand = "usp_list_Auto_common_duration_MM";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter duration_SoftwaresubcomponentID;
                            Parameter duration_LoginLanguageID;
                            Parameter duration_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                duration_SoftwaresubcomponentID = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, "0");
                                duration_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                duration_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                duration_SoftwaresubcomponentID = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, ((short)arrArgument[0]).ToString());
                                duration_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[1].ToString());
                                duration_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(duration_SoftwaresubcomponentID);
                            ds.SelectParameters.Add(duration_LoginLanguageID);
                            ds.SelectParameters.Add(duration_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_common_acceptreject:
                            {
                                ds.SelectCommand = "usp_list_Auto_common_acceptreject";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;

                                Parameter Auto_common_LoginLanguageID;
                                Parameter Auto_common_DisplayBlank;

                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    Auto_common_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    Auto_common_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                                }
                                else
                                {
                                    Auto_common_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    Auto_common_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                                }

                                ds.SelectParameters.Add(Auto_common_LoginLanguageID);
                                ds.SelectParameters.Add(Auto_common_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                                break;
                            }

                        case Common.Enum_SoftwareSubComponent.Auto_common_month:
                            ds.SelectCommand = "usp_list_Auto_common_month";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Auto_common_month_LoginLanguageID;
                            Parameter Auto_common_month_DisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Auto_common_month_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Auto_common_month_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                            }
                            else
                            {
                                Auto_common_month_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Auto_common_month_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                            }

                            ds.SelectParameters.Add(Auto_common_month_LoginLanguageID);
                            ds.SelectParameters.Add(Auto_common_month_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_sd_replacementmode:
                            ds.SelectCommand = "usp_list_Auto_sd_replacementmode";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter ReplacementMode_LoginLanguageID;
                            Parameter ReplacementMode_DisplyBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                ReplacementMode_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                ReplacementMode_DisplyBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                ReplacementMode_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToByte(arrArgument[0]).ToString());
                                ReplacementMode_DisplyBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());
                            }
                            ds.SelectParameters.Add(ReplacementMode_LoginLanguageID);
                            ds.SelectParameters.Add(ReplacementMode_DisplyBlank);
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;

                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_hr_attendancetype:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_hr_attendancetype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Attendancetype_Loginlanguageid;
                            Parameter Attendancetype_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Attendancetype_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Attendancetype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                Attendancetype_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                Attendancetype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(Attendancetype_Loginlanguageid);
                            ds.SelectParameters.Add(Attendancetype_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_hr_gender:
                            ds.SelectCommand = "usp_list_Auto_hr_gender";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter gender_LoginLanguageID;
                            Parameter gender_DisplayAll;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                gender_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                gender_DisplayAll = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                gender_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                gender_DisplayAll = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(gender_LoginLanguageID);
                            ds.SelectParameters.Add(gender_DisplayAll);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_hr_leaveapplicationtype:
                            ds.SelectCommand = "usp_list_Auto_hr_leaveapplicationtype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter leaveapplicationtypeLoginLanguageID;
                            Parameter leaveapplicationtypeDisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                leaveapplicationtypeLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                leaveapplicationtypeDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());

                            }
                            else
                            {
                                leaveapplicationtypeLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                leaveapplicationtypeDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(leaveapplicationtypeLoginLanguageID);
                            ds.SelectParameters.Add(leaveapplicationtypeDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_hr_QualificationNature:
                            ds.SelectCommand = "usp_list_Auto_hr_QualificationNature";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter qualificationNature_LoginLanguageID;
                            Parameter qualificationNature_DisplayAll;
                            Parameter qualificationNature_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                qualificationNature_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                qualificationNature_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                qualificationNature_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                            }
                            else
                            {
                                qualificationNature_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                qualificationNature_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[1].ToString());
                                qualificationNature_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(qualificationNature_LoginLanguageID);
                            ds.SelectParameters.Add(qualificationNature_DisplayAll);
                            ds.SelectParameters.Add(qualificationNature_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_hr_QualificationClass:
                            ds.SelectCommand = "usp_list_Auto_hr_QualificationClass";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter qualificationClass_LoginLanguageID;
                            Parameter qualificationClass_DisplayAll;
                            Parameter qualificationClass_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                qualificationClass_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                qualificationClass_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                qualificationClass_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                qualificationClass_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                qualificationClass_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[1].ToString());
                                qualificationClass_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(qualificationClass_LoginLanguageID);
                            ds.SelectParameters.Add(qualificationClass_DisplayAll);
                            ds.SelectParameters.Add(qualificationClass_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_hr_reimbursementavailment_claimfor:
                            {
                                ds.SelectCommand = "usp_list_Auto_hr_reimbursementavailment_claimfor";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;

                                Parameter Auto_common_LoginLanguageID;
                                Parameter Auto_common_DisplayBlank;

                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    Auto_common_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    Auto_common_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                                }
                                else
                                {
                                    Auto_common_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    Auto_common_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                                }

                                ds.SelectParameters.Add(Auto_common_LoginLanguageID);
                                ds.SelectParameters.Add(Auto_common_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                                break;
                            }

                        case Common.Enum_SoftwareSubComponent.Auto_hr_relationaloperation:
                            ds.SelectCommand = "usp_list_Auto_hr_relationaloperation";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Auto_hr_relationaloperation_SoftwareSubComponentID;
                            Parameter Auto_hr_relationaloperation_LoginLanguageID;
                            Parameter Auto_hr_relationaloperation_DisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Auto_hr_relationaloperation_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEligibilityAndRecoveryRule)));
                                Auto_hr_relationaloperation_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Auto_hr_relationaloperation_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                            }
                            else
                            {
                                Auto_hr_relationaloperation_SoftwareSubComponentID = new Parameter("Softwaresubcomponentid", TypeCode.Int16, Convert.ToInt16(arrArgument[0]).ToString());
                                Auto_hr_relationaloperation_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToInt16(arrArgument[1]).ToString());
                                Auto_hr_relationaloperation_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[2]).ToString());

                            }

                            ds.SelectParameters.Add(Auto_hr_relationaloperation_SoftwareSubComponentID);
                            ds.SelectParameters.Add(Auto_hr_relationaloperation_LoginLanguageID);
                            ds.SelectParameters.Add(Auto_hr_relationaloperation_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_HR_CalculationFields:
                            ds.SelectCommand = "usp_list_Auto_HR_CalculationFields";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter CalculationFields_Loginlanguageid;
                            Parameter CalculationFields_DisplayBlank;
                            Parameter CalculationFields_SalaryHeadID;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                CalculationFields_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                CalculationFields_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                                CalculationFields_SalaryHeadID = new Parameter("SalaryHeadID", TypeCode.Int32, "0");
                            }
                            else
                            {
                                CalculationFields_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                CalculationFields_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                                CalculationFields_SalaryHeadID = new Parameter("SalaryHeadID", TypeCode.Int32, Convert.ToInt32(arrArgument[2]).ToString());
                            }
                            ds.SelectParameters.Add(CalculationFields_Loginlanguageid);
                            ds.SelectParameters.Add(CalculationFields_DisplayBlank);
                            ds.SelectParameters.Add(CalculationFields_SalaryHeadID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_hr_SectionLXXXItem:
                            {
                                ds.SelectCommand = "usp_list_Auto_hr_sectionLXXXitem";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;

                                Parameter Auto_common_LoginLanguageID;
                                Parameter Auto_common_DisplayBlank;

                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    Auto_common_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    Auto_common_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                                }
                                else
                                {
                                    Auto_common_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    Auto_common_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                                }

                                ds.SelectParameters.Add(Auto_common_LoginLanguageID);
                                ds.SelectParameters.Add(Auto_common_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                                break;
                            }

                        //
                        case Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage:
                            ds.SelectCommand = "usp_list_Auto_softwaresubcomponent_usage";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;


                            Parameter Note_LoginLanguageID;
                            Parameter Note_SoftwareSubComponentUsageID;
                            Parameter Note_DisplayAll;
                            Parameter Note_DisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Note_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Note_SoftwareSubComponentUsageID = new Parameter("SoftwareSubComponentUsageID", TypeCode.Int16, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Note_Type.ToString());
                                Note_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                Note_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());

                            }
                            else
                            {
                                Note_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Note_SoftwareSubComponentUsageID = new Parameter("SoftwareSubComponentUsageID", TypeCode.Int16, Convert.ToInt16(arrArgument[1]).ToString());
                                Note_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, Convert.ToBoolean(arrArgument[2]).ToString());
                                Note_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[3]).ToString());

                            }

                            ds.SelectParameters.Add(Note_LoginLanguageID);
                            ds.SelectParameters.Add(Note_SoftwareSubComponentUsageID);
                            ds.SelectParameters.Add(Note_DisplayAll);
                            ds.SelectParameters.Add(Note_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.PP_TAlloy:
                            ds.SelectCommand = "usp_List_Auto_Common_alloyType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter DisplayBlank1;
                            DisplayBlank1 = new Parameter("DisplayBlank", TypeCode.Int32, arrArgument[0].ToString());
                            ds.SelectParameters.Clear();
                            ds.SelectParameters.Add(DisplayBlank1);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        //\\
                        case Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk:
                            ds.SelectCommand = "usp_list_Auto_softwaresubcomponent_usage_Other";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;


                            Parameter NoteLoginLanguageID;
                            Parameter NoteSoftwareSubComponentUsageID;
                            Parameter NoteDisplayAll;
                            Parameter NoteDisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                NoteLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                NoteSoftwareSubComponentUsageID = new Parameter("SoftwareSubComponentUsageID", TypeCode.Int16, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Note_Type.ToString());
                                NoteDisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                NoteDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());

                            }
                            else
                            {
                                NoteLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                NoteSoftwareSubComponentUsageID = new Parameter("SoftwareSubComponentUsageID", TypeCode.Int16, Convert.ToInt16(arrArgument[1]).ToString());
                                NoteDisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, Convert.ToBoolean(arrArgument[2]).ToString());
                                NoteDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[3]).ToString());

                            }

                            ds.SelectParameters.Add(NoteLoginLanguageID);
                            ds.SelectParameters.Add(NoteSoftwareSubComponentUsageID);
                            ds.SelectParameters.Add(NoteDisplayAll);
                            ds.SelectParameters.Add(NoteDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        //\\
                        case Common.Enum_SoftwareSubComponent.Auto_pp_CourierRegisterStatus:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_pp_CourierRegisterStatus";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter SituationID;
                            SituationID = new Parameter("SituationID", TypeCode.Byte, arrArgument[0].ToString());


                            ds.SelectParameters.Add(SituationID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        //Auto_CommonCommunication Grid Combo Fill - Vikash
                        case Common.Enum_SoftwareSubComponent.Auto_CommonCommunication:
                            ds.SelectCommand = "usp_list_auto_commonCommunication";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                            ds.SelectCommand = "usp_list_Admin_MOrganizationUnit";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter SoftwareSubComponentID;
                            Parameter OrganizationLanguageID;
                            Parameter LoginLanguageID;
                            Parameter LoginCompanyID;
                            Parameter LoginOrganizationUnitID;
                            Parameter UserID;
                            Parameter DisplayAll;
                            Parameter DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Portal_Info.ToString());
                                OrganizationLanguageID = new Parameter("OrganizationLanguageID", TypeCode.Byte, objLogin_Information.OrganizationLanguageID.ToString());
                                LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                LoginCompanyID = new Parameter("LoginCompanyID", TypeCode.Byte, objLogin_Information.LoginCompanyID.ToString());
                                LoginOrganizationUnitID = new Parameter("LoginOrganizationUnitID", TypeCode.Byte, objLogin_Information.LoginOrganizationUnitID.ToString());
                                UserID = new Parameter("UserID", TypeCode.Int32, Convert.ToInt32(objLogin_Information.LoginUserID).ToString());
                                DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());

                            }
                            else
                            {
                                SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToInt16(arrArgument[0]).ToString());
                                OrganizationLanguageID = new Parameter("OrganizationLanguageID", TypeCode.Int32, Convert.ToInt32(arrArgument[1]).ToString());
                                LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Int32, Convert.ToInt32(arrArgument[2]).ToString());
                                LoginCompanyID = new Parameter("LoginCompanyID", TypeCode.Int32, Convert.ToInt32(arrArgument[3]).ToString());
                                LoginOrganizationUnitID = new Parameter("LoginOrganizationUnitID", TypeCode.Int32, Convert.ToInt32(arrArgument[4]).ToString());
                                UserID = new Parameter("UserID", TypeCode.Int32, Convert.ToInt32(arrArgument[5]).ToString());
                                DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, Convert.ToBoolean(arrArgument[6]).ToString());
                                DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[7]).ToString());

                            }

                            ds.SelectParameters.Add(SoftwareSubComponentID);
                            ds.SelectParameters.Add(OrganizationLanguageID);
                            ds.SelectParameters.Add(LoginLanguageID);
                            ds.SelectParameters.Add(LoginCompanyID);
                            ds.SelectParameters.Add(LoginOrganizationUnitID);
                            ds.SelectParameters.Add(UserID);
                            ds.SelectParameters.Add(DisplayAll);
                            ds.SelectParameters.Add(DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        //Prospect Status Grid Combo Fill - Vikash
                        case Common.Enum_SoftwareSubComponent.Auto_PP_ProspectStatus:
                            ds.SelectCommand = "usp_list_auto_PP_ProspectStatus";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter PSDisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                PSDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                PSDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[0].ToString());
                            }
                            ds.SelectParameters.Add(PSDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        //Price List Grid Combos
                        case Common.Enum_SoftwareSubComponent.PP_MPriceList:
                            ds.SelectCommand = "usp_list_PP_MPriceList";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter PPDisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                PPDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                PPDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[0].ToString());
                            }
                            ds.SelectParameters.Add(PPDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.Auto_HR_TimeInout:
                            ds.SelectCommand = "usp_list_Auto_HR_TimeInout";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_HR_TAttendanceAdjustment_Month:
                            ds.SelectCommand = "usp_list_Auto_HR_TAttendanceAdjustment_Month";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_Month:
                            ds.SelectCommand = "usp_list_Auto_Hr_TCfOTAndLeaveAdjustment_Month";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.HR_MSalaryHold:
                            ds.SelectCommand = "usp_list_Auto_HR_TSalary_Hold_FutureMonth";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.PP_MCity:
                            ds.SelectCommand = "usp_List_PP_City";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_HR_tOther_E_D_SalaryHead:
                            ds.SelectCommand = "usp_list_Auto_HR_tOther_E_D_SalaryHead";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_HR_TAttendanceAdjustment_Year:
                            ds.SelectCommand = "usp_list_Auto_HR_TAttendanceAdjustment_Year";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_admin_currency:
                            ds.SelectCommand = "usp_list_auto_admin_currency";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter currency_LoginLanguageID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[0].ToString());
                            }
                            ds.SelectParameters.Add(currency_LoginLanguageID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_HR_AllowanceAdjustment_Fields:
                            ds.SelectCommand = "usp_list_Auto_HR_AllowanceAdjustment_Fields";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter parma_SituationID;
                            parma_SituationID = new Parameter("SituationID", TypeCode.Byte, arrArgument[0].ToString());

                            ds.SelectParameters.Add(parma_SituationID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_fi_aa_assetstatus:
                            ds.SelectCommand = "usp_list_Auto_fi_aa_assetstatus";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter assetstatus_LoginLanguageID;
                            Parameter assetstatus_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                assetstatus_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                assetstatus_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                assetstatus_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                assetstatus_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(assetstatus_LoginLanguageID);
                            ds.SelectParameters.Add(assetstatus_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_mm_AssetStatus:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_MM_AssetStatus";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter _MM_AssetStatusID;
                            Parameter _MM_AssetStatusDisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                _MM_AssetStatusID = new Parameter("StatusID", TypeCode.Byte, 1.ToString());
                                _MM_AssetStatusDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                _MM_AssetStatusID = new Parameter("StatusID", TypeCode.Byte, arrArgument[0].ToString());
                                _MM_AssetStatusDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(_MM_AssetStatusID);
                            ds.SelectParameters.Add(_MM_AssetStatusDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.Auto_sd_criticality:
                            ds.SelectCommand = "usp_list_Auto_sd_criticality";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter criticality_LoginLanguageID;
                            Parameter criticality_DisplyBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                criticality_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                criticality_DisplyBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                criticality_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToByte(arrArgument[0]).ToString());
                                criticality_DisplyBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());
                            }
                            ds.SelectParameters.Add(criticality_LoginLanguageID);
                            ds.SelectParameters.Add(criticality_DisplyBlank);
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;

                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_mm_AssetIssueType:
                            ds.SelectCommand = "usp_list_Auto_MM_AssetIssueType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter _MM_AssetIssueTypeBlank;
                            _MM_AssetIssueTypeBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            ds.SelectParameters.Add(_MM_AssetIssueTypeBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_MM_ReorderLevel:
                            ds.SelectCommand = "usp_list_Auto_MM_ReorderLevel";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        //Ticket Management Grid Combos
                        case Common.Enum_SoftwareSubComponent.Auto_TM_Status:
                            ds.SelectCommand = "usp_list_auto_tm_status";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter TMstatusLoginLanguageID;
                            Parameter TMstatusDisplayBlank;
                            Parameter TMstatusSituationID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                TMstatusLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                TMstatusDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                                TMstatusSituationID = new Parameter("SituationID", TypeCode.Int16, 1.ToString());
                            }
                            else
                            {
                                TMstatusLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                TMstatusDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                                TMstatusSituationID = new Parameter("SituationID", TypeCode.Int16, 1.ToString());
                            }
                            ds.SelectParameters.Add(TMstatusLoginLanguageID);
                            ds.SelectParameters.Add(TMstatusDisplayBlank);
                            ds.SelectParameters.Add(TMstatusSituationID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_TM_Days:
                            ds.SelectCommand = "usp_list_Auto_TM_Days";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter TMDaysDisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                TMDaysDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                TMDaysDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[0].ToString());
                            }
                            ds.SelectParameters.Add(TMDaysDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_TM_Priority:
                            ds.SelectCommand = "usp_list_auto_tm_priority";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter TMPriorityLoginLanguageID;
                            Parameter TMPriorityDisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                TMPriorityLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                TMPriorityDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                TMPriorityLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                TMPriorityDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(TMPriorityLoginLanguageID);
                            ds.SelectParameters.Add(TMPriorityDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_TM_Attempt:
                            ds.SelectCommand = "usp_list_auto_tm_attempt";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter AttemptLoginLanguageID;
                            Parameter AttemptDisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                AttemptLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                AttemptDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                AttemptLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                AttemptDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(AttemptLoginLanguageID);
                            ds.SelectParameters.Add(AttemptDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype:
                            ds.SelectCommand = "usp_list_Auto_mm_Itemtype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Itemtype_LoginLanguageID;
                            Parameter Itemtype_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Itemtype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Itemtype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                Itemtype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Itemtype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(Itemtype_LoginLanguageID);
                            ds.SelectParameters.Add(Itemtype_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_HR_TAbsentAdjustmentType:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_HR_TAbsentAdjustmentType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_PP_InternalRedoType:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_PP_InternalRedoType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_DiscountType:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_PP_DiscountType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                            

                        case Common.Enum_SoftwareSubComponent.Auto_PP_MQueryPreference:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_PP_MQueryPreference";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        //case Common.Enum_SoftwareSubComponent.TM_QueryAnalyzer_CaseOnHoldReason:  //rupesh 27OCT2020
                        //    ds.SelectParameters.Clear();
                        //    ds.SelectCommand = "usp_list_PP_CaseOnHoldReasonType";
                        //    ds.DataSourceMode = SqlDataSourceMode.DataReader;

                        //    ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                        //    ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                        //    break;

                        case Common.Enum_SoftwareSubComponent.PP_MProcess:
                            ds.SelectCommand = "usp_list_PP_MProcess";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Process_DepartmentID;
                            Parameter Process_SituationID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Process_DepartmentID = new Parameter("DepartmentID", TypeCode.Int16, Convert.ToString(0));
                                Process_SituationID = new Parameter("SituationID", TypeCode.Int16, Convert.ToString(1));
                            }
                            else
                            {
                                Process_DepartmentID = new Parameter("DepartmentID", TypeCode.Int16, Convert.ToInt16(arrArgument[0]).ToString());
                                Process_SituationID = new Parameter("SituationID", TypeCode.Int16, Convert.ToString(1));
                            }
                            ds.SelectParameters.Add(Process_DepartmentID);
                            ds.SelectParameters.Add(Process_SituationID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_Purpose: //Add by Rupesh 20/10/2022
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_PP_Purpose";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.Auto_mm_item_planningtype:
                            {
                                ds.SelectCommand = "usp_list_Auto_mm_item_planningtype";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;

                                Parameter Auto_mm_item_planningtype_LoginLanguageID;
                                Parameter Auto_mm_item_planningtype_DisplayBlank;

                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    Auto_mm_item_planningtype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    Auto_mm_item_planningtype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                                }
                                else
                                {
                                    Auto_mm_item_planningtype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    Auto_mm_item_planningtype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                                }

                                ds.SelectParameters.Add(Auto_mm_item_planningtype_LoginLanguageID);
                                ds.SelectParameters.Add(Auto_mm_item_planningtype_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                                break;
                            }


                        case Common.Enum_SoftwareSubComponent.Auto_mm_item_source:
                            {
                                ds.SelectCommand = "usp_list_Auto_mm_item_source";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;

                                Parameter Auto_mm_item_source_LoginLanguageID;
                                Parameter Auto_mm_item_source_DisplayBlank;

                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    Auto_mm_item_source_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    Auto_mm_item_source_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                                }
                                else
                                {
                                    Auto_mm_item_source_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    Auto_mm_item_source_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                                }

                                ds.SelectParameters.Add(Auto_mm_item_source_LoginLanguageID);
                                ds.SelectParameters.Add(Auto_mm_item_source_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                                break;
                            }

                        case Common.Enum_SoftwareSubComponent.Auto_mm_item_allocationmethod:
                            {
                                ds.SelectCommand = "usp_list_Auto_mm_item_allocationmethod";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;

                                Parameter allocationmethod_LoginLanguageID;
                                Parameter allocationmethod_DisplayBlank;

                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    allocationmethod_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    allocationmethod_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                                }
                                else
                                {
                                    allocationmethod_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    allocationmethod_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                                }

                                ds.SelectParameters.Add(allocationmethod_LoginLanguageID);
                                ds.SelectParameters.Add(allocationmethod_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                                break;
                            }

                        //Added by sudhir


                        case Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType:
                            ds.SelectCommand = "usp_list_Auto_common_refdoctype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Auto_common_refdoctype_parentsoftwaresubcomponentid;
                            Parameter Auto_common_refdoctype_SoftwareSubComponentID;
                            Parameter Auto_common_refdoctype_LoginLanguageID;
                            Parameter Auto_common_refdoctype_DisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Auto_common_refdoctype_parentsoftwaresubcomponentid = new Parameter("parentsoftwaresubcomponentid", TypeCode.Int16, Convert.ToString(0));
                                Auto_common_refdoctype_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToString(0));
                                Auto_common_refdoctype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Auto_common_refdoctype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                            }
                            else
                            {
                                Auto_common_refdoctype_parentsoftwaresubcomponentid = new Parameter("parentsoftwaresubcomponentid", TypeCode.Int16, Convert.ToInt16(arrArgument[0]).ToString());
                                Auto_common_refdoctype_SoftwareSubComponentID = new Parameter("Softwaresubcomponentid", TypeCode.Int16, Convert.ToInt16(arrArgument[1]).ToString());
                                Auto_common_refdoctype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToInt16(arrArgument[2]).ToString());
                                Auto_common_refdoctype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[3]).ToString());
                            }
                            ds.SelectParameters.Clear();
                            ds.SelectParameters.Add(Auto_common_refdoctype_parentsoftwaresubcomponentid);
                            ds.SelectParameters.Add(Auto_common_refdoctype_SoftwareSubComponentID);
                            ds.SelectParameters.Add(Auto_common_refdoctype_LoginLanguageID);
                            ds.SelectParameters.Add(Auto_common_refdoctype_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_SA_CasePossibleOrNote:
                            ds.SelectCommand = "usp_list_Auto_SA_CasePossibleOrNote";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Auto_SA_CasePossibleOrNote_parentsoftwaresubcomponentid;
                            Parameter Auto_SA_CasePossibleOrNote_SoftwareSubComponentID;

                            //if (arrArgument.GetUpperBound(0) == -1)
                            //{
                            //    Auto_SA_CasePossibleOrNote_parentsoftwaresubcomponentid = new Parameter("parentsoftwaresubcomponentid", TypeCode.Int16, Convert.ToString(0));
                            //    Auto_SA_CasePossibleOrNote_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToString(0));                                
                            //}
                            //else
                            //{
                            //    Auto_SA_CasePossibleOrNote_parentsoftwaresubcomponentid = new Parameter("parentsoftwaresubcomponentid", TypeCode.Int16, Convert.ToInt16(arrArgument[0]).ToString());
                            //    Auto_SA_CasePossibleOrNote_SoftwareSubComponentID = new Parameter("Softwaresubcomponentid", TypeCode.Int16, Convert.ToInt16(arrArgument[1]).ToString());                                
                            //}
                            ds.SelectParameters.Clear();
                            //ds.SelectParameters.Add(Auto_SA_CasePossibleOrNote_parentsoftwaresubcomponentid);
                            //ds.SelectParameters.Add(Auto_SA_CasePossibleOrNote_SoftwareSubComponentID);                            

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_Tjobentry_Casestatus:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_PP_Tjobentry_CaseAction";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_acc_paymentreceiptroute";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter paymentreceiptroute_Loginlanguageid;
                            Parameter paymentreceiptroute_DisplayBlank;
                            Parameter paymentreceiptroute_SituationID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                paymentreceiptroute_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                paymentreceiptroute_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                                paymentreceiptroute_SituationID = new Parameter("SituationID", TypeCode.Int32, (0).ToString());
                            }
                            else
                            {

                                paymentreceiptroute_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                paymentreceiptroute_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                                if (arrArgument.Length == 3)
                                {
                                    paymentreceiptroute_SituationID = new Parameter("SituationID", TypeCode.Int32, arrArgument[2].ToString());
                                }
                                else
                                {
                                    paymentreceiptroute_SituationID = new Parameter("SituationID", TypeCode.Int32, (0).ToString());
                                }
                            }
                            ds.SelectParameters.Add(paymentreceiptroute_Loginlanguageid);
                            ds.SelectParameters.Add(paymentreceiptroute_DisplayBlank);
                            ds.SelectParameters.Add(paymentreceiptroute_SituationID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        //RUPESH
                        case Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_common_monthly";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_HR_MPerformanceBonus_TargetType:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_HR_MPerformanceBonus_TargetType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_HR_Quarter:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_HR_MTDS_Quarter";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_mm_Tenure:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_common_Tenure";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_common_Year:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_common_Year";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_acc_paymentreceiptmode";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter paymentreceiptmode_PaymentReceiptRouteID;
                            Parameter paymentreceiptmode_Loginlanguageid;
                            Parameter paymentreceiptmode_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                paymentreceiptmode_PaymentReceiptRouteID = new Parameter("PaymentReceiptRouteID", TypeCode.Byte, 0.ToString());
                                paymentreceiptmode_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                paymentreceiptmode_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                paymentreceiptmode_PaymentReceiptRouteID = new Parameter("PaymentReceiptRouteID", TypeCode.Byte, arrArgument[0].ToString());
                                paymentreceiptmode_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[1].ToString());
                                paymentreceiptmode_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(paymentreceiptmode_PaymentReceiptRouteID);
                            ds.SelectParameters.Add(paymentreceiptmode_Loginlanguageid);
                            ds.SelectParameters.Add(paymentreceiptmode_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        //Vishal
                        case Common.Enum_SoftwareSubComponent.Auto_softwarecomponent:
                            //ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_softwarecomponentDescription";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_Common_JobStatus:
                            //ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_Common_JobStatus";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_Common_Developers:
                            //ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_Common_Developers";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_Common_AssignedBy:
                            //ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_Common_AssignedBy";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_Common_RequirementType:
                            //ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_Common_RequirementType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_Common_IssueType:
                            //ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_Common_IssueType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        //Vishal


                        case Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus:
                            {
                                ds.SelectParameters.Clear();
                                ds.SelectCommand = "usp_list_auto_mm_stockstatus";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;
                                Parameter stockstatus_LoginLanguageID;
                                Parameter stockstatus_DisplayAll;
                                Parameter stockstatus_DisplayBlank;
                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    stockstatus_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    stockstatus_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                    stockstatus_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                                }
                                else
                                {
                                    stockstatus_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    stockstatus_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[1].ToString());
                                    stockstatus_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                                }
                                ds.SelectParameters.Add(stockstatus_LoginLanguageID);
                                ds.SelectParameters.Add(stockstatus_DisplayAll);
                                ds.SelectParameters.Add(stockstatus_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            }
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_mm_item_costingmethod:
                            ds.SelectCommand = "usp_list_Auto_mm_item_costingmethod";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Item_CostingMethod_LoginLanguageID;
                            Parameter Item_CostingMethod_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Item_CostingMethod_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Item_CostingMethod_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                Item_CostingMethod_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Item_CostingMethod_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(Item_CostingMethod_LoginLanguageID);
                            ds.SelectParameters.Add(Item_CostingMethod_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_mm_stocktype:
                            ds.SelectCommand = "usp_list_auto_mm_stocktype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter stocktype_LoginLanguageID;
                            Parameter stocktype_DisplayAll;
                            Parameter stocktype_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                stocktype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                stocktype_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                stocktype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                stocktype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                stocktype_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[1].ToString());
                                stocktype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(stocktype_LoginLanguageID);
                            ds.SelectParameters.Add(stocktype_DisplayAll);
                            ds.SelectParameters.Add(stocktype_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping:
                            {
                                //ds.SelectCommand = "usp_list_auto_mm_stockstatus_mr";
                                ds.SelectCommand = "usp_list_Auto_mm_stocktype_stocksubtype_mapping";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;
                                ds.SelectParameters.Clear();
                                Parameter stockstatus_LoginLanguageID;
                                Parameter stockstatus_stocktypeid;
                                Parameter stockstatus_DisplayAll;
                                Parameter stockstatus_DisplayBlank;
                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    stockstatus_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    stockstatus_stocktypeid = new Parameter("stocktypeid", TypeCode.Byte, 0.ToString());
                                    stockstatus_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                    stockstatus_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                                }
                                else
                                {
                                    stockstatus_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    stockstatus_stocktypeid = new Parameter("stocktypeid", TypeCode.Byte, arrArgument[1].ToString());
                                    stockstatus_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[2].ToString());
                                    stockstatus_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[3].ToString());
                                }
                                ds.SelectParameters.Add(stockstatus_LoginLanguageID);
                                ds.SelectParameters.Add(stockstatus_stocktypeid);
                                ds.SelectParameters.Add(stockstatus_DisplayAll);
                                ds.SelectParameters.Add(stockstatus_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            }
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_MM_StockSubType:
                            {
                                ds.SelectCommand = "usp_list_Auto_mm_stocksubtype";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;
                                ds.SelectParameters.Clear();
                                Parameter stockstatus_LoginLanguageID1;
                                Parameter stockstatus_DisplayAll1;
                                Parameter stockstatus_DisplayBlank1;
                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    stockstatus_LoginLanguageID1 = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    stockstatus_DisplayAll1 = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                    stockstatus_DisplayBlank1 = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                                }
                                else
                                {
                                    stockstatus_LoginLanguageID1 = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    stockstatus_DisplayAll1 = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[1].ToString());
                                    stockstatus_DisplayBlank1 = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                                }
                                ds.SelectParameters.Add(stockstatus_LoginLanguageID1);
                                ds.SelectParameters.Add(stockstatus_DisplayAll1);
                                ds.SelectParameters.Add(stockstatus_DisplayBlank1);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            }
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_mm_item_usage:
                            {
                                ds.SelectCommand = "usp_list_Auto_mm_item_usage";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;

                                Parameter Auto_mm_item_LoginLanguageID;
                                Parameter Auto_mm_item_DisplayBlank;

                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    Auto_mm_item_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    Auto_mm_item_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                                }
                                else
                                {
                                    Auto_mm_item_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                    Auto_mm_item_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                                }

                                ds.SelectParameters.Add(Auto_mm_item_LoginLanguageID);
                                ds.SelectParameters.Add(Auto_mm_item_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                                break;
                            }



                        case Common.Enum_SoftwareSubComponent.Auto_mm_physicalinventory_status:
                            ds.SelectCommand = "usp_list_Auto_mm_physicalinventory_status";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter PIStatus_Loginlanguageid;
                            Parameter PIStatus_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                PIStatus_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                PIStatus_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                PIStatus_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                PIStatus_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(PIStatus_Loginlanguageid);
                            ds.SelectParameters.Add(PIStatus_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_common_roundtype:
                            ds.SelectCommand = "usp_list_auto_common_roundtype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter common_roundtype_LoginLanguageID;
                            Parameter common_roundtype_DisplyBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                common_roundtype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                common_roundtype_DisplyBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                common_roundtype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToByte(arrArgument[0]).ToString());
                                common_roundtype_DisplyBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());
                            }
                            ds.SelectParameters.Add(common_roundtype_LoginLanguageID);
                            ds.SelectParameters.Add(common_roundtype_DisplyBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;

                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_Common_PartyTransactionType:

                            ds.SelectCommand = "usp_list_Auto_common_partytransactiontype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter party_LoginLanguageID;
                            Parameter party_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {


                                party_LoginLanguageID = new Parameter("LoginLanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                party_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());

                            }
                            else
                            {
                                party_LoginLanguageID = new Parameter("LoginLanguageid", TypeCode.Byte, "1");
                                party_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());

                            }

                            ds.SelectParameters.Add(party_LoginLanguageID);
                            ds.SelectParameters.Add(party_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_PP_MovementType:
                            {
                                ds.SelectCommand = "usp_list_Auto_PP_MovementType";
                                ds.DataSourceMode = SqlDataSourceMode.DataReader;

                                Parameter Auto_PP_MovementType_LoginLanguageID;
                                Parameter Auto_PP_MovementType_DisplayBlank;

                                if (arrArgument.GetUpperBound(0) == -1)
                                {
                                    Auto_PP_MovementType_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                    Auto_PP_MovementType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());

                                }
                                else
                                {
                                    Auto_PP_MovementType_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, Convert.ToInt16(arrArgument[0]).ToString());
                                    Auto_PP_MovementType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                                }

                                ds.SelectParameters.Add(Auto_PP_MovementType_LoginLanguageID);
                                ds.SelectParameters.Add(Auto_PP_MovementType_DisplayBlank);

                                ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                                ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                                break;
                            }
                        case Common.Enum_SoftwareSubComponent.Auto_PP_QuestionType:
                            ds.SelectCommand = "usp_list_Auto_PP_QuestionType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter questiontype_Loginlanguageid;
                            Parameter questiontype_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                questiontype_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                questiontype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                questiontype_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                questiontype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(questiontype_Loginlanguageid);
                            ds.SelectParameters.Add(questiontype_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_PageSide:
                            ds.SelectCommand = "usp_list_Auto_PP_PageSide";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter PageSide_Loginlanguageid;
                            Parameter PageSide_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                PageSide_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                PageSide_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                PageSide_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                PageSide_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(PageSide_Loginlanguageid);
                            ds.SelectParameters.Add(PageSide_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode:
                            ds.SelectCommand = "usp_list_Auto_PP_IssuingReceivingMode";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter IssuingReceivingMode_Loginlanguageid;
                            Parameter IssuingReceivingMode_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                IssuingReceivingMode_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                IssuingReceivingMode_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                IssuingReceivingMode_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                IssuingReceivingMode_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(IssuingReceivingMode_Loginlanguageid);
                            ds.SelectParameters.Add(IssuingReceivingMode_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.SA_MDesignProduct:
                            ds.SelectCommand = "usp_select_PP_MProduct_ProductWise";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter IssuingReceivingMode_ProductID;
                            Parameter IssuingReceivingMode_SituationID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                IssuingReceivingMode_ProductID = new Parameter("ProductID", TypeCode.Int32, 0.ToString());
                                IssuingReceivingMode_SituationID = new Parameter("SituationID", TypeCode.Int32, 0.ToString());
                            }
                            else
                            {
                                IssuingReceivingMode_ProductID = new Parameter("ProductID", TypeCode.Int32, arrArgument[0].ToString());
                                IssuingReceivingMode_SituationID = new Parameter("SituationID", TypeCode.Int32, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(IssuingReceivingMode_ProductID);
                            ds.SelectParameters.Add(IssuingReceivingMode_SituationID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_WarrantyCardTemplate:
                            ds.SelectCommand = "usp_list_Auto_WarrantyCardTemplate";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.Auto_DM_Status:
                            ds.SelectCommand = "usp_list_Auto_DM_Status";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_HR_MEmployeeTransfer:
                            ds.SelectCommand = "usp_list_Auto_HR_MEmployeeTransfer";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionStringTransfer;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_Admin_MOrganizationUnit:
                            ds.SelectCommand = "usp_list_Auto_Admin_MOrganizationUnit";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter LoginUserID;
 
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                LoginCompanyID = new Parameter("LoginCompanyID", TypeCode.Int32, objLogin_Information.LoginCompanyID.ToString());
                                LoginUserID = new Parameter("LoginUserID", TypeCode.Int32, objLogin_Information.LoginUserID.ToString());
                                LoginOrganizationUnitID = new Parameter("LoginOrganizationUnitID", TypeCode.Int32, objLogin_Information.LoginOrganizationID.ToString());
                            }
                            else
                            {
                                LoginCompanyID = new Parameter("LoginCompanyID", TypeCode.Int32, arrArgument[0].ToString());
                                LoginUserID = new Parameter("LoginUserID", TypeCode.Int32, arrArgument[1].ToString());
                                LoginOrganizationUnitID = new Parameter("LoginOrganizationUnitID", TypeCode.Int32, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(LoginCompanyID);
                            ds.SelectParameters.Add(LoginUserID);
                            ds.SelectParameters.Add(LoginOrganizationUnitID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.MM_MStorageSection_New:
                            ds.SelectCommand = "usp_list_Auto_Shelves_OUWise";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter OUId = null;
                            Parameter SituID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                OUId = new Parameter("OrganizationUnitID", TypeCode.Int32, arrArgument[0].ToString());
                                SituID = new Parameter("situationID", TypeCode.Int32, arrArgument[1].ToString());
                            }
                            else
                            {
                                OUId = new Parameter("OrganizationUnitID", TypeCode.Int32, arrArgument[0].ToString());
                                SituID = new Parameter("situationID", TypeCode.Int32, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(OUId);
                            ds.SelectParameters.Add(SituID);
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_PP_PageNumber:
                            ds.SelectCommand = "usp_list_Auto_PP_PageNumber";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter PageNumber_Loginlanguageid;
                            Parameter PageNumber_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                PageNumber_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                PageNumber_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                PageNumber_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                PageNumber_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(PageNumber_Loginlanguageid);
                            ds.SelectParameters.Add(PageNumber_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_FileType:
                            ds.SelectCommand = "usp_list_Auto_PP_FileType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter FileType_Loginlanguageid;
                            Parameter FileType_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                FileType_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                FileType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                FileType_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                FileType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(FileType_Loginlanguageid);
                            ds.SelectParameters.Add(FileType_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_ConsiderFieldValue:
                            ds.SelectCommand = "usp_list_Auto_PP_ConsiderFieldValue";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter ConsiderFieldValue_Loginlanguageid;
                            Parameter ConsiderFieldValue_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                ConsiderFieldValue_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                ConsiderFieldValue_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                ConsiderFieldValue_Loginlanguageid = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                ConsiderFieldValue_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(ConsiderFieldValue_Loginlanguageid);
                            ds.SelectParameters.Add(ConsiderFieldValue_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_Admin_Class_AttributeFormatType:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Auto_admin_class_attributeformattype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter ClassAttribute_InfoTypeID;
                            Parameter ClassAttribute_LoginLanguageID;
                            Parameter ClassAttribute_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                ClassAttribute_InfoTypeID = new Parameter("InfoTypeID", TypeCode.Byte, Common.Const_Zero_Value_In_String_DataType);
                                ClassAttribute_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                ClassAttribute_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                ClassAttribute_InfoTypeID = new Parameter("InfoTypeID", TypeCode.Byte, arrArgument[0].ToString());
                                ClassAttribute_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[1].ToString());
                                ClassAttribute_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(ClassAttribute_InfoTypeID);
                            ds.SelectParameters.Add(ClassAttribute_LoginLanguageID);
                            ds.SelectParameters.Add(ClassAttribute_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_common_creditdebit:
                            ds.SelectCommand = "usp_list_Auto_common_creditdebit";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter creditdebit_LoginLanguageID;
                            Parameter creditdebit_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                creditdebit_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                creditdebit_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                creditdebit_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                creditdebit_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(creditdebit_LoginLanguageID);
                            ds.SelectParameters.Add(creditdebit_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.Auto_MIS_ACCRUAL_SETUP:
                            ds.SelectCommand = "usp_list_FI_ACC_MIS_ACCRUAL_SETUP";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter ACCRUAL_LoginLanguageID;
                            Parameter ACCRUAL_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                ACCRUAL_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                ACCRUAL_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                ACCRUAL_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                ACCRUAL_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(ACCRUAL_LoginLanguageID);
                            ds.SelectParameters.Add(ACCRUAL_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_CaseType:
                            ds.SelectCommand = "usp_list_Auto_PP_CaseType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter CaseType_LoginLanguageID;
                            Parameter CaseType_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                CaseType_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                CaseType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                CaseType_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                CaseType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(CaseType_LoginLanguageID);
                            ds.SelectParameters.Add(CaseType_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment_Bulk:
                            ds.SelectCommand = "usp_list_Auto_pm_acc_paymentto_other";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;


                            Parameter LoginLanguage_ID;
                            Parameter Note_SoftwareSubComponentUsage_ID;
                            Parameter Display_All;
                            Parameter Display_Blank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                LoginLanguage_ID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Note_SoftwareSubComponentUsage_ID = new Parameter("SoftwareSubComponentUsageID", TypeCode.Int16, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Note_Type.ToString());
                                Display_All = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                Display_Blank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());

                            }
                            else
                            {
                                LoginLanguage_ID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Note_SoftwareSubComponentUsage_ID = new Parameter("SoftwareSubComponentUsageID", TypeCode.Int16, Convert.ToInt16(arrArgument[1]).ToString());
                                Display_All = new Parameter("DisplayAll", TypeCode.Boolean, Convert.ToBoolean(arrArgument[2]).ToString());
                                Display_Blank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[3]).ToString());

                            }

                            ds.SelectParameters.Add(LoginLanguage_ID);
                            ds.SelectParameters.Add(Note_SoftwareSubComponentUsage_ID);
                            ds.SelectParameters.Add(Display_All);
                            ds.SelectParameters.Add(Display_Blank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment:
                            ds.SelectCommand = "usp_list_Auto_FI_accountdefinationusagetype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter SoftwareSubComponent_UsageID;
                            Parameter Login_LanguageID;
                            Parameter DisplayBlank_1;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                SoftwareSubComponent_UsageID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MEmployeeLoanTypeDefinition.ToString());
                                Login_LanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                DisplayBlank_1 = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                SoftwareSubComponent_UsageID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToInt16(arrArgument[0]).ToString());
                                Login_LanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[1].ToString());
                                DisplayBlank_1 = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[2]).ToString());
                            }
                            ds.SelectParameters.Add(SoftwareSubComponent_UsageID);
                            ds.SelectParameters.Add(Login_LanguageID);
                            ds.SelectParameters.Add(DisplayBlank_1);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        /////Start vIVEK
                        case Common.Enum_SoftwareSubComponent.PP_MPriceListCategory:
                            ds.SelectCommand = "usp_list_Auto_PP_MPriceListCategory";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter PriceListCategory_LoginLanguageID;
                            Parameter PriceListCategory_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                PriceListCategory_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                PriceListCategory_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                PriceListCategory_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                PriceListCategory_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(PriceListCategory_LoginLanguageID);
                            ds.SelectParameters.Add(PriceListCategory_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                            ds.SelectCommand = "usp_list_Auto_PP_MJobDesign";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter JobDesign_LoginLanguageID;
                            Parameter JobDesign_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                JobDesign_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                JobDesign_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                JobDesign_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                JobDesign_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(JobDesign_LoginLanguageID);
                            ds.SelectParameters.Add(JobDesign_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        /////End
                        case Common.Enum_SoftwareSubComponent.Auto_fi_acc_PaymentMode:
                            ds.SelectCommand = "usp_list_Auto_fi_acc_PaymentMode";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter PaymentMode_LoginLanguageID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                PaymentMode_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                PaymentMode_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[0].ToString());
                            }
                            ds.SelectParameters.Add(PaymentMode_LoginLanguageID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_Common_Currency:
                            ds.SelectCommand = "usp_list_Auto_Common_Currency";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            //Parameter currency_LoginLanguageID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[0].ToString());
                            }
                            ds.SelectParameters.Add(currency_LoginLanguageID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_Common_Portal:
                            ds.SelectCommand = "usp_list_Auto_Common_Portal";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            //Parameter currency_LoginLanguageID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                                currency_LoginLanguageID = new Parameter("SituationID", TypeCode.Int16, 0.ToString());
                            }
                            else
                            {
                                currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                                currency_LoginLanguageID = new Parameter("SituationID", TypeCode.Int16, arrArgument[0].ToString());
                            }
                            ds.SelectParameters.Add(currency_LoginLanguageID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.Auto_Common_TimePart:
                            ds.SelectCommand = "usp_list_auto_common_TimePart";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            //Parameter currency_LoginLanguageID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[0].ToString());
                            }
                            ds.SelectParameters.Add(currency_LoginLanguageID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount_MISMapping:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_FI_ACC_MGeneralLedgerAccount";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter MISMapping_LoginLanguageID;
                            Parameter ControlTypeID;
                            Parameter MIS_SituationID;
                            Parameter ChartOf_AccountID;


                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                MISMapping_LoginLanguageID = new Parameter("LoginChartOfAccountID", TypeCode.Int16, objLogin_Information.LoginCompanyChartOfAccountID.ToString());
                                ControlTypeID = new Parameter("ControlAccounttypeID", TypeCode.Int16, BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Others.ToString());
                                MIS_SituationID = new Parameter("Situation", TypeCode.Int16, 0.ToString());
                                ChartOf_AccountID = new Parameter("AccountGroupID", TypeCode.Int16, 0.ToString());
                            }
                            else
                            {
                                MISMapping_LoginLanguageID = new Parameter("LoginChartOfAccountID", TypeCode.Int16, arrArgument[0].ToString());
                                ControlTypeID = new Parameter("ControlAccounttypeID", TypeCode.Int16, arrArgument[1].ToString());
                                MIS_SituationID = new Parameter("Situation", TypeCode.Int16, arrArgument[2].ToString());
                                ChartOf_AccountID = new Parameter("AccountGroupID", TypeCode.Int16, arrArgument[3].ToString());
                            }
                            ds.SelectParameters.Add(MISMapping_LoginLanguageID);
                            ds.SelectParameters.Add(ControlTypeID);
                            ds.SelectParameters.Add(MIS_SituationID);
                            ds.SelectParameters.Add(ChartOf_AccountID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_QualificationClass:
                            ds.SelectCommand = "usp_list_Auto_pp_QualificationClass";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            //Parameter qualificationClass_LoginLanguageID;
                            //Parameter qualificationClass_DisplayAll;
                            //Parameter qualificationClass_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                qualificationClass_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                qualificationClass_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                qualificationClass_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                qualificationClass_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                qualificationClass_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[1].ToString());
                                qualificationClass_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(qualificationClass_LoginLanguageID);
                            ds.SelectParameters.Add(qualificationClass_DisplayAll);
                            ds.SelectParameters.Add(qualificationClass_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_QualificationNature:
                            ds.SelectCommand = "usp_list_Auto_PP_QualificationNature";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            //Parameter qualificationNature_LoginLanguageID;
                            //Parameter qualificationNature_DisplayAll;
                            //Parameter qualificationNature_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                qualificationNature_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                qualificationNature_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                qualificationNature_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                            }
                            else
                            {
                                qualificationNature_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                qualificationNature_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[1].ToString());
                                qualificationNature_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(qualificationNature_LoginLanguageID);
                            ds.SelectParameters.Add(qualificationNature_DisplayAll);
                            ds.SelectParameters.Add(qualificationNature_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_PP_Gender:
                            ds.SelectCommand = "usp_list_Auto_pp_Gender";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Gender_LoginLanguageID;
                            Parameter Gender_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Gender_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Gender_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                            }
                            else
                            {
                                Gender_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Gender_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(Gender_LoginLanguageID);
                            ds.SelectParameters.Add(Gender_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.fi_acc_Miscellaneous_Account_Defination:
                            ds.SelectCommand = "usp_list_Auto_Common_Miscellaneous_Usage";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Miscellaneous_LoginLanguageID;
                            Parameter Miscellaneous_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Miscellaneous_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Miscellaneous_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                            }
                            else
                            {
                                Miscellaneous_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Miscellaneous_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(Miscellaneous_LoginLanguageID);
                            ds.SelectParameters.Add(Miscellaneous_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                        case Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype:
                            ds.SelectCommand = "usp_list_Auto_FI_accountdefinationusagetype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;


                            Parameter Accountdefinationusagetype_SoftwareSubComponentID;
                            Parameter Accountdefinationusagetype_LoginLanguageID;
                            Parameter Accountdefinationusagetype_DisplayBlank;
                            Parameter Accountdefinationusagetype_SituationID;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Accountdefinationusagetype_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype)));
                                Accountdefinationusagetype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Accountdefinationusagetype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");
                                Accountdefinationusagetype_SituationID = new Parameter("SituationID", TypeCode.Int32, (0).ToString());

                            }
                            else
                            {
                                Accountdefinationusagetype_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, arrArgument[0].ToString());
                                Accountdefinationusagetype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToInt16(arrArgument[1]).ToString());
                                Accountdefinationusagetype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[2]).ToString());

                                if (arrArgument.Length <= 3)
                                {
                                    Accountdefinationusagetype_SituationID = new Parameter("SituationID", TypeCode.Int32, (0).ToString());
                                }
                                else
                                {
                                    Accountdefinationusagetype_SituationID = new Parameter("SituationID", TypeCode.Int32, Convert.ToInt16(arrArgument[3]).ToString());

                                }

                            }

                            ds.SelectParameters.Add(Accountdefinationusagetype_SoftwareSubComponentID);
                            ds.SelectParameters.Add(Accountdefinationusagetype_LoginLanguageID);
                            ds.SelectParameters.Add(Accountdefinationusagetype_DisplayBlank);
                            ds.SelectParameters.Add(Accountdefinationusagetype_SituationID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_FI_accountdefinationusagetype1:
                            ds.SelectCommand = "usp_list_Auto_FI_accountdefinationusagetype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;


                            Parameter Accountdefinationusagetype_SoftwareSubComponentID1;
                            Parameter Accountdefinationusagetype_LoginLanguageID1;
                            Parameter Accountdefinationusagetype_DisplayBlank1;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Accountdefinationusagetype_SoftwareSubComponentID1 = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToString(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MItemAccountDefination)));
                                Accountdefinationusagetype_LoginLanguageID1 = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Accountdefinationusagetype_DisplayBlank1 = new Parameter("DisplayBlank", TypeCode.Boolean, "true");


                            }
                            else
                            {
                                Accountdefinationusagetype_SoftwareSubComponentID1 = new Parameter("SoftwareSubComponentID", TypeCode.Int16, arrArgument[0].ToString());
                                Accountdefinationusagetype_LoginLanguageID1 = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToInt16(arrArgument[1]).ToString());
                                Accountdefinationusagetype_DisplayBlank1 = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[2]).ToString());

                            }

                            ds.SelectParameters.Add(Accountdefinationusagetype_SoftwareSubComponentID1);
                            ds.SelectParameters.Add(Accountdefinationusagetype_LoginLanguageID1);
                            ds.SelectParameters.Add(Accountdefinationusagetype_DisplayBlank1);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_common_Status:
                            ds.SelectCommand = "usp_list_Auto_common_status";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter statusLoginLanguageID;
                            Parameter statusDisplayBlank;
                            Parameter status_SSCID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                status_SSCID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, 0.ToString());
                                statusLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                statusDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                status_SSCID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToInt16(arrArgument[0]).ToString());
                                statusLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[1].ToString());
                                statusDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(status_SSCID);
                            ds.SelectParameters.Add(statusLoginLanguageID);
                            ds.SelectParameters.Add(statusDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_HR_IncentiveType:
                            ds.SelectCommand = "usp_list_Auto_HR_IncentiveType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.HR_MIncentive_Template:
                            ds.SelectCommand = "usp_list_HR_MIncentiveTemplate_Parent";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter IncentiveTypeID;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                IncentiveTypeID = new Parameter("IncentiveTypeID", TypeCode.Int16, 0.ToString());
                            }
                            else
                            {
                                IncentiveTypeID = new Parameter("IncentiveTypeID", TypeCode.Int16, Convert.ToInt16(arrArgument[0]).ToString());
                            }
                            ds.SelectParameters.Add(IncentiveTypeID);
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        //case Common.Enum_SoftwareSubComponent.Auto_Common_Currency:
                        //    ds.SelectCommand = "usp_list_Auto_Common_Currency";
                        //    ds.DataSourceMode = SqlDataSourceMode.DataReader;
                        //    Parameter currency_LoginLanguageID;
                        //    if (arrArgument.GetUpperBound(0) == -1)
                        //    {
                        //        currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                        //    }
                        //    else
                        //    {
                        //        currency_LoginLanguageID = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[0].ToString());
                        //    }
                        //    ds.SelectParameters.Add(currency_LoginLanguageID);

                        //    ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                        //    ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                        //    break;

                        //sudhir
                        case Common.Enum_SoftwareSubComponent.Auto_fi_aa_retirementtype:
                            ds.SelectCommand = "usp_list_Auto_fi_aa_retirementtype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter RetirementTypeLoginLanguageID;
                            Parameter RetirementTypeDisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                RetirementTypeLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                RetirementTypeDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                RetirementTypeLoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                RetirementTypeDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(RetirementTypeLoginLanguageID);
                            ds.SelectParameters.Add(RetirementTypeDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_Common_Duration:
                            ds.SelectCommand = "usp_list_Auto_common_duration";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            //Parameter duration_SoftwaresubcomponentID1;
                            //Parameter duration_LoginLanguageID1;
                            //Parameter duration_DisplayBlank1;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                duration_SoftwaresubcomponentID = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, "0");
                                duration_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                duration_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                duration_SoftwaresubcomponentID = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, ((short)arrArgument[0]).ToString());
                                duration_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[1].ToString());
                                duration_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(duration_SoftwaresubcomponentID);
                            ds.SelectParameters.Add(duration_LoginLanguageID);
                            ds.SelectParameters.Add(duration_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        //case Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM:
                        //    ds.SelectCommand = "usp_list_Auto_common_duration_MM";
                        //    ds.DataSourceMode = SqlDataSourceMode.DataReader;
                        //    Parameter duration_SoftwaresubcomponentID1;
                        //    Parameter duration_LoginLanguageID1;
                        //    Parameter duration_DisplayBlank1;
                        //    if (arrArgument.GetUpperBound(0) == -1)
                        //    {
                        //        duration_SoftwaresubcomponentID1 = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, "0");
                        //        duration_LoginLanguageID1 = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                        //        duration_DisplayBlank1 = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                        //    }
                        //    else
                        //    {
                        //        duration_SoftwaresubcomponentID1 = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, ((short)arrArgument[0]).ToString());
                        //        duration_LoginLanguageID1 = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[1].ToString());
                        //        duration_DisplayBlank1 = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                        //    }
                        //    ds.SelectParameters.Add(duration_SoftwaresubcomponentID1);
                        //    ds.SelectParameters.Add(duration_LoginLanguageID1);
                        //    ds.SelectParameters.Add(duration_DisplayBlank1);

                        //    ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                        //    ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                        //    break;





                        case Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular:
                            ds.SelectCommand = "usp_list_Auto_common_onetimeregular";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter OnetimeRegular_LoginLanguageID;
                            Parameter OnetimeRegular_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                OnetimeRegular_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                OnetimeRegular_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                OnetimeRegular_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                OnetimeRegular_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(OnetimeRegular_LoginLanguageID);
                            ds.SelectParameters.Add(OnetimeRegular_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_fi_acc_controlaccounttype:
                            ds.SelectCommand = "usp_list_auto_fi_acc_controlaccounttype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter controlaccounttype_SoftwaresubcomponentID;
                            Parameter controlaccounttype_LoginLanguageID;
                            Parameter controlaccounttype_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                controlaccounttype_SoftwaresubcomponentID = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, "0");
                                controlaccounttype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                controlaccounttype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                controlaccounttype_SoftwaresubcomponentID = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, ((short)arrArgument[0]).ToString());
                                controlaccounttype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[1].ToString());
                                controlaccounttype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[2].ToString());
                            }
                            ds.SelectParameters.Add(controlaccounttype_SoftwaresubcomponentID);
                            ds.SelectParameters.Add(controlaccounttype_LoginLanguageID);
                            ds.SelectParameters.Add(controlaccounttype_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                            //case Common.Enum_SoftwareSubComponent.Auto_fi_acc_groupaccount:
                            //    ds.SelectCommand = "usp_list_Auto_fi_acc_groupaccount";
                            //    ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            //    Parameter groupaccount_SoftwaresubcomponentID;
                            //    Parameter groupaccount_LoginLanguageID;
                            //    if (arrArgument.GetUpperBound(0) == -1)
                            //    {
                            //        groupaccount_SoftwaresubcomponentID = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, Convert.ToString((short)Common.Enum_SoftwareSubComponent.Auto_fi_acc_groupaccount));
                            //        groupaccount_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                            //    }
                            //    else
                            //    {
                            //        groupaccount_SoftwaresubcomponentID = new Parameter("SoftwaresubcomponentID", TypeCode.Int16, ((short)arrArgument[0]).ToString());
                            //        groupaccount_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[1].ToString());
                            //    }
                            //    ds.SelectParameters.Add(groupaccount_SoftwaresubcomponentID);
                            //    ds.SelectParameters.Add(groupaccount_LoginLanguageID);

                            //    ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            //    ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            //    break;

                    }
                    break;
                case Common.Enum_SoftwareComponent.Administrator:
                    switch (enumSoftwareSubComponent)
                    {
                        case Common.Enum_SoftwareSubComponent.Admin_MUser:
                            ds.SelectCommand = "usp_list_Auto_Common_MobileApp_Language";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Miscellaneous_DisplayBlank;
                            //Parameter Miscellaneous_LoginLanguageID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                //Miscellaneous_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Miscellaneous_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                            }
                            else
                            {
                                //Miscellaneous_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, arrArgument[0].ToString());
                                Miscellaneous_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[0].ToString());
                            }

                            //ds.SelectParameters.Add(Miscellaneous_LoginLanguageID);
                            ds.SelectParameters.Add(Miscellaneous_DisplayBlank);
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        //case Common.Enum_SoftwareSubComponent.Auto_menuitem:
                        //    ds.SelectCommand = "usp_select_common_userdefinetype_treestructure";
                        //    ds.DataSourceMode = SqlDataSourceMode.DataReader;
                        //    Parameter Auto_userdefinetype_LoginLanguageID;
                        //    Parameter Auto_userdefinetype_UserID;

                        //    if (arrArgument.GetUpperBound(0) == -1)
                        //    {
                        //        Auto_userdefinetype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                        //        Auto_userdefinetype_UserID = new Parameter("LoginUserID", TypeCode.Int16, objLogin_Information.LoginUserID.ToString());

                        //    }
                        //    else
                        //    {
                        //        Auto_userdefinetype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToInt16(arrArgument[0]).ToString());
                        //        Auto_userdefinetype_UserID = new Parameter("LoginUserID", TypeCode.Int16, Convert.ToBoolean(arrArgument[1]).ToString());

                        //    }

                        //    ds.SelectParameters.Add(Auto_userdefinetype_LoginLanguageID);
                        //    ds.SelectParameters.Add(Auto_userdefinetype_UserID);
                        //    ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                        //    ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                        //    break;
                        //------
                        /////used meta cube procedure at present as no data in denta. change it later. done as told by sir
                        case Common.Enum_SoftwareSubComponent.Auto_menuitem://///used meta cube procedure at present as no data in denta. change it later. done as told by sir
                            ds.SelectCommand = "[usp_select_common_userdefinetype_treestructure]";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Auto_userdefinetype_LoginLanguageID;
                            Parameter Auto_userdefinetype_UserID;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Auto_userdefinetype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Auto_userdefinetype_UserID = new Parameter("LoginUserID", TypeCode.Int16, objLogin_Information.LoginUserID.ToString());

                            }
                            else
                            {
                                Auto_userdefinetype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, Convert.ToInt16(arrArgument[0]).ToString());
                                Auto_userdefinetype_UserID = new Parameter("LoginUserID", TypeCode.Int16, Convert.ToBoolean(arrArgument[1]).ToString());

                            }

                            ds.SelectParameters.Add(Auto_userdefinetype_LoginLanguageID);
                            ds.SelectParameters.Add(Auto_userdefinetype_UserID);
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Admin_Numbering_Sytem_Menuitem_New:
                            ds.SelectCommand = "usp_select_common_numberingsystem_treestructure_New";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Numbering_LoginLanguageID_Menuitem1;
                            Parameter Numbering_LoginUserID_Menuitem1;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Numbering_LoginLanguageID_Menuitem1 = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Numbering_LoginUserID_Menuitem1 = new Parameter("LoginUserID", TypeCode.Int16, objLogin_Information.LoginUserID.ToString());
                            }
                            else
                            {
                                Numbering_LoginLanguageID_Menuitem1 = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Numbering_LoginUserID_Menuitem1 = new Parameter("LoginUserID", TypeCode.Int16, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(Numbering_LoginLanguageID_Menuitem1);
                            ds.SelectParameters.Add(Numbering_LoginUserID_Menuitem1);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Admin_Numbering_Sytem_Menuitem:
                            ds.SelectCommand = "usp_select_common_numberingsystem_treestructure";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Numbering_LoginLanguageID_Menuitem;
                            Parameter Numbering_LoginUserID_Menuitem;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Numbering_LoginLanguageID_Menuitem = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Numbering_LoginUserID_Menuitem = new Parameter("LoginUserID", TypeCode.Int16, objLogin_Information.LoginUserID.ToString());
                            }
                            else
                            {
                                Numbering_LoginLanguageID_Menuitem = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Numbering_LoginUserID_Menuitem = new Parameter("LoginUserID", TypeCode.Int16, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(Numbering_LoginLanguageID_Menuitem);
                            ds.SelectParameters.Add(Numbering_LoginUserID_Menuitem);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange:
                            ds.SelectParameters.Clear();
                            ds.SelectCommand = "usp_list_Admin_mclass_attribute_validrange";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter validrange_ClassManagementID;
                            Parameter validrange_AttributeID;
                            Parameter validrange_LoginLanguageID;
                            Parameter validrange_DisplayAll;
                            Parameter validrange_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                validrange_ClassManagementID = new Parameter("ClassManagementID", TypeCode.Int32, "0");
                                validrange_AttributeID = new Parameter("AttributeID", TypeCode.Byte, "0");
                                validrange_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                validrange_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                validrange_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, true.ToString());
                            }
                            else
                            {
                                validrange_ClassManagementID = new Parameter("ClassManagementID", TypeCode.Int32, arrArgument[0].ToString());
                                validrange_AttributeID = new Parameter("AttributeID", TypeCode.Int32, arrArgument[1].ToString());
                                validrange_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[2].ToString());
                                validrange_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[3].ToString());
                                validrange_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[4].ToString());
                            }
                            ds.SelectParameters.Add(validrange_ClassManagementID);
                            ds.SelectParameters.Add(validrange_AttributeID);
                            ds.SelectParameters.Add(validrange_LoginLanguageID);
                            ds.SelectParameters.Add(validrange_DisplayAll);
                            ds.SelectParameters.Add(validrange_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Common_Userdefinetype: //uncommet by rupesh 27Oct2020
                            ds.SelectCommand = "usp_list_Common_userdefinetype";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Common_Userdefinetype_SoftwareSubComponentID;
                           // Parameter Common_Userdefinetype_LoginLanguageID;
                            Parameter Common_Userdefinetype_DisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Common_Userdefinetype_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                               // Common_Userdefinetype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Common_Userdefinetype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, objLogin_Information.LoginLanguageID.ToString());
                            }
                            else
                            {
                                Common_Userdefinetype_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, Convert.ToInt16(arrArgument[0]).ToString());
                               // Common_Userdefinetype_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[1].ToString());
                                Common_Userdefinetype_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[1].ToString());


                            }
                            ds.SelectParameters.Add(Common_Userdefinetype_SoftwareSubComponentID);
                            //ds.SelectParameters.Add(Common_Userdefinetype_LoginLanguageID);
                            ds.SelectParameters.Add(Common_Userdefinetype_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Common_NumberingSystem:
                            ds.SelectCommand = "usp_list_Common_numberingsystemdetail";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Numbering_SoftwareSubComponentID;
                            Parameter Numbering_OrganizationLanguageID;
                            Parameter Numbering_LoginLanguageID;
                            Parameter Numbering_LoginCompanyID;
                            Parameter Numbering_LoginOrganizationUnitID;
                            Parameter Numbering_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Numbering_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, "0");
                                Numbering_OrganizationLanguageID = new Parameter("OrganizationLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Numbering_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Numbering_LoginCompanyID = new Parameter("LoginCompanyID", TypeCode.Int32, objLogin_Information.LoginLanguageID.ToString());
                                Numbering_LoginOrganizationUnitID = new Parameter("LoginOrganizationUnitID", TypeCode.Int32, false.ToString());
                                Numbering_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                            }
                            else
                            {
                                Numbering_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, arrArgument[0].ToString());
                                Numbering_OrganizationLanguageID = new Parameter("OrganizationLanguageID", TypeCode.Byte, arrArgument[1].ToString());
                                Numbering_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[2].ToString());
                                Numbering_LoginCompanyID = new Parameter("LoginCompanyID", TypeCode.Int32, arrArgument[3].ToString());
                                Numbering_LoginOrganizationUnitID = new Parameter("LoginOrganizationUnitID", TypeCode.Int32, arrArgument[4].ToString());
                                Numbering_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[5].ToString());
                            }
                            ds.SelectParameters.Clear();
                            ds.SelectParameters.Add(Numbering_SoftwareSubComponentID);
                            ds.SelectParameters.Add(Numbering_OrganizationLanguageID);
                            ds.SelectParameters.Add(Numbering_LoginLanguageID);
                            ds.SelectParameters.Add(Numbering_LoginCompanyID);
                            ds.SelectParameters.Add(Numbering_LoginOrganizationUnitID);
                            ds.SelectParameters.Add(Numbering_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage:
                            ds.SelectCommand = "usp_list_Auto_softwaresubcomponent_usage_treestructure";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter Auto_softwaresubcomponent_usage_LoginLanguageID;
                            Parameter Auto_softwaresubcomponent_usage_SoftwareSubComponentUsageID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Auto_softwaresubcomponent_usage_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Auto_softwaresubcomponent_usage_SoftwareSubComponentUsageID = new Parameter("SoftwareSubComponentUsageID", TypeCode.Int32, 0.ToString());
                            }
                            else
                            {
                                Auto_softwaresubcomponent_usage_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[0].ToString());
                                Auto_softwaresubcomponent_usage_SoftwareSubComponentUsageID = new Parameter("SoftwareSubComponentUsageID", TypeCode.Int32, arrArgument[1].ToString());
                            }
                            ds.SelectParameters.Add(Auto_softwaresubcomponent_usage_LoginLanguageID);
                            ds.SelectParameters.Add(Auto_softwaresubcomponent_usage_SoftwareSubComponentUsageID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                            ds.SelectCommand = "usp_list_Admin_mclassmanagement";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter ClassManagement_InfoTypeID;
                            Parameter ClassManagement_SoftwareSubComponentID;
                            Parameter ClassManagement_LoginLanguageID;
                            Parameter ClassManagement_ModuleID;
                            Parameter ClassManagement_ModuleReferenceID;
                            Parameter ClassManagement_IsDeactivate;
                            Parameter ClassManagement_ShowAll;
                            Parameter ClassManagement_DisplayAll;
                            Parameter ClassManagement_DisplayBlank;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                ClassManagement_InfoTypeID = new Parameter("InfoTypeID", TypeCode.Byte, "0");
                                ClassManagement_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, "0");
                                ClassManagement_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                ClassManagement_ModuleID = new Parameter("ModuleID", TypeCode.Int32, "0");
                                ClassManagement_ModuleReferenceID = new Parameter("ModuleReferenceID", TypeCode.Int32, "0");
                                ClassManagement_IsDeactivate = new Parameter("IsDeactivate", TypeCode.Boolean, false.ToString());
                                ClassManagement_ShowAll = new Parameter("ShowAll", TypeCode.Boolean, false.ToString());
                                ClassManagement_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, false.ToString());
                                ClassManagement_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, false.ToString());
                            }
                            else
                            {
                                ClassManagement_InfoTypeID = new Parameter("InfoTypeID", TypeCode.Byte, arrArgument[0].ToString());
                                ClassManagement_SoftwareSubComponentID = new Parameter("SoftwareSubComponentID", TypeCode.Int16, arrArgument[1].ToString());
                                ClassManagement_LoginLanguageID = new Parameter("LoginLanguageID", TypeCode.Byte, arrArgument[2].ToString());
                                ClassManagement_ModuleID = new Parameter("ModuleID", TypeCode.Int32, arrArgument[3].ToString());
                                ClassManagement_ModuleReferenceID = new Parameter("ModuleReferenceID", TypeCode.Int32, arrArgument[4].ToString());
                                ClassManagement_IsDeactivate = new Parameter("IsDeactivate", TypeCode.Boolean, arrArgument[5].ToString());
                                ClassManagement_ShowAll = new Parameter("ShowAll", TypeCode.Boolean, arrArgument[6].ToString());
                                ClassManagement_DisplayAll = new Parameter("DisplayAll", TypeCode.Boolean, arrArgument[7].ToString());
                                ClassManagement_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, arrArgument[8].ToString());
                            }
                            ds.SelectParameters.Add(ClassManagement_InfoTypeID);
                            ds.SelectParameters.Add(ClassManagement_SoftwareSubComponentID);
                            ds.SelectParameters.Add(ClassManagement_LoginLanguageID);
                            ds.SelectParameters.Add(ClassManagement_ModuleID);
                            ds.SelectParameters.Add(ClassManagement_ModuleReferenceID);
                            ds.SelectParameters.Add(ClassManagement_IsDeactivate);
                            ds.SelectParameters.Add(ClassManagement_ShowAll);
                            ds.SelectParameters.Add(ClassManagement_DisplayAll);
                            ds.SelectParameters.Add(ClassManagement_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;



                    }
                    break;
                case Common.Enum_SoftwareComponent.Material_Management:
                    switch (enumSoftwareSubComponent)
                    {
                        case Common.Enum_SoftwareSubComponent.MM_TConsumption:
                            ds.SelectCommand = "usp_list_mm_ItemDepartmentMapping";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter ItemId;
                            ItemId = new Parameter("ItemId", TypeCode.Int32, arrArgument[0].ToString());

                            ds.SelectParameters.Clear();
                            ds.SelectParameters.Add(ItemId);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.MM_MDivision:
                            ds.SelectCommand = "usp_list_Auto_MM_MDivision";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Auto_common_BonusType_LoginLanguageID;
                            Parameter Auto_common_BonusType_DisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Auto_common_BonusType_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Auto_common_BonusType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                            }
                            else
                            {
                                Auto_common_BonusType_LoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, Convert.ToInt16(arrArgument[0]).ToString());
                                Auto_common_BonusType_DisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                            }

                            ds.SelectParameters.Add(Auto_common_BonusType_LoginLanguageID);
                            ds.SelectParameters.Add(Auto_common_BonusType_DisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                        case Common.Enum_SoftwareSubComponent.CTRL_TCommonCostCenter:
                            ds.SelectCommand = "usp_list_CTRL_mcostcenter";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;

                            Parameter Auto_common_BonusType_CLoginLanguageID;
                            Parameter Auto_common_BonusType_CDisplayBlank;

                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                Auto_common_BonusType_CLoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());
                                Auto_common_BonusType_CDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, "true");

                            }
                            else
                            {
                                Auto_common_BonusType_CLoginLanguageID = new Parameter("Loginlanguageid", TypeCode.Byte, Convert.ToInt16(arrArgument[0]).ToString());
                                Auto_common_BonusType_CDisplayBlank = new Parameter("DisplayBlank", TypeCode.Boolean, Convert.ToBoolean(arrArgument[1]).ToString());

                            }

                            ds.SelectParameters.Add(Auto_common_BonusType_CLoginLanguageID);
                            ds.SelectParameters.Add(Auto_common_BonusType_CDisplayBlank);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;


                    }
                    break;
                case Common.Enum_SoftwareComponent.Production_Planning:
                    switch (enumSoftwareSubComponent)
                    {
                        case Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                            ds.SelectCommand = "usp_List_PP_City_Station";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            Parameter ModuleID;
                            Parameter SituationID;
                            if (arrArgument.GetUpperBound(0) == -1)
                            {
                                ModuleID = new Parameter("ModuleID", TypeCode.Int32, "0");
                                SituationID = new Parameter("SituationID", TypeCode.Int32, "0");
                            }
                            else
                            {
                                ModuleID = new Parameter("ModuleID", TypeCode.Int32, "0");
                                SituationID = new Parameter("SituationID", TypeCode.Int32, "0");
                            }
                            ds.SelectParameters.Add(ModuleID);
                            ds.SelectParameters.Add(SituationID);

                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_PP_CheckType:
                            ds.SelectCommand = "usp_list_Auto_PP_CheckType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                        case Common.Enum_SoftwareSubComponent.Auto_PP_Warranty:
                            ds.SelectCommand = "usp_list_Auto_PP_Warranty";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;

                        case Common.Enum_SoftwareSubComponent.Auto_PP_DiscountType:
                            ds.SelectCommand = "usp_list_Auto_PP_DiscountType";
                            ds.DataSourceMode = SqlDataSourceMode.DataReader;
                            ds.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
                            ds.ConnectionString = BL_Common.Login_Information.varConnectionString;
                            break;
                    }
                    break;
               


            }
        }
        #endregion

        public static void Clear_Grid(RadGrid rdGrid)
        {
            if (rdGrid.MasterTableView.IsItemInserted == true)
            {
                rdGrid.MasterTableView.IsItemInserted = false;
            }
            if (rdGrid.EditItems.Count != 0)
            {
                GridIndexCollection gic;
                gic = rdGrid.EditIndexes;
                for (int i = 0; i <= gic.Count; i++)
                {
                    rdGrid.Items[gic[i]].Edit = false;
                }
            }
            rdGrid.Rebind();
        }
        public static decimal Get_Total_For_Debit_Credit(DataTable SQL_MyDataTable, BL_Common.Common.Enum_DebitCredit enumCalculateTotalFor_DebitCredit, string varDRCR_Column_UniqueName, string varAmount_Column_UniqueName, string varDelete_Column_UniqueName, bool varIgnore_Delete_Column)
        {
            Decimal varTotalAmount = 0;
            for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
            {
                if (Convert.ToByte(SQL_MyDataTable.Rows[i][varDRCR_Column_UniqueName]) == (byte)enumCalculateTotalFor_DebitCredit)
                {
                    if (varIgnore_Delete_Column == true)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDecimal(SQL_MyDataTable.Rows[i][varAmount_Column_UniqueName]);
                    }
                    else
                    {
                        if (Convert.ToBoolean(SQL_MyDataTable.Rows[i][varDelete_Column_UniqueName]) == false)
                        {
                            varTotalAmount = varTotalAmount + Convert.ToDecimal(SQL_MyDataTable.Rows[i][varAmount_Column_UniqueName]);
                        }
                    }
                }
            }
            return varTotalAmount;
        }


        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_For_Grid_DefaultValue(RadAjaxManager ajxmngr, DataTable SQL_MyDataTable, DataTable DataTable_Common_Error_Msg_Session, string varDefault_Column_Unique_Name, string varDelete_Column_Unique_Name, string varSelect_Column_Unique_Name, bool varIgnoreDeleteCol, bool varDefaultColumnISCompulsary)
        {
            DataRow[] dr;
            if (varSelect_Column_Unique_Name != "")
            {
                dr = SQL_MyDataTable.Select("" + varDefault_Column_Unique_Name + "= true and " + varSelect_Column_Unique_Name + "=true");
                if ((dr.Length != 1) && (varDefaultColumnISCompulsary == true))
                {
                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DefaultFlagInGrid]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                else if (dr.Length > 1)
                {
                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DefaultFlagInGrid]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                if (varIgnoreDeleteCol == true)
                {
                    dr = SQL_MyDataTable.Select("" + varDefault_Column_Unique_Name + "= true");
                    if ((dr.Length != 1) && (varDefaultColumnISCompulsary == true))
                    {
                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DefaultFlagInGrid]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (dr.Length > 1)
                    {
                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DefaultFlagInGrid]["Description"].ToString());
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    dr = SQL_MyDataTable.Select("" + varDefault_Column_Unique_Name + "= true and " + varDelete_Column_Unique_Name + "=false"); if ((dr.Length != 1) && (varDefaultColumnISCompulsary = true))
                        if ((dr.Length != 1) && (varDefaultColumnISCompulsary == true))
                        {
                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DefaultFlagInGrid]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (dr.Length > 1)
                        {
                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DefaultFlagInGrid]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        //public static void Set_Grid_Column_Attribute(RadAjaxManager ajxmngr, RadGrid grdRadGrid, GridItemEventArgs e, Common.Enum_SoftwareComponent enumSoftwareComponent, Control cntlFirstControl, Control cntlLastControl)
        //{
        //    if (e != null)
        //    {
        //        if (cntlLastControl is TextBox)
        //        {
        //            (cntlLastControl as TextBox).Attributes.Add("onblur", "MoveRight('" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
        //        }
        //        else if (cntlLastControl is RadTextBox)
        //        {
        //            (cntlLastControl as RadTextBox).Attributes.Add("onblur", "MoveRight('" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
        //        }
        //        else if (cntlLastControl is RadNumericTextBox)
        //        {
        //            (cntlLastControl as RadNumericTextBox).Attributes.Add("onblur", "MoveRight('" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
        //        }
        //        else if (cntlLastControl is RadComboBox)
        //        {
        //            (cntlLastControl as RadComboBox).Attributes.Add("onblur", "MoveRight('" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
        //        }
        //        //else if (cntlLastControl is CheckBox)
        //        //{
        //        //    (cntlLastControl as CheckBox).Attributes.Add("onchange", "MoveRight('" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
        //        //    (cntlLastControl as CheckBox).Attributes.Add("onfocus", "MoveRight('" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
        //        //    (cntlLastControl as CheckBox).Attributes.Add("onclick", "MoveRight('" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
        //        //}
        //        else if (cntlLastControl is RadDatePicker)
        //        {
        //            (cntlLastControl as RadDatePicker).Attributes.Add("onblur", "MoveRight('" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
        //        }
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cntlFirstControl);
        //        e.Item.Attributes.Add("onkeydown", "InsertAndCancel(" + e.Item.ItemIndex + ", " + grdRadGrid.Items.Count + ")");

        //    }
        //}


        //public static void Set_Grid_Attribute(RadGrid rdGrid)
        //{
        //    rdGrid.Attributes.Add("onfocus", "AddNewRow()");
        //}
        //sudhir
        public static void Set_Grid_AttributeForCalculationOFAssetBookValue(System.Web.SessionState.HttpSessionState Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRoundingUp, TextBox Operand1, TextBox Operand2, TextBox Operand3)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varOperand1 = Operand1.ClientID;
            string varOperand2 = Operand2.ClientID;
            string varOperand3 = Operand3.ClientID;

            if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
            {
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAssetBookValue('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAssetBookValue('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAssetBookValue('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
            }
            else
            {
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAssetBookValue('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAssetBookValue('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAssetBookValue('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
            }
        }

        public static void Set_Grid_AttributeForPriceList(System.Web.SessionState.HttpSessionState Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRoundingUp, RadNumericTextBox Operand1, RadNumericTextBox Operand2, TextBox Operand3)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varOperand1 = Operand1.ClientID;
            string varOperand2 = Operand2.ClientID;
            string varOperand3 = Operand3.ClientID;

            if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
            {
                Operand1.Attributes.Add("onkeydown", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand2.Attributes.Add("onkeydown", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand3.Attributes.Add("onkeydown", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");

            }
            else
            {
                Operand1.Attributes.Add("onkeydown", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand2.Attributes.Add("onkeydown", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand3.Attributes.Add("onkeydown", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");

            }

        }








        public static void Set_Grid_Column_Attribute(RadAjaxManager ajxmngr, RadGrid grdRadGrid, GridItemEventArgs e, Common.Enum_SoftwareComponent enumSoftwareComponent, Control cntlFirstControl, Control cntlLastControl)
        {
            if (e != null)
            {
                if (cntlLastControl is TextBox)
                {
                    (cntlLastControl as TextBox).Attributes.Add("OnKeyDown", "MoveRight('" + grdRadGrid.ID + "', '" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
                }
                else if (cntlLastControl is RadTextBox)
                {
                    (cntlLastControl as RadTextBox).Attributes.Add("OnKeyDown", "MoveRight('" + grdRadGrid.ID + "','" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
                }
                else if (cntlLastControl is RadNumericTextBox)
                {
                    (cntlLastControl as RadNumericTextBox).Attributes.Add("OnKeyDown", "MoveRight('" + grdRadGrid.ID + "','" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
                }
                else if (cntlLastControl is RadComboBox)
                {
                    (cntlLastControl as RadComboBox).Attributes.Add("OnKeyDown", "MoveRight('" + grdRadGrid.ID + "','" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
                }
                else if (cntlLastControl is RadDatePicker)
                {
                    (cntlLastControl as RadDatePicker).Attributes.Add("OnKeyDown", "MoveRight('" + grdRadGrid.ID + "','" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
                }
                else if (cntlLastControl is ImageButton)
                {
                    (cntlLastControl as ImageButton).Attributes.Add("OnKeyDown", "MoveRight('" + grdRadGrid.ID + "','" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
                }
                else if (cntlLastControl is Button)
                {
                    (cntlLastControl as Button).Attributes.Add("OnKeyDown", "MoveRight('" + grdRadGrid.ID + "','" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
                }
                else if (cntlLastControl is LinkButton)
                {
                    (cntlLastControl as LinkButton).Attributes.Add("OnKeyDown", "MoveRight('" + grdRadGrid.ID + "','" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
                }
                else if (cntlLastControl is CheckBox)
                {
                    (cntlLastControl as CheckBox).Attributes.Add("OnKeyDown", "MoveRight('" + grdRadGrid.ID + "','" + e.Item.ItemIndex + "'," + grdRadGrid.Items.Count + ");");
                }

                e.Item.Attributes.Add("onkeydown", "InsertAndCancel('" + grdRadGrid.ID + "'," + e.Item.ItemIndex + ", " + grdRadGrid.Items.Count + ")");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cntlFirstControl);
            }
        }


        public static void Set_Grid_AttributeForCalculation(string varOperator, RadNumericTextBox Operand1, RadNumericTextBox Operand2, TextBox Result)
        {
            string varOperand1 = Operand1.ClientID;
            string varOperand2 = Operand2.ClientID;
            string varResult = Result.ClientID;
            Operand1.Attributes.Add("onChange", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "'; Calculation('" + varOperator + "'," + varResult + ")");
            Operand2.Attributes.Add("onChange", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "'; Calculation('" + varOperator + "'," + varResult + ")");
            Result.Enabled = false;
        }

        #region JobEntry_Create_EmptyDataset

        public static DataSet JobEntry_Create_EmptyDataset()
        {
            DataSet SQL_MY_InitialDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_Auto_Common_Teeth";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.Fill(SQL_MY_InitialDataSet);

            }
            catch (Exception ex)
            {
                SQL_MY_InitialDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return SQL_MY_InitialDataSet;
        }

        #endregion

        #region Check_For_Grid_Number_Slab_Information_With_Repeated_Column

        public static bool Check_For_Grid_Number_Slab_Information_With_Repeated_Column(RadAjaxManager ajxmngr, RadGrid rdGrid, DataTable grid_Data_Table, int varEffective_From_Number_Col_index, string varEffective_From_Number_Col_Unique_Name, int varEffective_To_Number_Col_index, string varEffective_To_Number_Col_Unique_Name, int varDelete_Column_ColumnIndex, bool varIgnoreDeleteCol, DataTable DataTable_Common_Error_Msg_Session, bool varSlabCanBeZero, params int[] arrArgument_Consider_Repeated_ColIndex)
        {
            int varCountEqualCol = 0;

            #region // to ignore delete col
            if (varIgnoreDeleteCol == true)
            {
                for (int OuterRowIndex = 0; OuterRowIndex < grid_Data_Table.Rows.Count; OuterRowIndex++)
                {
                    varCountEqualCol = 0;

                    // check Maximumn Value should not be less than or Equal to Minimum value
                    if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                    {
                        if (varSlabCanBeZero == true)
                        {
                            if (
                                    ((Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) != 0))
                                && ((Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) != 0))
                                )
                            {
                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Number_Col_Unique_Name);
                                return false;
                            }
                        }
                        else
                        {
                            if (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                            {
                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Number_Col_Unique_Name);
                                return false;
                            }
                        }
                    }
                    if (grid_Data_Table.Rows.Count > 1)
                    {
                        for (int InnerRowIndex = OuterRowIndex + 1; InnerRowIndex < grid_Data_Table.Rows.Count; InnerRowIndex++)
                        {
                            if (arrArgument_Consider_Repeated_ColIndex.GetUpperBound(0) == -1)
                            {
                                if (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0)
                                {
                                    if ((Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index])))
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name);
                                        return false;
                                    }
                                }
                                else
                                {
                                    if (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0)
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name);
                                        return false;
                                    }
                                }
                                if ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index])))
                                {
                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name);
                                    return false;
                                }
                                if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                                {
                                    if (varSlabCanBeZero == true)
                                    {
                                        if (
                                                ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0))
                                            && ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) != 0))
                                            )
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);
                                            return false;
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]))
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);
                                            return false;
                                        }
                                    }
                                    if (
                                            (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) >= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                        && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                        )
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name);
                                        return false;
                                    }
                                    if (
                                            (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) >= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                        && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                        )
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);
                                        return false;
                                    }
                                }
                            }
                            else
                            {
                                for (int ColIndex = 0; ColIndex < arrArgument_Consider_Repeated_ColIndex.Length; ColIndex++)
                                {
                                    if (grid_Data_Table.Rows[OuterRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString() == grid_Data_Table.Rows[InnerRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString())
                                    {
                                        varCountEqualCol++;
                                    }
                                }
                                if (varCountEqualCol == arrArgument_Consider_Repeated_ColIndex.Length)
                                {
                                    if (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0)
                                    {
                                        if ((Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index])))
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name);
                                            return false;
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0)
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name);
                                            return false;
                                        }
                                    }
                                    if ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index])))
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name);
                                        return false;
                                    }
                                    if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                                    {
                                        if (varSlabCanBeZero == true)
                                        {
                                            if (
                                                ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0))
                                            && ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) != 0))
                                            )
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);//Effective To Date should be greater than Effective From 
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]))
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);//Effective To Date should be greater than Effective From 
                                                return false;
                                            }
                                        }
                                        if (
                                                (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) >= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                            && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                            )
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name);
                                            return false;
                                        }
                                        if (
                                                (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) >= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                            && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                            )
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);
                                            return false;
                                        }
                                    }
                                    varCountEqualCol = 0;
                                }
                                else
                                {
                                    varCountEqualCol = 0;
                                }
                            }
                        }// Inner For
                    }
                }
            }
            #endregion
            else
            {
                for (int OuterRowIndex = 0; OuterRowIndex < grid_Data_Table.Rows.Count; OuterRowIndex++)
                {
                    varCountEqualCol = 0;
                    if (Convert.ToBoolean(grid_Data_Table.Rows[OuterRowIndex][varDelete_Column_ColumnIndex]) == false)
                    {
                        // check Maximumn Value should not be less than or Equal to Minimum value
                        if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                        {
                            if (varSlabCanBeZero == true)
                            {
                                if (
                                        ((Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) != 0))
                                    && ((Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) != 0))
                                    )
                                {
                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                    Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Number_Col_Unique_Name);
                                    return false;
                                }
                            }
                            else
                            {
                                if (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                {
                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                    Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Number_Col_Unique_Name);
                                    return false;
                                }
                            }
                        }
                        if (grid_Data_Table.Rows.Count > 1)
                        {
                            for (int InnerRowIndex = OuterRowIndex + 1; InnerRowIndex < grid_Data_Table.Rows.Count; InnerRowIndex++)
                            {
                                if (Convert.ToBoolean(grid_Data_Table.Rows[InnerRowIndex][varDelete_Column_ColumnIndex]) == false)
                                {
                                    if (arrArgument_Consider_Repeated_ColIndex.GetUpperBound(0) == -1)
                                    {
                                        if (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0)
                                        {
                                            if ((Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index])))
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name);
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0)
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name);
                                                return false;
                                            }
                                        }
                                        if ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index])))
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name);
                                            return false;
                                        }
                                        if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                                        {
                                            if (varSlabCanBeZero == true)
                                            {
                                                if (
                                                        ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0))
                                                    && ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) != 0))
                                                    )
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);
                                                    return false;
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]))
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);
                                                    return false;
                                                }
                                            }
                                            if (
                                                    (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) >= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                                && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                                )
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name);
                                                return false;
                                            }
                                            if (
                                                    (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) >= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                                && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                                )
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);
                                                return false;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        for (int ColIndex = 0; ColIndex < arrArgument_Consider_Repeated_ColIndex.Length; ColIndex++)
                                        {
                                            if (grid_Data_Table.Rows[OuterRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString() == grid_Data_Table.Rows[InnerRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString())
                                            {
                                                varCountEqualCol++;
                                            }
                                        }
                                        if (varCountEqualCol == arrArgument_Consider_Repeated_ColIndex.Length)
                                        {
                                            if (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0)
                                            {
                                                if ((Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index])))
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                    Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name);
                                                    return false;
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0)
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                    Set_Focus(ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name);
                                                    return false;
                                                }
                                            }
                                            if ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index])))
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name);
                                                return false;
                                            }
                                            if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                                            {
                                                if (varSlabCanBeZero == true)
                                                {
                                                    if (
                                                        ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0))
                                                    && ((Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) != 0))
                                                    )
                                                    {
                                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);//Effective To Date should be greater than Effective From 
                                                        return false;
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]))
                                                    {
                                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                        Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);//Effective To Date should be greater than Effective From 
                                                        return false;
                                                    }
                                                }
                                                if (
                                                        (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) >= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                                    && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                                    )
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name);
                                                    return false;
                                                }
                                                if (
                                                        (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) >= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                                    && (Convert.ToInt32(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToInt32(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                                    )
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                    Set_Focus(ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name);
                                                    return false;
                                                }
                                            }
                                            varCountEqualCol = 0;
                                        }
                                        else
                                        {
                                            varCountEqualCol = 0;
                                        }
                                    }
                                }
                            }// Inner For
                        }
                    }
                }
            }
            return true;
        }

        #endregion

        public static void SetNumberFormat(GridEditableItem item, bool DecimalAllowed, string varColumnUniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns enumType)
        {
            (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).MinValue = 0;
            (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).MaxValue = BL_Common.Common.Const_Decimal_Max_Value;
            (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
            (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

            switch (enumType)
            {
                case Common.Enum_TypeOfDecimalColumns.Rate:
                    if (DecimalAllowed == true)
                    {
                        (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                        (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                        (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = ".";
                    }
                    else
                    {
                        (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                        (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                        (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                        (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
                    }
                    break;
                case Common.Enum_TypeOfDecimalColumns.ExchangeRate:
                    (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                    (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                    break;
                case Common.Enum_TypeOfDecimalColumns.Amount:
                    (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                    (item[varColumnUniqueName].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                    break;

            }
        }

        public static void Set_Focus_New(bool varConsiderPaging, RadAjaxManager ajxmngr, RadGrid rdGrid, int varRowIndex, string varColumn_UniqueName, bool varRebindGrid)
        {
            if (rdGrid.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdGrid);
                GridEditableItem gi = rdGrid.MasterTableView.GetInsertItem();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (gi[varColumn_UniqueName].Controls[0]));
            }
            else
            {
                if (varConsiderPaging == true)
                {
                    rdGrid.CurrentPageIndex = varRowIndex / rdGrid.PageSize;
                    rdGrid.Items[varRowIndex % rdGrid.PageSize].Edit = true;
                    if (varRebindGrid == true)
                    {
                        rdGrid.Rebind();
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdGrid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (rdGrid.Items[varRowIndex % rdGrid.PageSize][varColumn_UniqueName].Controls[0]));
                }
                else
                {
                    rdGrid.Items[varRowIndex].Edit = true;
                    if (varRebindGrid == true)
                    {
                        rdGrid.Rebind();
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdGrid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (rdGrid.Items[varRowIndex][varColumn_UniqueName].Controls[0]));
                }
            }
        }

        public static bool Check_For_Grid_Row_Status(RadAjaxManager ajxmngr, DataTable SQL_MyDataTable_Error_Messages, RadGrid grdRadGrid, bool varSuppressMessage)
        {
            if ((grdRadGrid.EditItems.Count != 0) || (grdRadGrid.MasterTableView.IsItemInserted == true))
            {
                if (varSuppressMessage == false)
                {
                    ajxmngr.Alert(SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdRadGrid);
                return false;
            }
            return true;
        }
        #region Set_Numeric field in arabic format

        public static void Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent varSoftwareComponentID, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRoundUpTo, System.Web.SessionState.HttpSessionState Session, bool varConsiderPaging, GridEditableItem itm, RadGrid grdRadGrid, params string[] arrArgument)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.English && varSoftwareComponentID == Common.Enum_SoftwareComponent.Finance)
            {
                decimal varOutput = 0;
                if (arrArgument.Length != 0)
                {
                    if (itm == null)
                    {
                        for (int i = 0; i < arrArgument.Length; i++)
                        {
                            for (int j = 0; j < grdRadGrid.Items.Count; j++)
                            {
                                if (grdRadGrid.Items[j].IsInEditMode == false)
                                {
                                    if (System.Decimal.TryParse(grdRadGrid.Items[j][arrArgument[i]].Text, out varOutput) == true)
                                    {
                                        if ((arrArgument[i] == pconst_ExchangeRate) || (arrArgument[i] == pconst_ExchangeRate_Comp))
                                        {
                                            grdRadGrid.Items[j][arrArgument[i]].Text = Math.Round(varOutput, Convert.ToInt32(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces)).ToString();
                                        }
                                        else
                                        {
                                            grdRadGrid.Items[j][arrArgument[i]].Text = Math.Round(varOutput, (int)varRoundUpTo).ToString();
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < arrArgument.Length; i++)
                        {
                            if (itm[arrArgument[i]].Controls[0] is TextBox)
                            {
                                if (System.Decimal.TryParse((itm[arrArgument[i]].Controls[0] as TextBox).Text, out varOutput) == true)
                                {
                                    if ((arrArgument[i] == pconst_ExchangeRate) || (arrArgument[i] == pconst_ExchangeRate_Comp))
                                    {
                                        (itm[arrArgument[i]].Controls[0] as TextBox).Text = Math.Round(varOutput, Convert.ToInt32(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces)).ToString();
                                    }
                                    else
                                    {
                                        (itm[arrArgument[i]].Controls[0] as TextBox).Text = Math.Round(varOutput, (int)varRoundUpTo).ToString();
                                    }

                                }

                            }
                        }
                    }
                }
            }
            else if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.Arabic)
            {
                if (arrArgument.Length != 0)
                {
                    if (itm == null)
                    {
                        for (int i = 0; i < arrArgument.Length; i++)
                        {
                            for (int j = 0; j < grdRadGrid.Items.Count; j++)
                            {
                                if (grdRadGrid.Items[j].IsInEditMode == false)
                                {
                                    grdRadGrid.Items[j][arrArgument[i]].Text = TranslateNumerals(true, grdRadGrid.Items[j][arrArgument[i]].Text);
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < arrArgument.Length; i++)
                        {
                            if (itm[arrArgument[i]].Controls[0] is TextBox)
                            {
                                (itm[arrArgument[i]].Controls[0] as TextBox).Text = TranslateNumerals(true, (itm[arrArgument[i]].Controls[0] as TextBox).Text);

                            }
                        }
                    }
                }
            }
        }

        public static string TranslateNumerals(bool varSet, string varInputText)
        {
            System.Text.StringBuilder varTranslatedText = new System.Text.StringBuilder();

            char[] cTransChar = new char[2];
            byte[] bytes = { 217, 160 };
            char[] aChars = varInputText.ToCharArray();
            if (varSet == true)
            {
                System.Text.UTF8Encoding enc = new System.Text.UTF8Encoding();
                System.Text.Decoder utf8Decoder = null;
                utf8Decoder = enc.GetDecoder();

                foreach (char c in aChars)
                {
                    if (char.IsDigit(c))
                    {
                        bytes[1] = Convert.ToByte(160 + Convert.ToInt32(char.GetNumericValue(c)));
                        utf8Decoder.GetChars(bytes, 0, 2, cTransChar, 0);
                        varTranslatedText.Append(cTransChar[0]);
                    }
                    else
                    {
                        varTranslatedText.Append(c);
                    }
                }
                return varTranslatedText.ToString();
            }
            else
            {
                foreach (char c in aChars)
                {
                    if (char.IsDigit(c))
                    {
                        varTranslatedText.Append(char.GetNumericValue(c));
                    }
                    else
                    {
                        varTranslatedText.Append(c);
                    }
                }

                return varTranslatedText.ToString();
            }
        }

        public static void Set_Numeric_Fields_Attribute_For_Arabic_Conversion(System.Web.SessionState.HttpSessionState Session, bool varConsiderPaging, GridEditableItem itm, RadGrid grdRadGrid, params string[] arrArgument)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.Arabic)
            {
                if (arrArgument.Length != 0)
                {
                    if (itm != null)
                    {
                        for (int i = 0; i < arrArgument.Length; i++)
                        {
                            if (itm[arrArgument[i]].Controls[0] is TextBox)
                            {
                                (itm[arrArgument[i]].Controls[0] as TextBox).Attributes.Add("onkeyup", "ConvertNumbersToOtherLanguage(1," + (itm[arrArgument[i]].Controls[0] as TextBox).ClientID + ")");
                            }
                        }
                    }
                }
            }
        }

        public static void Set_DateTime_Fields_In_Arabic_format(System.Web.SessionState.HttpSessionState Session, bool varConsiderPaging, GridEditableItem itm, RadGrid grdRadGrid, params string[] arrArgument)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.Arabic)
            {
                if (arrArgument.Length != 0)
                {
                    for (int i = 0; i < arrArgument.Length; i++)
                    {
                        for (int j = 0; j < itm[arrArgument[i]].Controls.Count; j++)
                        {
                            if (itm[arrArgument[i]].Controls[j].ID != null)
                            {
                                if (itm[arrArgument[i]].FindControl(itm[arrArgument[i]].Controls[j].ID) is Panel)
                                {
                                    for (int k = 0; k < (itm[arrArgument[i]].FindControl(itm[arrArgument[i]].Controls[j].ID) as Panel).Controls.Count; k++)
                                    {
                                        if ((itm[arrArgument[i]].FindControl(itm[arrArgument[i]].Controls[j].ID) as Panel).Controls[k].ID != null)
                                        {
                                            if (((itm[arrArgument[i]].FindControl(itm[arrArgument[i]].Controls[j].ID) as Panel).Controls[k]) is System.Web.UI.WebControls.Calendar)
                                            {
                                                (((itm[arrArgument[i]].FindControl(itm[arrArgument[i]].Controls[j].ID) as Panel).Controls[k]) as System.Web.UI.WebControls.Calendar).Attributes["dir"] = "rtl";
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }


        #endregion
        public static void SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent varSoftwareComponentID, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRoundUpTo, bool varCallPostBack, System.Web.SessionState.HttpSessionState Session, GridEditableItem item, bool DecimalAllowed, string varColumnUniqueName, BL_Common.Common.Enum_TypeOfDecimalColumns enumType)
        {
            Page page = System.Web.HttpContext.Current.CurrentHandler as Page;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            // currently done for account and english language.
            if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.English && varSoftwareComponentID == Common.Enum_SoftwareComponent.Finance)
            {
                bool varConvertToArabic = false;
                if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.Arabic)
                {
                    varConvertToArabic = true;
                }
                switch (enumType)
                {
                    case Common.Enum_TypeOfDecimalColumns.None:
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,false)");
                        }
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Units:
                        if (DecimalAllowed == true)
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,2,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(true ,'" + (item[varColumnUniqueName].Controls[0] as TextBox).ClientID + "',event);", true);

                        }
                        else
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,false)");
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,0,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(false ,'" + (item[varColumnUniqueName].Controls[0] as TextBox).ClientID + "',event);", true);
                        }
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Rate:
                        if (DecimalAllowed == true)
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,2,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(true ,'" + (item[varColumnUniqueName].Controls[0] as TextBox).ClientID + "',event);", true);
                        }
                        else
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,false)");
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,0,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(false ,'" + (item[varColumnUniqueName].Controls[0] as TextBox).ClientID + "',event);", true);
                        }
                        break;
                    case Common.Enum_TypeOfDecimalColumns.ExchangeRate:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,4,1000,'" + varConvertToArabic + "','" + item.ItemIndex + "')");
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Cost:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,2,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Amount:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,2,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                        break;

                    case Common.Enum_TypeOfDecimalColumns.Amount_FourPlaces:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,4,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                        break;

                    case Common.Enum_TypeOfDecimalColumns.Amount_NegativeAllow:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric_AllowNegative(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,2,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Percentage:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,2,100,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                        break;
                }

            }
            else
            {
                bool varConvertToArabic = false;
                if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.Arabic)
                {
                    varConvertToArabic = true;
                }
                switch (enumType)
                {
                    case Common.Enum_TypeOfDecimalColumns.None:
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,false)");


                        }
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Units:
                    case Common.Enum_TypeOfDecimalColumns.Rent:
                        if (DecimalAllowed == true)
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,2,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(true ,'" + (item[varColumnUniqueName].Controls[0] as TextBox).ClientID + "',event);", true);

                        }
                        else
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,false)");
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,0,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(false ,'" + (item[varColumnUniqueName].Controls[0] as TextBox).ClientID + "',event);", true);
                        }
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Rate:
                        if (DecimalAllowed == true)
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,4,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(true ,'" + (item[varColumnUniqueName].Controls[0] as TextBox).ClientID + "',event);", true);
                        }
                        else
                        {
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,false)");
                            (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,0,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                            ScriptManager.RegisterStartupScript(page, page.GetType(), "AllowDecimal", "AllowDecimal(false ,'" + (item[varColumnUniqueName].Controls[0] as TextBox).ClientID + "',event);", true);
                        }
                        break;
                    case Common.Enum_TypeOfDecimalColumns.ExchangeRate:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,4,1000,'" + varConvertToArabic + "')");
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Cost:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,4,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Amount:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,4,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Amount_NegativeAllow:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric_AllowNegative(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,4,922337203685476.5807,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                        break;
                    case Common.Enum_TypeOfDecimalColumns.Percentage:
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("OnKeyPress", "IsNumeric(this,event,true)");
                        (item[varColumnUniqueName].Controls[0] as TextBox).Attributes.Add("onblur", "CheckForDecimalPointsAndMaxValue(this,event,2,100,'" + varConvertToArabic + "','" + varCallPostBack + "','" + item.ItemIndex + "')");
                        break;


                }
            }
        }

        #region Set_StockSubType
        public static void Set_StockSubType(GridEditableItem varGridEditableItem, byte varStockTypeID, string varStockSubTypeColumnName)
        {
            RadComboBox cmbStockSubType = varGridEditableItem[varStockSubTypeColumnName].Controls[0] as RadComboBox;

            foreach (RadComboBoxItem itm in cmbStockSubType.Items)
            {
                itm.Visible = false;
            }

            if (varStockTypeID == 0)
            {
                cmbStockSubType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            else
            {
                foreach (RadComboBoxItem itm in cmbStockSubType.Items)
                {
                    switch (varStockTypeID)
                    {
                        case (byte)BL_Common.Common.Enum_StockTpe.Valueated_Stock:
                            {
                                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Quality_Inspection_Stock).ToString()
                               || itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Blocked_Stock).ToString()
                               || itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Unrestricted_Stock).ToString())
                                {
                                    itm.Visible = true;
                                }
                                else
                                {
                                    itm.Visible = false;
                                }

                                if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    itm.Visible = true;
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_StockTpe.Non_Valueated_Stock:
                            {
                                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.GR_Blocked_Stock).ToString()
                               || itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Consignment_Stock).ToString())
                                {
                                    itm.Visible = true;
                                }
                                else
                                {
                                    itm.Visible = false;
                                }

                                if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    itm.Visible = true;
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_StockTpe.Companys_Owned_Special_Stock:
                            {
                                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Stock_Of_Material_Provided_to_Supplier).ToString()
                               || itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Consignment_Stock_At_Customer).ToString()
                               || itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Returnable_Packaging_stock_At_Customer).ToString())
                                {
                                    itm.Visible = true;
                                }
                                else
                                {
                                    itm.Visible = false;
                                }

                                if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    itm.Visible = true;
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_StockTpe.Externally_Owned_Special_Stock:
                            {
                                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Supplier_consignment).ToString()
                               || itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Returnable_Transport_Packaging).ToString()
                               || itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Sales_order_Stock).ToString()
                               || itm.Value == Convert.ToByte(BL_Common.Common.Enum_StockSubType.Project_Stock).ToString())
                                {
                                    itm.Visible = true;
                                }
                                else
                                {
                                    itm.Visible = false;
                                }
                                if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    itm.Visible = true;
                                }
                            }
                            break;
                    }
                }
            }
        }
        #endregion
        //sudhir adding for account 
        #region Set_ReceiptType
        public static void Set_ReceiptType(GridEditableItem varGridEditableItem, byte varReceiptMode, string varColumnName)
        {
            RadComboBox cmbReceiptType = varGridEditableItem[varColumnName].Controls[0] as RadComboBox;

            foreach (RadComboBoxItem itm in cmbReceiptType.Items)
            {
                itm.Visible = false;
            }

            if (varReceiptMode == 0)
            {
                cmbReceiptType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
            else
            {
                foreach (RadComboBoxItem itm in cmbReceiptType.Items)
                {
                    switch (varReceiptMode)
                    {
                        case (Byte)BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank:
                            {
                                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque).ToString()
                               || itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Demand_Draft).ToString()
                                || itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Direct_Debit).ToString())
                                {
                                    itm.Visible = true;
                                }
                                else
                                {
                                    itm.Visible = false;
                                }

                                if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    itm.Visible = true;
                                }
                            }
                            break;
                        case (Byte)BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash:
                            {
                                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash).ToString())
                                {
                                    itm.Visible = true;
                                }
                                else
                                {
                                    itm.Visible = false;
                                }

                                if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    itm.Visible = true;
                                }
                            }
                            break;
                    }
                }
            }
        }
        //Sudhir Adding fo account..
        //sudhir adding for Account 
        public static void Set_Grid_CalculatingAmountWithDiscount(System.Web.SessionState.HttpSessionState Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRoundingUp, TextBox Operand1, TextBox Operand2, TextBox Operand3, TextBox Operand4, TextBox Operand5)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varOperand1 = Operand1.ClientID;
            string varOperand2 = Operand2.ClientID;
            string varOperand3 = Operand3.ClientID;
            string varOperand4 = Operand4.ClientID;
            string varOperand5 = Operand5.ClientID;

            if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
            {
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                // Operand4.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand4 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                // Operand5.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand5 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
            }
            else
            {
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                //   Operand4.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand4 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                //   Operand5.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand5 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
            }
        }
        public static void Set_Grid_CalculatingAmountWithDiscountNew(System.Web.SessionState.HttpSessionState Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRoundingUp, RadNumericTextBox Operand1, RadNumericTextBox Operand2, RadNumericTextBox Operand3, RadNumericTextBox Operand4, RadNumericTextBox Operand5)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varOperand1 = Operand1.ClientID + "_text";
            string varOperand2 = Operand2.ClientID + "_text";
            string varOperand3 = Operand3.ClientID + "_text";
            string varOperand4 = Operand4.ClientID + "_text";
            string varOperand5 = Operand5.ClientID + "_text";

            if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
            {
                //Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; alert('Hi Clicked!');");
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscountNew('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "');");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscountNew('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscountNew('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                // Operand4.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand4 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                // Operand5.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand5 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
            }
            else
            {
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscountNew('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscountNew('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscountNew('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                //   Operand4.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand4 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                //   Operand5.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "';varOperator4ClientID = '" + varOperand4 + "';varOperator5ClientID = '" + varOperand5 + "'; CalculatingAmountWithDiscount('" + varOperand5 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
            }
        }
        //sudhir adding for Account

        #endregion
        public static void Set_Grid_AttributeForCalculationOFAmount(System.Web.SessionState.HttpSessionState Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRoundingUp, TextBox Operand1, TextBox Operand2, TextBox Operand3)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varOperand1 = Operand1.ClientID;
            string varOperand2 = Operand2.ClientID;
            string varOperand3 = Operand3.ClientID;

            if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
            {
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
            }
            else
            {
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; CalculationOFAmount1('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
            }

        }

        public static void Set_Grid_AttributeForCalculationOFAmount_Discount(System.Web.SessionState.HttpSessionState Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRoundingUp, TextBox Operand1, TextBox Operand2, TextBox Operand3, TextBox Operand4)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string varOperand1 = Operand1.ClientID;
            string varOperand2 = Operand2.ClientID;
            string varOperand3 = Operand3.ClientID;
            string varOperand4 = "";
            if (Operand4 != null)
            {
                varOperand4 = Operand4.ClientID;
            }
            if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
            {
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; varOperator4ClientID = '" + varOperand4 + "'; CalculationOFAmountDiscount('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; varOperator4ClientID = '" + varOperand4 + "'; CalculationOFAmountDiscount('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; varOperator4ClientID = '" + varOperand4 + "'; CalculationOFAmountDiscount('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                if (Operand4 != null)
                {
                    Operand4.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; varOperator4ClientID = '" + varOperand4 + "'; CalculationOFAmountDiscount('" + varOperand4 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
                }
            }
            else
            {
                Operand1.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; varOperator4ClientID = '" + varOperand4 + "'; CalculationOFAmountDiscount('" + varOperand1 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand2.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; varOperator4ClientID = '" + varOperand4 + "'; CalculationOFAmountDiscount('" + varOperand2 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                Operand3.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; varOperator4ClientID = '" + varOperand4 + "'; CalculationOFAmountDiscount('" + varOperand3 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                if (Operand4 != null)
                {
                    Operand4.Attributes.Add("onkeyup", "varOperator1ClientID = '" + varOperand1 + "'; varOperator2ClientID = '" + varOperand2 + "';varOperator3ClientID = '" + varOperand3 + "'; varOperator4ClientID = '" + varOperand4 + "'; CalculationOFAmountDiscount('" + varOperand4 + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_Arabic + "')");
                }
            }

        }

        public static void Set_Grid_AttributeForCalculationOfGST(System.Web.SessionState.HttpSessionState Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo varRoundingUp, TextBox Units, TextBox Rate, TextBox Discount, TextBox Amount, TextBox IGSTRate, TextBox CGSTRate, TextBox SGSTRate, TextBox IGSTAmount, TextBox CGSTAmount, TextBox SGSTAmount)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varUnits = (Units == null ? null : Units.ClientID);
            string varRate = (Rate == null ? null : Rate.ClientID);
            string varDiscount = (Discount == null ? null : Discount.ClientID);

            string varAmount = Amount.ClientID;

            string varIGSTRate = IGSTRate.ClientID;
            string varCGSTRate = CGSTRate.ClientID;
            string varSGSTRate = SGSTRate.ClientID;

            string varIGSTAmount = IGSTAmount.ClientID;
            string varCGSTAmount = CGSTAmount.ClientID;
            string varSGSTAmount = SGSTAmount.ClientID;

            if (Units != null)
                Units.Attributes.Add("onfocusout", "varUnitsClientID = '" + varUnits + "';varRateClientID = '" + varRate + "';varDiscountClientID = '" + varDiscount + "'; varAmountClientID = '" + varAmount + "'; varIGSTRateClientID = '" + varIGSTRate + "'; varCGSTRateClientID = '" + varCGSTRate + "'; varSGSTRateClientID = '" + varSGSTRate + "'; varIGSTAmountClientID = '" + varIGSTAmount + "'; varCGSTAmountClientID = '" + varCGSTAmount + "'; varSGSTAmountClientID = '" + varSGSTAmount + "';  CalculationOfGST('" + varUnits + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
            if (Rate != null)
                Rate.Attributes.Add("onfocusout", "varUnitsClientID = '" + varUnits + "';varRateClientID = '" + varRate + "';varDiscountClientID = '" + varDiscount + "'; varAmountClientID = '" + varAmount + "'; varIGSTRateClientID = '" + varIGSTRate + "'; varCGSTRateClientID = '" + varCGSTRate + "'; varSGSTRateClientID = '" + varSGSTRate + "'; varIGSTAmountClientID = '" + varIGSTAmount + "'; varCGSTAmountClientID = '" + varCGSTAmount + "'; varSGSTAmountClientID = '" + varSGSTAmount + "';  CalculationOfGST('" + varRate + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");
            if (Discount != null)
                Discount.Attributes.Add("onfocusout", "varUnitsClientID = '" + varUnits + "';varRateClientID = '" + varRate + "';varDiscountClientID = '" + varDiscount + "'; varAmountClientID = '" + varAmount + "'; varIGSTRateClientID = '" + varIGSTRate + "'; varCGSTRateClientID = '" + varCGSTRate + "'; varSGSTRateClientID = '" + varSGSTRate + "'; varIGSTAmountClientID = '" + varIGSTAmount + "'; varCGSTAmountClientID = '" + varCGSTAmount + "'; varSGSTAmountClientID = '" + varSGSTAmount + "';  CalculationOfGST('" + varDiscount + "'," + Convert.ToByte(varRoundingUp) + ",'" + BL_Common.Common.Const_CultureInfo_English + "')");

        }


        public static void ShowColumnValueInHeader(System.Web.SessionState.HttpSessionState Session, RadGrid varGrdID, string varCode, string varDescription)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "JustShowMe", "ShowColumnValueInHeader( '" + varGrdID.ClientID + "',  '" + varCode + "', '" + varDescription + "');", true);

            //ScriptManager.RegisterStartupScript(page, page.GetType(), "JustShowMe", "ShowColumnValueInHeader('" + page.Server.UrlEncode(varCode).Replace("'", "\\'") + "', '" + page.Server.UrlEncode(varDescription).Replace("'", "\\'") + "');", true);
        }

        public static void Set_Grid_Calender_Property(System.Web.SessionState.HttpSessionState Session,
      GridEditableItem item,
      RadGrid varGrdID,
      string varColumnUniqueName,
      string varTextBoxID,
      string varCalenderID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            TextBox txt = (item[varColumnUniqueName].FindControl(varTextBoxID) as TextBox);
            System.Web.UI.WebControls.Calendar cal = (item[varColumnUniqueName].FindControl(varCalenderID) as System.Web.UI.WebControls.Calendar);
            if (txt.Text != "")
            {
                cal.VisibleDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txt.Text.Trim()));
                cal.SelectedDate = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txt.Text.Trim()));
            }
            if (objLogin_Information.LoginLanguageID == (byte)BL_Common.Common.Enum_Auto_Common_Language.Arabic)
            {
                txt.Attributes.Add("onfocus", "SetCalenderProperty(" + varGrdID.ID + ", " + txt.ClientID + "," + cal.ClientID + ")");
            }
        }

        public static void Set_Focus_GridDateColumn(bool varConsiderPaging, RadAjaxManager ajxmngr, RadGrid rdGrid, int varRowIndex, string varColumn_UniqueName, string varControlID, bool varRebindGrid)
        {
            if (rdGrid.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdGrid);
                GridEditableItem gi = rdGrid.MasterTableView.GetInsertItem();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (gi[varColumn_UniqueName].FindControl(varControlID)));
            }
            else
            {
                if (varConsiderPaging == true)
                {
                    rdGrid.CurrentPageIndex = varRowIndex / rdGrid.PageSize;
                    rdGrid.Items[varRowIndex % rdGrid.PageSize].Edit = true;
                    if (varRebindGrid == true)
                    {
                        rdGrid.Rebind();
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdGrid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (rdGrid.Items[varRowIndex][varColumn_UniqueName].FindControl(varControlID)));
                }
                else
                {
                    rdGrid.Items[varRowIndex].Edit = true;
                    if (varRebindGrid == true)
                    {
                        rdGrid.Rebind();
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdGrid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (rdGrid.Items[varRowIndex][varColumn_UniqueName].FindControl(varControlID)));
                }
            }
        }
        public static void Set_Serial_Number_Select_Grid(RadGrid grd, string varSelectColumn_UniqueName, string varSerialNumberColumn_UniqueName)
        {
            Int16 varSerialNo = 1;
            for (int i = 0; i < grd.Items.Count; i++)
            {
                if (Convert.ToBoolean((grd.Items[i][varSelectColumn_UniqueName].FindControl("chkSelectAll") as CheckBox).Checked) == true)
                {
                    (grd.Items[i][varSerialNumberColumn_UniqueName].Controls[0] as TextBox).Text = varSerialNo.ToString();
                    varSerialNo++;
                }
                else
                {
                    (grd.Items[i][varSerialNumberColumn_UniqueName].Controls[0] as TextBox).Text = 0.ToString();
                }
            }

        }

        public static void Set_Focus_AddressContact(RadAjaxManager ajxmngr, RadGrid rdGrid, int varRowIndex, string varColumn_UniqueName, string varControlID, bool varRebindGrid)
        {
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, rdGrid);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (rdGrid.Items[varRowIndex][varColumn_UniqueName].FindControl(varControlID)));
        }

        #region Check_For_Grid_Decimal_Number_Slab_Information_With_Repeated_Column

        public static bool Check_For_Grid_Decimal_Number_Slab_Information_With_Repeated_Column(bool varConsiderPaging, RadAjaxManager ajxmngr, RadGrid rdGrid, DataTable grid_Data_Table, int varEffective_From_Number_Col_index, string varEffective_From_Number_Col_Unique_Name, int varEffective_To_Number_Col_index, string varEffective_To_Number_Col_Unique_Name, int varDelete_Column_ColumnIndex, bool varIgnoreDeleteCol, DataTable DataTable_Common_Error_Msg_Session, bool varSlabCanBeZero, params int[] arrArgument_Consider_Repeated_ColIndex)
        {
            int varCountEqualCol = 0;

            #region // to ignore delete col
            if (varIgnoreDeleteCol == true)
            {
                for (int OuterRowIndex = 0; OuterRowIndex < grid_Data_Table.Rows.Count; OuterRowIndex++)
                {
                    varCountEqualCol = 0;

                    // check Maximumn Value should not be less than or Equal to Minimum value
                    if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                    {
                        if (varSlabCanBeZero == true)
                        {
                            if (
                                    ((Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) != 0))
                                && ((Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) != 0))
                                )
                            {
                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                return false;
                            }
                        }
                        else
                        {
                            if (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                            {
                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                return false;
                            }
                        }
                    }
                    if (grid_Data_Table.Rows.Count > 1)
                    {
                        for (int InnerRowIndex = OuterRowIndex + 1; InnerRowIndex < grid_Data_Table.Rows.Count; InnerRowIndex++)
                        {
                            if (arrArgument_Consider_Repeated_ColIndex.GetUpperBound(0) == -1)
                            {
                                if (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0)
                                {
                                    if ((Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index])))
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                        return false;
                                    }
                                }
                                else
                                {
                                    if (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0)
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                        return false;
                                    }
                                }
                                if ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index])))
                                {
                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                    Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                    return false;
                                }
                                if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                                {
                                    if (varSlabCanBeZero == true)
                                    {
                                        if (
                                                ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0))
                                            && ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) != 0))
                                            )
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                            Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                            return false;
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]))
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                            Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                            return false;
                                        }
                                    }
                                    if (
                                            (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) >= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                        && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                        )
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                        return false;
                                    }
                                    if (
                                            (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) >= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                        && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                        )
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                        return false;
                                    }
                                }
                            }
                            else
                            {
                                for (int ColIndex = 0; ColIndex < arrArgument_Consider_Repeated_ColIndex.Length; ColIndex++)
                                {
                                    if (grid_Data_Table.Rows[OuterRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString() == grid_Data_Table.Rows[InnerRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString())
                                    {
                                        varCountEqualCol++;
                                    }
                                }
                                if (varCountEqualCol == arrArgument_Consider_Repeated_ColIndex.Length)
                                {
                                    if (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0)
                                    {
                                        if ((Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index])))
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                            return false;
                                        }
                                    }
                                    else
                                    {
                                        if (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0)
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                            return false;
                                        }
                                    }
                                    if ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index])))
                                    {
                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                        Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                        return false;
                                    }
                                    if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                                    {
                                        if (varSlabCanBeZero == true)
                                        {
                                            if (
                                                ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0))
                                            && ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) != 0))
                                            )
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);//Effective To Date should be greater than Effective From 
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]))
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);//Effective To Date should be greater than Effective From 
                                                return false;
                                            }
                                        }
                                        if (
                                                (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) >= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                            && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                            )
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                            return false;
                                        }
                                        if (
                                                (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) >= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                            && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                            )
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                            return false;
                                        }
                                    }
                                    varCountEqualCol = 0;
                                }
                                else
                                {
                                    varCountEqualCol = 0;
                                }
                            }
                        }// Inner For
                    }
                }
            }
            #endregion
            else
            {
                for (int OuterRowIndex = 0; OuterRowIndex < grid_Data_Table.Rows.Count; OuterRowIndex++)
                {
                    varCountEqualCol = 0;
                    if (Convert.ToBoolean(grid_Data_Table.Rows[OuterRowIndex][varDelete_Column_ColumnIndex]) == false)
                    {
                        // check Maximumn Value should not be less than or Equal to Minimum value
                        if (grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                        {
                            if (varSlabCanBeZero == true)
                            {
                                if (
                                        ((Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) != 0))
                                    && ((Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) != 0))
                                    )
                                {
                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                    Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                    return false;
                                }
                            }
                            else
                            {
                                if (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                {
                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                    Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                    return false;
                                }
                            }
                        }
                        if (grid_Data_Table.Rows.Count > 1)
                        {
                            for (int InnerRowIndex = OuterRowIndex + 1; InnerRowIndex < grid_Data_Table.Rows.Count; InnerRowIndex++)
                            {
                                if (Convert.ToBoolean(grid_Data_Table.Rows[InnerRowIndex][varDelete_Column_ColumnIndex]) == false)
                                {
                                    if (arrArgument_Consider_Repeated_ColIndex.GetUpperBound(0) == -1)
                                    {
                                        if (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0)
                                        {
                                            if ((Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index])))
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0)
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                                return false;
                                            }
                                        }
                                        if ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index])))
                                        {
                                            ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                            Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                            return false;
                                        }
                                        if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                                        {
                                            if (varSlabCanBeZero == true)
                                            {
                                                if (
                                                        ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0))
                                                    && ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) != 0))
                                                    )
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                    Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                                    return false;
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]))
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                    Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                                    return false;
                                                }
                                            }
                                            if (
                                                    (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) >= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                                && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                                )
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                                return false;
                                            }
                                            if (
                                                    (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) >= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                                && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                                )
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                                return false;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        for (int ColIndex = 0; ColIndex < arrArgument_Consider_Repeated_ColIndex.Length; ColIndex++)
                                        {
                                            if (grid_Data_Table.Rows[OuterRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString() == grid_Data_Table.Rows[InnerRowIndex][arrArgument_Consider_Repeated_ColIndex[ColIndex]].ToString())
                                            {
                                                varCountEqualCol++;
                                            }
                                        }
                                        if (varCountEqualCol == arrArgument_Consider_Repeated_ColIndex.Length)
                                        {
                                            if (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0)
                                            {
                                                if ((Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index])))
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                    Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                                    return false;
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]) == 0)
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                    Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, OuterRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                                    return false;
                                                }
                                            }
                                            if ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) == 0) && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index])))
                                            {
                                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                                Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                                return false;
                                            }
                                            if (grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index] != DBNull.Value)
                                            {
                                                if (varSlabCanBeZero == true)
                                                {
                                                    if (
                                                        ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index])) && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0))
                                                    && ((Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) != 0) || (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) != 0))
                                                    )
                                                    {
                                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                        Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);//Effective To Date should be greater than Effective From 
                                                        return false;
                                                    }
                                                }
                                                else
                                                {
                                                    if (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]))
                                                    {
                                                        ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_Less_MaximumQuantity]["Description"].ToString());
                                                        Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);//Effective To Date should be greater than Effective From 
                                                        return false;
                                                    }
                                                }
                                                if (
                                                        (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) >= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                                    && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_From_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                                    )
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MinimumQuantity_SlabFailed]["Description"].ToString());
                                                    Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_From_Number_Col_Unique_Name, true);
                                                    return false;
                                                }
                                                if (
                                                        (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) >= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_From_Number_Col_index]))
                                                    && (Convert.ToDecimal(grid_Data_Table.Rows[InnerRowIndex][varEffective_To_Number_Col_index]) <= Convert.ToDecimal(grid_Data_Table.Rows[OuterRowIndex][varEffective_To_Number_Col_index]))
                                                    )
                                                {
                                                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MaximumQuantity_SlabFailed]["Description"].ToString());
                                                    Set_Focus_New(varConsiderPaging, ajxmngr, rdGrid, InnerRowIndex, varEffective_To_Number_Col_Unique_Name, true);
                                                    return false;
                                                }
                                            }
                                            varCountEqualCol = 0;
                                        }
                                        else
                                        {
                                            varCountEqualCol = 0;
                                        }
                                    }
                                }
                            }// Inner For
                        }
                    }
                }
            }
            return true;
        }

        #endregion


    }
}
#endregion