<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobProcessNew_WT.aspx.cs" 
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TJobProcessNew_WT" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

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
    </style>
    <%--<telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


            //            function togglestyle(el) {
            //                if (el.className == "on") {
            //                    el.className = "off";
            //                    el.value = "No";
            //                } else {
            //                    el.className = "on";
            //                    el.value = "Yes";
            //                }
            //            }

            var countdown;
            var countdown_number;
            var countdown1;
            var countdown_number1;

            function countdown_Clear() {
                countdown_number = 0;
            }

            function countdown_init() {
                countdown_number = document.getElementById('lblConfirmIn').innerHTML;
                //   alert(countdown_number);
                countdown_trigger();
            }
            function countdown_init1() {
                countdown_number1 = parseInt(document.getElementById('lblConfirmIn').innerHTML) + 5;
                countdown_trigger1();
            }

            function countdown_trigger() {
                if (countdown_number > 0) {
                    countdown_number--;
                    if (document.getElementById('lblConfirmIn') != null && document.getElementById('lblConfirmIn') != 'undefined')
                        document.getElementById('lblConfirmIn').innerHTML = countdown_number;
                    if (countdown_number > 0) {
                        countdown = setTimeout('countdown_trigger()', 1000);
                    }
                    else {
                        if (document.getElementById('lblMessage').innerHTML == "" || document.getElementById('lblMessage').innerHTML == "Provided Employee and Confirm Employee does not Match.") {
                            document.getElementById('lblMessage').innerHTML = "As the Confirm Employee is not Provided,System will Cancel the Current Job Process.";
                            countdown_init1();
                        }
                    }

                }
            }

            function countdown_trigger1() {

                if (countdown_number1 > 0) {
                    countdown_number1--;
                    if (document.getElementById('lblConfirmIn') != null && document.getElementById('lblConfirmIn') != 'undefined')
                        document.getElementById('lblConfirmIn').innerHTML = countdown_number1;
                    if (countdown_number1 > 0) {
                        countdown1 = setTimeout('countdown_trigger1()', 1000);
                    }
                    else {
                        document.getElementById("btnClear").click();
                    }
                }
            }
            function countdown_clear() {
                clearTimeout(countdown);
            }

            function Open_LinkReport_IP(varDepartment, varProcess, varDay, varEmployee, varLocation) {
                var oWnd = radopen("../Reports/pg_rpt_pp_LabTechnicianPerformance_Dashboard_Dets.aspx?Department=" + varDepartment + "&Day=" + varDay + "&Process=" + varProcess + "&Employee=" + varEmployee + "&Location=" + varLocation, "RadWindow1");
                oWnd.Center();
            }
        </script>

    </telerik:RadScriptBlock>--%>
