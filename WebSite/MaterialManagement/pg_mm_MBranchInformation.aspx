<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MBranchInformation.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MBranchInformation" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function centerLoadingPanel() {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function CheckNo(value) {
                debugger;
                if (value.name == 'grdTaxInformation_ctl00_ctl04_txtCharValue_text')                   
                     {
                    var masterTable = $find("<%= grdTaxInformation.ClientID %>").get_masterTableView();
                    var item1 = $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[0];
                    var item2 = $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6];

                    var PanNo = item1.value.substring(2, 12);
                    if (item1.value != "") {
                        if (item1.value.length != 15) {
                            alert('GST No Lenght Should Be 15 character');
                            item1.focus();
                            item1.value = "";
                            item2.value = "";
                            return false;
                            //item2.value = PanNo;
                        }
                        if (item1.value.length == 15) {
                            item2.focus();
                            item2.value = PanNo;
                            $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].disabled = true;
                        }
                        else {
                            $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].value = "";
                            item2.focus();
                            $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].disabled = false;
                        }

                    }
                    else {
                        $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].value = "";
                        item2.focus();
                        $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6].disabled = false;
                    }
                }
                if (value.name == 'grdTaxInformation_ctl00_ctl06_txtCharValue_text') {
                    var masterTable = $find("<%= grdTaxInformation.ClientID %>").get_masterTableView();
                    var item1 = $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[0];
                    var item2 = $telerik.$(masterTable.get_element()).find('input[id*="txtCharValue"]')[6];
                    if (item2.value.length != 10) {
                        alert('PAN No Lenght Should Be 10 character');
                        item2.focus();
                        item2.value = "";                        
                        return false;
                        //item2.value = PanNo;
                    }
                }
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMBrachInformation" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
            ClientEvents-OnRequestStart="centerLoadingPanel" EnablePageHeadUpdate="false">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                            LoadingPanelID="RadAjaxLoadingPanel1" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdItemInformation" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnBranch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageBranchInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdtabDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdmulpageDetailInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplierCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSupplierID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCalendarID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplier" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSupplierCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplierCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSupplierID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfCalendarID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSupplier" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdQualityManagementInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdQualityManagementInformation" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSoftwareSubComponentID" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSearchComponent" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SUPPLIER BRANCH INFORMATION"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <telerik:RadTabStrip ID="rdtabBranchInformation" runat="server" MultiPageID="rdmulpageBranchInformation"
                    SkinID="Logistic_RadTabStrip" SelectedIndex="0">
                    <Tabs>
                        <telerik:RadTab Text="Supplier Information" PageViewID="pgvSupplierInformation" Selected="True"
                            TabIndex="7">
                        </telerik:RadTab>
                        <telerik:RadTab Text="Quality Management System" PageViewID="pgvQualityManagementInformation"
                            TabIndex="10" Visible="false">
                        </telerik:RadTab>
                    </Tabs>
                </telerik:RadTabStrip>
                <telerik:RadMultiPage ID="rdmulpageBranchInformation" runat="server" SelectedIndex="0"
                    Height="215px" SkinID="Logistic_MultiPage">
                    <telerik:RadPageView ID="pgvSupplierInformation" runat="server" SkinID="Logisctic_RadPageView_Without_Border">
                        <table class="PanelTable" border="0">
                            <tr>
                                <td class="TD1"></td>
                                <td class="TD3"></td>
                                <td class="TD4"></td>
                                <td class="TD6"></td>
                                <td class="TD5"></td>
                                <td class="TD1"></td>
                            </tr>
                            <tr>
                                <td class="TD2">&nbsp;
                                </td>
                                <td>
                                    <asp:Label ID="lblCode" runat="server" SkinID="RequiredField" Text="Supplier"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtSupplierCode" runat="server" SkinID="Logistic_Text_Mid"
                                        OnTextChanged="txtSupplierCode_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                        TabIndex="1">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnSupplierCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        TabIndex="-1" OnClick="imgbtnSupplier_Click" />
                                    <%--<asp:RequiredFieldValidator ID="rqfvSupplierCode" runat="server" ControlToValidate="txtSupplierCode"
                                    Display="None" ErrorMessage="*" AutoCompleteType="Disabled" SetFocusOnError="True"
                                    ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                    <asp:HiddenField ID="hdfSupplierID" runat="server" />
                                    <asp:HiddenField ID="hdfCalendarID" runat="server" />
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtSupplier" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                                        AutoCompleteType="Disabled" TabIndex="-1">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                                <td>
                                    <asp:Label ID="lblBranchcode" runat="server" Text="Branch code" SkinID="RequiredAndUniqueField"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Logistic_Text_Mid" OnTextChanged="txtCode_TextChanged"
                                        AutoCompleteType="Disabled" TabIndex="2">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnBranch" runat="server" ImageUrl="../Image/Component_Search.png"
                                        TabIndex="-1" OnClick="imgbtnBranch_Click" />
                                    <%--<asp:RequiredFieldValidator ID="rqfvBranchCode" runat="server" ControlToValidate="txtCode"
                                    Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>--%>
                                    <asp:HiddenField ID="hdfBranchID" runat="server" />
                                </td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                                <td>
                                    <asp:Label ID="lblDescription" runat="server" SkinID="RequiredAndUniqueField" Text="Description"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtBranchDescription" runat="server" SkinID="Logistic_Text_Mid"
                                        AutoCompleteType="Disabled" TabIndex="3">
                                    </telerik:RadTextBox>
                                    <%--<asp:RequiredFieldValidator ID="rqfvBranchDescription" runat="server" ControlToValidate="txtBranchDescription"
                                    Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                                </asp:RequiredFieldValidator>--%>
                                </td>
                                <td>&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                                <td>
                                    <asp:Label ID="lblContactPerson" runat="server" Text="Contact person" SkinID="Logistic_Text_Mid"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtContactperson" runat="server" SkinID="Logistic_Text_Mid"
                                        AutoCompleteType="Disabled" TabIndex="4">
                                    </telerik:RadTextBox>
                                </td>
                                <td>
                                    <asp:CheckBox ID="chkIsheadoffice" runat="server" TabIndex="5" Text="Is head office"
                                        SkinID="CheckBox_NotAvalilableSearchFieldIndicator"></asp:CheckBox>
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                                <td valign="top">
                                    <asp:Label ID="lblParticular" runat="server" Text="Remark"></asp:Label>
                                </td>
                                <td colspan="3">
                                    <telerik:RadTextBox ID="txtParticular" runat="server" SkinID="Logistic_Text_Remark_WithoutWidth"
                                        Width="666px" AutoCompleteType="Disabled" TabIndex="6">
                                    </telerik:RadTextBox>
                                </td>
                            </tr>
                        </table>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="pgvQualityManagementInformation" runat="server" SkinID="Logistic_RadPageView_Without_Border">
                        <telerik:RadGrid ID="grdQualityManagementInformation" runat="server" SkinID="Logistic_Grid_Without_Height_Max_Width"
                            AutoGenerateColumns="false" OnPreRender="grdQualityManagementInformation_PreRender"
                            Height="210px" OnNeedDataSource="grdQualityManagementInformation_NeedDataSource"
                            OnItemCreated="grdQualityManagementInformation_ItemCreated" OnItemDataBound="grdQualityManagementInformation_ItemDataBound"
                            OnItemCommand="grdQualityManagementInformation_ItemCommand">
                            <MasterTableView CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                        AccessKey="A" onfocus="AddNewRow(grdQualityManagementInformation)" TabIndex="10">
                                    </asp:LinkButton>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <%--<asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>--%>
                                </CommandItemTemplate>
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
                                    <telerik:GridNumericColumn DataField="SupplierBranchQualityTypeID" UniqueName="SupplierBranchQualityTypeID"
                                        Visible="false" NumericType="Number" />
                                    <telerik:GridNumericColumn DataField="SupplierBranchID" UniqueName="SupplierBranchID"
                                        Visible="false" NumericType="Number" />
                                    <telerik:GridNumericColumn DataField="QualityTypeUserDefineTypeID" UniqueName="QualityTypeUserDefineTypeID#"
                                        Visible="false" NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="QualityTypeUserDefineTypeCode" UniqueName="QualityTypeUserDefineTypeCode@"
                                        HeaderText="Quality Management System Code" HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px"
                                        DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="QualityTypeUserDefineType" UniqueName="QualityTypeUserDefineType$"
                                        HeaderText="Quality Management System" HeaderStyle-Width="250px" DataType="System.String" />
                                    <telerik:GridTemplateColumn HeaderText="Validity Date" DataField="ValidityDate" UniqueName="ValidityDate"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.DateTime">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtValidityDate" runat="server" SkinID="Logistic_TextBox_For_Date"
                                                ReadOnly="true" Style="border: none;" Text='<%# Eval("ValidityDate")%>'>
                                            </asp:TextBox>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:PopupControlExtender ID="pceValidityDate" runat="server" PopupControlID="pnlValidityDate"
                                                TargetControlID="txtValidityDate" BehaviorID="ValidityDate">
                                            </asp:PopupControlExtender>
                                            <asp:TextBox ID="txtValidityDate" runat="server" SkinID="Logistic_TextBox_For_Date"
                                                Text='<%# Eval("ValidityDate")%>' OnTextChanged="txtValidityDate_TextChanged"
                                                AutoPostBack="true">
                                            </asp:TextBox>
                                            <asp:Panel ID="pnlValidityDate" runat="server" Style="display: none">
                                                <table>
                                                    <tr>
                                                        <td class="calendar">
                                                            <asp:Calendar ID="calValidityDate" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                                                OnVisibleMonthChanged="calValidityDate_VisibleMonthChanged" OnSelectionChanged="calValidityDate_SelectionChanged"></asp:Calendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                        HeaderStyle-Width="500px" DataType="System.String" />
                                    <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                        HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Lang.)"
                                        HeaderStyle-Width="500px" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                        ItemStyle-HorizontalAlign="Left" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>
                </telerik:RadMultiPage>
            </div>
        </div>
        <br />
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Address, Contact & Tax Document Information"
                        CssClass="SectionHeaderLabel" SkinID="Logistic_RadTabStrip"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <telerik:RadTabStrip ID="rdtabDetailInformation" runat="server" MultiPageID="rdmulpageDetailInformation"
                    SkinID="Logistic_RadTabStrip" SelectedIndex="0">
                    <Tabs>
                        <telerik:RadTab Text="Address Information" PageViewID="pgvAddressClass" Selected="True"
                            TabIndex="7">
                        </telerik:RadTab>
                        <telerik:RadTab Text="Contact Information" PageViewID="pgvContactClass" TabIndex="10">
                        </telerik:RadTab>
                        <telerik:RadTab Text="Tax Information" PageViewID="pgvTaxClass" TabIndex="13">
                        </telerik:RadTab>
                    </Tabs>
                </telerik:RadTabStrip>
                <telerik:RadMultiPage ID="rdmulpageDetailInformation" runat="server" SelectedIndex="0"
                    SkinID="Logistic_MultiPage">
                    <telerik:RadPageView ID="pgvAddressClass" runat="server" SkinID="Logisctic_RadPageView_Without_Border">
                        <table class="PanelTable" border="0">
                            <tr>
                                <td class="TD1"></td>
                                <td class="TD2"></td>
                                <td class="TD4"></td>
                                <td class="TD3"></td>
                                <td class="TD5"></td>
                                <td class="TD6"></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblAddressclass" runat="server" Text="Address template"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                        SkinID="Logistic_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                        DropDownWidth="700px" TabIndex="6">
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="width: 60px; text-align: center;">
                                                        <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                                    </td>
                                                    <td style="width: 100px; text-align: left;">
                                                        <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                    </td>
                                                    <td style="width: 250px; text-align: left;">
                                                        <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td style="width: 60px; text-align: center;">
                                                        <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                                    </td>
                                                    <td style="width: 100px; text-align: left;">
                                                        <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                    </td>
                                                    <td style="width: 250px; text-align: left;">
                                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                        <%--  <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'>--%>
                                                        <%--  </asp:HiddenField>--%>
                                                        <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                    </td>
                                                    <%--<td style="width: 60px; text-align: center;">
                                                    <asp:CheckBox ID="ckValidationFailed" Enabled="false" runat="server" Checked='<%# Eval("ValidationFailed")%>'
                                                        Visible="false" />
                                                </td>--%>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblAddressclassDescription" runat="server" Text="Description"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtAddressClassDescription" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnAddressClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                        OnClick="imgbtnAddressClassCancel_OnClick" TabIndex="9" />
                                    <asp:ImageButton ID="imgbtnAddressClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                        OnClick="imgbtnAddressClassConfirm_OnClick" TabIndex="8" />
                                </td>
                            </tr>
                        </table>
                        <telerik:RadGrid ID="grdAddressInformation" runat="server" OnNeedDataSource="grdAddressInformation_NeedDataSource"
                            OnPreRender="grdAddressInformation_PreRender" OnItemDataBound="grdAddressInformation_ItemDataBound"
                            AllowMultiRowEdit="true" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                            Height="180px" TabIndex="7">
                            <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" HeaderStyle-HorizontalAlign="Center"
                                HeaderStyle-VerticalAlign="Middle">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                        HeaderStyle-Width="250px" DataType="System.String">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="LogisticSkin"
                                                EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                            </telerik:RadTextBox>
                                            <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True" NumberFormat-GroupSeparator=""
                                                Skin="LogisticSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                IncrementSettings-InterceptMouseWheel="false">
                                            </telerik:RadNumericTextBox>
                                            <asp:PopupControlExtender ID="pceAddressDateTimeValue" runat="server" PopupControlID="pnlAddressDateTimeValue"
                                                TargetControlID="txtDateTimeValue" BehaviorID="AddressDateTimeValue">
                                            </asp:PopupControlExtender>
                                            <asp:TextBox ID="txtDateTimeValue" Visible="false" runat="server" SkinID="Logistic_TextBox_For_Date"
                                                Text='<%# Eval("DateValue")%>' OnTextChanged="txtAddressDateTimeValue_TextChanged"
                                                AutoPostBack="true">
                                            </asp:TextBox>
                                            <asp:Panel ID="pnlAddressDateTimeValue" runat="server" Style="display: none">
                                                <table>
                                                    <tr>
                                                        <td class="calendar">
                                                            <asp:Calendar ID="calAddressDateTimeValue" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                                                OnSelectionChanged="calAddressDateTimeValue_SelectionChanged" OnVisibleMonthChanged="calAddressDateTimeValue_VisibleMonthChanged"></asp:Calendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                            <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="LogisticSkin"
                                                EnableEmbeddedSkins="false" Width="100%">
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="70px"
                                        HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                        DataType="System.String" HeaderStyle-Width="250px">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="LogisticSkin"
                                                EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                            </telerik:RadTextBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                        UniqueName="AttributeFormatTypeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="50px"
                                        UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                        UniqueName="AttributeValidRangeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                        UniqueName="ClassDetailInformationID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                        UniqueName="ClassManagementID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                        UniqueName="ClassAttributeID" Visible="false" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="pgvContactClass" runat="server" SkinID="Logistic_RadPageView_Without_Border">
                        <table class="PanelTable">
                            <tr>
                                <td class="TD1"></td>
                                <td class="TD2"></td>
                                <td class="TD4"></td>
                                <td class="TD3"></td>
                                <td class="TD5"></td>
                                <td class="TD6"></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblContactClassCode" runat="server" Text="Contact template"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadComboBox ID="cmbContact" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbContact_SelectedIndexChanged"
                                        SkinID="Logistic_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                        DropDownWidth="700px" TabIndex="11">
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="width: 60px; text-align: center;">
                                                        <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                                    </td>
                                                    <td style="width: 100px; text-align: left;">
                                                        <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                    </td>
                                                    <td style="width: 250px; text-align: left;">
                                                        <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td style="width: 60px; text-align: center;">
                                                        <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                                    </td>
                                                    <td style="width: 100px; text-align: left;">
                                                        <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                    </td>
                                                    <td style="width: 250px; text-align: left;">
                                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                        <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblContactClassDescription" runat="server" Text="Description"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtContactClassDescription" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnContactClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                        OnClick="imgbtnContactClassCancel_OnClick" TabIndex="14" />
                                    <asp:ImageButton ID="imgbtnContactClassConfirm" runat="server" ImageUrl="../Image/AddRecord.gif"
                                        OnClick="imgbtnContactClassConfirm_OnClick" TabIndex="13" />
                                </td>
                            </tr>
                        </table>
                        <telerik:RadGrid ID="grdContactInformation" runat="server" OnNeedDataSource="grdContactInformation_NeedDataSource"
                            OnPreRender="grdContactInformation_PreRender" OnItemDataBound="grdContactInformation_ItemDataBound"
                            AllowMultiRowEdit="true" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                            Height="180px" TabIndex="12">
                            <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" HeaderStyle-HorizontalAlign="Center"
                                HeaderStyle-VerticalAlign="Middle">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                        HeaderStyle-Width="250px" DataType="System.String">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="LogisticSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadTextBox>
                                            <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                NumberFormat-GroupSeparator=""
                                                Skin="LogisticSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                IncrementSettings-InterceptMouseWheel="false">
                                            </telerik:RadNumericTextBox>
                                            <asp:PopupControlExtender ID="pceContactDateTimeValue" runat="server" PopupControlID="pnlContactDateTimeValue"
                                                TargetControlID="txtDateTimeValue" BehaviorID="ContactDateTimeValue">
                                            </asp:PopupControlExtender>
                                            <asp:TextBox ID="txtDateTimeValue" Visible="false" runat="server" SkinID="Logistic_TextBox_For_Date"
                                                Text='<%# Eval("DateValue")%>' OnTextChanged="txtContactDateTimeValue_TextChanged"
                                                AutoPostBack="true">
                                            </asp:TextBox>
                                            <asp:Panel ID="pnlContactDateTimeValue" runat="server" Style="display: none">
                                                <table>
                                                    <tr>
                                                        <td class="calendar">
                                                            <asp:Calendar ID="calContactDateTimeValue" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                                                OnSelectionChanged="calContactDateTimeValue_SelectionChanged" OnVisibleMonthChanged="calContactDateTimeValue_VisibleMonthChanged"></asp:Calendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                            <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="LogisticSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Language" HeaderStyle-Width="100px" HeaderText="Language"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                        DataType="System.String" HeaderStyle-Width="250px">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="LogisticSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadTextBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                        UniqueName="AttributeFormatTypeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                        UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                        UniqueName="AttributeValidRangeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                        UniqueName="ClassDetailInformationID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                        UniqueName="ClassManagementID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                        UniqueName="ClassAttributeID" Visible="false" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="pgvTaxClass" runat="server" SkinID="Logistic_RadPageView_Without_Border">
                        <table class="PanelTable" border="0">
                            <tr>
                                <td class="TD1"></td>
                                <td class="TD2"></td>
                                <td class="TD4"></td>
                                <td class="TD3"></td>
                                <td class="TD5"></td>
                                <td class="TD6"></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblTaxclass" runat="server" Text="Tax template"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadComboBox ID="cmbTax" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbTax_SelectedIndexChanged"
                                        SkinID="Logistic_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                        DropDownWidth="700px" TabIndex="23">
                                        <HeaderTemplate>
                                            <table>
                                                <tr>
                                                    <td style="width: 60px; text-align: center;">
                                                        <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                                                    </td>
                                                    <td style="width: 100px; text-align: left;">
                                                        <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                                                    </td>
                                                    <td style="width: 250px; text-align: left;">
                                                        <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td style="width: 60px; text-align: center;">
                                                        <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                                                    </td>
                                                    <td style="width: 100px; text-align: left;">
                                                        <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                    </td>
                                                    <td style="width: 250px; text-align: left;">
                                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>

                                                        <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                    </td>
                                                    <td style="width: 60px; text-align: center;"></td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblTaxclassDescription" runat="server" Text="Description"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtTaxClassDescription" runat="server" SkinID="Logistic_Text_ReadOnly_Mid"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnTaxClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                        OnClick="imgbtnTaxClassCancel_OnClick" TabIndex="26" />
                                    <asp:ImageButton ID="imgbtnTaxClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                        OnClick="imgbtnTaxClassConfirm_OnClick" TabIndex="25" />
                                </td>
                            </tr>
                        </table>
                        <telerik:RadGrid ID="grdTaxInformation" runat="server" OnNeedDataSource="grdTaxInformation_NeedDataSource"
                            TabIndex="24" OnPreRender="grdTaxInformation_PreRender" OnItemDataBound="grdTaxInformation_ItemDataBound"
                            AllowMultiRowEdit="true" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                            Height="180px">
                            <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" HeaderStyle-HorizontalAlign="Center"
                                HeaderStyle-VerticalAlign="Middle">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                        HeaderStyle-Width="250px" DataType="System.String">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="LogisticSkin"
                                                EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll" onchange="CheckNo(this)">
                                                <%--<ClientEvents OnValueChanging="CheckNo(this.value)" />--%>
                                            </telerik:RadTextBox>
                                            <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True" NumberFormat-GroupSeparator=""
                                                Skin="LogisticSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                IncrementSettings-InterceptMouseWheel="false">
                                            </telerik:RadNumericTextBox>
                                            <asp:PopupControlExtender ID="pceTaxDateTimeValue" runat="server" PopupControlID="pnlTaxDateTimeValue"
                                                TargetControlID="txtDateTimeValue" BehaviorID="TaxDateTimeValue">
                                            </asp:PopupControlExtender>
                                            <asp:TextBox ID="txtDateTimeValue" Visible="false" runat="server" SkinID="Logistic_TextBox_For_Date"
                                                Text='<%# Eval("DateValue")%>' OnTextChanged="txtTaxDateTimeValue_TextChanged"
                                                AutoPostBack="true">
                                            </asp:TextBox>
                                            <asp:Panel ID="pnlTaxDateTimeValue" runat="server" Style="display: none">
                                                <table>
                                                    <tr>
                                                        <td class="calendar">
                                                            <asp:Calendar ID="calTaxDateTimeValue" runat="server" TabIndex="-1" SkinID="Logistic_Calendar"
                                                                OnSelectionChanged="calTaxDateTimeValue_SelectionChanged" OnVisibleMonthChanged="calTaxDateTimeValue_VisibleMonthChanged"></asp:Calendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                            <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="LogisticSkin"
                                                EnableEmbeddedSkins="false" Width="100%">
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="70px"
                                        HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                        DataType="System.String" HeaderStyle-Width="250px">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="LogisticSkin"
                                                EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                            </telerik:RadTextBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                        UniqueName="AttributeFormatTypeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="50px"
                                        UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                        UniqueName="AttributeValidRangeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                        UniqueName="ClassDetailInformationID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                        UniqueName="ClassManagementID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                        UniqueName="ClassAttributeID" Visible="false" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>
                </telerik:RadMultiPage>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" TabIndex="22" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click"></asp:LinkButton>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                            TabIndex="23" DataType="System.Int32">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="24"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="25"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save_Granted"
                            TabIndex="16" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search_Granted" OnClick="btnSearch_Click" TabIndex="17" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="18" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete_Granted" TabIndex="19" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="20" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="21" OnClick="btnLanguage_Click" />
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
                            <asp:Label ID="lblMessage" runat="server" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <div>
            <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
                runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
                Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1" align="right">
                            <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                        </td>
                        <td class="TD2">
                            <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                        </td>
                        <td class="TD3" align="right">
                            <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                        </td>
                        <td class="TD4">
                            <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </telerik:RadToolTip>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfAddressClassID" runat="server" />
        <asp:HiddenField ID="hdfAddressClass_Deactivate" runat="server" />
        <asp:HiddenField ID="hdfInfosubtypeID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <%--<asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />--%>
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    </form>

    <script type="text/javascript" src="../scripts/collapsible_div.js"></script>

</body>
</html>
