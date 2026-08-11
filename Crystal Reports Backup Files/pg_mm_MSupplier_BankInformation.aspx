<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MSupplier_BankInformation.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MSupplier_BankInformation" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmSuppBankInformation" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
        ClientEvents-OnRequestStart="centerLoadingPanel" EnablePageHeadUpdate="false">
        <ajaxsettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                        LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdBankInformation" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSupplierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlSupplierBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdBankInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdBankInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </ajaxsettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="SUPPLER BANK INFORMATION"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Logistic_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder">
        <asp:Panel ID="pnlSupplierBankInformation" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1">
                    </td>
                    <td class="TD3">
                    </td>
                    <td class="TD4">
                    </td>
                    <td class="TD3">
                    </td>
                    <td class="TD5">
                    </td>
                    <td class="TD1">
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <asp:Label ID="lblSupplierCodeCap" runat="server" Text="Supplier" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtSupplierCode" runat="server" SkinID="Logistic_Text_Mid"
                            OnTextChanged="txtSupplierCode_textChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                            TabIndex="1">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnSearchCode_Click" TabIndex="-1" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtSupplierDescription" runat="server" SkinID="Logistic_Text_ReadOnly"
                            TabIndex="-1" AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfSupplierID" runat="server" />
                    </td>
                    <td>
                        &nbsp;
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Bank Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlBankInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdBankInformation" runat="server" SkinID="Logistic_Grid_Without_Height"
                                OnPreRender="grdBankInformation_PreRender" OnNeedDataSource="grdBankInformation_NeedDataSource"
                                OnItemCreated="grdBankInformation_ItemCreated" OnItemDataBound="grdBankInformation_ItemDataBound"
                                ClientSettings-Scrolling-SaveScrollPosition="false" Height="400px" OnItemCommand="grdBankInformation_ItemCommand"
                                Width="100%">
                                <mastertableview editmode="InPlace" commanditemdisplay="Top">
                                    <%--<CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdBankInformation)" TabIndex="2">
                                        </asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="lblFixedColumnText" Text="Selected Branch:" runat="server" SkinID="No_Skin"></asp:Label>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                    </CommandItemTemplate>--%>
                                    <CommandItemTemplate>
                                <table id="tblCommandItem" runat="server">
                                    <tr>
                                        <td>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdBankInformation)" TabIndex="2">
                                            </asp:LinkButton>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="lblFixedColumnText" Text="Selected Branch:" runat="server" SkinID="No_Skin"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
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
                                        <telerik:GridNumericColumn DataField="SupplierBankDetailID" UniqueName="SupplierBankDetailID"
                                            HeaderText="SupplierBankDetailID" HeaderStyle-Width="60px" Visible="false" DataType="System.Int32"
                                            ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="BankName" UniqueName="BankName#" HeaderText="Bank Name"
                                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="BankName1" UniqueName="BankName1#" HeaderText="Bank Name(Org.lang)"
                                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="BranchCode" UniqueName="BranchCode#" HeaderText="Branch Code"
                                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="BranchDescription" UniqueName="BranchDescription#"
                                            HeaderText="Branch" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Bold="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="BranchDescription1" UniqueName="BranchDescription1#"
                                            HeaderText="Branch (Org.lang)" DataType="System.String" HeaderStyle-Width="250px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDropDownColumn DataField="CountryID" UniqueName="CountryID#" HeaderText="Country"
                                            DataType="System.String" HeaderStyle-Width="150px" DataSourceID="dtsCountry"
                                            HeaderStyle-Font-Bold="true" ListTextField="description" ListValueField="CountryID">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="Country" UniqueName="Country" Visible="false"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="BankAccount" UniqueName="BankAccount" HeaderText="Bank Account"
                                            DataType="System.String" HeaderStyle-Width="150px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="AccountName" UniqueName="AccountName" HeaderText="Account Name"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="AccountName1" UniqueName="AccountName1" HeaderText="Account Name(Org.lang)"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridDropDownColumn DataField="AccountTypeID" UniqueName="AccountTypeID"
                                            HeaderText="Account Type" DataType="System.String" HeaderStyle-Width="150px"
                                            ListValueField="bankaccounttypeid" ListTextField="description" DataSourceID="dtsAccountType">
                                        </telerik:GridDropDownColumn>
                                        <telerik:GridBoundColumn DataField="AccountType" UniqueName="AccountType" Visible="false"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="MICRCode" UniqueName="MICRCode" HeaderText="MICR Code"
                                            DataType="System.String" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="IFSCCode" UniqueName="IFSCCode" HeaderText="IFSC Code"
                                            DataType="System.String" HeaderStyle-Width="150px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="IBAN" UniqueName="IBAN" HeaderText="IBAN Code"
                                            DataType="System.String" HeaderStyle-Width="150px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="SWIFTCode" UniqueName="SWIFTCode" HeaderText="SWIFT Code"
                                            DataType="System.String" HeaderStyle-Width="150px">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            DataType="System.String" HeaderStyle-Width="500px" />
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.lang)"
                                            DataType="System.String" HeaderStyle-Width="500px" />
                                        <telerik:GridTemplateColumn UniqueName="Language" HeaderText="Lang.." HeaderStyle-Width="100px"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                            <EditItemTemplate>
                                                <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridCheckBoxColumn DataField="Default" UniqueName="Default" HeaderText="Default"
                                            DataType="System.String" HeaderStyle-Width="50px" Visible="true" ItemStyle-HorizontalAlign="Center">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridCheckBoxColumn DataField="Deactivate" UniqueName="Deactivate" HeaderText="Deactivate"
                                            DataType="System.String" HeaderStyle-Width="60px" Visible="true" ItemStyle-HorizontalAlign="Center">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" DataType="System.String" HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true"  HeaderStyle-Font-Italic="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" DataType="System.String" HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true"  HeaderStyle-Font-Italic="true" DataType="System.String" HeaderStyle-Width="150px" />
                                    </Columns>
                                </mastertableview>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        TabIndex="3" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save_Granted" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        TabIndex="4" Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        TabIndex="5" Width="45px" OnClick="btnDelete_Click" CommandName="Delete_Granted" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        TabIndex="6" Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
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
                            SkinID="MetaCube_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <%--  <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="The Supplier Bank Informaton "></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfModuleID" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:SqlDataSource ID="dtsAccountType" runat="server" OnInit="dtsAccountType_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dtsCountry" runat="server" OnInit="dtsCountry_Init"></asp:SqlDataSource>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtSupplierCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
</body>
</html>