</head>
<body>
    <updatepanel>
    <form id="frmProcess" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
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
        <table width="100%" border="0">
            <tr>
                <td valign="top">
                    <asp:Panel ID="pnlMain" runat="server">
                        <%--<div class="Control_Holder">--%>
                        <table class="PanelTable" border="0">
                            <tr>
                                <td class="TD1_7"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_3"></td>
                                <td class="TD1_4"></td>
                                <td class="TD1_5"></td>
                                <td class="TD1_6"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_8"></td>
                            </tr>
                            <tr id="trOU" runat="server" style="display: none;">
                                <td colspan="4" valign="top">
                                    <asp:Label ID="lblOrganizationUnit" runat="server" Text="Organization Unit:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbOrganizationUnit" runat="server"
                                        AutoPostBack="true" OnSelectedIndexChanged="cmbOrganizationUnit_SelectedIndexChanged"
                                        Width="610px" TabIndex="1" BackColor="Bisque" Style="color: Black; font-family: Times New Roman;">
                                    </telerik:RadComboBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" valign="top">
                                    <asp:Label ID="lblDept" runat="server" Text="Department:" Style="color: Blue; font-family: Times New Roman;"></asp:Label><br />
                                    <br />
                                    <br />
                                    <br />
                                    <asp:Label ID="lblProcess" runat="server" Text="Process:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                </td>
                                <td colspan="6">
                                    <asp:TextBox ID="txtDepartmentCode" runat="server" Width="200px" AutoCompleteType="Disabled"
                                        AutoPostBack="true" OnTextChanged="txtDepartmentCode_TextChanged" TabIndex="7"
                                        BackColor="Bisque" Style="color: Black; font-family: Times New Roman;">
                                    </asp:TextBox>
                                    <asp:ImageButton ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnDepartmentCode_Click" TabIndex="-1" />
                                    <asp:TextBox ID="txtDepartment" runat="server" AutoCompleteType="Disabled"
                                        TabIndex="-1" BackColor="Bisque" Width="250px" Enabled="false" Style="color: Black; font-family: Times New Roman;">
                                    </asp:TextBox>
                                    <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                                    <br />
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txtProcessCode" runat="server" AutoCompleteType="Disabled"
                                        Width="200px" AutoPostBack="true" OnTextChanged="txtProcessCode_TextChanged"
                                        TabIndex="8" BackColor="Bisque" Style="color: Black; font-family: Times New Roman;">
                                    </asp:TextBox>
                                    <asp:ImageButton ID="imgbtnProcessCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                        OnClick="imgbtnProcessCode_Click" TabIndex="-1" />
                                    <asp:TextBox ID="txtProcess" runat="server" AutoCompleteType="Disabled" TabIndex="-1"
                                        BackColor="Bisque" Width="250px" Enabled="false" Style="color: Black; font-family: Times New Roman;">
                                    </asp:TextBox>
                                    <asp:HiddenField ID="hdfProcessID" runat="server" />
                                </td>
                            </tr>
                        </table>
                        <%--  </div>--%>


                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <table class="PanelTable" runat="server" border="0" id="dvEmpInfo">
                            <tr>
                                <td class="TD1_7"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_3"></td>
                                <td class="TD1_4"></td>
                                <td class="TD1_5"></td>
                                <td class="TD1_6"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_8"></td>
                            </tr>
                            <tr>
                                <td valign="middle" colspan="2">
                                    <asp:Label ID="lblFirst" runat="server" Text="Employee:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                </td>
                                <td colspan="6">
                                    <asp:TextBox ID="txtEmpCode" runat="server" BackColor="Bisque" AutoCompleteType="None" Width="200px"
                                        Style="color: Black; font-family: Times New Roman;" AutoPostBack="true" OnTextChanged="txtEmployeeCode_TextChanged">
                                    </asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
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
                                    &nbsp;
                                        <asp:TextBox ID="txtEmp" runat="server" BackColor="Bisque" AutoCompleteType="None"
                                            Width="250px" Style="color: Black; font-family: Times New Roman;" Enabled="false">
                                        </asp:TextBox>
                                </td>
                            </tr>
                            <tr style="display: none;">
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Image:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                </td>
                                <td colspan="4">
                                    <telerik:RadBinaryImage ID="rbimgEmployeePhoto" runat="server" Width="20%" Height="150px"
                                        AutoAdjustImageControlSize="false" />
                                </td>
                            </tr>
                        </table>
                        <table class="PanelTable" border="0" runat="server" id="dvImpressionInfo">
                            <tr>
                                <td class="TD1_7"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_3"></td>
                                <td class="TD1_4"></td>
                                <td class="TD1_5"></td>
                                <td class="TD1_6"></td>
                                <td class="TD1_7"></td>
                                <td class="TD1_8"></td>
                            </tr>
                            <tr>
                                <td valign="middle" colspan="2">
                                    <asp:Label ID="lblSecond" runat="server" Text="Imp. No.:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                </td>
                                <td colspan="5">
                                    <asp:TextBox ID="txtImpressionNo" runat="server" BackColor="Bisque" Style="color: Black; font-family: Times New Roman;"
                                        AutoCompleteType="None" AutoPostBack="true" OnTextChanged="txtImpressionNo_textChanged">
                                    </asp:TextBox>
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
                            </tr>
                            <tr valign="top">
                                <td colspan="2">
                                    <asp:Label ID="lblFirst1" runat="server" Text="Employee:" Style="color: Blue; font-family: Times New Roman;"></asp:Label><br />
                                    <br />
                                    <asp:Label ID="lblSecond1" runat="server" Text="Imp. No.:" Style="color: Blue; font-family: Times New Roman;"></asp:Label><br />
                                    <%--
                    <asp:Label ID="lblThird1" runat="server" Text="Selected Product:" Style="font-size: xx-large;
                        color: Blue;"></asp:Label><br />--%>
                                    <%-- <asp:Label ID="lblForth1" runat="server" Text="Department:" Style="font-size: xx-large;
                        color: Blue;"></asp:Label><br />
                    <asp:Label ID="lblFifth1" runat="server" Text="Process:" Style="font-size: xx-large;
                        color: Blue;"></asp:Label><br />--%>
                                    <%-- <asp:Label ID="lblSixth1" runat="server" Text="Process Type:" Style="
                        color: Blue;"></asp:Label><br />--%>
                                    <%--  <asp:Label ID="lblSeventh" runat="server" Text="Send For Rework:" Style="font-size: xx-large;
                        color: Blue;" Visible="false"></asp:Label>--%>
                                </td>
                                <td colspan="5">
                                    <asp:Label ID="lblFirst11" runat="server" Text="" Style="color: Blue; font-family: Times New Roman;"></asp:Label><br />
                                    <br />
                                    <asp:Label ID="lblSecond11" runat="server" Text="" Style="color: Blue; font-family: Times New Roman;"></asp:Label><br />
                                    <%--  <asp:Label ID="lblThird11" runat="server" Text="" Style="font-size: xx-large; color: Blue;"></asp:Label><br />
                                    --%>
                                    <%--<asp:Label ID="lblForth11" runat="server" Text="" Style="font-size: xx-large; color: Blue;"></asp:Label><br />
                    <asp:Label ID="lblFifth11" runat="server" Text="" Style="font-size: xx-large; color: Blue;"></asp:Label><br />
                                    --%>
                                    <%-- <asp:Label ID="lblSixth11" runat="server" Text="" Style="font-size: xx-large; color: Blue;"></asp:Label><br />--%>
                                    <%--   <asp:Button ID="btnRedo" Text="No" CssClass="off" OnClick="btnRedo_Click" runat="server"
                        Visible="false" Style="font-size: x-large; color: Blue; text-align: center; width: 55px;
                        height: 35px" /><br />--%>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="8">
                                    <div id="divSkipped" runat="server">
                                        <asp:GridView ID="grdSkipped" runat="server" Visible="true" 
                                            Width="350px" Height="100px" AutoGenerateColumns="false">
                                           <%-- <MasterTableView CommandItemDisplay="None">--%>
                                                <Columns>
                                                    <asp:BoundField DataField="Department" HeaderText="Department" 
                                                        HeaderStyle-Font-Names="Times New Roman" ItemStyle-Font-Names="Times New Roman"
                                                        HeaderStyle-Font-Size="15px" ItemStyle-Font-Size="15px" HeaderStyle-Width="100px" />
                                                    <asp:BoundField DataField="Process" HeaderText="Process" 
                                                        HeaderStyle-Font-Names="Times New Roman" ItemStyle-Font-Names="Times New Roman"
                                                        HeaderStyle-Font-Size="15px" ItemStyle-Font-Size="15px" HeaderStyle-Width="100px"
                                                        />
                                                    <asp:BoundField DataField="IssueReceipt" HeaderText="Last Action" 
                                                        HeaderStyle-Width="100px" HeaderStyle-Font-Names="Times New Roman"
                                                        ItemStyle-Font-Names="Times New Roman" HeaderStyle-Font-Size="15px" ItemStyle-Font-Size="15px" />
                                                </Columns>
                                         <%--   </MasterTableView>--%>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="8">
                                    <div id="dvProcessGrid" runat="server">
                                        <asp:GridView ID="grdJobProcessInformation" runat="server" Visible="true" 
                                            Width="410px" Height="100px" 
                                            AutoGenerateColumns="false"  >
                                          <%--  <MasterTableView CommandItemDisplay="None">--%>
                                                <Columns>
                                                    <asp:BoundField DataField="RowID" HeaderText="Sr. No."
                                                        HeaderStyle-Font-Size="15px" ItemStyle-Font-Size="15px" HeaderStyle-Font-Names="Times New Roman"
                                                        ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                                         HeaderStyle-Width="33px" ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField DataField="ProductCode" HeaderText="Product Code"
                                                        HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true"
                                                        Visible="false" />
                                                    <asp:BoundField DataField="Product" HeaderText="Product"
                                                        HeaderStyle-Font-Names="Times New Roman" ItemStyle-Font-Names="Times New Roman"
                                                        HeaderStyle-Font-Size="15px" ItemStyle-Font-Size="15px" HeaderStyle-Width="183px"
                                                       />
                                                    <asp:BoundField DataField="Units" HeaderText="Units" 
                                                        HeaderStyle-Font-Names="Times New Roman" ItemStyle-Font-Names="Times New Roman"
                                                         DataFormatString="{0:f0}" HeaderStyle-Font-Size="15px"
                                                        ItemStyle-Font-Size="15px" HeaderStyle-Width="55px"  ItemStyle-VerticalAlign="Middle"
                                                        ItemStyle-HorizontalAlign="Center" />
                                                    <asp:BoundField DataField="NextStep" HeaderText="Next Process Step" 
                                                        HeaderStyle-Width="300px" HeaderStyle-Font-Names="Times New Roman"
                                                        ItemStyle-Font-Names="Times New Roman" ItemStyle-ForeColor="White" HeaderStyle-Font-Size="15px"
                                                        ItemStyle-Font-Size="15px" />
                                                    <asp:BoundField DataField="NextStep_Num" HeaderText="NextStep_Num" 
                                                        HeaderStyle-Width="1px" Visible="false" />
                                                </Columns>
                                          <%--  </MasterTableView>--%>
                                        </asp:GridView>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <!-- Authored By Section-->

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
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="lblAuthBy" runat="server" Text="Authorised By:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:TextBox ID="txtAuthEmployeeCode" runat="server" BackColor="Bisque" AutoCompleteType="None"
                                        Style="color: Black; font-family: Times New Roman;" AutoPostBack="true" OnTextChanged="txtAuthEmployeeCode_TextChanged">
                                    </asp:TextBox>
                                    <asp:HiddenField ID="hdnAuthEmployeeID" runat="server" />
                                    <asp:HiddenField ID="hdfLastEmployeeID" runat="server" Value="0" />
                                </td>
                                <td colspan="4">
                                    <asp:TextBox ID="txtAuthEmployee" runat="server" BackColor="Bisque" AutoCompleteType="None"
                                        Width="337px" Style="color: Black; font-family: Times New Roman;" Enabled="false">
                                    </asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>

                    <asp:Panel ID="pnlConfirmEmployee" runat="server" Visible="false">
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
                                <td valign="middle" colspan="2">
                                    <asp:Label ID="lblConfirmEmployee" runat="server" Text="Confirm:"
                                        Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:TextBox ID="txtConfirmEmpCode" runat="server" BackColor="Bisque" AutoCompleteType="None"
                                        Style="color: Black; font-family: Times New Roman;" AutoPostBack="true" OnTextChanged="txtConfirmEmployeeCode_TextChanged">
                                    </asp:TextBox>
                                    <asp:HiddenField ID="hdfConfirmEmployeeID" runat="server" />
                                </td>
                                <td colspan="4">
                                    <asp:TextBox ID="txtConfirmEmp" runat="server" BackColor="Bisque" AutoCompleteType="None"
                                        Width="337px" Style="color: Black; font-family: Times New Roman;" Enabled="false">
                                    </asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td valign="middle" colspan="2">
                                    <asp:Label ID="lblConfirmTimer" runat="server" Text="Confirm in:" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                </td>
                                <td colspan="3">
                                    <asp:Label ID="lblConfirmIn" runat="server" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                    &nbsp;&nbsp;
                            <asp:Label ID="lblSeconds" runat="server" Text="Second(s)" Style="color: Blue; font-family: Times New Roman;"></asp:Label>
                                </td>
                                <td align="right" colspan="3">&nbsp;&nbsp; 
                            <asp:Button ID="btnSave" runat="server" Text="Save" Width="100px" BackColor="Bisque"
                                OnClick="btnSave_Click" Style="font-size: medium;" ValidationGroup="SavingValidation"
                                CommandName="Save" Visible="false" />
                                    <asp:Button ID="btnClear" runat="server" Text="Cancel" BackColor="Bisque" Style="font-size: x-large; font-family: Times New Roman;"
                                        Width="100px" Height="30px" CommandName="Clear" OnClick="btnClear_click" />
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
                                    <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage" Style="font-family: Times New Roman;"></asp:Label>
                                    <asp:Image ID="imgLogo" runat="server" ImageUrl="~/Image/ThumsUp.jpg" Visible="false" 
                                        Width="35px" Height="25px" Style="font-size: medium;"/>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
                <td valign="top">
                    <asp:Label ID="lblRefresh" runat="server" Text="Click here to get latest Units:  " Visible="false"></asp:Label>
                    <asp:Button runat="server" ID="btnRefresh" Text="Refresh" OnClick="btnRefresh_Click" Width="100px" BackColor="Bisque" Visible="false"/>
                    <br />
                    <br />
                    <asp:GridView ID="grdProcessDetails" runat="server" AllowMultiRowEdit="false" Visible="false"
                        GridLines="Both" HeaderStyle-Wrap="true"
                        TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" Height="570px"
                        AutoGenerateColumns="false" AllowSorting="false" AllowPaging="false" ShowFooter="false" ExportSettings-ExportOnlyData="true"
                        ExportSettings-IgnorePaging="true">

                       <%-- <MasterTableView CommandItemDisplay="None" TableLayout="Auto" Width="100%">--%>
                            <Columns>
                                <asp:BoundField DataField="Employee" HeaderText="Employee"
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="50px"
                                    ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                     ItemStyle-HorizontalAlign="Left" />

                                <asp:BoundField DataField="Day1" HeaderText="Day1" 
                                    HeaderStyle-Font-Names="Times New Roman" ItemStyle-Font-Names="Times New Roman" HeaderStyle-Width="10px"
                                    ItemStyle-VerticalAlign="Middle"
                                    ItemStyle-HorizontalAlign="Center" />

                                <asp:BoundField DataField="Day2" HeaderText="Day2" 
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="10px"
                                    ItemStyle-Font-Names="Times New Roman" />

                                <asp:BoundField DataField="Day3" HeaderText="Day3"
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="10px"
                                    ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                     ItemStyle-HorizontalAlign="Center" />

                                <asp:BoundField DataField="Day4"  HeaderText="Day4"
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="10px"
                                    ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                     ItemStyle-HorizontalAlign="Center" />

                                <asp:BoundField DataField="Day5"  HeaderText="Day5"
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="10px"
                                    ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                    ItemStyle-HorizontalAlign="Center" />

                                <asp:BoundField DataField="Day6"  HeaderText="Day6"
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="30px"
                                    ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                     ItemStyle-HorizontalAlign="Center" />

                                <asp:BoundField DataField="NJ"  HeaderText="NJ"
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="10px"
                                    ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                     ItemStyle-HorizontalAlign="Center" />

                                <asp:BoundField DataField="NJless" HeaderText="NJLess"
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="20px"
                                    ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                    ItemStyle-HorizontalAlign="Center" />

                                <asp:BoundField DataField="OJ"  HeaderText="OJ"
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="10px"
                                    ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                    ItemStyle-HorizontalAlign="Center" />

                                <asp:BoundField DataField="SR" HeaderText="SR"
                                    HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="10px"
                                    ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                                    ItemStyle-HorizontalAlign="Center" />
                            </Columns>
                     <%--   </MasterTableView>--%>
                     <%--   <ClientSettings
                            AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true">
                            <Scrolling AllowScroll="true"
                                SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings
                                FocusKey="G" />
                        </ClientSettings>
                        <GroupingSettings
                            RetainGroupFootersVisibility="true" />--%>
                    </asp:GridView>
                </td>
            </tr>

        </table>


        <%-- <div  style="vertical-align:top; float:right;">
               <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_7"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                   <tr>
                   <td colspan="4">
            <asp:GridView ID="grdProcessDetails" runat="server" SkinID="Pages_Grid_ForExport_AutoColumn" AllowMultiRowEdit="false"
                GridLines="Both" HeaderStyle-Wrap="true" Height="50px"
                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                AutoGenerateColumns="false" AllowSorting="false" AllowPaging="false" ShowFooter="false" ExportSettings-ExportOnlyData="true"
                ExportSettings-IgnorePaging="true">
                <ExportSettings>
                    <Excel Format="Html"
                        FileExtension=".xls" />
                </ExportSettings>
                <MasterTableView CommandItemDisplay="None">
                    <Columns>
                        <asp:BoundField DataField="Employee" UniqueName="Employee" HeaderText="Employee"
                            HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="200px"
                            ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="Day1" HeaderText="Day1" DataType="System.String"
                            HeaderStyle-Font-Names="Times New Roman" ItemStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            NumericType="Number" AllowRounding="false" DataFormatString="{0:f0}" UniqueName="Day1" ItemStyle-VerticalAlign="Middle"
                            ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="Day2" HeaderText="Day2" DataType="System.String"
                            UniqueName="Day2" HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            ItemStyle-Font-Names="Times New Roman" ItemStyle-ForeColor="White" />

                        <asp:BoundField DataField="Day3" UniqueName="Day3" HeaderText="Day3"
                            HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="Day4" UniqueName="Day4" HeaderText="Day4"
                            HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="Day5" UniqueName="Day5" HeaderText="Day5"
                            HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="Day6" UniqueName="Day6" HeaderText="Day6"
                            HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="NJ" UniqueName="NJ" HeaderText="NJ"
                            HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="NJless" UniqueName="NJless" HeaderText="NJLess"
                            HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="OJ" UniqueName="OJ" HeaderText="OJ"
                            HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                        <asp:BoundField DataField="SR" UniqueName="SR" HeaderText="SR"
                            HeaderStyle-Font-Names="Times New Roman" HeaderStyle-Width="150px"
                            ItemStyle-Font-Names="Times New Roman" ReadOnly="true" Visible="true"
                            DataType="System.String" ItemStyle-HorizontalAlign="Center" />
                    </Columns>
                </MasterTableView>
                <ClientSettings
                    AllowKeyboardNavigation="true">
                    <Scrolling AllowScroll="true"
                        SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                        UseStaticHeaders="true" />
                    <KeyboardNavigationSettings
                        FocusKey="G" />
                </ClientSettings>
                <GroupingSettings
                    RetainGroupFootersVisibility="true" />
            </asp:GridView>
                       </td>
                       </tr>
                   </table>
        </div>--%>



        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
        </updatepanel>
</body>
</html>

