<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_tm_ViewAttachments.aspx.cs"
    Inherits="DentaSoft.TicketManagement.pg_tm_ViewAttachments" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="ASPNetFlashVideo.NET3" Namespace="ASPNetFlashVideo" TagPrefix="ASPNetFlashVideo" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="FlashUpload" Namespace="FlashUpload" TagPrefix="FlashUpload" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script type='text/javascript' src='https://cdn.firebase.com/js/client/1.0.15/firebase.js'></script>
    <script type='text/javascript' src="https://www.gstatic.com/firebasejs/3.5.2/firebase.js"></script>
    <script src="../Scripts/Firebase.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>


    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_AttachedFiles() {
                var oWnd = radopen("../TicketManagement/pg_tm_viewImage.aspx", "RadWindow1");
                oWnd.Center();
            }

            function OnClientLoad(editor, args) {
                var style = editor.get_contentArea().style;
                style.fontFamily = 'Tahoma';
                style.fontSize = 13 + 'px';
                style.forColor = 'Red';
            }

            //            function gridRequestStart(grid, eventArgs) {
            //                if ((eventArgs.EventTarget.indexOf("lnkbtnview") != -1)) {
            //                    eventArgs.EnableAjax = false;
            //                }
            //                eventArgs.EnableAjax = false;
            //                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            //            }


            var varSet = false;
            var varIndex = -1;
            function RowClick(sender, eventArgs) {
                var grid = $find("<%= grdAttemptInfo.ClientID %>");

                if (grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[4].innerText != "") {
                    if (varSet == true && varIndex == eventArgs.get_itemIndexHierarchical()) {
                        grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[3].innerText = grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[4].innerText.replace(/(\r\n|\n|\r)/gm, "");
                        varSet = false;
                    }
                    else {
                        grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[3].innerText = grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[5].innerText.replace(/(\r\n|\n|\r)/gm, "");
                        varSet = true;
                    }

                    varIndex = eventArgs.get_itemIndexHierarchical();
                }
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
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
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
                <telerik:AjaxSetting AjaxControlID="btnSaveAttempt">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAttemptInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAttemptInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlChecklist" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAttempt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
               
                <telerik:AjaxSetting AjaxControlID="lnkbtnview">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rbiFileContent" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="VIEW QUERY ATTACHMENTS"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlAttachement" runat="server" Visible="false">
            <div class="Control_Holder">
                <telerik:RadGrid ID="grdAttachments" runat="server" TabIndex="9" SkinID="Pages_Grid_Without_Height"
                    EnableViewState="true" Height="500px" AllowMultiRowEdit="true" OnNeedDataSource="grdAttachments_NeedDataSource"
                    OnItemCommand="grdAttachments_ItemCommand" OnPreRender="grdAttachments_PreRender">
                    <MasterTableView TableLayout="Auto" EditMode="InPlace" Width="100%" CommandItemDisplay="None">
                        <Columns>
                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                Visible="false" ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                            </telerik:GridEditCommandColumn>
                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle">
                            </telerik:GridButtonColumn>

                            <telerik:GridTemplateColumn HeaderStyle-Width="170px" HeaderText="Play" DataField="Play"
                                UniqueName="Play" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <audio controls="controls" id="auPlayer" runat="server" style="width: 165px;" visible='<%# Eval("FileType").ToString().ToUpper() =="MP3" || Eval("FileType").ToString().ToUpper() =="WAV" || Eval("FileType").ToString().ToUpper() =="OGG" ||Eval("FileType").ToString().ToUpper() =="3GPP" || Eval("FileType").ToString().ToUpper() =="3GP" ?true:false %>'>
                                        <source src=<%# Eval("VirtualFilePath") %>  type="audio/mpeg" visible =<%# Eval("FileType").ToString().ToUpper() =="MP3" ?true:false %>>
                                        <source src=<%# Eval("VirtualFilePath") %>  type="audio/wav" visible =<%# Eval("FileType").ToString().ToUpper() =="WAV" ?true:false %>>
                                        <source src=<%# Eval("VirtualFilePath") %>  type="audio/ogg" visible =<%# Eval("FileType").ToString().ToUpper() =="OGG" ?true:false %>>
                                        <source src=<%# Eval("VirtualFilePath") %>  type="audio/3gp" visible =<%# Eval("FileType").ToString().ToUpper() =="3GP" ?true:false %>>
                                        <source src=<%# Eval("VirtualFilePath") %>  type="audio/3gpp" visible =<%# Eval("FileType").ToString().ToUpper() =="3GPP" ?true:false %>>                                   
                                   </audio>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn UniqueName="FileContent" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center"
                                HeaderText="Content" ItemStyle-VerticalAlign="Middle" Visible="true">
                                <ItemTemplate>
                                    <telerik:RadBinaryImage ID="rbiFileContent" runat="server" AutoAdjustImageControlSize="false" 
                                        ImageAlign="AbsMiddle"  Visible="true" DataValue='<%# Eval("FileContent") is DBNull ? null : Eval("FileContent")%>' ResizeMode ="None"
                                        Width="100%" EnableViewState="true" />
                                    <asp:LinkButton ID="lnkbtnview" runat="server" visible="true"  Text="View" OnClick="lnkbtnview_Click"></asp:LinkButton>
                                     <a id="aRx"  runat="server"  href='<%# Eval("ImageFile")%>' >Download</a>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn DataField="FileName" UniqueName="FileName" HeaderText="File Name"
                                DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="FileType" ReadOnly="true" UniqueName="FileType"
                                HeaderText="File Type" DataType="System.String" HeaderStyle-Width="100px" />
                            <telerik:GridBoundColumn DataField="FileSize" ReadOnly="true" UniqueName="FileSize"
                                HeaderText="File Size" DataType="System.String" HeaderStyle-Width="100px" Visible="false" />
                            <telerik:GridNumericColumn DataField="TicketFileID" UniqueName="TicketFileID" HeaderText="TicketFileID"
                                DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="PhysicalFilePath" Visible="false" UniqueName="PhysicalFilePath"
                                ReadOnly="true" HeaderText="PhysicalFilePath" DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="true" />
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>

            </div>
        </asp:Panel>
      <%--  <asp:Button ID="btnAdd" runat="server" Text="Add Attachements" CssClass="btn_TurGreen"
            OnClick="btnAdd_Click" />--%>
        <asp:Panel ID="pnlAddAttachement" runat="server" >
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label2" runat="server" Text="Add More Attachements" SkinID="SectionHeaderLabel"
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
                        <tr>
                            <td>
                              <%--  <FlashUpload:FlashUpload ID="FlashUpload1" runat="server" UploadPage="Upload2.axd"
                                    OnUploadComplete="UploadComplete()" Visible="true" FileTypeDescription="All Files"
                                    FileTypes="*.gif; *.png; *.jpg; *.jpeg,*.pdf,*.mp3,*.avi,*.3gp,*.mp4,*.zip,*.rar"
                                    UploadFileSizeLimit="9999999999" TotalUploadSizeLimit="999999999" />
                                <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click"></asp:LinkButton>--%>

                                 <asp:FileUpload ID="fluploadRx" Multiple="Multiple" runat="server"   />                               

                            </td>

                               <td valign="top">
                                <asp:Button ID="btnUploadFiles" CssClass="btn_LightBlue" Text="Upload Files" runat="server" OnClick="btnUploadFiles_Click" ValidationGroup="kk" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlChecklist" runat="server" Visible="false">
            <div class="Control_Holder_Head">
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
                            <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="145px" ID="txtImpressionNo"
                                runat="server" AutoCompleteType="Disabled" TabIndex="8">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblOffice" runat="server" Text="Office"></asp:Label>
                        </td>
                        <td valign="top">
                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="145px" ID="txtOffice"
                                runat="server" AutoCompleteType="Disabled" TabIndex="8">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <img alt="" src="~/Image/Contact.jpg" id="img1" runat="server" width="20" height="20"
                                style="text-align: b; overflow: auto; vertical-align: middle; cursor: pointer;" />
                        </td>
                        <td>
                            <asp:Label ID="lblTicketNo" runat="server" Text="Query No."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="145px" ID="txtTicketNo"
                                runat="server" AutoCompleteType="Disabled" TabIndex="8">
                            </telerik:RadTextBox>
                            <telerik:RadComboBox Width="145px" ID="ddlTicketNos" runat="server" TabIndex="8" SkinID="Pages_Combo_WithoutWidth"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlTicketNos_SelectedIndexChanged"
                                Visible="false">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="lblCommentsDetail" runat="server" Text="Technician Checklist and Query"
                            SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a>
                </h3>
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1"></td>
                        <td class="TD1_2"></td>
                        <td class="TD1_3"></td>
                        <td class="TD1_4"></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Panel ID="pnlDetails" runat="server" Visible="true">
                                <table border="1" style="border-color: Blue;">
                                    <tr>
                                        <td valign="top">
                                            <table border="0">
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="Label4" runat="server" Text="Imp. not Clear" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkVoid" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label5" runat="server" Text="Void"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkRepeatImpression" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label6" runat="server" Text="Repeat Impression"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <i>
                                                            <asp:Label ID="Label7" runat="server" Text="Margin" SkinID="RequiredField"></asp:Label></i>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkMesial" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label8" runat="server" Text="Mesially"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkDistal" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label9" runat="server" Text="Distally"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkBuccal" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label10" runat="server" Text="Buccal"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkLingual" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label11" runat="server" Text="Lingual"></asp:Label>
                                                    </td>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:Label ID="lblSurfaceReduction" runat="server" Text="Surface Reduction" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chkLabial" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label36" runat="server" Text="Labial "></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="ChkLingual1" runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label37" runat="server" Text="Lingual "></asp:Label>
                                                        </td>
                                                    </tr>
                                                </tr>
                                            </table>
                                        </td>
                                        <td valign="top">
                                            <table border="0">
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="Label12" runat="server" Text="Occlusal Clearance" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkPrepAdjustment" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label13" runat="server" Text="Prep adj. with Reduction coping"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkAdjustOpposing" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label14" runat="server" Text="Adjust Opposing"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkMetalSpot" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label16" runat="server" Text="Metal Spot"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkMetalOcclusionOnly" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label17" runat="server" Text="Metal Occlusion only"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkFacing" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label18" runat="server" Text="Facing (Porcelain Buccal Only)"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="Label38" runat="server" Text="Preparation Round-off" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="ChkLineangles" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label39" runat="server" Text="Line angles"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="ChkAllwalls" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label40" runat="server" Text="All walls"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="Label45" runat="server" Text="Cavity Present" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="ChkBlockthecavity" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label46" runat="server" Text="Block the Cavity"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="ChkUseasretention" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label47" runat="server" Text="Use as Retention"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td valign="top">
                                            <table border="0">
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Label ID="Label23" runat="server" Text="Implant Parts Needed" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkAbutment" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label24" runat="server" Text="Abutment"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkAnalog" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label25" runat="server" Text="Analog"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkMetalTryIn" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label19" runat="server" Text="Metal Try In"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkReductionCoping" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label20" runat="server" Text="Reduction Coping"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkAdjPrepMarkRed" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label21" runat="server" Text="Adjust Prep. & Mark in Red"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkUcRepeatImpression" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label22" runat="server" Text="Repeat Imp."></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="ChkMesial1" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label42" runat="server" Text="Mesially"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="ChkDistal1" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label43" runat="server" Text="Distally"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="ChkReduceaspermarking" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label44" runat="server" Text="Reduce as Per Marking"></asp:Label>
                                                    </td>
                                                </tr>

                                            </table>
                                        </td>
                                        <td valign="top" style="width: 30%;">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkShade" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label26" runat="server" Text="Shade" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkStumpShade" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label27" runat="server" Text="Stump Shade" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkRedoReason" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label28" runat="server" Text="Redo Reason" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkPhotosRequired" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label29" runat="server" Text="Photos Required" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkConfirmPreperation" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label30" runat="server" Text="Confirm Prep." SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkConfirmBiteRegistration" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label31" runat="server" Text="Confirm Bite Reg." SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkBiteRegistrationNeeded" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label32" runat="server" Text="Bite Reg. Needed" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkNA" runat="server" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="Label3" runat="server" Text="NA" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                                <telerik:RadGrid ID="grdChecklist" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    Visible="false" OnPreRender="grdChecklist_PreRender" AllowMultiRowEdit="true"
                                    Height="150px" OnItemDataBound="grdChecklist_ItemDataBound" OnNeedDataSource="grdChecklist_NeedDataSource"
                                    AllowPaging="true" AllowCustomPaging="true" OnPageIndexChanged="grdChecklist_PageIndexChanged"
                                    PageSize="10" TabIndex="22">
                                    <MasterTableView EditMode="InPlace">
                                        <Columns>
                                            <telerik:GridTemplateColumn Visible="false" UniqueName="Select" HeaderStyle-Width="50px"
                                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdChecklist_ToggleRowSelection"
                                                        AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                                </ItemTemplate>
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdChecklist_ToggleSelectedState"
                                                        AutoPostBack="True" />
                                                </HeaderTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="Checklist" UniqueName="Checklist" HeaderText="Query"
                                                DataType="System.String" HeaderStyle-Width="200px" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Remarks" ReadOnly="true" UniqueName="Remarks"
                                                HeaderText="Remarks" DataType="System.String" HeaderStyle-Width="300px" />

                                            <telerik:GridBoundColumn DataField="ChecklistRemark1" UniqueName="ChecklistRemark1"
                                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="400px"
                                                HeaderStyle-Font-Bold="false" Visible="true" Display="false" />
                                            <telerik:GridBoundColumn DataField="ChecklistRemark2" UniqueName="ChecklistRemark2"
                                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="400px"
                                                HeaderStyle-Font-Bold="false" Visible="true" Display="false" />
                                            <telerik:GridNumericColumn DataField="ChecklistDetailID" UniqueName="ChecklistDetailID"
                                                Visible="false" NumericType="Number" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                                NumericType="Number" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="TicketRegisterID" UniqueName="TicketRegisterID"
                                                Visible="false" NumericType="Number" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="ChecklistID" UniqueName="ChecklistID" Visible="false"
                                                NumericType="Number" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="Modification Date"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" ReadOnly="true"
                                                HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </asp:Panel>
                        </td>
                        <td valign="top" colspan="2">
                            <telerik:RadEditor runat="server" BorderColor="Blue" SkinID="BasicSetOfTools" ID="txtChecklistRemarks"
                                Enabled="true" TabIndex="2" Width="570px" Height="290" BackColor="#dbeaf0" ForeColor="Red"
                                OnClientLoad="OnClientLoad" EditModes="Design">
                            </telerik:RadEditor>
                        </td>
                    </tr>
                </table>
            </div>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlAttempt" runat="server" Visible="false">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label1" runat="server" Text="Attempt Information" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a>
                </h3>
                <br />
                <br />
                <br />
                <telerik:RadGrid ID="grdAttemptInfo" runat="server" SkinID="Pages_Grid_Without_Height_OK"
                    OnNeedDataSource="grdAttemptInfo_NeedDataSource" OnPreRender="grdAttemptInfo_PreRender"
                    OnItemCommand="grdAttemptInfo_ItemCommand" OnItemDataBound="grdAttemptInfo_ItemDataBound"
                    OnItemCreated="grdAttemptInfo_ItemCreated" Height="250px">
                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                TabIndex="9">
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
                            <telerik:GridDateTimeColumn DataField="ResponseDate" UniqueName="ResponseDate#" HeaderText="Response Date"
                                DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                DataFormatString="{0:dd-MM-yyyy}">
                            </telerik:GridDateTimeColumn>

                            <telerik:GridBoundColumn DataField="ChecklistRemark" UniqueName="ChecklistRemark#"
                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="600px"
                                HeaderStyle-Font-Bold="true" Visible="true" ItemStyle-Wrap="true" />

                            <telerik:GridBoundColumn DataField="ChecklistRemark1" UniqueName="ChecklistRemark1"
                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="400px"
                                HeaderStyle-Font-Bold="false" Visible="true" Display="false" />
                            <telerik:GridBoundColumn DataField="ChecklistRemark2" UniqueName="ChecklistRemark2"
                                HeaderText="Query/Response" DataType="System.String" HeaderStyle-Width="400px"
                                HeaderStyle-Font-Bold="false" Visible="true" Display="false" />


                            <telerik:GridNumericColumn DataField="TicketRegisterID" UniqueName="TicketRegisterID"
                                Visible="false" ReadOnly="true" NumericType="Number" />
                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                NumericType="Number" />
                            <telerik:GridNumericColumn DataField="ResponseID" UniqueName="ResponseID" Visible="false"
                                NumericType="Number" />
                            <telerik:GridDropDownColumn DataField="ReasonID" UniqueName="ReasonID#" HeaderText="Reason"
                                HeaderStyle-Width="200px" DataType="System.Int32" DataSourceID="dsReason" ListTextField="Description"
                                ListValueField="UserDefineTypeID" SortExpression="dsReason">
                            </telerik:GridDropDownColumn>

                            <telerik:GridDropDownColumn DataField="AttemptID" UniqueName="AttemptID#" HeaderText="Communication Type"
                                DataType="System.Byte" HeaderStyle-Width="150px" DataSourceID="dsAttempt" ListTextField="Description"
                                ListValueField="AttemptID" SortExpression="dsAttempt">
                            </telerik:GridDropDownColumn>
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="true" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                Visible="false" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime"
                                HeaderStyle-Width="150px" />
                        </Columns>
                    </MasterTableView>
                    <ClientSettings>
                        <ClientEvents OnRowClick="RowClick" />
                    </ClientSettings>
                </telerik:RadGrid>
            </div>
        </asp:Panel>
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
                        <asp:Button ID="btnSaveAttempt" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSaveAttempt_Click"
                            TabIndex="21" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <telerik:RadComboBox ID="cmbContact" runat="server" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false"
            HighlightTemplatedItems="true" DropDownWidth="700px" TabIndex="12" Visible="false">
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
                            <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </telerik:RadComboBox>
        <telerik:RadToolTip ID="tltpDataHistory" Position="TopRight" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="300px" Height="130px"
            ShowEvent="OnClick" TargetControlID="img1" ContentScrolling="Auto">
            <telerik:RadGrid ID="grdContactInformation" runat="server" AutoGenerateColumns="false"
                TabIndex="-1" AllowMultiRowEdit="true">
                <MasterTableView ShowHeader="true">
                    <Columns>
                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Charvalue" UniqueName="Charvalue" HeaderText="Description"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>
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
        <asp:SqlDataSource ID="dsAttempt" runat="server" OnInit="dsAttempt_Init"></asp:SqlDataSource>
         <asp:SqlDataSource ID="dsReason" runat="server" OnInit="dsReason_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
