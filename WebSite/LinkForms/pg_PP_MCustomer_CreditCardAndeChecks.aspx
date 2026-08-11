
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_MCustomer_CreditCardAndeChecks.aspx.cs"
    Inherits="DentaSoft.LinkForms.pg_PP_MCustomer_CreditCardAndeChecks" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function SendAndClose() {
                //var oWindow = GetRadWindow();
                //oWindow.Close();

                var oWindow = GetRadWindow();
                var arg = new Array(1);
                arg[0] = document.getElementById("hdfSoftwareSubComponentID").value;;
                oWindow.Close(arg);
            }
        </script>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMCustAddAdditionalInfo" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerCreditCard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomereChecks" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerCreditCard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCustomerCreditCard">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerCreditCard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdCustomereChecks">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomereChecks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerCreditCard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomereChecks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnsaveDelivaryBoy">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomereChecks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="Label2" runat="server" Text="CREDIT CARD AND eCHECKS"
                        class="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlPortalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td></td>

                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer code" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerCode" runat="server"
                                    SkinID="Pages_Text_Mid" ReadOnly="true"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" readonly="true" Visible="false" />
                            </td>

                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer name" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomer" runat="server" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:SqlDataSource ID="dsState" runat="server" OnInit="dsState_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsCheckType" runat="server" OnInit="dsCheckType_Init"></asp:SqlDataSource>
          <asp:SqlDataSource ID="dsState1" runat="server" OnInit=" dsState_Init1"></asp:SqlDataSource>
       
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label4" runat="server" Text="CREDIT CARD" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlLinkButton" runat="server">
                    <table class="PanelTable" border="0">
                      
                        <div class="Control_Holder_Head">
                            <div class="Control_Holder">
                                <table class="PanelTable">
                                    <tr>
                                        <td>
                                            <telerik:RadGrid ID="grdCustomerCreditCard" runat="server" SkinID="Pages_Grid_Without_Height"
                                                OnPreRender="grdCustomerCreditCard_PreRender" OnNeedDataSource="grdCustomerCreditCard_NeedDataSource"
                                                OnItemDataBound="grdCustomerCreditCard_ItemDataBound" OnItemCommand="grdCustomerCreditCard_ItemCommand"
                                                OnItemCreated="grdCustomerCreditCard_ItemCreated" Height="250px" AutoGenerateColumns="false"
                                                TabIndex="2">
                                                <MasterTableView CommandItemDisplay="Top">
                                                    <CommandItemTemplate>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdCustomerCreditCard)" TabIndex="2">
                                                        </asp:LinkButton>
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;                                  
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
                                                       <telerik:GridNumericColumn DataField="CreditCardID" Visible="false" DataType="System.Int32"
                                                            UniqueName="CreditCardID">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridNumericColumn DataField="CustomerID" Visible="false" DataType="System.Int32"
                                                            UniqueName="CustomerID">
                                                        </telerik:GridNumericColumn>
                                                        <%--<telerik:GridNumericColumn DataField="CreditCardNo" UniqueName="CreditCardNo#" HeaderText="CreditCard No" AllowRounding="false"
                                                            HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" HeaderStyle-Font-Bold="true" MaxLength="20" />--%>
                                                        <telerik:GridBoundColumn DataField="CreditCardNo" UniqueName="CreditCardNo#" HeaderText="CreditCard No"
                                                            HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" MaxLength="20" />
                                                        <telerik:GridNumericColumn DataField="Month" HeaderText="Month" HeaderStyle-Width="80px" 
                                                            DataType="System.Int32" UniqueName="Month#" ItemStyle-VerticalAlign="Middle"  HeaderStyle-Font-Bold="true" MaxLength="2"/>
                                                          <telerik:GridNumericColumn DataField="Year" HeaderText="Year" HeaderStyle-Width="80px"
                                                            DataType="System.Int32" UniqueName="Year#" ItemStyle-VerticalAlign="Middle"  HeaderStyle-Font-Bold="true" MaxLength="4" />
                                                          <telerik:GridBoundColumn DataField="Name" HeaderText="Name" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="Name#" ItemStyle-VerticalAlign="Middle"  HeaderStyle-Font-Bold="true" />
                                                          <telerik:GridBoundColumn DataField="Address1" HeaderText="Address1" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="Address1" HeaderStyle-Font-Italic="true" />
                                                           <telerik:GridBoundColumn DataField="Address2" HeaderText="Address1" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="Address2" HeaderStyle-Font-Italic="true" />
                                                         <telerik:GridBoundColumn DataField="City" HeaderText="City" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="City" HeaderStyle-Font-Italic="true" />
                                                        
                                                        <telerik:GridDropDownColumn DataField="StateID" HeaderText="State" UniqueName="StateID"
                                                            DataType="System.String" HeaderStyle-Width="170px" ListTextField="Description"
                                                            ListValueField="ModuleID" DataSourceID="dsState" HeaderStyle-Font-Bold="true" />
                                                         <telerik:GridBoundColumn DataField="ZipCode" HeaderText="Zip Code" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="ZipCode" HeaderStyle-Font-Italic="true" MaxLength="10" />
                                                         <telerik:GridBoundColumn DataField="Country" HeaderText="Country" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="Country" HeaderStyle-Font-Italic="true" />
                                                         <telerik:GridBoundColumn DataField="SecurityCode" HeaderText="Security Code" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="SecurityCode#" ItemStyle-VerticalAlign="Middle"  HeaderStyle-Font-Bold="true"  />
                                                         <telerik:GridCheckBoxColumn DataField="IsDefault" UniqueName="IsDefault" HeaderText="Is Default"
                                                         DataType="System.Boolean" HeaderStyle-Width="80px" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark" ItemStyle-Wrap="true"
                                                            HeaderStyle-Width="170px" ItemStyle-VerticalAlign="Middle" DataType="System.string" />
                                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                            ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                                            HeaderStyle-Font-Italic="true" />
                                                    </Columns>
                                                </MasterTableView>
                                            </telerik:RadGrid>
                                        </td>
                                    </tr>
                                </table>
                                <table class="OperationButton_Table" border="0">
                                    <tr>
                                        <td align="center" valign="middle">
                                            <asp:Panel ID="pnlOperationButton" runat="server">
                                                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                                    CommandName="Save" OnClick="btnSave_Click"
                                                    TabIndex="52" />
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
       
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="eCHECKS" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="Panel3" runat="server">
                    <table class="PanelTable" border="0">
                      
                        <div class="Control_Holder_Head">
                            <div class="Control_Holder">
                                <table class="PanelTable">
                                    <tr>
                                        <td>
                                            <telerik:RadGrid ID="grdCustomereChecks" runat="server" SkinID="Pages_Grid_Without_Height"
                                                OnPreRender="grdCustomereChecks_PreRender" OnNeedDataSource="grdCustomereChecks_NeedDataSource"
                                                OnItemDataBound="grdCustomereChecks_ItemDataBound" OnItemCommand="grdCustomereChecks_ItemCommand"
                                                OnItemCreated="grdCustomereChecks_ItemCreated" Height="250px" AutoGenerateColumns="false"
                                                TabIndex="2">
                                                <MasterTableView CommandItemDisplay="TopAndBottom">
                                                    <CommandItemTemplate>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                        <asp:LinkButton ID="lnkbtnAddRecord1" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow1(grdCustomereChecks)" TabIndex="2">
                                                        </asp:LinkButton>
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;                                    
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
                                                        <telerik:GridNumericColumn DataField="eCheckID" Visible="false" DataType="System.Int32"
                                                            UniqueName="eCheckID">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridNumericColumn DataField="CustomerID" Visible="false" DataType="System.Int32"
                                                            UniqueName="CustomerID">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridBoundColumn DataField="eChecksName" UniqueName="eChecksName#" HeaderText="eChecks Name"
                                                            HeaderStyle-Width="180px" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                                        <telerik:GridBoundColumn DataField="BankRoutingNumber" HeaderText="BankRouting Number" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="BankRoutingNumber#" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />
                                                         <telerik:GridBoundColumn DataField="AccountNumber" HeaderText="Account Number" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="AccountNumber#" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />
                                                         <telerik:GridBoundColumn DataField="DriverLicense" HeaderText="Driver License" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="DriverLicense" HeaderStyle-Font-Italic="true" />
                                                         <telerik:GridBoundColumn DataField="TaxID" HeaderText="Tax ID/TIN" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="TaxID#" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />
                                                         <telerik:GridBoundColumn DataField="Name" HeaderText="Name" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="Name#" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />
                                                         <telerik:GridBoundColumn DataField="Address1" HeaderText="Address1" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="Address1" HeaderStyle-Font-Italic="true" />
                                                           <telerik:GridBoundColumn DataField="Address2" HeaderText="Address1" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="Address2" HeaderStyle-Font-Italic="true" />
                                                         <telerik:GridBoundColumn DataField="City" HeaderText="City" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="City" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridDropDownColumn DataField="StateID" HeaderText="State" UniqueName="StateID"
                                                            DataType="System.String" HeaderStyle-Width="170px" ListTextField="Description"
                                                            ListValueField="ModuleID" DataSourceID="dsState1" HeaderStyle-Font-Bold="true" />
                                                         <telerik:GridBoundColumn DataField="ZipCode" HeaderText="Zip Code" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="ZipCode" HeaderStyle-Font-Italic="true" MaxLength="10" />
                                                         <telerik:GridBoundColumn DataField="Country" HeaderText="Country" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="Country" HeaderStyle-Font-Italic="true" />
                                                          <telerik:GridDropDownColumn DataField="CheckTypeID" HeaderText="Check Type" UniqueName="CheckTypeID#"
                                                            DataType="System.String" HeaderStyle-Width="170px" ListTextField="Description"
                                                            ListValueField="CheckTypeID" DataSourceID="dsCheckType" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" />
                                                        <telerik:GridCheckBoxColumn DataField="IsDefault" UniqueName="IsDefault" HeaderText="Is Default"
                                                         DataType="System.Boolean" HeaderStyle-Width="80px" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark" ItemStyle-Wrap="true"
                                                            HeaderStyle-Width="170px" ItemStyle-VerticalAlign="Middle" DataType="System.string" />
                                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                            ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                                            HeaderStyle-Font-Italic="true" />
                                                        


                                                    </Columns>
                                                </MasterTableView>
                                            </telerik:RadGrid>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <table class="OperationButton_Table" border="0">
                                <tr>
                                    <td align="center" valign="middle">
                                        <asp:Panel ID="Panel1" runat="server">
                                            <asp:Button ID="btnsaveDelivaryBoy" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                                CommandName="Save" OnClick="btnSave_eChecks_Click"
                                                TabIndex="52" />
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                        </div>
       
                    </table>
                </asp:Panel>
            </div>
        </div>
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
                            <asp:ValidationSummary ID="vSummary" runat="server"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>

        <asp:Panel ID="pnlRQFV" runat="server">
        </asp:Panel>
    </form>
 
</body>
</html>



