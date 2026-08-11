<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_TGoodsReceipt_Inspection.aspx.cs" Inherits="DentaSoft.LinkForms.pg_mm_TGoodsReceipt_Inspection" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="FlashUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            <%--function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("lnkbtnView1") != -1) || (eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }--%>
            //if (e.href == "" || e.href == undefined || e.href == null) {
            function check_File(e) {
                if (e.attributes.href.value.toLowerCase().indexOf('blob.illusiondentallab.com') == -1) {                    
                    e.attributes.href.value = "#";
                    e.removeAttribute('target');
                    alert('Document not Uploaded');
                }
                //else {
                //    e.disabled = true;
                //}
            }
        
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTUpdatelotnumber" runat="server" defaultbutton="btnrdwinclose">
        <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
        </telerik:RadStyleSheetManager>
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
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                            LoadingPanelID="RadAjaxLoadingPanel1" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="LinkButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInspectionDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="LinkButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnUpdatelotNumberdetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCommentInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInspectionDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInspectionDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInspectionDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="LinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnView" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="LinkButton">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="LinkButton" UpdatePanelRenderMode="Inline" />  
                        <telerik:AjaxUpdatedControl ControlID="grdInspectionDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="FlashUpload1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls> 
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnView">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnView" UpdatePanelRenderMode="Inline" />  
                        <telerik:AjaxUpdatedControl ControlID="grdInspectionDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="FlashUpload1" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls> 
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnok">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtLotNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkSetLotNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInspectionDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlremark" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SPECIFIC REQUIREMENT" SkinID="ScreenInformation"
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
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdInspectionDetails" runat="server" AutoGenerateColumns="false"
                                TabIndex="-1" AllowMultiRowEdit="true" SkinID="Pages_Grid_Without_Height"
                                OnPreRender="grdInspectionDetails_PreRender" OnItemDataBound="grdInspectionDetails_ItemDataBound"
                                OnNeedDataSource="grdInspectionDetails_NeedDataSource" MasterTableView-NoMasterRecordsText="No data found"
                                OnRowDataBound ="" >
                                <ExportSettings>
                                    <Excel Format="Html" FileExtension=".xls" />
                                    <Pdf PageTitle="Report" Title="Report" />
                                </ExportSettings>
                                <MasterTableView ShowHeader="true" CommandItemDisplay="None" GroupsDefaultExpanded="false"
                                    GroupLoadMode="Client">
                                    <Columns>
                                        
                                        <telerik:GridNumericColumn DataType="System.Int32" DataField="GoodsReceiptInspectionID"
                                            UniqueName="GoodsReceiptInspectionID" Visible="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataType="System.Int32" DataField="InspectionID"
                                            UniqueName="InspectionID" Visible="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridBoundColumn DataField="MaterialProdchkPt" UniqueName="MaterialProdchkPt" HeaderText="Material / Product check point" HeaderStyle-Width="325px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridCheckBoxColumn UniqueName="YesNo" DataField="YesNo" HeaderText="Yes / No"
                                            HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.Boolean">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <%--<telerik:GridTemplateColumn HeaderStyle-Width="100px" HeaderText="File Download" DataField="CompleteFilePath"
                                        UniqueName="CompleteFilePath" DataType="System.string" ItemStyle-HorizontalAlign="Center" Visible="true">
                                        <<ItemTemplate>>
                                            <asp:LinkButton ID="lnkbtnView" runat="server" ForeColor="Blue" Text="..." OnClick="lnkbtnView_Click" ></asp:LinkButton>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>--%>
                                        <telerik:GridTemplateColumn UniqueName="CompleteFilePath" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center"
                                                HeaderText="File" ItemStyle-VerticalAlign="Middle" Visible="true">
                                            <%--<ItemTemplate>
                                                <asp:LinkButton ID="lnkbtnView" runat="server" ForeColor="Blue" Text="..." OnClick="lnkbtnView_Click" ></asp:LinkButton>
                                                 <asp:LinkButton ID="lnkbtnView1" runat="server" ForeColor="Blue" Text="..." OnClick="lnkbtnView_Click" ></asp:LinkButton>
                                                </ItemTemplate>--%>
                                            <ItemTemplate>
                                                   <%-- <telerik:RadBinaryImage ID="rbiFileContent" runat="server" AutoAdjustImageControlSize="false"
                                                        ImageAlign="AbsMiddle"                                                         
                                                        DataValue='<%#Eval("FileContent") is DBNull ? null : Eval("FileContent")%>'
                                                        ResizeMode="None"
                                                        Width="100%" EnableViewState="true" Visible="false" />
                                                    <telerik:RadBinaryImage ID="RadBinaryImage1" runat="server" AutoAdjustImageControlSize="false"
                                                        ImageAlign="AbsMiddle" ResizeMode="None"
                                                        Width="50%" EnableViewState="true" visible ="false"/>--%>                                                    
                                                <%--<asp:LinkButton ID="lnkbtnview" runat="server" ForeColor="Blue" Text="Download" PostBackUrl='<%#Eval("CompleteFilePath") is DBNull ? null : Eval("CompleteFilePath")%>' ></asp:LinkButton>--%>
                                                <%--<a href="https://blob.illusiondentallab.com/demo/AP/2022/April/18/RX_18042022042202.PDF" target="_blank" rel="noopener noreferrer">Link</a>--%>
                                                <a href= '<%#Eval("CompleteFilePath") is DBNull ? null : Eval("CompleteFilePath")%>' target="_blank" ForeColor="Blue" onclick="check_File(this)"  >Download</a>
                                             <%--   <a href= '<%#Eval("CompleteFilePath") is DBNull ? null : Eval("CompleteFilePath")%>' target="_blank" rel="noopener noreferrer">Download</a>--%>
                                                   <%-- <asp:LinkButton ID="lnkbtnview1" runat="server" Text="View" OnClick="lnkbtnview_Click"></asp:LinkButton>--%>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="140px" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="140px" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="140px" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="140px" />
                                       
                                       
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings AllowKeyboardNavigation="true">
                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                        UseStaticHeaders="true" />
                                    <KeyboardNavigationSettings FocusKey="G" />
                                </ClientSettings>
                                <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <br />
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlremark" runat="server">
                    <table class="PanelTable_1" border="0">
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
                            <td>
                                <asp:Label ID="lblRemark" runat="server" Text="Comments"></asp:Label>
                            </td>
                            <td colspan="7">
                                <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Pages_Text_Remark_WithoutWidth"
                                    AutoCompleteType="Disabled" TabIndex="26" Width="820px">
                                </telerik:RadTextBox>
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
                        <asp:Button ID="btnUpdatelotNumberdetail" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnUpdatelotNumberdetail_Click"
                            TabIndex="2" />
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
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
        </asp:Panel>
    </form>
</body>
</html>

