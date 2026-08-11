<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TDepartment_Review.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TDepartment_Review" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>


<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>


    <script type="text/javascript">

        //  setInterval(RefreshGrid, 30000); ///5 min

        function RefreshGrid() {
            var combo = $find("cmbDepartment");
            var cmbValue = combo.get_selectedItem().get_value();
            debugger;
            $.ajax({
                type: "POST",
                url: "pg_pp_TDepartment_INOUT1.aspx/RefreshGridAjax",
                data: JSON.stringify({ departmentID: cmbValue }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    // alert("Success");
                    debugger;
                    updateGrid(result.d);
                },
                failure: function () {
                    // alert("error");
                }
            });
        }

        function updateGrid(result) {
            debugger;
            var data = JSON.parse(result);
            var tableView = $find("grdDeptInOutDashboard").get_masterTableView();
            tableView.set_dataSource(data);
            tableView.dataBind();
        }

        function SetColor(varName, varColor) {
            $(document).ready(function () {
                debugger;
                if (varColor == "#2724C0") {
                    $("#" + varName).css("color", 'white');
                }
                $("#" + varName).css("background-color", varColor); //edit, body must be in quotes!
            });
        }
    </script>
    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">



            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                debugger;
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
                var varbtnSave = document.getElementById("btnSave");
                varbtnSave.disabled = true;

            }

            function Open_JobProgressDetail(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TProgressDetail.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }

            function OnResponseEnd_DI(sender, args) {

                var varbtnSave = document.getElementById("btnSave");
                varbtnSave.disabled = false;

            }


        </script>

    </telerik:RadScriptBlock>
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary {
            color: white;
            font-size: smaller;
        }

        .button-success {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: smaller;
        }

        .button-Confirm {
            background: rgb(102, 163, 255); /* this is a green */
            font-size: 12px;
        }

        .circle {
            width: 50px;
            height: 50px;
            border-radius: 50%;
            font-size: 15px;
            /*color: black;*/
            line-height: 50px;
            text-align: center;
            background-color: blue;
            font-weight: bold;
        }

            .circle a {
                color: white;
            }


        .circleTotal {
            width: 60px;
            height: 60px;
            border-radius: 50%;
            font-size: 30px;
            color: black;
            line-height: 60px;
            text-align: center;
            background: orange;
            font-weight: bold;
        }

        .circle_Extra {
            width: 50px;
            height: 50px;
            border-radius: 50%;
            font-size: 15px;
            color: #9C9C9C;
            line-height: 50px;
            text-align: center;
            background-color: blue;
            font-weight: bold;
        }
    </style>
