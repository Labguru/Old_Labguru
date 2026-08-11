<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobProcessNew2.aspx.cs"
    Inherits="DentaSoft.pg_pp_TJobProcessNew2" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns='http://www.w3.org/1999/xhtml'>
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <style type="text/css">
        .off {
            background: #ccc;
            cursor: pointer;
            border-top: solid 2px #eaeaea;
            border-left: solid 2px #eaeaea;
            border-bottom: solid 2px #777;
            border-right: solid 2px #777;
            padding: 5px 5px;
        }

        .on {
            background: #bbb;
            border-top: solid 2px #777;
            border-left: solid 2px #777;
            border-bottom: solid 2px #eaeaea;
            border-right: solid 2px #eaeaea;
            cursor: pointer;
        }

        .button-Confirm {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: 12px;
        }
    </style>
    <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmProcess" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain2" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="rbimgEmployeePhoto" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="dvImpressionInfo" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAuthEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlConfirmEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain2" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="rbimgEmployeePhoto" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="dvImpressionInfo" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlAuthEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlConfirmEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmpCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmpCode" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="HiddenField1" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="txtEmp" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="rbimgEmployeePhoto" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="dvImpressionInfo" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlAuthEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlConfirmEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtConfirmEmpCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtConfirmEmpCode" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="txtConfirmEmp" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdfConfirmEmployeeID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain2" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="rbimgEmployeePhoto" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="dvImpressionInfo" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlAuthEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlConfirmEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdfOUID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="grdJobProcessInformation" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="grdSkipped" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="lblThird" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="dvProductInfo" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain2" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlAuthEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlConfirmEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdnAuthEmployeeID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="txtAuthEmployeeCode" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdfLastEmployeeID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAuthEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlAuthEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlConfirmEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdnAuthEmployeeID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="txtAuthEmployeeCode" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdfLastEmployeeID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="txtAuthEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdJobProcessInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobProcessInformation" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnProcessCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProcessCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProcessCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeIN">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeIN" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeIN" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>

                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="JOB PROCESS"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <telerik:RadAjaxLoadingPanel ID="LoadingPanel1" runat="server">
        </telerik:RadAjaxLoadingPanel>
        <table class="PanelTable" border="0">
            <tr>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td>
                    <asp:Panel ID="pnlMain" runat="server">

                        <table class="PanelTable" border="0">
                            <tr>
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Employee IN:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                        <%--</td>
                    <td>--%>
                                    <telerik:RadTextBox ID="txtEmployeeIN" runat="server" AutoCompleteType="None" Style="color: Black; font-family: Times New Roman;" BackColor="Bisque"
                                        AutoPostBack="true" OnTextChanged="txtEmployeeIN_TextChanged" TabIndex="1" Width="200px">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfEmployeeIN" runat="server" />
                                    <br />
                                    <br />
                                    <%--</td>
                    <td>--%>
                                    <asp:Label ID="lblDept" runat="server" Text="Department:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <%--</td>
                    <td>--%>
                                    <telerik:RadTextBox ID="txtDepartmentCode" runat="server" AutoCompleteType="Disabled" Style="color: Black; font-family: Times New Roman;" BackColor="Bisque"
                                        AutoPostBack="true" OnTextChanged="txtDepartmentCode_TextChanged" TabIndex="2" Width="200px">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnDepartmentCode_Click" TabIndex="-1" />
                                    <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                                    <%--</td>
                    <td>--%>
                                    <br />
                                    <br />
                                    <asp:Label ID="lblProcess" runat="server" Text="Process:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <%--</td>
                    <td>--%>
                                    <telerik:RadTextBox ID="txtProcessCode" runat="server" AutoCompleteType="Disabled" Style="color: Black; font-family: Times New Roman;" BackColor="Bisque"
                                        AutoPostBack="true" OnTextChanged="txtProcessCode_TextChanged" Width="200px"
                                        TabIndex="3">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnProcessCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnProcessCode_Click" TabIndex="-1" />
                                    <asp:HiddenField ID="hdfProcessID" runat="server" />
                                    <%--</td>
                    <td>--%>
                                    <br />
                                    <br />
                                    <asp:Label ID="lblFirst" runat="server" Text="Employee:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <%--</td>
                    <td>--%>
                                    <telerik:RadTextBox ID="txtEmpCode" runat="server" AutoCompleteType="None" Style="color: Black; font-family: Times New Roman;" BackColor="Bisque" Width="200px"
                                        AutoPostBack="true" OnTextChanged="txtEmployeeCode_TextChanged" TabIndex="4">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                                    <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbNumberingType" runat="server" HighlightTemplatedItems="true"
                                        Visible="false">
                                        <ItemTemplate>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                        <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                            Visible="false"></asp:Label>
                                                        <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:RadComboBox>

                                    <%--</td>
                    <td>--%>
                                    <br />
                                    <br />
                                    <asp:Label ID="lblSecond" runat="server" Text="Imp. No.:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <%--</td>
                    <td>--%>
                                    <telerik:RadTextBox ID="txtImpressionNo" runat="server" TabIndex="5" Style="color: Black; font-family: Times New Roman;" BackColor="Bisque"
                                        Width="200px" AutoCompleteType="None" AutoPostBack="true" OnTextChanged="txtImpressionNo_textChanged">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfOUID" runat="server" />
                                    <br />
                                    <br />
                                    <asp:Label ID="lblConfirmEmployee" runat="server" Text="Confirm:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                    <%-- </td>
                                    <td>--%>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    <telerik:RadTextBox ID="txtConfirmEmpCode" runat="server" AutoCompleteType="None" Style="color: Black; font-family: Times New Roman;" BackColor="Bisque"
                                        Width="200px" AutoPostBack="true" OnTextChanged="txtConfirmEmployeeCode_TextChanged">
                                    </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdfConfirmEmployeeID" runat="server" />
                                    <br />
                                    <br />
                                    <%--</td>
                                    <td colspan="2">--%>
                                    <telerik:RadTextBox ID="txtConfirmEmp" runat="server" Visible="false" AutoCompleteType="None" SkinID="Pages_Text_ReadOnly">
                                    </telerik:RadTextBox>  

                                    <asp:Label ID="lblAuthBy" runat="server" Text="Authorised By:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                    &nbsp;
                                              <telerik:RadTextBox ID="txtAuthEmployeeCode" runat="server" AutoCompleteType="None" Style="color: black; font-family: Times New Roman;" BackColor="Bisque"
                                                  Width="200px" OnTextChanged="txtAuthEmployeeCode_TextChanged">
                                              </telerik:RadTextBox>
                                    <asp:HiddenField ID="hdnAuthEmployeeID" runat="server" />
                                    <asp:HiddenField ID="hdfLastEmployeeID" runat="server" Value="0" />
                                    <br />
                                    <asp:Button ID="btnClear" runat="server" Text="Cancel" CssClass="button-Confirm" Style="color: black; font-family: Times New Roman;"
                                        CommandName="Clear" OnClick="btnClear_click" /><br />

                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
               
                <td colspan="2" valign="top">
                    <asp:Panel ID="pnlMain2" runat="server" Visible="false">
                        <table class="PanelTable" border="0">
                            <tr>
                                <td class="TD1_7"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_6"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_8"></td>
                                <td class="TD1_8"></td>
                                <td class="TD1_8"></td>
                            </tr>
                            <tr>
                                <td colspan="10">
                                    <div id="divSkipped" runat="server">
                                        <telerik:RadGrid ID="grdSkipped" runat="server" Visible="true" SkinID="BarCodeGrid"
                                            Width="400px" Height="300px" AutoGenerateColumns="false">
                                            <MasterTableView CommandItemDisplay="None" Font-Size="Small">
                                                <Columns>
                                                    <telerik:GridBoundColumn DataField="Department" HeaderText="Department" UniqueName="Department" HeaderStyle-Font-Size="Small"
                                                        DataType="System.String"
                                                        HeaderStyle-Width="100px" />
                                                    <telerik:GridBoundColumn DataField="Process" HeaderText="Process" DataType="System.String" HeaderStyle-Font-Size="Small"
                                                        HeaderStyle-Width="100px"
                                                        UniqueName="Process" />
                                                    <telerik:GridBoundColumn DataField="IssueReceipt" HeaderText="Last Action" DataType="System.String" HeaderStyle-Font-Size="Small"
                                                        HeaderStyle-Width="100px" UniqueName="IssueReceipt" />
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="10" valign="top">
                                    <div id="dvProcessGrid" runat="server">
                                        <telerik:RadGrid ID="grdJobProcessInformation" runat="server" Visible="true" SkinID="BarCodeGrid"
                                            Width="350px" Height="150px" OnItemDataBound="grdJobProcessInformation_ItemDataBound"
                                            AutoGenerateColumns="false" OnNeedDataSource="grdJobProcessInformation_NeedDataSource"
                                            OnPreRender="grdJobProcessInformation_PreRender">
                                            <MasterTableView CommandItemDisplay="None" Font-Size="Small">
                                                <Columns>
                                                    <telerik:GridNumericColumn DataField="RowID" UniqueName="RowID" HeaderText="Sr. No." HeaderStyle-Font-Size="Small"
                                                        ReadOnly="true" Visible="true" NumericType="Number"
                                                        DataType="System.Int32" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" />
                                                    <telerik:GridBoundColumn DataField="ProductCode" HeaderText="Product Code" UniqueName="ProductCode"
                                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                                        Visible="false" />
                                                    <telerik:GridBoundColumn DataField="Product" HeaderText="Product" DataType="System.String" HeaderStyle-Font-Size="Small"
                                                        HeaderStyle-Width="183px"
                                                        UniqueName="Product" />
                                                    <telerik:GridNumericColumn DataField="Units" HeaderText="Units" DataType="System.Decimal" HeaderStyle-Font-Size="Small"
                                                        NumericType="Number" AllowRounding="false" DataFormatString="{0:f0}"
                                                        HeaderStyle-Width="55px" UniqueName="Units" ItemStyle-VerticalAlign="Middle"
                                                        ItemStyle-HorizontalAlign="Center" />
                                                    <telerik:GridBoundColumn DataField="NextStep" HeaderText="Next Process Step" DataType="System.String" HeaderStyle-Font-Size="Small"
                                                        HeaderStyle-Width="300px" UniqueName="NextStep"
                                                        ItemStyle-ForeColor="White" />
                                                    <telerik:GridBoundColumn DataField="NextStep_Num" HeaderText="NextStep_Num" DataType="System.String"
                                                        HeaderStyle-Width="1px" UniqueName="NextStep_Num" Visible="false" />
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button ID="btnSave" runat="server" Text="Save" Width="100px" BackColor="Bisque"
                                        OnClick="btnSave_Click" Style="font-size: medium;" ValidationGroup="SavingValidation"
                                        CommandName="Save" Visible="false" />

                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td> 
            </tr>
        </table>
        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1_7"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_6"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_8"></td>
                </tr>
                <tr>
                    <td colspan="8" valign="top">
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage" Style="color: red; font-family: Times New Roman;"></asp:Label>
                        <asp:Image ID="imgLogo" runat="server" ImageUrl="~/Image/ThumsUp.jpg" Visible="false"
                            Width="35px" Height="25px" Style="font-size: medium;" />
                    </td>
                </tr>

            </table>
        </asp:Panel>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="HiddenField1" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
