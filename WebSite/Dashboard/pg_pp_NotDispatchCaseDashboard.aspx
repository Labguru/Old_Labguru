<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_NotDispatchCaseDashboard.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_NotDispatchCaseDashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) ||
                    (eventArgs.EventTarget.indexOf("btnPrint") != -1)
                ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
    <script type="text/javascript">

        function CheckAll() {
            $(document).ready(function () {

                $('#cmbMonth_i0_chkSelectMonth').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbMonth_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbMonth_DropDown input').removeAttr("checked");
                    }
                });
            });
        }

    </script>

    <script type="text/javascript">

        function CheckAll() {
            $(document).ready(function () {
                $('#cmbSubHeader_i0_chkSelectHeader').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbSubHeader_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbSubHeader_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbArea_i0_chkSelectArea').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbArea_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbArea_DropDown input').removeAttr("checked");
                    }
                });
                //$('#cmbMonth_i0_chkSelectMonth').click(function (event) {  //on click 
                //    if (this.checked) { // check select status
                //        $('#cmbMonth_DropDown input').attr("checked", true);
                //    } else {
                //        $('#cmbMonth_DropDown input').removeAttr("checked");
                //    }
                //});
                $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbOU_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbOU_DropDown input').removeAttr("checked");
                    }
                });
            });
        }

    </script>
    <script type="text/javascript">

        function CheckAll() {
            $(document).ready(function () {
                $('#cmbSubHeader_i0_chkSelectHeader').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbSubHeader_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbSubHeader_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbArea_i0_chkSelectArea').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbArea_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbArea_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbMonth_i0_chkSelectMonth').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbMonth_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbMonth_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbOU_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbOU_DropDown input').removeAttr("checked");
                    }
                });
            });
        }

    </script>

</head>
<body>
    <form id="frmReceivedCasesDashboard" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerAnalysis" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnFromCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTeritory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbArea" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdNotDispatchCase">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdNotDispatchCase" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDigitalOrImportant">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdNotDispatchCase" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmbJobEntryLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdNotDispatchCase" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="NOT DISPATCH CASES" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlCustomerAnalysis" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>

                                <telerik:RadComboBox ID="cmbOU" runat="server" DropDownWidth="200px" TabIndex="1">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOU" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Withoutwidth" Width="145px" ID="txtCustomerCode"
                                    OnTextChanged="txtCustomerCode_TextChanged" runat="server" TabIndex="2" AutoPostBack="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnFromCustomerCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imbbtnFromCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth"
                                    Width="270px" ReadOnly="true" AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                        </tr>




                        <tr>
                            <td>
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="3">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblFilter" runat="server" Text="Filter" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDigitalOrImportant" runat="server">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text=" " />
                                        <telerik:RadComboBoxItem Value="1" Text="Prime Customer" />
                                        <telerik:RadComboBoxItem Value="2" Text="Digital Case" Visible="false" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblLocation" runat="server" Text="Location"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbJobEntryLocation" SkinID="Pages_Combo" TabIndex="16"
                                    runat="server">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" OnClick="btnGetDetail_Click" TabIndex="5" Text="Get Detail" />
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlDetail" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1_1"></td>
                    <td class="TD1_2"></td>
                    <td class="TD1_3"></td>
                    <td class="TD1_4"></td>
                    <td class="TD1_5"></td>
                    <td class="TD1_6"></td>
                </tr>
                <tr>
                    <td colspan="6">
                        <asp:Label ID="lblRecordCount" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Visible="false"></asp:Label>
                        <telerik:RadGrid ID="grdNotDispatchCase" runat="server"
                            AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                            SkinID="Pages_Grid_Without_Height_Export" Height="500px"
                            TabIndex="-1" HeaderStyle-BorderStyle="Solid"
                            AllowSorting="false" AllowCustomPaging="true" AutoGenerateColumns="false"
                            OnItemCreated="grdNotDispatchCase_ItemCreated"
                            ExportSettings-ExportOnlyData="true" OnPreRender="grdNotDispatchCase_PreRender">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Not Dispatched Case" IgnorePaging="true">
                                <Excel Format="Html" FileExtension="xls" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                GroupLoadMode="Client" ShowGroupFooter="true">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" TabIndex="6" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="OrganizationUnitDescription" UniqueName="OrganizationUnitDescription" HeaderText="Organization Unit" HeaderStyle-Width="200px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="true" />
                                    <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing" ReadOnly="true"
                                        HeaderStyle-Width="130px" ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" />
                                    <telerik:GridBoundColumn DataField="Imp No." UniqueName="Imp No." HeaderText="Impression No." HeaderStyle-Width="100px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="Imp. date" UniqueName="Imp. date" HeaderText="Imp. date" HeaderStyle-Width="100px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime"
                                        ReadOnly="true">
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode" HeaderText="Code" ReadOnly="true"
                                        HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer" ReadOnly="true"
                                        HeaderStyle-Width="200px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient" ReadOnly="true"
                                        HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="Due Date" UniqueName="Due Date" HeaderText="Due Date" ReadOnly="true"
                                        HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" />
                                    <telerik:GridBoundColumn DataField="Delivery Date" UniqueName="Delivery Date" HeaderText="Delivery Date" ReadOnly="true"
                                        HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" />

                                    <telerik:GridBoundColumn DataField="Area" UniqueName="Area" ReadOnly="true"
                                        HeaderText="Area" HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridBoundColumn DataField="Station" UniqueName="Station" ReadOnly="true"
                                        HeaderText="Station" DataType="System.String" HeaderStyle-Width="100px" />
                                    <telerik:GridBoundColumn DataField="City" UniqueName="City" ReadOnly="true"
                                        HeaderText="City" DataType="System.String" HeaderStyle-Width="100px" />
                                    <telerik:GridBoundColumn DataField="State" UniqueName="State" ReadOnly="true"
                                        HeaderText="State" DataType="System.String" HeaderStyle-Width="100px" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>

            </table>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Visible="false" Text="Export" CssClass="Operation_Button"
                            Width="45px" TabIndex="17" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="7" />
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
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    </form>
</body>
</html>
