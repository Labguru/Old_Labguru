<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="DentaSoft.WebForm2"
    Theme="DentaSoftSkin" StylesheetTheme="DentaSoftSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .tooltip {
            position: relative;
            display: inline-block;
            border-bottom: 1px dotted black;
        }

            .tooltip .tooltiptext {
                visibility: hidden;
                width: 1000px;
                background-color: white;
                color: darkred;
                text-align: left;
                border-radius: 6px;
                padding: 5px 0;
                /* Position the tooltip */
                position: absolute;
                z-index: 1;
                top: -5px;
                left: 105%;
            }

            .tooltip:hover .tooltiptext {
                visibility: visible;
            }

        .blinking {
            animation: blinkingText 1.5s infinite;
        }

        @keyframes blinkingText {
            0% {
                color: gray;
            }

            49% {
                color: gray;
            }

            60% {
                color: transparent;
            }

            99% {
                color: transparent;
            }

            100% {
                color: gray;
            }
        }
    </style>

    <script src="Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script type="text/javascript">
        function ClearHistoryAndRedirectToLogin() {
            var backlen = history.length;
            history.go(-backlen);
            window.top.location.replace('Index.aspx');
        }
    </script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function OnClientLoad(editor, args) {
                var style = editor.get_contentArea().style;
                style.fontFamily = 'Times New Roman';
                style.fontSize = 20 + 'px';
                style.forColor = 'Blue';
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body bgcolor="#ffffff">
    <form id="form1" runat="server">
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
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCollectNewJob" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnDispatchJobForProcessing" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnJobEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnJobProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnJobDelivery" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnJobInquiry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOUPerformanceAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnSalesAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnMonthlySalesAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnLabTechnician" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerInquiry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkJobInquiry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnFeedbback" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkFeedback" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnDownload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkDownload" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnQuality" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkQuality" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkCustomerStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnRedoJobs" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkRedoJobs" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkChangePassword" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnChangePassword" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <asp:Panel ID="pnlFormShortcuts" runat="server">
            <table style="table-layout: fixed; width: 100%;" border="0">
                <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="0">
                            <tr>
                                <td valign="top" align="center" colspan="2">
                                    <asp:ImageButton ID="imgbtnCustomer" runat="server" Height="55px" ImageUrl="~/Image/customer.bmp"
                                        Width="55px" OnClick="btnCustomer_Click" ToolTip="Customer" BorderStyle="Solid"
                                        BorderWidth="1px" />
                                   
                                <asp:ImageButton ID="imgbtnCollectNewJob" runat="server" Height="55px" Width="55px"
                                    OnClick="btnCollectNewJob_Click" ToolTip="Collect New Job" ImageUrl="~/Image/Collect New Job.png"
                                    BorderStyle="Solid" BorderWidth="1px" />
                                    <asp:ImageButton ID="imgbtnDispatchJobForProcessing" runat="server" Height="55px"
                                        ImageUrl="~/Image/dispatch_Job For Processing.png" Width="55px" OnClick="btnDispatchJobForProcessing_Click"
                                        ToolTip="Dispatch Job For Processing" BorderStyle="Solid" BorderWidth="1px" />
                                   
                                <asp:ImageButton ID="imgbtnJobEntry" runat="server" Height="55px" ImageUrl="~/Image/Job Entry.PNG"
                                    Width="55px" OnClick="btnJobEntry_Click" Visible="false" ToolTip="Job Entry" BorderStyle="Solid"
                                    BorderWidth="1px" />
                                    <asp:ImageButton ID="imgbtnJobProcess" runat="server" Height="55px" Width="55px"
                                        OnClick="btnJobProcess_Click" ToolTip="Job Process" ImageUrl="~/Image/Job Process.png"
                                        BorderStyle="Solid" BorderWidth="1px" />
                                  
                                <asp:ImageButton ID="imgbtnJobDelivery" runat="server" Height="55px" ImageUrl="~/Image/Job Delivery.png"
                                    Width="55px" OnClick="btnJobDelivery_Click" Visible="false" ToolTip="Job Delivery" BorderStyle="Solid"
                                    BorderWidth="1px" />
                                    <asp:ImageButton ID="imgbtnInvoice" runat="server" Height="55px" ImageUrl="~/Image/Invoice.png"
                                        Width="55px" OnClick="btnInvoice_Click" ToolTip="Invoice" BorderStyle="Solid"
                                        BorderWidth="1px" />
                                   
                                <asp:ImageButton ID="imgbtnJobInquiry" runat="server" Height="55px" ImageUrl="~/Image/Job Inquiry.png"
                                    Width="55px" OnClick="btnInquiry_Click" ToolTip="Job Inquiry" BorderStyle="Solid"
                                    BorderWidth="1px" />
                                  
                                <asp:ImageButton ID="imgbtnOUPerformanceAnalysis" runat="server" Height="55px" ImageUrl="~/Image/ORGANIZATION UNIT PERFORMANCE ANALYSIS.gif"
                                    Width="55px" OnClick="btnOUPerformanceAnalysis_Click" ToolTip="Organization Unit Performance Analysis"
                                    BorderStyle="Solid" BorderWidth="1px" />
                                    <asp:ImageButton ID="imgbtnSalesAnalysis" runat="server" Height="55px" ImageUrl="~/Image/Sales Analysis.png"
                                        Width="55px" OnClick="btnSalesAnalysis_Click" ToolTip="Sales Analysis" BorderWidth="1px" />
                                    <asp:ImageButton ID="imgbtnCustomerAnalysis" runat="server" Height="55px" ImageUrl="~/Image/Customer Analysis.png"
                                        Width="55px" OnClick="btnCustomerAnalysis_Click" ToolTip="Customer Analysis"
                                        BorderWidth="1px" />
                                    <asp:ImageButton ID="imgbtnMonthlySalesAnalysis" runat="server" Height="55px" ImageUrl="~/Image/Monthly sales Analysis.png"
                                        Width="55px" OnClick="btnMonthlySalesAnalysis_Click" ToolTip="Monthly Sales Analysis"
                                        BorderWidth="1px" />
                                    <asp:ImageButton ID="imgbtnLabTechnician" runat="server" Height="55px" Width="55px"
                                        OnClick="btnLabTechnician_Click" ImageUrl="~/Image/Lab_Tech_Performance.png"
                                        ToolTip="Lab Technician Performance" BorderWidth="1px" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 100%;" border="0">
                            <tr>
                                <%--<td style="width:10%">
                    </td>
                    <td style="width:10%">
                    </td>
                    <td style="width:15%">
                    </td>
                    <td style="width:10%">
                    </td>--%>
                                <td style="width: 30%"></td>
                                <td style="width: 10%"></td>
                                <td style="width: 5%"></td>
                                <td style="width: 15%"></td>
                            </tr>
                            <tr>
                                <td valign="top" align="right">
                                    <asp:ImageButton ID="imgbtnCustomerInquiry" runat="server" Height="55px" ImageUrl="~/Image/JobInquiry.jpg"
                                        OnClick="btnCustomerInquiry_Click" ToolTip="Case Search" BorderStyle="Solid"
                                        BorderWidth="1px" CssClass="ChangeStyle_Main" />
                                </td>
                                <td valign="middle" colspan="2">
                                    <asp:LinkButton ID="lnkJobInquiry" runat="server" Text="Case Search" CssClass="LinkEffect_A"
                                        OnClick="btnCustomerInquiry_Click"></asp:LinkButton>
                                </td>
                                <td valign="top" align="right">
                                    <asp:ImageButton ID="imgbtnCustomerInvoice" runat="server" Height="55px" ImageUrl="~/Image/CustomerRegister.jpg"
                                        CssClass="ChangeStyle_Main" OnClick="btnCustomerInvoice_Click" ToolTip="Customer Statement"
                                        BorderStyle="Solid" BorderWidth="1px" />
                                </td>
                                <td valign="middle" colspan="2">
                                    <asp:LinkButton ID="lnkInvoice" OnClick="btnCustomerInvoice_Click" runat="server"
                                        Text="Customer Statement" CssClass="LinkEffect_A"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" align="right">
                                    <asp:ImageButton ID="imgbtnQuality" runat="server" ImageUrl="~/Image/CC.jpg"
                                        OnClick="btnQuality_Click" ToolTip="Cases Communication" BorderStyle="Solid" BorderWidth="1px"
                                        CssClass="ChangeStyle_Main" />
                                </td>
                                <td valign="middle" colspan="2">
                                    <asp:LinkButton ID="lnkQuality" OnClick="btnQuality_Click" runat="server" Text="Cases Communication"
                                        CssClass="LinkEffect_A"></asp:LinkButton>
                                </td>
                                <td valign="top" align="right">
                                    <asp:ImageButton ID="imgbtnCustomerStatement" runat="server" Height="55px" ImageUrl="~/Image/CustomerStatement.jpg"
                                        CssClass="ChangeStyle_Main" OnClick="btnCustomerStatement_Click" ToolTip="Customer Financial Statement"
                                        BorderStyle="Solid" BorderWidth="1px" />
                                </td>
                                <td valign="middle" colspan="2">
                                    <asp:LinkButton ID="lnkCustomerStatement" OnClick="btnCustomerStatement_Click" runat="server"
                                        Text="Customer Financial Statement" CssClass="LinkEffect_A"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" align="right">
                                    <asp:ImageButton ID="imgbtnFeedbback" runat="server" Height="55px" ImageUrl="~/Image/CustomerFeedback.jpg"
                                        OnClick="btnFeedbback_Click" ToolTip="CJob Entry Register" BorderStyle="Solid" BorderWidth="1px"
                                        CssClass="ChangeStyle_Main" />
                                </td>
                                <td valign="middle" colspan="2">
                                    <%--<asp:LinkButton ID="lnkFeedback" OnClick="btnFeedbback_Click" runat="server" Text="Customer Request"
                                    CssClass="LinkEffect_A"></asp:LinkButton>--%>
                                    <asp:LinkButton ID="lnkFeedback" OnClick="btnFeedbback_Click" runat="server" Text="Job Entry Register"
                                        CssClass="LinkEffect_A"></asp:LinkButton>
                                </td>
                                <td valign="top" align="right">
                                    <asp:ImageButton ID="imgbtnRedoJobs" runat="server" Height="55px" ImageUrl="~/Image/RedoJob.png"
                                        CssClass="ChangeStyle_Main" OnClick="btnRedoJobs_Click" ToolTip="Redo Job Register"
                                        BorderStyle="Solid" BorderWidth="1px" />
                                </td>
                                <td valign="middle" colspan="2">
                                    <asp:LinkButton ID="lnkRedoJobs" OnClick="btnRedoJobs_Click" runat="server" Text="Redo Job Register"
                                        CssClass="LinkEffect_A"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                            </tr>
                            <tr>
                                <td valign="top" align="right">
                                    <asp:ImageButton ID="imgbtnDownload" runat="server" Height="55px" ImageUrl="~/Image/download.jpg"
                                        OnClick="btnDownload_Click" ToolTip="Download" BorderStyle="Solid" BorderWidth="1px"
                                        CssClass="ChangeStyle_Main" />
                                </td>
                                <td valign="middle" colspan="2">
                                    <asp:LinkButton ID="lnkDownload" OnClick="btnDownload_Click" runat="server" Text="Download"
                                        CssClass="LinkEffect_A"></asp:LinkButton>
                                </td>
                                <td valign="top" align="right">
                                    <asp:ImageButton ID="imgbtnChangePassword" runat="server" Height="50px" ImageUrl="~/Image/ChangePassword_New.gif"
                                        CssClass="ChangeStyle_Main" OnClick="Changepassword_Click" ToolTip="Change Password"
                                        BorderStyle="Solid" BorderWidth="1px" />
                                </td>
                                <td valign="middle" colspan="2">
                                    <asp:LinkButton ID="lnkChangePassword" OnClick="Changepassword_Click" runat="server"
                                        Text="Change Password" CssClass="LinkEffect_A"></asp:LinkButton>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" align="right">
                                    <asp:ImageButton ID="imgbtnPreferences" runat="server" Height="55px" ImageUrl="~/Image/preferences.png"
                                        OnClick="btnPreference_Click" ToolTip="Preference" BorderStyle="Solid" BorderWidth="1px"
                                        CssClass="ChangeStyle_Main" />
                                </td>
                                <td valign="middle" colspan="2">
                                    <asp:LinkButton ID="lnkPreference" OnClick="btnPreference_Click" runat="server" Text="Preference"
                                        CssClass="LinkEffect_A"></asp:LinkButton>
                                </td>
                                <td valign="top" align="right">&nbsp;
                                </td>
                                <td valign="middle" colspan="2">&nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr style="display:none;">
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="1">
                            <tr>
                                <td align="center"><span class="blinking" style="color: gray; font-weight: bold; font-size: 20px">&#8595; IMPORTANT MESSAGE RELATED TO YEAR END &#8595;</span></td>
                            </tr>

                             <tr style="color:red; font-weight:bolder; font-size:20px;">
                                <td align="center"><span >HI ALL , LABGURU WILL NOT BE AVAILABLE FROM 10:00 PM IST TO 08 AM IST DAILLY</span></td>
                            </tr>

                            <tr style="color:red;font-family: 'Brush Script MT';font-weight:bolder; font-size:20px;">
                                <td>

                                    <h4><span><span>Dear Labguru Users,</span></span></h4>
                                    <h4><span> 
                                        
                                       This is to inform you all that we have finished yet another Financial Year In Labguru. 
Please note for now onward you have to Select New Financial Year "Financial Year 2020-21" for any current year entry.
 </span></h4>
                                    <h4> <span>
                                       
                               For back year entry or any transaction search, you have to login in Last Financial Year that is " Financial Year 2019-2020      <h4><span><span>
                                        
                                        </span></span></h4>
                                </td>
                            </tr>
                            <tr style="color:deepskyblue;font-family: 'Brush Script MT';font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <h4><span> 
                                        Thank you, </span>
                                        <span> 
                                            <br />
                                            TEAM LABGURU.&nbsp;</span></h4>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>


                <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="0">
                            <tr>
                                <td colspan="2" align="center" style="background-image: url('Image/Startup.JPG'); background-position: bottom; background-repeat: no-repeat; width: 100%; height: 250px;">&nbsp;
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <telerik:RadToolTip ID="tltpUpdates" Position="BottomCenter" Animation="Resize" runat="server"
            Width="450px" Height="250px" ManualClose="true" ShowEvent="FromCode" ContentScrolling="None">
            <table>
                <tr>
                    <td align="left">
                        <asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" ToolTip="Alert will be shown until user click on OK" />
                    </td>
                </tr>
            </table>
            <table border="0">
                <tr>

                    <td align="left">
                        <telerik:RadEditor runat="server" SkinID="BasicSetOfTools" ID="lblReleaseDetail"
                            BorderColor="Blue" Width="603px" Height="250" BackColor="#dbeaf0" Enabled="false"
                            OnClientLoad="OnClientLoad" ForeColor="Blue" EditModes="Preview">
                        </telerik:RadEditor>
                    </td>
                </tr>
            </table>

        </telerik:RadToolTip>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <%--<telerik:RadWindowManager ID="rdwinOpen" runat="server" InitialBehaviors="Maximize"
        DestroyOnClose="true" Behaviors="None" VisibleTitlebar="false" OnClientClose="Close_Search_Component_Window"
        Modal="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager> Test--%>
    </form>
</body>
</html>
