<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_DM_MDocument_Upload.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_DM_MDocument_Upload" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="ASPNetFlashVideo.NET3" Namespace="ASPNetFlashVideo" TagPrefix="ASPNetFlashVideo" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="FlashUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/Firebase.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>


    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if (eventArgs.EventTarget.indexOf("lnkbtnview") != -1) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTViewAttachments" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlChecklist" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttempt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttachement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlChecklist" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttempt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="LinkButton1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="LinkButton1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="FlashUpload1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAttachments">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbReporttype" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                
                <telerik:AjaxSetting AjaxControlID="lnkbtnview">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rbiFileContent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnIsArchive">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReporttype">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnllabtechperformence" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DOCUMENT UPLOADED" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>

            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnllabtechperformence" runat="server">
                    <table class="PanelTable" border="0">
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
                                <asp:Label ID="lbl" runat="server" Text="Document Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbStatus" runat="server" TabIndex="1" Width="150px" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged">
                                </telerik:RadComboBox>
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlAttachement" runat="server">
            <div class="Control_Holder">
                <telerik:RadGrid ID="grdAttachments" runat="server" TabIndex="9" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                    EnableViewState="true" Height="250px" AllowMultiRowEdit="true" OnNeedDataSource="grdAttachments_NeedDataSource"
                      OnPreRender="grdAttachments_PreRender" OnItemDataBound="grdAttachments_ItemDataBound">
                    <MasterTableView TableLayout="Auto" EditMode="InPlace" Width="100%" CommandItemDisplay="None">
                        <Columns>
                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit" Visible="false"
                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                            </telerik:GridEditCommandColumn>
                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton" Visible="false"
                                HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle">
                            </telerik:GridButtonColumn>
                            <telerik:GridNumericColumn DataField="DocumentDetailID" UniqueName="DocumentDetailID"
                                DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                ReadOnly="true" />
                            <telerik:GridNumericColumn DataField="DocumentID" UniqueName="DocumentID"
                                DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                ReadOnly="true" />

                            <telerik:GridBoundColumn DataField="FileName" UniqueName="FileName" HeaderText="File Name"
                                DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="PhysicalFilePath" Visible="false" UniqueName="PhysicalFilePath"
                                ReadOnly="true" HeaderText="PhysicalFilePath" DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="false" />
                            <telerik:GridBoundColumn DataField="VirtualFilePath" Visible="false" UniqueName="VirtualFilePath"
                                ReadOnly="true" HeaderText="VirtualFilePath" DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="false" />
                            <telerik:GridTemplateColumn UniqueName="FileContent" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center"
                                HeaderText="Download" ItemStyle-VerticalAlign="Middle" Visible="true">
                                <ItemTemplate>                                    
                                    <asp:LinkButton ID="lnkbtnview" runat="server" Text="Download" OnClick="lnkbtnview_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn DataField="FileType" ReadOnly="true" UniqueName="FileType"
                                HeaderText="File Type" DataType="System.String" HeaderStyle-Width="100px" />
                            <telerik:GridBoundColumn DataField="FileSize" ReadOnly="true" UniqueName="FileSize"
                                HeaderText="File Size" DataType="System.String" HeaderStyle-Width="100px" Visible="false" />
                            <telerik:GridDropDownColumn DataField="StatusID" UniqueName="StatusID" HeaderText="Status "
                                DataType="System.Int16" HeaderStyle-Width="80px" DataSourceID="dsStatus" ListTextField="Status"
                                ListValueField="StatusID" HeaderStyle-Font-Bold="false" />
                            <telerik:GridTemplateColumn UniqueName="Status" HeaderStyle-Width="150px" HeaderText="Update Status"
                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle">
                                <EditItemTemplate>
                                    <asp:LinkButton ID="lnkbtnStatus" runat="server" OnClick="lnkbtnStatus_Click" Text="..." ToolTip="click to here update status">                                       
                                    </asp:LinkButton>
                                </EditItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="false" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="false" />
                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="false" />
                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="false" />                           
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>

            </div>
        </asp:Panel>
        <asp:Button ID="btnAdd" runat="server" Text="Add Attachements" CssClass="btn_TurGreen"
            OnClick="btnAdd_Click" Visible="false" />
        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn_TurGreen"
            OnClick="btnRefresh_Click" />
        <asp:Label ID="lblhh" runat="server" Text="If you feel any inconsistency while uploading document click refresh and try again"  style="color:red;font-weight:bold;"></asp:Label>
        <asp:Panel ID="pnlAddAttachement" runat="server"  >
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label2" runat="server" Text="Add Attachements" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a>
                </h3>
                <div class="Control_Holder">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                        </tr>
                       <%-- <tr>
                            <td>
                                <FlashUpload:FlashUpload ID="FlashUpload1" runat="server" UploadPage="Upload2.axd"
                                    OnUploadComplete="UploadComplete()" Visible="true" FileTypeDescription="All Files"
                                    FileTypes="*.gif; *.png; *.jpg; *.jpeg,*.pdf,*.mp3,*.avi,*.3gp,*.mp4,*.zip,*.rar"
                                    UploadFileSizeLimit="9999999999" TotalUploadSizeLimit="999999999" />
                                <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>
                            </td>
                        </tr>--%>

                         <tr>
                            <td valign="top" align="center" style="border: 1px solid blue;">


                                <asp:FileUpload ID="fluploadRx" Multiple="Multiple" runat="server"  /> 
                             


                            </td>
                            <td valign="top">
                                <asp:Button ID="btnUploadFiles" CssClass="btn_LightBlue" Text="Upload Files" runat="server" OnClick="btnUploadFiles_Click" ValidationGroup="kk" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>

        <br />

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed; display: none;" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="21" />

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
        <asp:SqlDataSource ID="dsStatus" runat="server" OnInit="dsStatus_Init"></asp:SqlDataSource>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
