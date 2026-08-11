<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PP_MProduct_Digital_Model.aspx.cs"
    Inherits="DentaSoft.LinkForms.PP_MProduct_Digital_Model" Theme="DentaSoftSkin"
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
                         <telerik:AjaxUpdatedControl ControlID="grdMProduct_Digital_Model" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                      
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdMProduct_Digital_Model" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdMProduct_Digital_Model">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdMProduct_Digital_Model" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPortalInformation" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="grdMProduct_Digital_Model" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProductCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdMProduct_Digital_Model" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPortalInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="Label2" runat="server" Text="PRODUCT DIGITAL MODEL"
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
                         
                        
                        </tr>

                          <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblProduct" runat="server" Text="Product" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_Mid" ID="txtProductCode"
                                    runat="server" TabIndex="1"  AutoPostBack="true" OnTextChanged="txtProductCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnProductCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnProductCode_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfProductID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblProductName" runat="server" Text="Product. name" SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly" ID="txtProduct"
                                    runat="server" TabIndex="-1">
                                </telerik:RadTextBox>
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

        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlLinkButton" runat="server">
                    <table class="PanelTable" border="0">

                        <div class="Control_Holder_Head">
                            <div class="Control_Holder">
                                <table class="PanelTable">
                                    <tr>
                                        <td>
                                            <telerik:RadGrid ID="grdMProduct_Digital_Model" runat="server" SkinID="Pages_Grid_Without_Height"
                                                OnPreRender="grdMProduct_Digital_Model_PreRender" OnNeedDataSource="grdMProduct_Digital_Model_NeedDataSource"
                                                OnItemDataBound="grdMProduct_Digital_Model_ItemDataBound" OnItemCommand="grdMProduct_Digital_Model_ItemCommand"
                                                OnItemCreated="grdMProduct_Digital_Model_ItemCreated" Height="450px" AutoGenerateColumns="false"
                                                TabIndex="2">
                                                <MasterTableView CommandItemDisplay="Top">
                                                    <CommandItemTemplate>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdMProduct_Digital_Model)" TabIndex="2">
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
                                                        <telerik:GridNumericColumn DataField="ModelID" Visible="false" DataType="System.Int32"
                                                            UniqueName="ModelID">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridNumericColumn DataField="ProductID" Visible="false" DataType="System.Int32"
                                                            UniqueName="ProductID">
                                                        </telerik:GridNumericColumn>
                                                        <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode#" HeaderText="Code"
                                                            HeaderStyle-Width="80px" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                                        <telerik:GridBoundColumn DataField="Product" HeaderText="Product" HeaderStyle-Width="180px"
                                                            DataType="System.String" UniqueName="Product" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark" ItemStyle-Wrap="true"
                                                            HeaderStyle-Width="170px" ItemStyle-VerticalAlign="Middle" DataType="System.string" />
                                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />
                                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />

                                                    </Columns>
                                                </MasterTableView>
                                            </telerik:RadGrid>
                                        </td>
                                    </tr>
                                </table>
                             
                                <%----------------------------------operation button----------------------------------------%>
                                <table class="OperationButton_Table" border="0">
                                    <tr>
                                        <td align="left" style="width: 170px; table-layout: fixed" valign="middle"></td>
                                        <td align="right" valign="middle">
                                            <asp:Panel ID="pnlOperationButton" runat="server">
                                                <asp:Button ID="btnSave" runat="server" CommandName="Save" CssClass="Operation_Button"
                                                    TabIndex="2" OnClick="btnSave_Click" Text="Save" ValidationGroup="SavingValidation"
                                                    Width="45px" />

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


