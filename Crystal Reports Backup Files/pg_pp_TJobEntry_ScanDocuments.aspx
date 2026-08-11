<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobEntry_ScanDocuments.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TJobEntry_ScanDocuments" Theme="DentaSoftSkin"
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

            function Open_AttachedFilesInBrowser() {
                var oWnd = GetRadWindow().get_windowManager().open("../TicketManagement/pg_tm_viewPage.aspx", "RadWindow123");
                oWnd.Center();
                ClientShow(oWnd);
            }

            //function Open_AttachedFilesInBrowser() {
            //    myWindow = radopen("../TicketManagement/pg_tm_viewPage.aspx", "RadWindow");
            //    myWindow.Center();
            //  //  setInterval(function () { closeWin() }, 5000);
            //}
            function closeWin() {
                myWindow.Close();
            }

            //function Open_AttachedFilesInBrowser() {
            //    myWindow = radopen("../TicketManagement/pg_tm_viewPage.aspx", "RadWindow1");
            //    myWindow.Center();
            //    //window.open("../TicketManagement/pg_tm_viewPage.aspx", "Portal", "height = 10px,Width = 10px");
            //    // myWindow = window.open("../TicketManagement/pg_tm_viewPage.aspx", "myWindow", "width=200, height=100");
            //    setInterval(function () { closeWin() }, 5000);
            //}


            function Open_AttachedFiles() {
                var oWnd = radopen("../TicketManagement/pg_tm_viewImage.aspx", "RadWindow1");
                oWnd.Center();
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("lnkbtnview1") != -1)
                ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>
        <style type="text/css">
            .tooltip {
                position: relative;
                display: inline-block;
                border-bottom: 1px dotted black;
                /* If you want dots under the hoverable text */
            }
        </style>
    </telerik:RadScriptBlock>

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

    </script>

