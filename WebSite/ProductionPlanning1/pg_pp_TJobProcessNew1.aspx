<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobProcessNew1.aspx.cs"
    Inherits="DentaSoft.pg_pp_TJobProcessNew1" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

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

        .highlighted td {
            color: Red !important;
            background-color: blue !important;
        }
    </style>

    <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel1() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_LinkReport_IP(varDepartment, varProcess, varDay, varEmployee, varLocation) {
                var oWnd = radopen("../Reports/pg_rpt_pp_LabTechnicianPerformance_Dashboard_Dets.aspx?Department=" + varDepartment + "&Day=" + varDay + "&Process=" + varProcess + "&Employee=" + varEmployee + "&Location=" + varLocation, "RadWindow1");
                oWnd.Center();
            }

            function centerLoadingPanel(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnExcel1") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function RowDblClick(sender, eventArgs) {
                debugger;
                var grid = $find("<%=grdProcessDetails.ClientID %>");
                var masterTable = grid.get_masterTableView();
                var editedRow = eventArgs.get_itemIndexHierarchical()
                document.getElementById("HiddenField1").value = editedRow;
                masterTable.fireCommand("RowClick", editedRow);
            }
            function EnterKeyPressed(sender, eventArgs) {
                debugger;
                var c = eventArgs.get_keyCode();
                if (c == 13)
                    eventArgs.set_cancel(true);
            }
            //function TRremovedRoleWise() {
            //    debugger;
            //    document.getElementById("TRremovedRoleWise").style.display = 'none';
            //    //alert("Hery");
            //}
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
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetails" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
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
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetails" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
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
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAuthEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlAuthEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlConfirmEmployee" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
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
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetails" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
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
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetails" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeIN">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeIN" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeIN" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbEmployeeStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbShowColumns">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmblocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProcessDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdProcessDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpPT" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadToolTip1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadToolTip2" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdAllUnitInfoDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAllUnitInfoDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td align="left">
                    <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Pages_Combo_WithoutWidth"
                        Width="180PX" AutoPostBack="true" OnSelectedIndexChanged="cmblocation_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="JOB PROCESS"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                    <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="100px" DropDownWidth="150px" ID="cmblocation" runat="server" TabIndex="-1"
                        AutoPostBack="true" OnSelectedIndexChanged="cmblocation_SelectedIndexChanged">
                    </telerik:RadComboBox>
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

        <asp:Panel ID="pnlMain" runat="server">

            <table class="PanelTable" border="0">
                <%--<tr>
                    <td class="TD1_11_1"></td>
                    <td class="TD1_22_1"></td>
                    <td class="TD1_11_2"></td>
                    <td class="TD1_22_2"></td>
                    <td class="TD1_11_3"></td>
                    <td class="TD1_22_3"></td>
                    <td class="TD1_11_4"></td>
                    <td class="TD1_22_4"></td>
                    <td class="TD1_11_5"></td>
                    <td class="TD1_22_5"></td>
                </tr>--%>
                <tr>
                    <td id="TRremovedRoleWise1" runat="server">
                        <asp:Label ID="Label1" runat="server" Text="Employee IN:" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td id="TRremovedRoleWise2" runat="server">
                        <telerik:RadTextBox ID="txtEmployeeIN" runat="server" AutoCompleteType="None" SkinID="Pages_Text_Mid"
                            AutoPostBack="true" OnTextChanged="txtEmployeeIN_TextChanged" TabIndex="1">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfEmployeeIN" runat="server" />
                    </td>
                    <td>
                        <asp:Label ID="lblDept" runat="server" Text="Department:" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtDepartmentCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                            AutoPostBack="true" OnTextChanged="txtDepartmentCode_TextChanged" TabIndex="2">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnDepartmentCode_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                    </td>
                    <td>

                        <asp:Label ID="lblProcess" runat="server" Text="Process:" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtProcessCode" runat="server" AutoCompleteType="Disabled"
                            SkinID="Pages_Text_Mid" AutoPostBack="true" OnTextChanged="txtProcessCode_TextChanged"
                            TabIndex="3">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnProcessCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnProcessCode_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfProcessID" runat="server" />
                    </td>
                    <td id="TRremovedRoleWise3" runat="server">
                        <asp:Label ID="lblFirst" runat="server" Text="Employee:" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td id="TRremovedRoleWise4" runat="server">
                        <telerik:RadTextBox ID="txtEmpCode" runat="server" AutoCompleteType="None" SkinID="Pages_Text_Mid"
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

                    </td>
                    <td id="TRremovedRoleWise5" runat="server">
                        <asp:Label ID="lblSecond" runat="server" Text="Imp. No.:" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td id="TRremovedRoleWise6" runat="server">
                        <telerik:RadTextBox ID="txtImpressionNo" runat="server" SkinID="Pages_Text_Mid" TabIndex="5"
                            AutoCompleteType="None" AutoPostBack="true" OnTextChanged="txtImpressionNo_textChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfOUID" runat="server" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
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
                                Width="350px" Height="100px" AutoGenerateColumns="false">
                                <MasterTableView CommandItemDisplay="None">
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="Department" HeaderText="Department" UniqueName="Department"
                                            DataType="System.String"
                                            HeaderStyle-Width="100px" />
                                        <telerik:GridBoundColumn DataField="Process" HeaderText="Process" DataType="System.String"
                                            HeaderStyle-Width="100px"
                                            UniqueName="Process" />
                                        <telerik:GridBoundColumn DataField="IssueReceipt" HeaderText="Last Action" DataType="System.String"
                                            HeaderStyle-Width="100px" UniqueName="IssueReceipt" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="6">
                        <div id="dvProcessGrid" runat="server">
                            <telerik:RadGrid ID="grdJobProcessInformation" runat="server" Visible="true" SkinID="BarCodeGrid"
                                Width="250px" Height="100px" OnItemDataBound="grdJobProcessInformation_ItemDataBound"
                                AutoGenerateColumns="false" OnNeedDataSource="grdJobProcessInformation_NeedDataSource"
                                OnPreRender="grdJobProcessInformation_PreRender">
                                <MasterTableView CommandItemDisplay="None">
                                    <Columns>
                                        <telerik:GridNumericColumn DataField="RowID" UniqueName="RowID" HeaderText="Sr. No."
                                            ReadOnly="true" Visible="true" NumericType="Number"
                                            DataType="System.Int32" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridBoundColumn DataField="ProductCode" HeaderText="Product Code" UniqueName="ProductCode"
                                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="Product" HeaderText="Product" DataType="System.String"
                                            HeaderStyle-Width="183px"
                                            UniqueName="Product" />
                                        <telerik:GridNumericColumn DataField="Units" HeaderText="Units" DataType="System.Decimal"
                                            NumericType="Number" AllowRounding="false" DataFormatString="{0:f0}"
                                            HeaderStyle-Width="55px" UniqueName="Units" ItemStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridBoundColumn DataField="NextStep" HeaderText="Next Process Step" DataType="System.String"
                                            HeaderStyle-Width="300px" UniqueName="NextStep"
                                            ItemStyle-ForeColor="White" />
                                        <telerik:GridBoundColumn DataField="NextStep_Num" HeaderText="NextStep_Num" DataType="System.String"
                                            HeaderStyle-Width="1px" UniqueName="NextStep_Num" Visible="false" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </td>
                    <td>
                        <asp:Label ID="lblConfirmEmployee" runat="server" Text="Confirm:"
                            SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtConfirmEmpCode" runat="server" AutoCompleteType="None"
                            SkinID="Pages_Text_Mid" AutoPostBack="true" OnTextChanged="txtConfirmEmployeeCode_TextChanged">
                            <ClientEvents OnKeyPress="EnterKeyPressed" />
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfConfirmEmployeeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtConfirmEmp" runat="server" Visible="false" AutoCompleteType="None" SkinID="Pages_Text_ReadOnly">
                        </telerik:RadTextBox>
                        <asp:Button ID="btnClear" runat="server" Text="Cancel" CssClass="btn_Red"
                            CommandName="Clear" OnClick="btnClear_click" />

                        <asp:Button ID="btnSave" runat="server" Text="Save" Width="100px" CssClass="btn_TurGreen"
                            OnClick="btnSave_Click" ValidationGroup="SavingValidation"
                            CommandName="Save" Visible="false" />
                    </td>

                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Panel ID="pnlAuthEmployee" runat="server" Visible="false">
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
                                    <td colspan="3">
                                        <asp:Label ID="lblAuthBy" runat="server" Text="Authorised By:" SkinID="RequiredField"></asp:Label>
                                    </td>
                                    <td colspan="3">
                                        <telerik:RadTextBox ID="txtAuthEmployeeCode" runat="server" AutoCompleteType="None"
                                            SkinID="Pages_Text_Mid" OnTextChanged="txtAuthEmployeeCode_TextChanged">
                                        </telerik:RadTextBox>
                                        <asp:HiddenField ID="hdnAuthEmployeeID" runat="server" />
                                        <asp:HiddenField ID="hdfLastEmployeeID" runat="server" Value="0" />
                                    </td>
                                    <td colspan="4">
                                        <telerik:RadTextBox ID="txtAuthEmployee" runat="server" AutoCompleteType="None" SkinID="Pages_Text_ReadOnly">
                                        </telerik:RadTextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>


                    </td>
                </tr>
            </table>
        </asp:Panel>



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
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                        <asp:Image ID="imgLogo" runat="server" ImageUrl="~/Image/ThumsUp.jpg" Visible="false"
                            Width="35px" Height="25px" Style="font-size: medium;" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lbllastMonth" runat="server" Text="Last Month"></asp:Label>
                    </td>
                    <%--  <td>
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmblastWeek" runat="server" TabIndex="1">
                        </telerik:RadComboBox>
                    </td>--%>
                    <td>
                        <telerik:RadComboBox SkinID="pages_combo" ID="cmblastMonth" runat="server" TabIndex="1">
                        </telerik:RadComboBox>
                    </td>


                    <td>
                        <asp:Label ID="Label3" runat="server" Text="Show Columns"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbShowColumns" runat="server" TabIndex="2" AutoPostBack="false" OnSelectedIndexChanged="cmbShowColumns_SelectedIndexChanged">
                            <Items>

                                <telerik:RadComboBoxItem Value="1" Text="Units" />
                                <telerik:RadComboBoxItem Value="2" Text="Points" Selected="true" />
                                <telerik:RadComboBoxItem Value="3" Text="All" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="Employee Status"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbEmployeeStatus" runat="server" TabIndex="3" AutoPostBack="true" OnSelectedIndexChanged="cmbEmployeeStatus_SelectedIndexChanged">
                            <Items>

                                <telerik:RadComboBoxItem Value="1" Text="Busy - Red" />
                                <telerik:RadComboBoxItem Value="2" Text="Free - Green" />
                                <telerik:RadComboBoxItem Value="3" Text="Both" Selected="true" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>

                    <td>
                        <asp:Button runat="server" ID="btnRefresh" Text="Refresh" OnClick="btnRefresh_Click" Width="100px" CssClass="btn_TurGreen" />
                    </td>

                </tr>
            </table>
        </asp:Panel>


        <asp:Label ID="lblRefresh" runat="server" Text="Click here to get latest Units:  " Style="display: none;"></asp:Label>
        <telerik:RadGrid ID="grdProcessDetails" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width" AllowMultiRowEdit="false"
            GridLines="Both" HeaderStyle-Wrap="true" OnItemCommand="grdProcessDetails_ItemCommand" OnNeedDataSource="grdProcessDetails_NeedDataSource"
            TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" Height="480px" OnPreRender="grdProcessDetails_PreRender"
            AutoGenerateColumns="false" AllowSorting="false" AllowPaging="false" ShowFooter="false" ExportSettings-ExportOnlyData="true"
            OnItemCreated="grdProcessDetails_ItemCreated" OnItemDataBound="grdProcessDetails_ItemDataBound"
            ExportSettings-IgnorePaging="true" ClientSettings-Scrolling-AllowScroll="true">
            <ExportSettings FileName="Technicial_Report">
                <Excel Format="Html" FileExtension=".xls" />
                <Pdf PageTitle="Report" Title="Report" />
            </ExportSettings>
            <MasterTableView CommandItemDisplay="Top" Width="100%">
                <CommandItemTemplate>
                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                        Text="Export to Excel" />
                </CommandItemTemplate>
                <Columns>
                    <telerik:GridTemplateColumn UniqueName="Detail" HeaderText="..." HeaderStyle-Width="30px"
                        SortExpression="Detail" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnDetail" runat="server" Text="..." ToolTip="Click to view case wise Point Distribution"
                                ForeColor="Blue" OnClick="lnkbtnDetail_Click"></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                        HeaderStyle-Width="150px"
                        ReadOnly="true" Visible="true"
                        DataType="System.String" ItemStyle-HorizontalAlign="Left" />



                    <telerik:GridTemplateColumn UniqueName="IsTargetAchieved" HeaderStyle-Width="50px" HeaderText="..." Visible="true"
                        HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="left">
                        <ItemTemplate>
                            <asp:Image ID="TargetUnits" runat="server" Height="30px" Width="30px"
                                ImageUrl='<%# Eval("IsTargetAchieved").ToString() == "1" ? "../Image/smile.png" : Eval("IsTargetAchieved").ToString() == "2" ? "../Image/sad.png" : ""%>'
                                Visible='<%# Eval("IsTargetAchieved").ToString() == "3" ?false: true %>' />
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridDateTimeColumn DataField="IN Time" UniqueName="IN Time"
                        HeaderText="IN Time" ReadOnly="true" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm}"
                        PickerType="TimePicker">
                    </telerik:GridDateTimeColumn>

                    <telerik:GridDateTimeColumn DataField="TotalTime" UniqueName="TotalTime"
                        HeaderText="Total Time" ReadOnly="true" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm}"
                        PickerType="TimePicker">
                    </telerik:GridDateTimeColumn>

                    <telerik:GridBoundColumn DataField="TargetPoint" UniqueName="TargetPoint" HeaderText="Target Points" DataFormatString="{0:n}"
                        HeaderStyle-Width="65px" ReadOnly="true" Visible="True"
                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                     <telerik:GridNumericColumn DataField="TargetUnits" UniqueName="TargetUnits" HeaderStyle-Width="50px"
                        HeaderText="Target Units" NumericType="Number" DataType="System.Int32" Visible="true" />

                    <telerik:GridBoundColumn DataField="TotalCases" HeaderText="Cases" DataType="System.String" Visible="True"
                        UniqueName="TotalCases" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" />






                    <telerik:GridBoundColumn DataField="NJ" UniqueName="NJ" HeaderText="NJ"
                        HeaderStyle-Width="30px" ReadOnly="true" Visible="True" DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="NJless" UniqueName="NJless" HeaderText="Less"
                        HeaderStyle-Width="32px" ReadOnly="true" Visible="True" DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="OJ" UniqueName="OJ" HeaderText="OJ"
                        HeaderStyle-Width="30px" ReadOnly="true" Visible="True"
                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="SR" UniqueName="SR" HeaderText="SR"
                        HeaderStyle-Width="30px" ReadOnly="true" Visible="True"
                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="TotalUnits" HeaderText="Units" DataType="System.String" Visible="True"
                        UniqueName="Cases" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" />



                    <telerik:GridTemplateColumn UniqueName="All_Units" HeaderStyle-Width="40px" HeaderText="All Units" Visible="True"
                        HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnAll" ToolTip="click to view process wise points Units" runat="server" Text='<%# Eval("All_Units")%>' OnClick="lnkbtnAll_Click" Style="color: white"></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>


                    <telerik:GridBoundColumn DataField="NJP" UniqueName="NJP" HeaderText="NJ P" Visible="true" DataFormatString="{0:n}"
                        HeaderStyle-Width="60px" ReadOnly="true" DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="NJlessP" UniqueName="NJlessP" HeaderText="Less P" Visible="true" DataFormatString="{0:n}"
                        HeaderStyle-Width="60px" ReadOnly="true" DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="OJP" UniqueName="OJP" HeaderText="OJ P" DataFormatString="{0:n}"
                        HeaderStyle-Width="60px" ReadOnly="true" Visible="true"
                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="SRP" UniqueName="SRP" HeaderText="SR P" DataFormatString="{0:n}"
                        HeaderStyle-Width="60px" ReadOnly="true" Visible="true"
                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                    <telerik:GridBoundColumn DataField="TotalPoint" UniqueName="TotalPoint" HeaderText="Total P" DataFormatString="{0:n}"
                        HeaderStyle-Width="60px" ReadOnly="true" Visible="true"
                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />


                    <telerik:GridTemplateColumn UniqueName="All_Point" HeaderStyle-Width="70px" HeaderText="All Points"
                        HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnPointsEarned" runat="server" ToolTip="click to view process wise Points Earned"
                                Text='<%# Eval("All_Point","{0:N2}") %>'
                                OnClick="lnkbtnPointsEarned_Click" Style="color: white"></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridBoundColumn DataField="Achievement" UniqueName="Achievement" HeaderText="Achieved %" DataFormatString="{0:n}"
                        HeaderStyle-Width="65px" ReadOnly="true" Visible="true" HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Middle"
                        DataType="System.String" ItemStyle-HorizontalAlign="Center" HeaderTooltip="Achieved % is based on Last 30 Working Day Attendance and Totall Points Earned." />

                    <telerik:GridTemplateColumn UniqueName="TrayCount" HeaderStyle-Width="70px" HeaderText="No. of Trays"
                        HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnTrayCount" runat="server" ToolTip="click to view process wise Points Earned"
                                Text='<%# Eval("TrayCount","{0:D}") %>'
                                OnClick="lnkbtnTrayCount_Click" Style="color: white"></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>


                    <%--  <telerik:GridBoundColumn DataField="PointsEarned" UniqueName="PointsEarned" HeaderText="Points Earned" DataFormatString="{0:n}"
                        HeaderStyle-Width="65px" ReadOnly="true" Visible="true"
                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />--%>

                    <telerik:GridBoundColumn DataField="HR_1" HeaderText="00:00" DataType="System.String"
                        UniqueName="HR_1" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_2" HeaderText="01:00" DataType="System.String"
                        UniqueName="HR_2" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_3" HeaderText="02:00" DataType="System.String"
                        UniqueName="HR_3" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_4" HeaderText="03:00" DataType="System.String"
                        UniqueName="HR_4" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_5" HeaderText="04:00" DataType="System.String"
                        UniqueName="HR_5" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_6" HeaderText="05:00" DataType="System.String"
                        UniqueName="HR_6" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_7" HeaderText="06:00" DataType="System.String"
                        UniqueName="HR_7" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_8" HeaderText="07:00" DataType="System.String"
                        UniqueName="HR_8" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_9" HeaderText="08:00" DataType="System.String"
                        UniqueName="HR_9" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_10" HeaderText="09:00" DataType="System.String"
                        UniqueName="HR_10" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_11" HeaderText="10:00" DataType="System.String"
                        UniqueName="HR_11" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_12" HeaderText="11:00" DataType="System.String"
                        UniqueName="HR_12" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_13" HeaderText="12:00" DataType="System.String"
                        UniqueName="HR_13" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_14" HeaderText="13:00" DataType="System.String"
                        UniqueName="HR_14" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_15" HeaderText="14:00" DataType="System.String"
                        UniqueName="HR_15" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_16" HeaderText="15:00" DataType="System.String"
                        UniqueName="HR_16" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_17" HeaderText="16:00" DataType="System.String" DataFormatString=""
                        UniqueName="HR_17" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_18" HeaderText="17:00" DataType="System.String"
                        UniqueName="HR_18" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_19" HeaderText="18:00" DataType="System.String"
                        UniqueName="HR_19" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_20" HeaderText="19:00" DataType="System.String"
                        UniqueName="HR_20" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_21" HeaderText="20:00" DataType="System.String"
                        UniqueName="HR_21" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_22" HeaderText="21:00" DataType="System.String"
                        UniqueName="HR_22" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_23" HeaderText="22:00" DataType="System.String"
                        UniqueName="HR_23" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="HR_24" HeaderText="23:00" DataType="System.String"
                        UniqueName="HR_24" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />

                    <telerik:GridBoundColumn DataField="EmployeeStatusID" UniqueName="EmployeeStatusID"
                        HeaderStyle-Width="40px" ReadOnly="true" Visible="false"
                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                   
                </Columns>
            </MasterTableView>
            <ClientSettings AllowKeyboardNavigation="true">
                <%--ClientEvents-OnRowDblClick="RowDblClick"--%>
                <ClientEvents />
            </ClientSettings>
            <GroupingSettings
                RetainGroupFootersVisibility="true" />
        </telerik:RadGrid>

        <%--Added by sudhir ToolTip--%>
        <telerik:RadToolTip ID="tltpDataOffice" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="600px" Height="210px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">

            <asp:Label ID="lblAllunit" runat="server" Text="Total Count unit:" Style="font-weight: bold; color: blue; font-size: 15px"></asp:Label>
            <br />
            <br />
            <telerik:RadGrid ID="grdAllUnitInfoDetail" runat="server" AutoGenerateColumns="false"
                TabIndex="-1" AllowMultiRowEdit="true">
                <MasterTableView ShowHeader="true">
                    <Columns>
                        <telerik:GridBoundColumn DataField="Location" UniqueName="Location" HeaderText="Location" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="NJ" UniqueName="NJ" HeaderText="NJ"
                            HeaderStyle-Width="40px" ReadOnly="true" Visible="true" DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="NJless" UniqueName="NJless" HeaderText="Less"
                            HeaderStyle-Width="40px" ReadOnly="true" Visible="true" DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="OJ" UniqueName="OJ" HeaderText="OJ"
                            HeaderStyle-Width="40px" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="SR" UniqueName="SR" HeaderText="SR"
                            HeaderStyle-Width="40px" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="TotalUnits" HeaderText="Units" DataType="System.String"
                            UniqueName="Cases" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>
        <%--End ToolTip--%>

        <telerik:RadToolTip ID="RadToolTip1" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="600px" Height="350px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">

            <asp:Label ID="lblAllpoints" runat="server" Text="Total Count My:" Style="font-weight: bold; color: blue; font-size: 15px"></asp:Label>
            <br />
            <br />
            <telerik:RadGrid ID="RadGrid1" runat="server" AutoGenerateColumns="false"
                TabIndex="-1" AllowMultiRowEdit="true">
                <MasterTableView ShowHeader="true">
                    <Columns>
                        <telerik:GridBoundColumn DataField="Location" UniqueName="Location" HeaderText="Location" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="NJ" UniqueName="NJ" HeaderText="NJ P"
                            HeaderStyle-Width="40px" ReadOnly="true" Visible="true" DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="NJless" UniqueName="NJless" HeaderText="Less P"
                            HeaderStyle-Width="40px" ReadOnly="true" Visible="true" DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="OJ" UniqueName="OJ" HeaderText="OJ P"
                            HeaderStyle-Width="40px" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="SR" UniqueName="SR" HeaderText="SR P"
                            HeaderStyle-Width="40px" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                        <telerik:GridBoundColumn DataField="Adjustment" UniqueName="Adjustment" HeaderText="Adjustment"
                            HeaderStyle-Width="40px" ReadOnly="true" Visible="true"
                            DataType="System.Decimal" ItemStyle-HorizontalAlign="Center" DataFormatString="{0:#####0.00}">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="TotalUnits" HeaderText="Total Points" DataType="System.Decimal"
                            UniqueName="Cases" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center" Visible="true" DataFormatString="{0:#####0.00}">
                        </telerik:GridBoundColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>


        <telerik:RadToolTip ID="RadToolTip2" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="700px" Height="350px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">

            <asp:Label ID="Label4" runat="server" Style="font-weight: bold; color: blue; font-size: 15px"></asp:Label>
            <br />
            <br />
            <telerik:RadGrid ID="RadGrid2" runat="server" AutoGenerateColumns="true"
                Skin="PagesSkin" EnableEmbeddedSkins="false" Font-Names="Tahoma" Font-Size="11px" OnColumnCreated="RadGrid2_ColumnCreated"
                PagerStyle-Visible="true" MasterTableView-NoMasterRecordsText="" MasterTableView-TableLayout="Auto"
                MasterTableView-EditMode="InPlace" MasterTableView-HeaderStyle-HorizontalAlign="Center" ShowFooter="true"
                MasterTableView-HeaderStyle-VerticalAlign="Middle" Style="height: auto; width: auto;"
                TabIndex="-1" AllowMultiRowEdit="true">
                <MasterTableView ShowHeader="true" CommandItemDisplay="None" Width="100%">
                    <CommandItemTemplate>
                        <asp:Button ID="gridBtnExcel1" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                            Text="Export to Excel" />
                    </CommandItemTemplate>
                    <Columns>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>

        <telerik:RadToolTip ID="tltpPT" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="500px" Height="210px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <telerik:RadGrid ID="grdPT" runat="server" AutoGenerateColumns="true"
                TabIndex="-1" AllowMultiRowEdit="true">
                <MasterTableView ShowHeader="true">
                    <Columns>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </telerik:RadToolTip>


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
