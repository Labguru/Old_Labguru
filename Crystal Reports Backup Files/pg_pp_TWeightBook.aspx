<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TWeightBook.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TWeightBook" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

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
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTWeightBook" runat="server" defaultbutton="btnrdwinClose">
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdWeightBook">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbRefCustomer">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdWeightBook" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="WEIGHT BOOK" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlTWeightBook" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomer" runat="server" TabIndex="1" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                 >
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblRefCustomer" runat="server" Text="Ref. Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbRefCustomer" runat="server" TabIndex="2" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                   >
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="lblAlloy" runat="server" Text="Alloy"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbAlloy" runat="server" TabIndex="3" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                    AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblImpNo" runat="server" Text="Imp. No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtImpNo" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" TabIndex="4">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="7" OnClick="btnGetDetails_Click" ValidationGroup="SavingValidationGetDetail" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader3" runat="server" Text="Weight Book Details"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdWeightBook" runat="server" SkinID="Pages_Grid_Without_Height" Height="398px"
                                OnPreRender="grdWeightBook_PreRender" OnNeedDataSource="grdWeightBook_NeedDataSource"
                                OnItemDataBound="grdWeightBook_ItemDataBound" OnItemCommand="grdWeightBook_ItemCommand" OnItemCreated="grdWeightBook_ItemCreated">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <asp:Button ID="gridBtnExcel" CssClass="btn_Red" runat="server"
                                            Text="Export to Excel" OnClick="btnExport_Click" />
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdWeightBook)" TabIndex="6">
                                        </asp:LinkButton>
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
                                        <telerik:GridNumericColumn DataField="WeightBookID" UniqueName="WeightBookID"
                                            HeaderText="WeightBookID" HeaderStyle-Width="150px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.Int32" NumericType="Number"
                                            Visible="false" />
                                        <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID"
                                            HeaderText="JobEntryID" HeaderStyle-Width="150px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.Int32" NumericType="Number"
                                            Visible="false" />
                                        <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                            HeaderText="ReferenceID" HeaderStyle-Width="150px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.Int32" NumericType="Number"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo#" HeaderStyle-Font-Bold="true"
                                            HeaderText="Imp. No." HeaderStyle-Width="90px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.string" />
                                         <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode"
                                            HeaderText="Product Code" HeaderStyle-Width="100px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            Visible="true"  />
                                        <telerik:GridBoundColumn DataField="ProductDescription" UniqueName="ProductDescription"
                                            HeaderText="Product" HeaderStyle-Width="200px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            Visible="true" />
                                        <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign"
                                            HeaderText="Job Design" HeaderStyle-Width="100px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            Visible="true"  />

                                        <telerik:GridNumericColumn DataField="AlloyWeight" UniqueName="AlloyWeight#" HeaderText="Value"
                                            HeaderStyle-Width="90px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.Decimal" NumericType="Number" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="CustCode" UniqueName="CustCode" 
                                            HeaderText="Cust. Code" HeaderStyle-Width="100px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            Visible="true" />
                                        <telerik:GridBoundColumn DataField="CustDescription" UniqueName="CustDescription"
                                            HeaderText="Customer" HeaderStyle-Width="200px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            Visible="true" />
                                        <telerik:GridBoundColumn DataField="RefCustCode" UniqueName="RefCustCode"
                                            HeaderText="Ref. Cust. Code" HeaderStyle-Width="100px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            Visible="true" />
                                        <telerik:GridBoundColumn DataField="RefCustDescription" UniqueName="RefCustDescription"
                                            HeaderText="Ref. Cust." HeaderStyle-Width="200px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.string" />
                                        <telerik:GridBoundColumn DataField="OfficeCode" UniqueName="OfficeCode" HeaderText="Office Code"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String"  />
                                        <telerik:GridBoundColumn DataField="OfficeDescription" UniqueName="OfficeDescription"
                                            HeaderText="Office" HeaderStyle-Width="200px"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            Visible="true" />
                                        <telerik:GridBoundColumn DataField="AlloyCode" UniqueName="AlloyCode"
                                            HeaderText="Alloy Code" HeaderStyle-Width="100px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.string"/>
                                        <telerik:GridBoundColumn DataField="AlloyDescription" UniqueName="AlloyDescription" HeaderText="Alloy"
                                            HeaderStyle-Width="200px" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String"/>
                                        <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" HeaderText="ProductID"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.Decimal" NumericType="Number" Visible="false" HeaderStyle-Font-Bold="true" />
                                        
                                         <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID"
                                            HeaderText="JobDesignID" HeaderStyle-Width="100px" 
                                            ItemStyle-VerticalAlign="Middle" DataType="System.Int32"
                                            Visible="false"  />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            HeaderStyle-Width="100px" ReadOnly="true" DataType="System.String" Visible="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            HeaderStyle-Width="150px" DataType="System.DateTime" Visible="true" ReadOnly="true"  />
                                        <%-- <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            HeaderStyle-Width="100px" ReadOnly="true" DataType="System.String" Visible="true" />
                                        <telerik:GridBoundColumn DataField="modificationDate" UniqueName="modificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            HeaderStyle-Width="150px" ReadOnly="true" DataType="System.DateTime" Visible="true" />--%>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="52" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="53" />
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
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidationGetDetail"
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
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <%-- <asp:RequiredFieldValidator ID="rqfvCustomer" runat="server" ControlToValidate="cmbCustomer"
                Display="None" ErrorMessage="Please select Customer." SetFocusOnError="True" ValidationGroup="SavingValidationGetDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefCustomer" runat="server" ControlToValidate="cmbRefCustomer"
                Display="None" ErrorMessage="Please Select Ref. Customer." SetFocusOnError="True" ValidationGroup="SavingValidationGetDetail"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>
