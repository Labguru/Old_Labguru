<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_HR_MDeclaration_FormDetails.aspx.cs"
    Inherits="DentaSoft.HR.pg_HR_MDeclaration_FormDetails" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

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

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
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
<body id="body1" runat="server">
    <form id="frmHRIncomeTaxDetails" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            EnablePageHeadUpdate="false"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1" ClientEvents-OnRequestStart="gridRequestStart">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="TextBox" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="TextBox" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                
               
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="TextBox" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="TextBox" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="Label19" runat="server" SkinID="ScreenInformation" Text="DECLARATION FORM"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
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
                        <td></td>

                        <td>
                            <asp:Label ID="lblCalendar" runat="server" Text="Financial Year"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCalendar" runat="server" TabIndex="-1" SkinID="HR_Combo">
                            </telerik:RadComboBox>
                        </td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblEmployee" runat="server" Text="Employee" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode" TabIndex="1" OnTextChanged="txtEmployeeCodeHeader_TextChanged"
                                AutoPostBack="true" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployee" runat="server" OnClick="imgbtnEmployee_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>


                    </tr>


                </table>
            </asp:Panel>
        </div>
          <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Declaration Form details" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" ></asp:Label></a></h3>
        <div class="Control_Holder">
            <div class="Control_Holder">
                <asp:Panel ID="TextBox" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1"></td>
                        <td class="TD1_1"></td>
                        <td class="TD1_1"></td>
                        <td class="TD1_1"></td>
                        <td class="TD1_1"></td>
                        <td class="TD1_1"></td>
                        <td class="TD1_1"></td>
                        <td class="TD1_1"></td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="lblSessionTimeOut" runat="server" Text="(A) Sections 80C,80CCC,80CCD,80D :" SkinID="RequiredField"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                         <td></td> 
                        <td colspan="3">
                            <asp:Label ID="Label15" runat="server" Text="(a) Deductions in Respect Of Specified Investment / Savings  - 80C " ></asp:Label>
                        </td> 
                    </tr>
                    
                    <tr style="display:none;">
                        <td></td><td></td>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="1) Recognised Provident Fund"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtRecognisedProvidentFund" runat="server" SkinID="HR_Text_Mid" TabIndex="2" 
                                >
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                           &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="Label2" runat="server" Text="1) Life Insuranc Premium"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtLifeInsurancPremium" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="3"
                                   NumberFormat-DecimalDigits="2">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  <asp:Label ID="Label4" runat="server" Text="2) Pubilc Provident Fund"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtPubilcProvidentFund" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="4" NumberFormat-DecimalDigits="2" >
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>

                     <tr>
                        <td></td>
                        <td colspan="2">
                          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  <asp:Label ID="Label17" runat="server" Text="3) Housing Loan Principal"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtHousingLoanPrincipal" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="5" NumberFormat-DecimalDigits="2" >
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>


                     <tr>
                        <td></td>
                        <td colspan="2">
                          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  <asp:Label ID="Label18" runat="server" Text="4) Tuition Fee"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtTuitionFee" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="6" NumberFormat-DecimalDigits="2" >
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>

                     <tr>
                        <td></td>
                        <td colspan="2">
                          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  <asp:Label ID="Label20" runat="server" Text="5) Other Investment - 80 C"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtOtherInvestment80C" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="7" NumberFormat-DecimalDigits="2" >
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                     <tr>
                        <td></td>
                        <td colspan="2">
                          &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  <asp:Label ID="Label21" runat="server" Text="6) Medical Insurance Premium Paid"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtMedicalInsurancePremiumPaid" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="8" NumberFormat-DecimalDigits="2" >
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>



                    <tr style="display:none;">
                         <td></td> 
                        <td colspan="2">
                            <asp:Label ID="Label16" runat="server" Text="(b) Other Sections under Chapter VI-A" ></asp:Label>
                        </td> 

                         <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtOtherSectionsunderChapterVIA" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="5" NumberFormat-DecimalDigits="2" >
                            </telerik:RadNumericTextBox>
                        </td>

                    </tr>

                    <tr>
                        <td colspan="2">
                            <asp:Label ID="Label5" runat="server" Text="(B) Allowance to the extent exempt under section 10 :" SkinID="RequiredField"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="Label6" runat="server" Text="1) Conveyance Allowance"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtConveyanceallowance" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="9" NumberFormat-DecimalDigits="2">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="Label7" runat="server" Text="2) Medical Allowance"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtMedicalAllowance" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="10" NumberFormat-DecimalDigits="2">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="Label8" runat="server" Text="3) Leave Travel Allowance"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtLeaveTravelallowance" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="11" NumberFormat-DecimalDigits="2">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="Label9" runat="server" Text="4) Standard Allowance"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtStandardallowance" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="12" >
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>


                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="Label22" runat="server" Text="5) HRA Exemption"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtHRAExemption" runat="server" SkinID="HR_Tiny_TextBox" TabIndex="13" >
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>


                    <tr>
                        <td colspan="2">
                            <asp:Label ID="Label10" runat="server" Text="(C) Other Income :" SkinID="RequiredField"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="Label11" runat="server" Text="1) Income From House Property"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtIncomefromhouseproperty" runat="server" SkinID="HR_Tiny_TextBox_AllowNegativeValues"  TabIndex="14" NumberFormat-DecimalDigits="2">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="Label12" runat="server" Text="2) Income From Business And Profession"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtIncomefrombusinessandprofession" runat="server" SkinID="HR_Tiny_TextBox_AllowNegativeValues" TabIndex="14" NumberFormat-DecimalDigits="2" >
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="Label13" runat="server" Text="3) Income From Capital Gain"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtIncomefromcapitalgain" runat="server" SkinID="HR_Tiny_TextBox_AllowNegativeValues" TabIndex="15" NumberFormat-DecimalDigits="2">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="Label14" runat="server" Text="4) Income From Other Source"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadNumericTextBox ID="txtIncomefromothersource" runat="server" SkinID="HR_Tiny_TextBox_AllowNegativeValues" TabIndex="16" NumberFormat-DecimalDigits="2">
                            </telerik:RadNumericTextBox>
                        </td>
                    </tr>
                </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" ">
          


            <div class="Control_Holder">
                <div class="Control_Holder">
                     
                    <table class="OperationButton_Table" border="0">
                        <tr>
                            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                            </td>
                            <td align="right" valign="middle">
                                <asp:Panel ID="Panel2" runat="server">
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                        CommandName="Save" OnClick="btnSave_Click"
                                        TabIndex="17" />
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="18" />
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>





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
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
                  
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <tr>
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

        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
       
        <asp:Button runat="server" ID="btnSearchComponent" 
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    </form>
</body>
</html>
