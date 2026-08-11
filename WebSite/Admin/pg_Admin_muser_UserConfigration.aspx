<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_muser_UserConfigration.aspx.cs"
    Inherits="DentaSoft.Admin.pg_Admin_muser_UserConfigration" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmUserConfigration" runat="server" defaultbutton="btnrdwinClose">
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
                        <%--<telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlUserConfigrationAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlUserConfigrationInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="USER CONFIGRATION"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlUserConfigrationInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblUser" runat="server" Text="User" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtUserCode" runat="server" SkinID="Pages_Text_Mid"
                                    TabIndex="1" ReadOnly="true">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfUserID" runat="server" />
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtUser" runat="server" AutoCompleteType="Disabled" SkinID="Pages_Text_ReadOnly"
                                    TabIndex="-1" ReadOnly="true">
                                </telerik:RadTextBox>
                            </td>
                           
                        </tr>


                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="User Configration" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlUserConfigrationInfo" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD7"></td>
                            <td class="TD8"></td>
                        </tr>

                        <tr>
                         
                           <td colspan="1"></td>
                            <td>
                                <asp:CheckBox ID="chkAllowChargeRedoCase" runat="server" Text="No Warranty "
                                    TabIndex="-1" Enabled="true" />
                            </td>
                            <td colspan="2">
                                <asp:CheckBox ID="chkAllowChangePurchaseRate" runat="server" Text="Change rate on Puchase order and GR"
                                    TabIndex="-1" Enabled="true" />
                            </td>
                             <td>
                                <asp:Label ID="lblAccessType" runat="server" Text="Mobile App(Data Filter)"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbAccessType" runat="server" TabIndex="3">
                                </telerik:RadComboBox>
                            </td>
                             
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblUserSalary" runat="server" Text="Salary Range (Upto)" SkinID="RequiredField" ></asp:Label>
                                <img alt="" src="../Image/history2.png" id="imgSalaryDetails" runat="server" class="Screen_DataHistory_Image" />
                                </td>
                                <td>

                                   <%-- <telerik:RadNumericTextBox runat="server" AutoCompleteType="Disabled" ID="txtGrossSalaryAmount">

                                    </telerik:RadNumericTextBox>--%>
                                
                               <%-- <telerik:RadNumericTextBox  ID="txtGrossSalaryAmount" runat="server" SkinID="Pages_Text" 
                                     TabIndex="6" MinValue="0"  EnabledStyle-HorizontalAlign="Right"
                                    MaxValue="100" Enabled="false" DataType="System.Decimal" DataFormatString="{#:###.##}">
                                </telerik:RadNumericTextBox>--%>
                             
                                    <telerik:RadNumericTextBox ID="txtGrossSalary" runat="server" SkinID="Pages_Text_Mid_WithoutWidth" Width="142px"
                                        TabIndex="6"  EnabledStyle-HorizontalAlign="Right"
                                        DataType="System.Decimal" DataFormatString="{#:###.##}">

                                    </telerik:RadNumericTextBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkmapalldoctors" runat="server" Text="Map all Doctors"
                                    TabIndex="-1" Enabled="true" />
                            </td>
                             <td>

                            </td>
                            <td>
                                    <asp:Label ID="lblLocation" runat="server" Text="Location (Entry)">
                                    </asp:Label>
                                </td>
                                <td >
                                    <telerik:RadComboBox SkinID="Pages_Combo_Mid" ID="cmbLocation" runat="server" TabIndex="5">
                                    </telerik:RadComboBox>
                                </td>
                        </tr>
                        <tr>
                             <td>
                                 <asp:Label ID="lblOpenID" runat="server" Text="Open ID (Iscanpro)">
                                  </asp:Label>
                                </td>
                                <td>
                                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOpenID" runat="server"
                                        TabIndex="1" AutoCompleteType="Disabled">
                                    </telerik:RadTextBox>
                                </td>
                            <td colspan="2">
                                <asp:CheckBox ID="chkAllowDiscountChange" runat="server" Text="Allow Discount Change" TabIndex="-1" Enabled="true" />
                            </td>

                            <td>
                                <asp:Label ID="lblViewID" runat="server" Text="View ID (Implant)"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtViewID" runat="server" TabIndex="7" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>
        <%-----------------------------------------------operation buttons----------------------------------%>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td valign="middle" align="right">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="10" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel">
                <%--CssClass="SectionHeaderLabel"--%>
                    </asp:Label></a></h3>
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
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <%-- <tr>
                <td class="TD1" align="right">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td class="TD2">
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td class="TD3" align="right">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td class="TD4">
                    <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                </td>
            </tr>--%>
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

           <telerik:RadToolTip ID="tltpSalaryDetails" Position="TopLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="400px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgSalaryDetails" ContentScrolling="None">
            <table class="PanelTable">
               
                <tr>
                    <td align="left">
                        <b><asp:Label ID="Label1" runat="server" Text="User will be able to filter employee as per given salary 
                            range on below pages: Employee Salary Details, Pay Slip, Bonus & Leave Salary "></asp:Label></b>
                    </td>
                    
                </tr>
            </table>
        </telerik:RadToolTip>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvUser" runat="server" ControlToValidate="txtUserCode"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqvfvSalarylimit" runat="server" ControlToValidate="txtGrossSalary"
                SetFocusOnError="True" ValidationGroup="SavingValidation" ErrorMessage="Please Enter Salary Limit"></asp:RequiredFieldValidator>

        </asp:Panel>
    </form>
</body>
</html>
