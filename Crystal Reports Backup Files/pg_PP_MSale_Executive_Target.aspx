<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_MSale_Executive_Target.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_PP_MSale_Executive_Target" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>


    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function IsNumeric(sender, evt, AllowDecimalPoint) {
                debugger;
                var keycode = (evt.which) ? evt.which : event.keyCode
                if ((keycode > 31 && keycode != 1586 && keycode != 46) && (keycode < 48 || keycode > 57))
                    event.returnValue = false;
                if (keycode == 46) {
                    if (sender.value.indexOf('.') != -1) {
                        event.returnValue = false;
                    }
                    if (AllowDecimalPoint == false) {
                        event.returnValue = false;
                    }
                }
                var input = document.getElementById('txtGrowth');
                input.addEventListener('change', function (e) {
                    var num = parseInt(this.value, 10),
                        min = 0,
                        max = 100;

                    if (isNaN(num)) {
                        this.value = "";
                        return;
                    }

                    this.value = Math.max(num, min);
                    this.value = Math.min(num, max);
                });
            }
            function Open_PCWT(varTargetID, varMonth, varYear, varAmount, varCalendarID, varMonthName, varSalePersonID, varPreviousCalendarID) {
                debugger;
                var oWnd = radopen("../Sales/pg_PP_MSalesZone_PCagetory_Target.aspx?TargetID=" + varTargetID + "&Month=" + varMonth + "&Year=" + varYear + "&Amount=" + varAmount + "&CalendarID=" + varCalendarID + "&MonthName=" + varMonthName + "&SalePersonID=" + varSalePersonID + "&PreviousCalendarID=" + varPreviousCalendarID, "RadWindow1");
                oWnd.Center();
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmHREmployeeMapping" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            EnablePageHeadUpdate="false" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="cmbSalesTargetType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbSalesTargetType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />                        
                        <telerik:AjaxUpdatedControl ControlID="lblEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbCalendar">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdEmployeeInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btncalculatesavetaget" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrowth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblsetSale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbPreviousCalendar" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDashboardCouponDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDashboardCouponDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="lnkbtnCurrentFinancialYearTarget">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDashboardCouponDetail" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="grdDashboardCoupon" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>



                <telerik:AjaxSetting AjaxControlID="btncalculatesavetaget">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrowth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="cmbPreviousCalendar" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PERFORMANCE BONUS DETAIL"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder">
            <asp:Panel ID="PnltextChange" runat="server">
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
                            <asp:Label ID="lblCalendar" runat="server" Text="Current Financial Year" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCalendar" runat="server" TabIndex="1" SkinID="Pages_Combo">
                            </telerik:RadComboBox>
                        </td>
                        <td colspan="1">
                            <asp:Label ID="Label3" runat="server" Text="Previous Financial Year" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbPreviousCalendar" runat="server" TabIndex="1" SkinID="Pages_Combo" Enabled="true">
                            </telerik:RadComboBox>
                        </td>
                        <td></td>
                        <td></td>
                        <td></td>

                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSalesTargetType" runat="server" Text="Target Type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbSalesTargetType" AutoPostBack="true" runat="server" TabIndex="1" SkinID="Pages_Combo" OnSelectedIndexChanged="cmbSalesTargetType_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEmployee" runat="server" Text="Sale Person" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtEmployeeCode" TabIndex="2" OnTextChanged="txtEmployeeCodeHeader_TextChanged"
                                AutoPostBack="true" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployee" runat="server" OnClick="imgbtnEmployee_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                        </td>
                        <td colspan="1">
                            <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="Pages_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>

                        <td>
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get detail" CssClass="btn_TurGreen"
                                TabIndex="3" ValidationGroup="GetDetailValidation" OnClick="btnGetDetail_Click" />
                        </td>
                    </tr>



                </table>
            </asp:Panel>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Sales Person Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label>
                </a>
            </h3>
            <asp:Panel ID="Panel1" runat="server">
                <table border="0">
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


                        <td>&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblsale" runat="server" Text="Prev. Fin. Year Sale"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblsetSale" runat="server" Text="0" Style="font-weight: bold;"></asp:Label>
                            &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;
                            <asp:Label ID="Label1" runat="server" Text="% Growth"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtGrowth" TabIndex="4" runat="server" SkinID="Pages_Text_Mid" Enabled="false"
                                onkeypress="return IsNumeric(this,event,true)"
                                EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Button ID="btncalculatesavetaget" runat="server" Text="Calculate & Save Target" CssClass="btn_TurGreen" Enabled="false"
                                TabIndex="5" ValidationGroup="GetDetailValidation" OnClick="btncalculatesavetaget_Click" />
                        </td>

                    </tr>
                </table>
            </asp:Panel>

            <div class="Control_Holder">
                <asp:Panel ID="pnlEmployeeInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdEmployeeInformation" runat="server" SkinID="Pages_Grid_Without_Height"
                                    Height="390px" OnPreRender="grdEmployeeInformation_PreRender" OnNeedDataSource="grdEmployeeInformation_NeedDataSource"
                                    OnItemCreated="grdEmployeeInformation_ItemCreated" OnItemDataBound="grdEmployeeInformation_ItemDataBound"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdEmployeeInformation_ItemCommand" ShowFooter="true">
                                    <MasterTableView TableLayout="Fixed" CommandItemDisplay="Top" Width="100%" GroupLoadMode="Client" ShowGroupFooter="true" HierarchyDefaultExpanded="false" GroupsDefaultExpanded="false">
                                        <CommandItemTemplate>
                                        </CommandItemTemplate>
                                        <Columns>

                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridNumericColumn DataField="TargetID" UniqueName="TargetID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="SaleID" UniqueName="SaleID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />

                                            <telerik:GridDropDownColumn DataField="Month" UniqueName="Month#"
                                                HeaderText="Month" HeaderStyle-Width="72px" DataType="System.Byte" ListTextField="Name"
                                                ListValueField="Month" DataSourceID="dsFromMonthID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridDropDownColumn DataField="Year" UniqueName="Year#"
                                                HeaderText="Year" HeaderStyle-Width="55px" DataType="System.Int32" ListTextField="Description"
                                                ListValueField="YearID" DataSourceID="dsFromYearID">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="LastFinancialYearTarget" UniqueName="LastFinancialYearTarget" HeaderText="Last Fin.Year Sale"
                                                DataFormatString="{0:#####0}" Aggregate="Sum" FooterText="Total: " ItemStyle-HorizontalAlign="Right"
                                                FooterStyle-HorizontalAlign="Right" FooterAggregateFormatString="{0:n}"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" />



                                            <telerik:GridBoundColumn DataField="CurrentFinancialYearTarget" UniqueName="CurrentFinancialYearTarget"
                                                HeaderText="Current Fin.Year Target" DataFormatString="{0:#####0}" Aggregate="Sum" FooterText="Total: "
                                                ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right" FooterAggregateFormatString="{0:n}"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" />


                                           <%-- <telerik:GridTemplateColumn HeaderStyle-Width="100px" HeaderText="Product Cagetory Wise Target" DataField="ProductCagetoryWiseTarget"
                                                UniqueName="ProductCagetoryWiseTarget" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                                <EditItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnPCWT" runat="server" ForeColor="Blue" Text="Click me" ToolTip="Product Cagetory Wise Target"
                                                        OnClick="lnkbtnPCWT_Click"></asp:LinkButton>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>--%>

                                            <telerik:GridBoundColumn DataField="Remark" runat="server" UniqueName="Remark"
                                                HeaderStyle-Font-Bold="false" HeaderText="Remark" HeaderStyle-Width="200px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="Modificationby" UniqueName="Modificationby" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="120px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="6" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="8" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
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


        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:SqlDataSource ID="dsFromMonthID" runat="server" OnInit="dsFromMonthID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsFromYearID" runat="server" OnInit="dsFromYearID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsToMonthID" runat="server" OnInit="dsToMonthID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsToYearID" runat="server" OnInit="dsToYearID_Init"></asp:SqlDataSource>
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    </form>
</body>
</html>
