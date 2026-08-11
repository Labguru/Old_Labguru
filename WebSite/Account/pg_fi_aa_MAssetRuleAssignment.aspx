<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_aa_MAssetRuleAssignment.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_aa_MAssetRuleAssignment" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

     <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
 
</head>
<body id="body1" runat="server">
    <form id="frmMAssetRuleAssignment" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ASSET RULE ASSIGNMENT"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD5">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDepreciationCategoryCode" runat="server" Text=" Dep. category"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDepreciationCategoryCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="True" OnTextChanged="txtDepreciationCategoryCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDepreciationCategoryCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfDepreciationCategoryID" runat="server" />
                            <asp:RequiredFieldValidator ID="rqfvDepreciationCategoryCode" runat="server" ControlToValidate="txtDepreciationCategoryCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDepreciationCategoryDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvDepreciationCategoryDescription" runat="server"
                                ControlToValidate="txtDepreciationCategoryDescription" Display="None" ErrorMessage="*"
                                SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Asset Rule Assignment Detail"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdAssetRuleAssignmentDetail" runat="server" SkinID="Finance_Grid"
                                OnNeedDataSource="grdAssetRuleAssignmentDetail_NeedDataSource" OnItemCreated="grdAssetRuleAssignmentDetail_ItemCreated"
                                OnItemDataBound="grdAssetRuleAssignmentDetail_ItemDataBound" 
                                OnItemCommand="grdAssetRuleAssignmentDetail_ItemCommand" OnPreRender="grdAssetRuleAssignmentDetail_PreRender">
                                <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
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
                                        <telerik:GridBoundColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="Sr. No."
                                            DataType="System.Int16" HeaderStyle-Width="75px" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="DepreciationRulesID" UniqueName="DepreciationRulesID#"
                                            HeaderStyle-Width="150px" HeaderText="DepreciationRulesID" NumericType="Number"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="DepreciationRulesCode" UniqueName="DepreciationRulesCode"
                                            HeaderStyle-Width="150px" HeaderText="Depreciation Rule Code" />
                                        <telerik:GridBoundColumn DataField="DepreciationRules" UniqueName="DepreciationRules"
                                            HeaderStyle-Width="250px" HeaderText="Depreciation Rule" />
                                        <telerik:GridDateTimeColumn DataField="EffectiveDate" UniqueName="EffectiveDate"
                                            HeaderStyle-Width="150px" HeaderText="Effective Date" />
                                        <telerik:GridDateTimeColumn DataField="ExpiryDate" UniqueName="ExpiryDate" HeaderStyle-Width="150px"
                                            HeaderText="Expiry Date" />
                                        <telerik:GridBoundColumn DataField="Remark" HeaderStyle-Width="500px" UniqueName="Remark"
                                            HeaderText="Remark" />
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderStyle-Width="500px"
                                            HeaderText="Remark [Org. Lang.]" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" ReadOnly="true" HeaderStyle-Width="250px"
                                            HeaderText="Created By" />
                                        <telerik:GridBoundColumn DataField="CreationDate" HeaderStyle-Width="250px"
                                             HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  />
                                        <telerik:GridBoundColumn DataField="ModifyBy" ReadOnly="true" HeaderStyle-Width="250px"
                                            HeaderText="Modify By" />
                                        <telerik:GridBoundColumn DataField="ModificationDate"  HeaderStyle-Width="150px"
                                             HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  />
                                        <telerik:GridNumericColumn DataField="AssetRuleAssignmentID" UniqueName="AssetRuleAssignmentID"
                                            HeaderStyle-Width="150px" HeaderText="AssetRuleAssignmentID" NumericType="Number"
                                            ReadOnly="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:ImageButton ID="imgbtnLanguageSetting" runat="server" ImageUrl="../Image/language.bmp"
                                    OnClientClick="Open_Language_Setting_Window();" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" onclick="btnClear_Click" CommandName="Clear" />
                        <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                    <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <table class="PanelTable">
                <tr>
                    <td>
                        <asp:Label ID="lblMessage" runat="server" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                    </td>
                </tr>
            </table>
        </div>
    </telerik:RadAjaxPanel>
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Asset Rule Assignment"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    </form>
</body>
</html>