</head>
<body>
    <form id="frmTDepartmentINOUT" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd_DI" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDepartment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDepartmentInOutReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentInOutReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdDeptInOutDashboard">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDeptInOutDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkSU">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkSU">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkM">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkT">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkW">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkTH">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkF">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkS">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkTotal">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlTDepartmentINOUT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>




        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DEPARTMENT IN/OUT MOVEMENT" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>

        <asp:Panel ID="pnlTDepartmentINOUT" runat="server">
            <table class="PanelTable" width="100%" border="0">


                <tr>
                    <td class="TD1_1"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                    <td class="TD_DI"></td>
                </tr>
                <tr style="display:none;">


                    <td style="width: 10%;" align="center">
                        <span><b>MON</b></span>
                        <div class="circle" id="M" runat="server">
                            <asp:LinkButton ID="lnkM" runat="server">0</asp:LinkButton>
                        </div>
                    </td>
                    <td style="width: 10%;" align="center">
                        <span><b>TUE</b></span>
                        <div class="circle" id="T" runat="server">
                            <asp:LinkButton ID="lnkT" runat="server">0</asp:LinkButton>
                        </div>
                    </td>
                    <td style="width: 10%;" align="center">
                        <span><b>WED</b></span>
                        <div class="circle" id="W" runat="server">
                            <asp:LinkButton ID="lnkW" runat="server">0</asp:LinkButton>
                        </div>
                    </td>
                    <td style="width: 10%;" align="center">
                        <span><b>THU</b></span>
                        <div class="circle" id="TH" runat="server">
                            <asp:LinkButton ID="lnkTH" runat="server">0</asp:LinkButton>
                        </div>
                    </td>
                    <td style="width: 10%;" align="center">
                        <span><b>FRI</b></span>
                        <div class="circle" id="F" runat="server">
                            <asp:LinkButton ID="lnkF" runat="server">0</asp:LinkButton>
                        </div>
                    </td>
                    <td style="width: 10%;" align="center">
                        <span><b>SAT</b></span>
                        <div class="circle" id="S" runat="server">
                            <asp:LinkButton ID="lnkS" runat="server" ForeColor="Blue">0</asp:LinkButton>
                        </div>
                    </td>
                    <td style="width: 10%;" align="center">
                        <span><b>SUN</b></span>
                        <div class="circle" id="SU" runat="server">
                            <asp:LinkButton ID="lnkSU" runat="server">0</asp:LinkButton>
                        </div>
                    </td>


                    <td style="width: 10%;" align="center">
                        <span><b>TOTAL</b></span>
                        <div class="circleTotal" id="dvTotal" runat="server">
                            <asp:LinkButton ID="lnkTotal" runat="server"></asp:LinkButton>
                        </div>

                    </td>


                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblDepartment" runat="server" Text="Dept" SkinID="RequiredField"></asp:Label>
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbType" runat="server" TabIndex="1" Visible="false">
                            <Items>
                                <telerik:RadComboBoxItem Value="0" Text="" />
                                <telerik:RadComboBoxItem Value="1" Text="In" Selected="true" />
                                <telerik:RadComboBoxItem Value="2" Text="Out" />
                            </Items>
                        </telerik:RadComboBox>
                    </td>
                    <td>

                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbDepartment" runat="server" TabIndex="2" AutoPostBack="true"
                            OnSelectedIndexChanged="cmbDepartment_SelectedIndexChanged" DropDownWidth="250px">
                        </telerik:RadComboBox>
                    </td>
                    <td >
                        <asp:Label ID="lblFromDate" runat="server" Text="From Date" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="2">
                        </telerik:RadDatePicker>
                    </td>
                    <td>
                        <asp:Label ID="lblToDate" runat="server" Text="To Date" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="3">
                        </telerik:RadDatePicker>
                    </td>
                    <td colspan="2" align="center">

                        <asp:Button ID="btnSave" CssClass="btn_TurGreen" runat="server" OnClick="btnSave_Click"
                            Text="Go" TabIndex="6" />
                    </td>

                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr >
                    <td colspan="12" valign="top">
                        <telerik:RadGrid ID="grdDeptInOutDashboard" runat="server" SkinID="Pages_Grid_Without_Height_DI"
                            TabIndex="-1" Height="510px" AllowMultiRowEdit="true"
                            AllowPaging="true" ExportSettings-ExportOnlyData="false"
                            AllowCustomPaging="false" PageSize="15"
                            OnPageIndexChanged="grdDeptInOutDashboard_PageIndexChanged"
                            OnNeedDataSource="grdDeptInOutDashboard_NeedDataSource"
                            OnPreRender="grdDeptInOutDashboard_PreRender"
                            ExportSettings-IgnorePaging="true">
                            <ExportSettings FileName="Dashboard">

                                <Excel Format="Html" FileExtension=".xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Bottom">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Imp. No"
                                        HeaderStyle-Font-Bold="false" DataType="System.String" HeaderStyle-Width="50px"
                                        ReadOnly="true" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black" />

                                    <telerik:GridBoundColumn DataField="RegDateTime" UniqueName="RegDateTime" HeaderText="IN Time" ItemStyle-ForeColor="Black"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="false"
                                        DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />

                                    <telerik:GridBoundColumn DataField="OUT Time" UniqueName="OUT Time" HeaderText="OUT Time" ItemStyle-ForeColor="Black"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px" HeaderStyle-Font-Bold="false"
                                        DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />

                                   


                                      <telerik:GridDateTimeColumn DataField="Age" UniqueName="Age" HeaderStyle-Font-Bold="false" HeaderStyle-VerticalAlign="Top"
                                        HeaderText="Ageing" ReadOnly="true" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:HH:mm}"
                                        PickerType="TimePicker" ItemStyle-ForeColor="Black">
                                    </telerik:GridDateTimeColumn>

                                    <telerik:GridBoundColumn DataField="Current Status" UniqueName="Current Status" HeaderText="IN/OUT" ItemStyle-ForeColor="Black"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="50px" HeaderStyle-Font-Bold="false"
                                        DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" />

                                    <telerik:GridBoundColumn DataField="AlternateNumber" UniqueName="AlternateNumber" HeaderText="Alt. No."
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Font-Bold="false"
                                        DataType="System.String" HeaderStyle-Width="70px" ReadOnly="true" Visible="false" ItemStyle-ForeColor="Black">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Bold="false" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" SortExpression="Product" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Design" UniqueName="Design" HeaderText="Design" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" SortExpression="Product" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="SelectedToothNumber" UniqueName="SelectedToothNumber" HeaderStyle-Font-Bold="false"
                                        HeaderText="Teeth No." ReadOnly="true" DataType="System.String" HeaderStyle-Width="70px" ItemStyle-ForeColor="Black"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderStyle-VerticalAlign="Top" />
                                    <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="34px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.String" ReadOnly="true" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>

                                    <%--  <telerik:GridBoundColumn DataField="PStatus" UniqueName="PStatus" HeaderText="Process Status" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                        DataType="System.String" ReadOnly="true" />--%>

                                    <telerik:GridTemplateColumn UniqueName="PStatus" HeaderText="Last Progress Detail" HeaderStyle-VerticalAlign="Top" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="250px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("PStatus")%>'
                                                OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>

                                            <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                                            <asp:HiddenField ID="ReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                            <asp:HiddenField ID="TransactionNumber" runat="server" Value='<%# Eval("TransactionNumber")%>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>


                                <%--    <telerik:GridBoundColumn DataField="RegDateTime" UniqueName="RegDateTime" HeaderText="IN Date Time" HeaderStyle-Font-Bold="false"
                                        HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="104px" ItemStyle-ForeColor="Black"
                                        DataType="System.String" ReadOnly="true" />--%>

                                    <telerik:GridBoundColumn DataField="DoneBy" UniqueName="DoneBy" HeaderText="Done By" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="80px" ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="GivenBy" UniqueName="GivenBy" HeaderText="Given By" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        HeaderStyle-Width="80px" ReadOnly="true" DataType="System.String" Visible="true" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="CDay" UniqueName="CDay" HeaderText="CDay" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Monday" UniqueName="Monday" HeaderText="Monday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Tuesday" UniqueName="Tuesday" HeaderText="Tuesday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Wednesday" UniqueName="Wednesday" HeaderText="Wednesday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Thursday" UniqueName="Thursday" HeaderText="Thursday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Friday" UniqueName="Friday" HeaderText="Friday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Saturday" UniqueName="Saturday" HeaderText="Saturday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Sunday" UniqueName="Sunday" HeaderText="Sunday" HeaderStyle-Font-Bold="false" ItemStyle-ForeColor="Black"
                                        DataType="System.String" Visible="false" HeaderStyle-VerticalAlign="Top">
                                    </telerik:GridBoundColumn>



                                </Columns>
                            </MasterTableView>


                        </telerik:RadGrid>
                    </td>
                </tr>


                

                <tr>
                    <td colspan="8">
                        <asp:Label ID="lblMessage" runat="server" Style="color: red; font: bold; font-size: large; font-family: 'Times New Roman'; animation: alternate-reverse;"></asp:Label>

                    </td>
                </tr>
            </table>
        </asp:Panel>



        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
