<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MSalaryHead_CalculationValues.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MSalaryHead_CalculationValues" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function SendAndClose() {
                //var oWindow = GetRadWindow();
                //oWindow.Close();

                var oWindow = GetRadWindow();
                var arg = new Array(1);
                arg[0] = document.getElementById("hdfSoftwareSubComponentID").value;;
                oWindow.Close(arg);
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMSalaryHeadCalculationValues" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadCalculationValues" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSalaryHeadCalculationValues">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSalaryHeadCalculationValues" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SALARY HEAD CALCULATION VALUES" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <table class="PanelTable">

                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdSalaryHeadCalculationValues" runat="server" SkinID="HR_Grid_Without_Height" Height="398px"
                                OnPreRender="grdSalaryHeadCalculationValues_PreRender" OnNeedDataSource="grdSalaryHeadCalculationValues_NeedDataSource"
                                OnItemDataBound="grdSalaryHeadCalculationValues_ItemDataBound" OnItemCommand="grdSalaryHeadCalculationValues_ItemCommand"
                                OnItemCreated="grdSalaryHeadCalculationValues_ItemCreated">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdSalaryHeadCalculationValues)" TabIndex="6">
                                        </asp:LinkButton>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                            InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                        <telerik:GridNumericColumn DataField="CalculationValueID" UniqueName="CalculationValueID" HeaderText="CalculationValueID" Visible="false"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" HeaderStyle-Font-Bold="true">
                                        </telerik:GridNumericColumn>
                                        <%--<telerik:GridBoundColumn DataField="CalculationFieldName" UniqueName="CalculationFieldName#" HeaderText="Field Name" 
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.string" HeaderStyle-Font-Bold ="true"/>--%>

                                        <telerik:GridDropDownColumn DataField="CalculationFieldNameID" UniqueName="CalculationFieldNameID#"
                                            HeaderText="Field Name" DataType="System.Byte" HeaderStyle-Width="100px"
                                            DataSourceID="dsCalculationFields" ListTextField="Description" ListValueField="CalculationFieldID"
                                            HeaderStyle-Font-Bold="true">
                                        </telerik:GridDropDownColumn>

                                        <telerik:GridBoundColumn DataField="CalculationFieldName" UniqueName="CalculationFieldName$" HeaderText="Field Name"  Visible="false"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.string" HeaderStyle-Font-Bold ="true"/>

                                        <telerik:GridNumericColumn DataField="CalculationValue" UniqueName="CalculationValue" HeaderText="Value" Visible="true" 
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="true" DataType="System.Decimal"
                                            DataFormatString="{0:#####0.00}">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataField="CalculationValueInPer" UniqueName="CalculationValueInPer" HeaderText="Value (%)" Visible="true" NumericType="Percent"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" HeaderStyle-Font-Bold="true"
                                            DataFormatString="{0:#####0.00}">
                                        </telerik:GridNumericColumn>

                                          <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                        HeaderStyle-Width="300px" DataType="System.String" />

                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true" />

                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            HeaderStyle-Width="150px" DataType="System.DateTime" ReadOnly="true" />

                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            HeaderStyle-Width="100px" ReadOnly="true" DataType="System.String" Visible="false" />

                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            HeaderStyle-Width="150px" ReadOnly="true" DataType="System.DateTime" Visible="false" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="center" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="52" />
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
                            <asp:ValidationSummary ID="vSummary" runat="server"
                                SkinID="DentaSoft_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <%--   <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />--%>
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <%--  <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />--%>
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:SqlDataSource ID="dsCalculationFields" runat="server" OnInit="dsCalculationFields_Init"></asp:SqlDataSource>
        <asp:Panel ID="pnlRQFV" runat="server">
            <%-- <asp:RequiredFieldValidator ID="rqfvCustomer" runat="server" ControlToValidate="cmbCustomer"
                Display="None" ErrorMessage="Please select Customer." SetFocusOnError="True" ValidationGroup="SavingValidationGetDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefCustomer" runat="server" ControlToValidate="cmbRefCustomer"
                Display="None" ErrorMessage="Please Select Ref. Customer." SetFocusOnError="True" ValidationGroup="SavingValidationGetDetail"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>


