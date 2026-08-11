<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_ctrl_Common_CostCenterDetail.aspx.cs"
    Inherits="DentaSoft.pg_ctrl_Common_CostCenterDetail" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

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


    <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

        <script type="text/javascript">

            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow;
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
                return oWindow;
            }
            function SendAndClose() {
                var oWindow = GetRadWindow();
                oWindow.Close();
            }
            //            function CloseWin() {
            //                if (event.keyCode == 27) {
            //                    document.getElementById("btnCancel").click();
            //                }
            //            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmCostCenterDetail" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCostCenterDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCostCenterDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCostCenterDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCostCenterDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="COST CENTER INFORMATION"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <br />
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCostCenter" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                           <%-- <td class="TD1_8">--%>
                        </tr>
                        <tr>

                            <td>
                                 <asp:Label ID="lblTranasctionType" runat="server" Text="Tranasction Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtTranasctionType" runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="-1"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                            <td style="display:none">
                                <telerik:RadComboBox SkinID="Admin_Combo_Max" ID="cmbTranasctionType" runat="server" 
                                 enabled="false" >
                              </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPartyCode" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                                    TabIndex="-1" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtParty" runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="-1"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblInvoiceAmount" runat="server" Text="Amount"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtInvoiceAmount" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <br />
        
        <div id="test" runat="server">
             <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="INFORMATION" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                    <asp:Panel ID="pnlUploadFile" runat="server" Style="display: table-row;">
                    <table>
                        <tr>
                            <td>
                                <asp:HyperLink ID="lnkbtnDownloadFileFormat" runat="server" SkinID="NoSkin" Font-Bold="true"
                                    Text="Download File Format" NavigateUrl="~/Import File/CostCenter.xlsx">
                                </asp:HyperLink>
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:FileUpload ID="fuBtnUpload" runat="server" />
                            </td>
                            <td>
                                <asp:Button ID="btnAttached" runat="server" Text="Attach" CssClass="btn_TurGreen" OnClick="btnAttached_Click" ValidationGroup="SavingValidation" />
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                            <td>
                                 <asp:LinkButton ID="lnkbtnViewErrorDetails" runat="server" Text="View File Upload Error Detail" OnClick="lnkbtnViewErrorDetails_Click"
                                    Font-Bold="true">

                                </asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
        </div>
       
        <telerik:RadGrid ID="grdCostCenterDetail" runat="server" AutoGenerateColumns="false"
            SkinID="Finance_Grid_Without_Height" Height="240px" OnNeedDataSource="grdCostCenterDetail_NeedDataSource"
            OnItemDataBound="grdCostCenterDetail_ItemDataBound" OnPreRender="grdCostCenterDetail_PreRender"
            OnItemCommand="grdCostCenterDetail_ItemCommand" ClientSettings-Scrolling-SaveScrollPosition="false"
            OnItemCreated="grdCostCenterDetail_ItemCreated" ShowFooter="true" OnCustomAggregate="grdCostCenterDetail_CustomAggregate">
            <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top"
                ShowFooter="true">
                <CommandItemTemplate>
                    <table id="tblCommandItem" runat="server">
                        <tr>
                            <td>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdCostCenterDetail)" TabIndex="32">
                                </asp:LinkButton>
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblFixedColumnText" Text="Selected Cost Center: " runat="server" Font-Bold="true"
                                SkinID="NoSkin"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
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
                    <telerik:GridNumericColumn DataField="CostCenterDetailID" UniqueName="CostCenterDetailID"
                        HeaderText="CostCenterDetailID" DataType="System.Int32" HeaderStyle-Width="150px"
                        NumericType="Number" Visible="false" ReadOnly="false" />
                    <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                        HeaderText="ReferenceID" DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number"
                        Visible="false" ReadOnly="false" />
                    <telerik:GridNumericColumn DataField="RefDocSoftwareSubComponentID" UniqueName="RefDocSoftwareSubComponentID"
                        HeaderText="RefDocSoftwareSubComponentID" DataType="System.Int16" HeaderStyle-Width="150px"
                        NumericType="Number" Visible="false" ReadOnly="false" />
                    <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" HeaderText="RefDocID"
                        DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                        ReadOnly="false" />
                    <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                        HeaderText="RefDocDetailID" DataType="System.Int32" HeaderStyle-Width="150px"
                        NumericType="Number" Visible="false" ReadOnly="false" />
                    <telerik:GridNumericColumn DataField="CostCenterID" UniqueName="CostCenterID#" HeaderText="CostCenterID"
                        DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                        ReadOnly="false" />
                    <telerik:GridBoundColumn DataField="CostCenterCode" UniqueName="CostCenterCode@"
                        HeaderStyle-Font-Bold="true" DataType="System.String" HeaderText="Cost Center Code"
                        HeaderStyle-Width="150px" />
                    <telerik:GridBoundColumn DataField="CostCenter" UniqueName="CostCenter$" DataType="System.String"
                        HeaderText="Cost Center" HeaderStyle-Width="150px" />
                    <telerik:GridDropDownColumn DataField="CreditDebitID" UniqueName="CreditDebitID"
                        HeaderText="Dr. / Cr." HeaderStyle-Width="75px" DataType="System.String" ListTextField="Description"
                        ListValueField="CreditDebitID" DataSourceID="dsCreditDebitID" HeaderStyle-Font-Bold="true"
                        Visible="false">
                    </telerik:GridDropDownColumn>
                    <telerik:GridBoundColumn DataField="CreditDebit" UniqueName="CreditDebit" DataType="System.String"
                        HeaderText="CreditDebit" HeaderStyle-Width="50px" Visible="false" />
                    <telerik:GridNumericColumn DataField="EmployeeID" Visible="false" DataType="System.Int32"
                        UniqueName="EmployeeID">
                    </telerik:GridNumericColumn>
                    <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode" HeaderText="Code"
                        HeaderStyle-Width="60px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                    <telerik:GridBoundColumn DataField="Employee" HeaderText="Employee" HeaderStyle-Width="100px"
                        DataType="System.String" UniqueName="Employee" />
                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount#" HeaderText="Amount"
                        ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal"
                        HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" FooterText=" " Aggregate="Custom"
                        FooterStyle-Width="200px" FooterStyle-HorizontalAlign="Right">
                    </telerik:GridBoundColumn>
                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                        HeaderStyle-Width="315px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                        DataType="System.String" />
                    <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org.Lang.)"
                        HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                        DataType="System.String" />
                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                         ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                         ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                        HeaderStyle-Font-Italic="true" />
                     <%-- <telerik:GridNumericColumn DataField="AccrualID" UniqueName="AccrualID" HeaderText="AccrualID"
                        DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                        ReadOnly="false" />
                      <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID" HeaderText="GeneralLedgerAccountID"
                        DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                        ReadOnly="false" />--%>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>



        <telerik:RadToolTip ID="tltpImportErrorDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblHeader" runat="server" SkinID="lblMessage" Text="File upload error details"></asp:Label>
                        <asp:Label ID="lblCount" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdUploadErrorDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="25px">
                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="55px"
                            CommandName="Save_Granted" OnClick="btnSave_Click" TabIndex="2" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" Visible="false" CssClass="Operation_Button"
                            Width="55px" OnClick="btnCancel_Click" TabIndex="3" />
                        <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="Operation_Button"
                            Width="55px" OnClick="btnClose_Click" TabIndex="4" />
                        <asp:Button ID="btnEscape" runat="server" Text="Cancel" CssClass="Operation_Button"
                            Width="55px" OnClick="btnEscape_Click" TabIndex="3" Visible="false" />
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
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:SqlDataSource ID="dsCreditDebitID" runat="server" OnInit="dsCreditDebitID_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
    </form>
</body>
</html>
