<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_aa_TAssetDepreciationAdjustment.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_aa_TAssetDepreciationAdjustment" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

     <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    

</head>
<body id="body1" runat="server">
    <form id="frmTAssetDepriciationAdjustmentInformation" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DEPRICIATION ADJUSTMENT INFORMATION"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true" DataType="System.Int32">
                        </telerik:RadNumericTextBox>
                        <%--<telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_Text"
                            DataType="System.Int32" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true">
                        </telerik:RadNumericTextBox>--%>
                        <asp:Label ID="Label3" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                            Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                            CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton_Top" runat="server">
                        <asp:ImageButton ID="imgbtnLanguageSetting" runat="server" ImageUrl="../Image/language.bmp"
                            OnClientClick="Open_Language_Setting_Window();" />
                        <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnAuthorize_Top" runat="server" Text="Authorize" CssClass="Operation_Button"
                            Width="70px" CommandName="Authorize" />
                        <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" CommandName="SaveAndAuthorize" />
                        <asp:Button ID="btnReverseTop" runat="server" Text="Reverse" CssClass="Operation_Button"
                            Width="55px" CommandName="Reverse" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                        <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnCancel_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Finance_Combo"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingtype"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDepAdjNo" runat="server" Text="Dep. adj. no." SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtDepAdjNo" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDepAdjNo" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:RequiredFieldValidator ID="rqfvDepAdjNo" runat="server" ControlToValidate="txtDepAdjNo"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblDepAdjDate" runat="server" Text="Dep. adj. date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Finance_DTP" ID="dtpDepAdjDate" runat="server">
                            </telerik:RadDatePicker>
                            <asp:RequiredFieldValidator ID="rqfvDepAdjDate" runat="server" ControlToValidate="dtpDepAdjDate"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceNumber" runat="server" Text="Reference number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtReferenceNumber" runat="server">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Finance_DTP" ID="dtpEntryDate" runat="server">
                            </telerik:RadDatePicker>
                            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCostcenterCode" runat="server" Text="Cost center"> </asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCostCenterCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtCostCenterCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCostCenterCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCostCenterDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:Label ID="lblRemark" runat="server" Text="Particulars"></asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Finance_Text_Remark">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label2" runat="server" Text="Search Criteria" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblAssetClassCode" runat="server" Text="Asset class" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtAssetClassCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtAssetClassCode_TextChanged">
                            </telerik:RadTextBox>
                            <%--<asp:RequiredFieldValidator ID="rqfvAssetClass" runat="server" ControlToValidate="txtAssetClassCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                            <asp:ImageButton ID="imgbtnAssetClassCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfAssetClassID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtAssetClassDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDepreciationCategory" runat="server" Text="Dep. category" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td style="width: 250px;">
                            <telerik:RadTextBox ID="txtDepreciationCategoryCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtDepreciationCategory_TextChanged">
                            </telerik:RadTextBox>
                            <%--<asp:RequiredFieldValidator ID="rqfvDepreciationCategoryCode" runat="server" ControlToValidate="txtDepreciationCategoryCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                            <asp:ImageButton ID="imgbtnDepreciationCategory" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfDepreciationCategoryID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDepreciationCatgoryDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblFromTagNo" runat="server" Text="From Tag no."> </asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtFromTagNo" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtFromTagNo_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnFromTagNo" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:RequiredFieldValidator ID="rqfvFromTagNo" runat="server" ControlToValidate="txtFromTagNo"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Enabled="false"></asp:RequiredFieldValidator>
                            <asp:HiddenField ID="hdfAssetTagInformationDetailID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCostCenterCodeSearch" runat="server" Text="Cost center"> </asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCostCenterCodeSearch" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtCostCenterCodeSearch_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCostCenterCodeSearch" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCostCenterCodeSearch" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCostCenterDescriptionSearch" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblToTagNo" runat="server" Text="To Tag no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtToTagNo" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtToTagNo_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnToTagno" runat="server" ImageUrl="../Image/Component_Search.png" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblAssetCode" runat="server" Text="Asset"> </asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtAssetCode" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtAssetCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvAssetCode" runat="server" ControlToValidate="txtAssetCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                                Enabled="false"></asp:RequiredFieldValidator>
                            <asp:ImageButton ID="imgbtnAssetCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfAssetID" runat="server" />
                            <asp:HiddenField ID="hdfAssetReferenceID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtAssetDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get Details" CssClass="Button"
                                ValidationGroup="GetValidation" autopostback="True" OnClick="btnGetDetail_Click" />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Asset Detail Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdAssetInformation" runat="server" SkinID="Finance_Grid" OnPreRender="grdAssetInformation_PreRender"
                                GridLines="Both" OnNeedDataSource="grdAssetInformation_NeedDataSource" OnItemDataBound="grdAssetInformation_ItemDataBound"
                                OnItemCommand="grdAssetInformation_ItemCommand">
                                <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                            InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                        <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No."
                                            DataType="System.Int16" HeaderStyle-Width="75px" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="AssetDepreciationAdjustmentDetailID" UniqueName="AssetDepreciationAdjustmentDetailID"
                                            Visible="false" ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="AssetDepreciationAdjustmentID" UniqueName="AssetDepreciationAdjustmentID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="AssetInformationDetailID" UniqueName="AssetInformationDetailID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="AssetInformationReferenceID" UniqueName="AssetInformationReferenceID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="AssetInformationCode" UniqueName="AssetInformationCode"
                                            HeaderText="Asset Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="AssetInformation" UniqueName="AssetInformation"
                                            HeaderText="Asset Information" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="TagDescription" UniqueName="TagDescription" HeaderText="Tag Description"
                                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridDropDownColumn DataField="CreditDebitID" UniqueName="CreditDebitID"
                                            HeaderText="Dr./Cr." HeaderStyle-Width="200px" DataType="System.String" ListTextField="Description"
                                            ListValueField="CreditDebitID" DataSourceID="dsCreditDebitID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridNumericColumn DataField="DepreciationCharge" UniqueName="DepreciationCharge"
                                            HeaderText="Depreciation Charge" DataType="System.Decimal" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org. Lang.)"
                                            HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../Image/language.bmp"
                            OnClientClick="Open_Language_Setting_Window();" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button"
                            Width="70px" CommandName="Authorize" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" CommandName="SaveAndAuthorize" />
                        <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button"
                            Width="55px" CommandName="Reverse" />&nbsp;&nbsp;&nbsp;
                        <%--OnClientClick="ShowConfirmation()"--%>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                        <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                    <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                    </td>
                </tr>
            </table>
        </div>
    </telerik:RadAjaxPanel>
    <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
        runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
        Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
        <table class="PanelTable">
            <tr>
                <td align="right" style="width: 20%">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td align="right" style="width: 35%">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Asset Depriciation Adjustment"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:SqlDataSource ID="dsCreditDebitID" runat="server" OnInit="dsCreditDebitID_Init">
    </asp:SqlDataSource>
    </form>
</body>
</html>
