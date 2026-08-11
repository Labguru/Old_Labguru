<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MQualityAssurance.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MQualityAssurance" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmQualityAssurance" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtProductcode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtImpressionno">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomercode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnProduct">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnImpressionno">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtncustomer">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlQualityAssurance" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="FEEDBACK"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlQualityAssurance" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <tr>
                            <td class="TD1_1">
                            </td>
                            <td class="TD1_2">
                            </td>
                            <td class="TD1_3">
                            </td>
                            <td class="TD1_4">
                            </td>
                            <td class="TD1_5">
                            </td>
                            <td class="TD1_6">
                            </td>
                            <td class="TD1_7">
                            </td>
                            <td class="TD1_8">
                            </td>
                        </tr>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomer" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomercode" runat="server" SkinID="Pages_Text_Mid" TabIndex="1"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtncustomer" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtncustomer_Click" />
                        </td>
                        <td colspan="2">
                            <asp:HiddenField ID="hdfcustomerid" runat="server" />
                            <telerik:RadTextBox ID="txtCustomer" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                         <td>
                            <asp:Label ID="lblDoctorcode" runat="server" Text="Doctor" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDoctorDescription" runat="server" SkinID="Pages_Text_Mid"
                                TabIndex="-1" ReadOnly="true" >
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPatient" runat="server" Text="Patient" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPatientDescription" runat="server" SkinID="Pages_Text_Mid"
                                TabIndex="-1" ReadOnly="true" Visible="false">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtImpressionno" runat="server" SkinID="Pages_Text_Mid" TabIndex="2"
                                AutoPostBack="true" OnTextChanged="txtImpressionno_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnImpressionno" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnImpression_Click" />
                            <asp:RequiredFieldValidator ID="rqfvImpressionNo" runat="server" ControlToValidate="txtImpressionno"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            <asp:HiddenField ID="hdfImpressionID" runat="server" />
                            <asp:HiddenField ID="hdfJobEntryReferenceID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblJobEntrydate" runat="server" Text="Job entry date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpJobEntrydate" Enabled="false" runat="server"
                                TabIndex="-1">
                            </telerik:RadDatePicker>
                        </td>
                       
                        <td>
                            <asp:Label ID="lblProduct" runat="server" Text="Product" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtProductcode" runat="server" SkinID="Pages_Text_Mid" TabIndex="3"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtProductcode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnProduct" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnProduct_Click" />
                        </td>
                        <td colspan="2">
                            <asp:HiddenField ID="hdfProductID" runat="server" />
                            <telerik:RadTextBox ID="txtProductDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblFeedbackDate" runat="server" Text="Feedback date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpFeedbackdate" runat="server" TabIndex="4">
                            </telerik:RadDatePicker>
                        </td>
                        <td valign="top">
                            <asp:Label ID="lblComments" runat="server" Text="Comments"></asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox ID="txtComments" runat="server" SkinID="Pages_Text_Remark" AutoCompleteType="Disabled" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <%-----------------------------------Detail Information---------------------------------%>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="Label3" runat="server" Text="Detail Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <asp:HiddenField ID="hdfIsTrueDelete" runat="server" />
            <br />
            <telerik:RadGrid ID="grdQualityAssurance" runat="server" AllowMultiRowEdit="true"
                AllowMultiRowSelection="true" OnNeedDataSource="grdQualityAssurance_NeedDataSource"
                OnItemDataBound="grdQualityAssurance_OnItemDataBound" OnPreRender="grdQualityAssurance_PreRender"
                SkinID="Pages_Grid_Without_Height_NoAddRow" Height="360px" TabIndex="5">
                <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                    <Columns>
                        <%--<telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                            ItemStyle-Width="50px" HeaderStyle-Width="40px" UniqueName="Select" ItemStyle-HorizontalAlign="Center" />--%>
                        <telerik:GridTemplateColumn DataField="Select" UniqueName="Select" HeaderStyle-Width="50px">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdQualityAssurance_ToggleRowSelection"
                                    AutoPostBack="True" Checked='<%#Eval("Select") %>' />
                            </ItemTemplate>
                            <HeaderTemplate>
                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdQualityAssurance_ToggleSelectedState"
                                    AutoPostBack="True" />
                            </HeaderTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                            Visible="false" ReadOnly="true" NumericType="Number" />
                        <telerik:GridNumericColumn DataField="QualityAssuranceID" UniqueName="QualityAssuranceID"
                            Visible="false" NumericType="Number" />
                        <telerik:GridNumericColumn DataField="FeedBackDetailID" UniqueName="FeedBackDetailID"
                            Visible="false" NumericType="Number" />
                        <telerik:GridBoundColumn DataField="QuestionTypeID" HeaderText="QuestionTypeID" DataType="System.String"
                            HeaderStyle-Width="200px" Visible="false" />
                        <telerik:GridBoundColumn DataField="Questions" UniqueName="Questions" HeaderText="Question"
                            DataType="System.String" HeaderStyle-Width="500px" ReadOnly="true" />
                        <telerik:GridCheckBoxColumn DataField="Compulsory" UniqueName="Compulsory" HeaderText="Compulsory"
                            DataType="System.Boolean" HeaderStyle-Width="65px" ReadOnly="true" ItemStyle-HorizontalAlign="Center">
                        </telerik:GridCheckBoxColumn>
                        <telerik:GridTemplateColumn UniqueName="DescriptiveAnswer" HeaderText="Preference"
                            HeaderStyle-Width="250px" DataType="System.String">
                            <ItemTemplate>
                                <telerik:RadComboBox ID="QuestionChoicesID" Visible="false" runat="server" Skin="PagesSkin"
                                    EnableEmbeddedSkins="false" Width="100%">
                                </telerik:RadComboBox>
                                <telerik:RadTextBox ID="DescriptiveAnswer" runat="server" Visible="false" Skin="PagesSkin"
                                    EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                </telerik:RadTextBox>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridBoundColumn DataField="DescriptiveAnswer1" UniqueName="DescriptiveAnswer1"
                            Visible="false" HeaderText="Preference (Org. lang.)" HeaderStyle-Width="200px"
                            ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="false" />
                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" Visible="false" />
                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" Visible="false"
                            ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>
    </div>
    <%-----------------------------------Detail Information---------------------------------%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        SkinID="Pages_Operation_Button" OnClick="btnSave_Click" CommandName="Save" ValidationGroup="SavingValidation"
                        TabIndex="22" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" SkinID="Pages_Operation_Button" CommandName="Search" OnClick="btnSearch_Click"
                        TabIndex="23" Visible="false" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" SkinID="Pages_Operation_Button" OnClick="btnClear_Click" CommandName="Cancel"
                        TabIndex="24" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" SkinID="Pages_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete"
                        TabIndex="25" Visible="false" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="Pages_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                        TabIndex="26" />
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
    <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text=""></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