</head>
<body>
    <form id="frm_CustomerDocuments" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <%-----------------------ajax starts here--------------------------%>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdAttachments" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlHeader" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="grdOrganizationMapping" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlRQFV" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="LinkButton">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="LinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="FlashUpload1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAttachments">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="LinkButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="FlashUpload1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <%----------------------------ajax ends here-----------------------------------%>
        <%---------------------------------page header-------------------------------%>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="IMPRESSION DOCUMENTS"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%------------------------------------------pnl header----------------------------------%>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlHeader" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD6"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:HiddenField ID="hdfSSCID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCode" runat="server" SkinID="RequiredAndUniqueField" Text="Impression No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCode" SkinID="Pages_Text_Mid" runat="server" TabIndex="1"
                                    AutoCompleteType="Disabled" OnTextChanged="txtCode_TextChanged" AutoPostBack="true">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSearchCode_Click" TabIndex="-1" Visible="false" />
                                <asp:HiddenField ID="hdfSupplierID" runat="server" />
                            </td>
                            <%--<td>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                        </td>--%>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDescription" SkinID="Pages_Text_ReadOnly" TabIndex="-1"
                                    AutoCompleteType="Disabled" runat="server" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <%--  <asp:Button ID="btnAdd" runat="server" Text="Add Attachements" CssClass="btn_TurGreen"
            Visible="false" OnClick="btnAdd_Click" />--%>
        <asp:Panel ID="pnlAddAttachement" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <h3 class="trigger">
                    <a>
                        <asp:Label ID="Label3" runat="server" Text="Attachements" SkinID="SectionHeaderLabel"
                            CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                <div class="Control_Holder">
                    <table class="PanelTable" border="0" style="table-layout: fixed; height: 100px;">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                        </tr>
                        <tr>
                            <%--<td colspan="2" valign="top" align="center" style="border: 1px solid blue;">
                                <FlashUpload:FlashUpload ID="FlashUpload1" runat="server" UploadPage="Upload2.axd"
                                    OnUploadComplete="UploadComplete()" Visible="true" FileTypeDescription="All Files"
                                    FileTypes="*.gif; *.png; *.jpg; *.jpeg,*.pdf,*.mp3,*.avi,*.3gp,*.mp4,*.zip,*.rar,*.pdf"
                                    UploadFileSizeLimit="9999999999" TotalUploadSizeLimit="999999999">
                                </FlashUpload:FlashUpload>
                                <asp:LinkButton ID="LinkButton" runat="server" OnClick="LinkButton_Click"></asp:LinkButton>
                            </td>--%>
                            <td valign="top" colspan="4">
                                <telerik:RadGrid ID="grdAttachments" runat="server" TabIndex="9" SkinID="Pages_Grid_Without_Height"
                                    Height="400px" AllowMultiRowEdit="true" OnNeedDataSource="grdAttachments_NeedDataSource"
                                    OnItemCommand="grdAttachments_ItemCommand" OnPreRender="grdAttachments_PreRender">
                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="None">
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
                                            <telerik:GridTemplateColumn UniqueName="FileContent" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center"
                                                HeaderText="Content" ItemStyle-VerticalAlign="Middle" Visible="true">
                                                <ItemTemplate>
                                                    <telerik:RadBinaryImage ID="rbiFileContent" runat="server" AutoAdjustImageControlSize="false"
                                                        ImageAlign="AbsMiddle" DataValue='<%# Eval("FileContent")%>' ResizeMode="None"
                                                        Width="100%" EnableViewState="true" />
                                                    <telerik:RadBinaryImage ID="RadBinaryImage1" runat="server" AutoAdjustImageControlSize="false"
                                                        ImageAlign="AbsMiddle" ResizeMode="None"
                                                        Width="80%" EnableViewState="true" />
                                                    <asp:LinkButton ID="lnkbtnview" runat="server" Text="View" OnClick="lnkbtnview_Click" Visible="false"></asp:LinkButton>
                                                    <asp:LinkButton ID="lnkbtnview1" runat="server" Text="View" OnClick="lnkbtnview_Click" Visible="false"></asp:LinkButton>
                                                    <%--<asp:HyperLink ID="HPview" runat="server" NavigateUrl='<%# Eval("CompleteFilePath")%>' Text="Image" >inage</asp:HyperLink>--%>

                                                    <asp:HyperLink ID="HPview" runat="server" Text="Image" NavigateUrl='<%# Eval("CompleteFilePath") %>'
                                                        ForeColor="Blue" SkinID="none" Target="_blank">
                                                        <img alt="" src="../Image/download-icon.jpg" vspace="-20px"  class="tooltip" title="Click to Download File..."/>
                                                    </asp:HyperLink>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Type"
                                                DataType="System.String" HeaderStyle-Width="110px" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="FileName" UniqueName="FileName" HeaderText="File Name"
                                                DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="FileType" ReadOnly="true" UniqueName="FileType"
                                                HeaderText="File Type" DataType="System.String" HeaderStyle-Width="100px" />
                                            <telerik:GridBoundColumn DataField="FileSize" ReadOnly="true" UniqueName="FileSize"
                                                HeaderText="File Size" DataType="System.String" HeaderStyle-Width="100px" Visible="false" />

                                            <telerik:GridBoundColumn DataField="DocumentID" UniqueName="DocumentID" HeaderText="DocumentID"
                                                DataType="System.String" HeaderStyle-Width="150px" Visible="false" />

                                            <telerik:GridBoundColumn DataField="FolderID" UniqueName="FolderID"
                                                DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="Panel1" runat="server">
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

                        <tr>
                            <td valign="top" align="center" style="border: 1px solid blue;">

                                <asp:FileUpload ID="fluploadRx" Multiple="Multiple" runat="server" />

                            </td>
                            <td valign="top">
                                <asp:Button ID="btnUploadFiles" CssClass="btn_LightBlue" Text="Upload Files" runat="server" OnClick="btnUploadFiles_Click" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>

        <table class="OperationButton_Table" border="0">
            <tr>
                <%-- <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                            CommandName="Previous" OnClick="lnkbtnPrevious_Click" TabIndex="-1"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32" TabIndex="18">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                            CommandName="Next" OnClick="lnkbtnNext_Click" TabIndex="19"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" OnClick="lnkbtnGo_Click" TabIndex="20"></asp:LinkButton>
                    </asp:Panel>
                </td>--%>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="21" />
                        <%--                        <asp:Button ID="btnSaveandMail" runat="server" Text="Save with Email" CssClass="Operation_Button"
                            Width="100px" ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSaveandMail_Click"
                            TabIndex="21" Visible="true" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="22" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="23" />--%>
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button" Visible="false"
                            Width="45px" CommandName="Delete" OnClick="btnDelete_Click" TabIndex="24" />
                        <%--     <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="25" />
                        <asp:LinkButton ID="lnkbtnAttachments" runat="server" Text="View Attachments" CssClass="Operation_Button"
                            TabIndex="32" Visible="false" />--%>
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
        <telerik:RadToolTip ID="tltpPageLoadMessage" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
           
            <table>
                <tr>
                    <td></td>
                    <td></td>
                </tr>

            </table>
            <table class="PanelTable" border="0">
               

             
                 <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="1">
                            <tr>
                                <td align="center"><span class="blinking" style="color:red; font-weight: bold; font-size: 20px">&#9888; Warning!!! &#9888;</span></td>
                            </tr>

                           <%--  <tr style="color:red; font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <span>
                                        <label  id="PageLoadMsg" runat="server"></label>
                                     </span>

                                </td>
                            </tr>--%>

                            <tr style="color:blue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;background-color: gold;">
                                <td>

                                    <h4><span><span>Dear Labguru Users,</span></span></h4>
                                    <h4><span> 
                                        
                                     This page will not be available from 1st Jan. 2022 please login into new labguru updated version on below URL :
                                        <br />
                                       
                                        <asp:HyperLink id="HyperLiveUrl" 
                                             
                                              Target="_new"
                                              runat="server"
                                            style="color: blue;
                                                font-family: 'Arial, Helvetica, sans-serif';
                                                font-size: 20px;
                                                font-weight: bolder;"/>  

                                     </span></h4>
                                          <h4> <span>
                                       
                                           Your user credentials remain the same.<br />
                                              <br />
                                          If you have any question please contact Labguru Team - 9702844758  <h4><span><span>
                                          </span></span></h4>
                                </td>
                            </tr>
                            <tr style="color:deepskyblue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <h4><span> 
                                        Thanks for your kind support </span>
                                        <span> 
                                            <br />
                                            TEAM LABGURU.&nbsp;</span></h4>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                
                
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>

        <asp:Button runat="server" ID="Button1" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
