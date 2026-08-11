<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_TOtherIncomeLossDetail.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_TOtherIncomeLossDetail" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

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



</head>
<body id="body1" runat="server">
    <form id="frmTOtherIncomeLossDetail" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager2" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOtherIncome" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOtherIncome" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOtherIncome" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOtherIncome" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOtherIncome" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdOtherIncome">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOtherIncome" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbTaxYear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlSearchCriteria" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOtherIncome" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlMessage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="tltpDataHistory" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="rdwinOpen" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="OTHER INCOME AND LOSS DETAILS"
                        SkinID="ScreenInformation" class="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSeactionHeader1" runat="server" Text="Search Criteria" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlSearchCriteria" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblTaxYear" runat="server" Text="Tax year" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbTaxYear" runat="server" SkinID="HR_Combo" AutoPostBack="true"
                                    OnSelectedIndexChanged="cmbTaxYear_SelectedIndexChanged">
                                </telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rqfTaxYear" runat="server" ControlToValidate="cmbTaxYear"
                                    Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblEmployeeCode" runat="server" Text="Employee"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtEmployeeCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                    OnTextChanged="txtEmployeeCode_OnTextChange" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgEmployee" runat="server" ImageUrl="../Image/Component_Search.png" />
                                <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployeeDescription" runat="server" SkinID="HR_Text_ReadOnly">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>&nbsp;
                            </td>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Details" OnClick="btnGetDetail_Click"
                                    CssClass="Button" ValidationGroup="SavingValidation" autopostback="True" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader3" runat="server" Text="Employee Application Details"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlOtherIncome" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdOtherIncome" runat="server" SkinID="HR_Grid_Without_Height"
                                    OnPreRender="grdOtherIncome_PreRender" OnNeedDataSource="grdOtherIncome_NeedDataSource"
                                    OnItemCreated="grdOtherIncome_ItemCreated" OnItemDataBound="grdOtherIncome_ItemDataBound"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdOtherIncome_ItemCommand"
                                    Height="270px">
                                    <MasterTableView Width="100%" EditMode="InPlace" CommandItemDisplay="None">
                                        <CommandItemTemplate>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="LinkButton2" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdOtherIncome)">
                                            </asp:LinkButton>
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
                                            <telerik:GridNumericColumn DataField="OtherIncomeLossID" UniqueName="OtherIncomeLossID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" HeaderText="OtherIncomeLossID"
                                                ItemStyle-HorizontalAlign="Right" />
                                            <telerik:GridNumericColumn DataField="TaxYearID" HeaderText="TaxYearID" UniqueName="TaxYearID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" ItemStyle-HorizontalAlign="Right" />
                                            <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID#" HeaderText="Employee ID"
                                                DataType="System.Int32" HeaderStyle-Width="150px" Visible="false" ItemStyle-HorizontalAlign="Right" />
                                            <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode@" HeaderText="Employee Code"
                                                HeaderStyle-Font-Bold="true" DataType="System.String" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee$" HeaderText="Employee"
                                                DataType="System.String" HeaderStyle-Width="250px" />
                                            <telerik:GridDropDownColumn DataField="SourceOfIncomeID" UniqueName="SourceOfIncomeID#"
                                                HeaderText="Source Of Income" DataType="System.Int32" HeaderStyle-Width="250px"
                                                DataSourceID="dsSourceOfIncomeID" ListTextField="Description" ListValueField="SourceOfIncomeID" />
                                            <%--<telerik:GridBoundColumn DataField="SourceOfIncome" UniqueName="SourceOfIncome" HeaderText="SourceOfIncome"
                                            DataType="System.String" HeaderStyle-Width="250px" Visible="false" /> --%>
                                            <telerik:GridNumericColumn DataField="AmountDeclared" UniqueName="AmountDeclared#"
                                                HeaderText="Amount Declared" NumericType="Number" DataType="System.Decimal" HeaderStyle-Width="150px"
                                                ItemStyle-HorizontalAlign="Right" />
                                            <%--<telerik:GridDropDownColumn DataField="StatusID" UniqueName="StatusID#" HeaderText="Status"
                                            DataType="System.Byte" HeaderStyle-Width="150px" DataSourceID="dsStatusID" ListTextField="Description"
                                            ListValueField="StatusID" />--%>
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                DataType="System.String" HeaderStyle-Width="500px" />
                                            <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org. Lang.)"
                                                DataType="System.String" HeaderStyle-Width="500px" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Width="250px" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modified By"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Width="250px" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                 HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" ReadOnly="true" HeaderStyle-Width="150px"
                                                ItemStyle-HorizontalAlign="Left" />
                                            <%-- <telerik:GridBoundColumn DataField="AuthorizedBy" UniqueName="AuthorizedBy" HeaderText="Authorized By"
                                            DataType="System.String" ReadOnly="true" HeaderStyle-Width="250px" />
                                        <telerik:GridBoundColumn DataField="AuthorizedDate" UniqueName="AuthorizedDate" HeaderText="Authorized On"
                                            DataType="System.String" ReadOnly="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" />
                                        <telerik:GridNumericColumn DataField="OldStatusID" UniqueName="OldStatusID" HeaderText="Old Status ID"
                                            DataType="System.Byte" HeaderStyle-Width="150px" Visible="false" ItemStyle-HorizontalAlign="Right" />--%>
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <%--<div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderOptionalLink" runat="server" Text="Optional Link" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnDocumentsRequired" runat="server">Documents Required</asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                 </div>
            </div>--%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <%-- <asp:Button ID="btnSearch" runat="server" Text="Search" CommandName="Search" CssClass="Operation_Button"
                        Width="50px" OnClick="btnSearch_Click" />--%>
                        <asp:Button ID="btnSave" runat="server" CommandName="Save" Text="Save" CssClass="Operation_Button"
                            Width="45px" OnClick="btnSave_Click" ValidationGroup="SavingValidation" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <%-------------------pnlmessage-------------------------------------------------%>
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
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%------------------------------------------tool tip------------------------------%>
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <tr>
                    <td class="TD1" align="right"></td>
                    <td class="TD2"></td>
                    <td class="TD3" align="right"></td>
                    <td class="TD4"></td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td>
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
        <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
            runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
            TargetControlID="lblScreenInformation" ContentScrolling="Auto">
            <table>
                <tr>
                    <td valign="middle">
                        <asp:Label ID="lblUserInformation" runat="server" Text="Other income and losses details."></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <%--------------------------------------tool tip ends here-----------------------------------------%>
        <asp:SqlDataSource ID="dsSourceOfIncomeID" runat="server" OnInit="dsSourceOfIncomeID_Init"></asp:SqlDataSource>
        <%--<asp:SqlDataSource ID="dsStatusID" runat="server" OnInit="dsStatusID_Init"></asp:SqlDataSource>--%>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
