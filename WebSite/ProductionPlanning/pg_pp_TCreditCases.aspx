<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TCreditCases.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TCreditCases" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnExport") != -1) || (eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTStageWiseJobOut" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
    </telerik:RadStyleSheetManager>
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdCreditCasesInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="dvCreditCase" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dvLateFee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="dvCreditCase" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dvLateFee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="dvCreditCase" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dvLateFee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbMonth">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="dvCreditCase" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dvLateFee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="dvLateFee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="dvCreditCase" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
           
            <telerik:AjaxSetting AjaxControlID="grdCreditCasesInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCreditCasesInformation" UpdatePanelRenderMode="Inline" /> 
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdLateFee">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdLateFee" UpdatePanelRenderMode="Inline" /> 
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="OTHER CHARGES"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center" valign="middle">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <br />
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlheader" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblType" runat="server" Text="Type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbType" SkinID="Pages_Combo" TabIndex="1" runat="server"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbType_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Month"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbMonth" runat="server" TabIndex="2"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbMonth_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head" id="dvCreditCase" runat="server" visible="false">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label3" runat="server" Text="Credit Cases Information" SkinID="SectionHeaderLabel"
                    TabIndex="-1" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <br /> <br />
        <telerik:RadGrid ID="grdCreditCasesInformation" runat="server" OnNeedDataSource="grdCreditCasesInformation_NeedDataSource"
            OnPreRender="grdCreditCasesInformation_PreRender" SkinID="Pages_Grid_Without_Height"
            OnItemCommand="grdCreditCasesInformation_ItemCommand" OnItemDataBound="grdCreditCasesInformation_ItemDataBound"
            OnItemCreated="grdCreditCasesInformation_ItemCreated" Height="380px" GridLines="Both" BorderStyle="Solid">
             <ExportSettings>
                        <Excel FileExtension="xls" />
                        <Pdf PageTitle="Report" Title="Report" />
                    </ExportSettings>
            <MasterTableView CommandItemDisplay="Top">
                <CommandItemTemplate>
                 <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                Style="color: Green" runat="server" />
                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                        onkeydown="AddNewRow(grdCreditCasesInformation)" TabIndex="17">
                    </asp:LinkButton>
                </CommandItemTemplate>
                <Columns>
                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                        ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                        UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                        EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                    </telerik:GridEditCommandColumn>
                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                        HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle">
                    </telerik:GridButtonColumn>
                    <telerik:GridNumericColumn DataField="JobEntryID" HeaderText="JobEntryID" Visible="false"
                        DataType="System.Int32" HeaderStyle-Width="150px" UniqueName="JobEntryID">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn DataField="JobEntryReferenceID" HeaderText="JobEntryReferenceID"
                        Visible="false" DataType="System.Int32" HeaderStyle-Width="150px" UniqueName="JobEntryReferenceID">
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn DataField="JobEntryNo" HeaderText="Imp. No" DataType="System.String"
                        HeaderStyle-Width="80px" UniqueName="JobEntryNo#" HeaderStyle-Font-Bold="true" />
                    <telerik:GridNumericColumn DataField="ProductID" HeaderText="ProductID" Visible="false"
                        DataType="System.Int32" HeaderStyle-Width="100px" UniqueName="ProductID">
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Prod. Code"
                        HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Product" HeaderText="Product" HeaderStyle-Width="250px"
                        DataType="System.String" UniqueName="Product" HeaderStyle-Font-Italic="true"
                        Visible="false" />
                    <telerik:GridBoundColumn DataField="JobDesignID" HeaderText="JobDesignID" HeaderStyle-Width="80px"
                        DataType="System.Int32" UniqueName="JobDesignID" HeaderStyle-Font-Italic="true"  Visible="false"/>
                    <telerik:GridBoundColumn DataField="Design" HeaderText="Design" HeaderStyle-Width="80px"
                        DataType="System.String" UniqueName="Design" HeaderStyle-Font-Italic="true"/>
                    <telerik:GridBoundColumn DataField="CustomerCode" HeaderText="Cust Code" DataType="System.String"
                        HeaderStyle-Width="80px" UniqueName="CustomerCode" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Customer" HeaderText="" DataType="System.String"
                        HeaderStyle-Width="80px" UniqueName="Customer" HeaderStyle-Font-Italic="true"
                        Visible="false" />
                    <telerik:GridBoundColumn DataField="OfficeCode" HeaderText="Office" DataType="System.String"
                        HeaderStyle-Width="80px" UniqueName="OfficeCode" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Office" HeaderText="" DataType="System.String"
                        HeaderStyle-Width="80px" UniqueName="Office" HeaderStyle-Font-Italic="true" Visible="false" />
                    <telerik:GridBoundColumn DataField="AltNo" HeaderText="Alt. No." DataType="System.String"
                        HeaderStyle-Width="80px" UniqueName="AltNo" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Patient" HeaderText="Patient" DataType="System.String"
                        HeaderStyle-Width="120px" UniqueName="Patient" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Doctor" HeaderText="Doctor" DataType="System.String"
                        HeaderStyle-Width="100px" UniqueName="Doctor" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="CSINo" HeaderText="CSI No." DataType="System.String"
                        HeaderStyle-Width="100px" UniqueName="CSINo" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="CSIDate" HeaderText="CSI Date" DataType="System.DateTime"
                        HeaderStyle-Width="100px" UniqueName="CSIDate"  DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="ToothNo" HeaderText="Tooth No" DataType="System.String"
                        HeaderStyle-Width="250px" UniqueName="ToothNo" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Units" HeaderText="Units" DataType="System.String"
                        HeaderStyle-Width="50px" UniqueName="Units" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Rate" HeaderText="Rate" DataType="System.String"
                        HeaderStyle-Width="50px" UniqueName="Rate" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Amount" HeaderText="Amount" DataType="System.String"
                        HeaderStyle-Width="50px" UniqueName="Amount" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="CreditToothNo" HeaderText="Credit Tooth Nos"
                        DataType="System.String" HeaderStyle-Width="100px" UniqueName="CreditToothNo#"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridNumericColumn DataField="CreditUnits" HeaderText="Credit Units" DataType="System.Decimal"
                        HeaderStyle-Width="80px" UniqueName="CreditUnits">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn DataField="CreditRate" HeaderText="Credit Rate" DataType="System.Decimal"
                        HeaderStyle-Width="80px" UniqueName="CreditRate#">
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn DataField="CreditAmount" HeaderText="Credit Amount" DataType="System.Decimal"
                        HeaderStyle-Width="100px" UniqueName="CreditAmount">
                    </telerik:GridBoundColumn>
                    <telerik:GridCheckBoxColumn DataField="Approved" HeaderText="Approved" DataType="System.Boolean"
                        HeaderStyle-Width="60px" UniqueName="Approved" ItemStyle-HorizontalAlign="Center">
                    </telerik:GridCheckBoxColumn>
                    <telerik:GridCheckBoxColumn DataField="CreditGiven" HeaderText="Credit Given" DataType="System.Boolean"
                        HeaderStyle-Width="70px" UniqueName="CreditGiven" ItemStyle-HorizontalAlign="Center"
                        ReadOnly="true">
                    </telerik:GridCheckBoxColumn>
                    <telerik:GridBoundColumn DataField="Remark" HeaderText="Remark" DataType="System.String"
                        HeaderStyle-Width="250px" UniqueName="Remark" />
                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                         HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridNumericColumn DataField="CreditCaseID" HeaderText="CreditCaseID" DataType="System.Int32"
                        Visible="false" UniqueName="CreditCaseID">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn DataField="ReferenceID" HeaderText="ReferenceID" DataType="System.Int32"
                        Visible="false" UniqueName="ReferenceID">
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn DataField="TransactionDate" UniqueName="TransactionDate"
                        HeaderText="TransactionDate" Visible="false" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="100px"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridNumericColumn DataField="Month" Visible="false" UniqueName="Month" HeaderText="Month"
                        DataType="System.Int32" HeaderStyle-Width="20px" HeaderStyle-Font-Italic="true">
                    </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="CSIDetailID" HeaderText="CSIDetailID" DataType="System.Int32"
                        Visible="false" UniqueName="CSIDetailID">
                    </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="CSIReferenceID" HeaderText="CSIReferenceID" DataType="System.Int32"
                        Visible="false" UniqueName="CSIReferenceID">
                    </telerik:GridNumericColumn>
                     <telerik:GridNumericColumn DataField="CSIID" HeaderText="CSIID" DataType="System.Int32"
                        Visible="false" UniqueName="CSIID">
                    </telerik:GridNumericColumn>
                </Columns>
            </MasterTableView>
            <ClientSettings>
                <Scrolling SaveScrollPosition="false" />
            </ClientSettings>
        </telerik:RadGrid>
    </div>
    <div class="Control_Holder_Head" id="dvLateFee" runat="server" visible="false">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label1" runat="server" Text="Late Fee Information" SkinID="SectionHeaderLabel"
                    TabIndex="-1" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <br />
        <telerik:RadGrid ID="grdLateFee" runat="server" OnNeedDataSource="grdLateFee_NeedDataSource"
            OnPreRender="grdLateFee_PreRender" SkinID="Pages_Grid_Without_Height" OnItemCommand="grdLateFee_ItemCommand"
            OnItemDataBound="grdLateFee_ItemDataBound" OnItemCreated="grdLateFee_ItemCreated"
            Height="300px">
             <ExportSettings>
                        <Excel FileExtension="xls" />
                        <Pdf PageTitle="Report" Title="Report" />
                    </ExportSettings>
            <MasterTableView CommandItemDisplay="Top">
                <CommandItemTemplate>
                  <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel" runat="server" />
                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                        onkeydown="AddNewRow(grdLateFee)" TabIndex="17">
                    </asp:LinkButton>
                </CommandItemTemplate>
                <Columns>
                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                        ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                        UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                        EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                    </telerik:GridEditCommandColumn>
                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                        HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle">
                    </telerik:GridButtonColumn>
                    <telerik:GridNumericColumn DataField="CustomerID" HeaderText="CustomerID" Visible="false"
                        DataType="System.Int32" HeaderStyle-Width="150px" UniqueName="CustomerID#">
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn DataField="CustomerCode" HeaderText="Cust Code" DataType="System.String"
                        HeaderStyle-Width="80px" UniqueName="CustomerCode" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="Customer" HeaderText="Customer" DataType="System.String"
                        HeaderStyle-Width="150px" UniqueName="Customer" HeaderStyle-Font-Italic="true" />
                    <telerik:GridNumericColumn DataField="Amount" HeaderText="Amount" DataType="System.Decimal"
                        HeaderStyle-Width="80px" UniqueName="Amount#">
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn DataField="Remark" HeaderText="Remark" DataType="System.String"
                        HeaderStyle-Width="250px" UniqueName="Remark" />
                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                         HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridNumericColumn DataField="LateFeeChargesID" HeaderText="LateFeeChargesID"
                        DataType="System.Int32" Visible="false" UniqueName="LateFeeChargesID">
                    </telerik:GridNumericColumn>
                    <telerik:GridNumericColumn DataField="ReferenceID" HeaderText="ReferenceID" DataType="System.Int32"
                        Visible="false" UniqueName="ReferenceID">
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn DataField="TransactionDate" UniqueName="TransactionDate"
                        HeaderText="TransactionDate" Visible="false" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="100px"
                        HeaderStyle-Font-Italic="true" />
                    <telerik:GridNumericColumn DataField="Month" Visible="false" UniqueName="Month" HeaderText="Month"
                        DataType="System.Int32" HeaderStyle-Width="20px" HeaderStyle-Font-Italic="true">
                    </telerik:GridNumericColumn>
                       <telerik:GridCheckBoxColumn DataField="CreditGiven" HeaderText="Credit Given" DataType="System.Boolean"
                        HeaderStyle-Width="70px" UniqueName="CreditGiven" ItemStyle-HorizontalAlign="Center"
                        ReadOnly="true">
                    </telerik:GridCheckBoxColumn>
                </Columns>
            </MasterTableView>
            <ClientSettings>
                <Scrolling SaveScrollPosition="false" />
            </ClientSettings>
        </telerik:RadGrid>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server" Visible="false">
                </asp:Panel>
            </td>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        OnClick="btnSave_Click" CommandName="Save" ValidationGroup="SavingValidation"
                        TabIndex="18" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Cancel" TabIndex="20" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="45px" OnClick="btnRefresh_Click" CommandName="Refresh" TabIndex="20" />
                    <asp:Button ID="btnExport" runat="server" Text="Print" CommandName="Print" CssClass="Operation_Button"
                        OnClick="btnExport_Click" Width="55px" Visible="false" ></asp:Button>
                </asp:Panel>
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="DentaSoft_vSummary" />
                        <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetValidation"
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    </form>
</body>
</html>
