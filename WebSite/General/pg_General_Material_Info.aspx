<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_General_Material_Info.aspx.cs"
    Inherits="DentaSoft.General.pg_General_Material_Info" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmGeneralMaterialInfo" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        EnablePageHeadUpdate="False">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                        LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdRecievedMaterialInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageMaterialInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageMaterialInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageMaterialInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdTabMaterialInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdTabMaterialInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageMaterialInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="rdMulPageMaterialInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageMaterialInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdRecievedMaterialInfo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdRecievedMaterialInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdCustomerMaterialSummeryInfo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCustomerMaterialSummeryInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbImpressionNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdMulPageMaterialInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="MATERIAL INFORMATION" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <%-- <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />--%>
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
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
                            <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbImpressionNo" runat="server" SkinID="Pages_Combo" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbImpressionNo_SelectedIndexChanged" HighlightTemplatedItems="true"
                                TabIndex="1">
                                <ItemTemplate>
                                    <asp:Label ID="lblReferenceID" runat="server" Text='<%#Eval("ReferenceID") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblImpressionNo" runat="server" Text='<%#Eval("TransactionNumber") %>'
                                        Visible="true"></asp:Label>
                                    <asp:Label ID="lblCustomerID" runat="server" Text='<%#Eval("CustomerID") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblCustomerCode" runat="server" Text='<%#Eval("Code") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblCustomerDesc" runat="server" Text='<%#Eval("Description") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblcustomer" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox><asp:HiddenField ID="hdfCustomerCode" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <telerik:RadTabStrip ID="rdTabMaterialInformation" runat="server" SelectedIndex="0"
                SkinID="Pages_RadTabStrip" MultiPageID="rdMulPageMaterialInformation" OnTabClick="rdTabMaterialInformation_TabClick">
                <Tabs>
                    <telerik:RadTab Text="Lab Material" PageViewID="pgvRecievedLabMaterial" TabIndex="2">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Customer Material" PageViewID="pgvRecievedLabMaterial" TabIndex="4">
                    </telerik:RadTab>
                    <telerik:RadTab Text=" Customer Material Summery" PageViewID="pgvCustomerMaterialSummery"
                        TabIndex="5">
                    </telerik:RadTab>
                </Tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rdMulPageMaterialInformation" runat="server" Height="400px"
                SkinID="Pages_MultiPage" SelectedIndex="0">
                <telerik:RadPageView ID="pgvRecievedLabMaterial" runat="server" SkinID="Pages_RadPageView_Mid_Without_Border">
                    <telerik:RadGrid ID="grdRecievedMaterialInfo" runat="server" OnNeedDataSource="grdRecievedMaterialInfo_NeedDataSource"
                        OnPreRender="grdRecievedMaterialInfo_PreRender" OnItemDataBound="grdRecievedMaterialInfo_ItemDataBound"
                        OnItemCommand="grdRecievedMaterialInfo_ItemCommand" OnItemCreated="grdRecievedMaterialInfo_ItemCreated"
                        SkinID="Pages_Grid_Without_Height_Max_Width" Height="400px">
                        <MasterTableView EditMode="InPlace" CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    TabIndex="3" onkeydown="AddNewRow(grdRecievedMaterialInfo)">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblFixedColumnText" Text="Selected Material: " SkinID="No_Skin" runat="server"></asp:Label>
                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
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
                                <telerik:GridNumericColumn DataField="MaterialInformationID" UniqueName="MaterialInformationID"
                                    Visible="False" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                    Visible="False" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                    Visible="False" NumericType="Number" DataType="System.Int16" />
                                <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" Visible="False"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="Module" UniqueName="Module" Visible="False" DataType="System.String" />
                                <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="False"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                    Visible="False" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo" Visible="False"
                                    DataType="System.String" />
                                <telerik:GridNumericColumn DataField="MaterialTypeID" UniqueName="MaterialTypeID"
                                    Visible="False" NumericType="Number" DataType="System.Byte" />
                                <telerik:GridBoundColumn DataField="MaterialType" UniqueName="MaterialType" Visible="False"
                                    DataType="System.String" />
                                <telerik:GridNumericColumn DataField="MaterialID" UniqueName="MaterialID#" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="MaterialCode" UniqueName="MaterialCode@" HeaderText="Material Code"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="Material" UniqueName="Material$" HeaderText="Material"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridDropDownColumn DataField="MovementTypeID" UniqueName="MovementTypeID"
                                    HeaderText="Movement Type" HeaderStyle-Width="200px" DataType="System.Byte" ListTextField="description"
                                    ListValueField="MovementTypeID" DataSourceID="dsMovement">
                                </telerik:GridDropDownColumn>
                                <telerik:GridBoundColumn DataField="MovementType" UniqueName="MovementType" Visible="False"
                                    DataType="System.String" />
                                <telerik:GridNumericColumn DataField="Quantity" UniqueName="Quantity#" HeaderStyle-Font-Bold="true"
                                    HeaderText="Quantity" NumericType="Number" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                    DataType="System.Decimal" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                                    HeaderStyle-HorizontalAlign="Left" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifiedBy" HeaderText="Modified By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                                    HeaderStyle-HorizontalAlign="Left" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                     HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true">
                            <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                            <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                        </ClientSettings>
                        <PagerStyle AlwaysVisible="true" />
                    </telerik:RadGrid>
                    <asp:SqlDataSource ID="dsMovement" runat="server" OnInit="dsMovementTypeID_Init">
                    </asp:SqlDataSource>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvCustomerMaterialSummery" runat="server" SkinID="Pages_RadPageView_Mid_Without_Border">
                    <telerik:RadTabStrip ID="rdTabCustomerMaterialSummery" runat="server" SelectedIndex="0"
                        SkinID="Pages_RadTabStrip" MultiPageID="rdMulPageCustomerMaterialSummery" OnTabClick="rdTabCustomerMaterialSummery_TabClick">
                        <Tabs>
                            <telerik:RadTab Text="Lab Material" PageViewID="pgvRecievableLabMaterial" TabIndex="6">
                            </telerik:RadTab>
                            <telerik:RadTab Text="Customer Material" PageViewID="pgvRecievableLabMaterial">
                            </telerik:RadTab>
                        </Tabs>
                    </telerik:RadTabStrip>
                    <telerik:RadMultiPage ID="rdMulPageCustomerMaterialSummery" runat="server" Height="274px"
                        Width="100%" SelectedIndex="0">
                        <telerik:RadPageView ID="pgvRecievableLabMaterial" runat="server" SkinID="Pages_RadPageView_Without_Border">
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
                                                &nbsp;
                                            </td>
                                            <td>
                                                <asp:CheckBox Font-Bold="true" ID="chkIncludeAllImpression" runat="server" Text="Include All Impression"
                                                    TabIndex="7" />
                                            </td>
                                            <td colspan="3">
                                                &nbsp;
                                            </td>
                                            <td>
                                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Details" CssClass="btn_TurGreen"
                                                    ValidationGroup="GetDetailValidation" AutoPostBack="true" OnClick="btnGetDetail_Click"
                                                    TabIndex="8" />
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                            <telerik:RadGrid ID="grdCustomerMaterialSummeryInfo" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width"
                                Height="350px" AutoGenerateColumns="false">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="Material" HeaderText="Material" DataType="System.Int16"
                                            HeaderStyle-Width="100px" Visible="true" />
                                        <telerik:GridBoundColumn DataField="BalanceQuantity" HeaderText="Quantity" DataType="System.Int16"
                                            HeaderStyle-Width="100px" Visible="true" ItemStyle-HorizontalAlign="Right" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </telerik:RadPageView>
                    </telerik:RadMultiPage>
                </telerik:RadPageView>
            </telerik:RadMultiPage>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <%-- <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="Pages_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="9" />--%>
                    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Operation_Button"
                        Width="45px" SkinID="Pages_Operation_Button" ValidationGroup="SavingValidation"
                        CommandName="Save" OnClick="btnSave_Click" TabIndex="10" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="3" />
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
                        <asp:ValidationSummary ID="vGetDetail" runat="server" ValidationGroup="GetDetailValidation"
                            SkinID="DentaSoft_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvImpressionNo" runat="server" ControlToValidate="cmbImpressionNo"
            Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvImpressionNoGetDetail" runat="server" ControlToValidate="cmbImpressionNo"
            Display="None" SetFocusOnError="True" ValidationGroup="GetDetailValidation">
        </asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
