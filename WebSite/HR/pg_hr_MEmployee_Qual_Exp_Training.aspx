<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MEmployee_Qual_Exp_Training.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MEmployee_Qual_Exp_Training" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frm_hr_MEmployee_Qual_Exp_Training" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSearchCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagedetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabdetails" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdQualification">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQualification" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdWorkExp">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdWorkExp" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdTrainingAttended">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdTrainingAttended" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="QUALIFICATION, WORK EXPERIENCE, TRAINING DETAILS"
                    CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/HR_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <asp:Panel ID="pnlEmployeeDetail" runat="server">
            <table class="PanelTable">
                <tr>
                    <td class="TD1">
                    </td>
                    <td class="TD3">
                    </td>
                    <td class="TD4">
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
                        <asp:Label ID="lblEmployeeCodeCap" runat="server" Text="Employee" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                            OnTextChanged="txtCode_TextChanged" AutoCompleteType="Disabled" TabIndex="1">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnSearchCode_Click" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="HR_Text_ReadOnly"
                            AutoCompleteType="Disabled">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <telerik:RadTabStrip ID="rdtabdetails" runat="server" MultiPageID="rdmulpagedetails"
                SkinID="HR_RadTabStrip" SelectedIndex="0">
                <Tabs>
                    <telerik:RadTab Text="Qualification Detail" PageViewID="pgvQualification" TabIndex="2">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Work Experience Detail" PageViewID="pgvWorkExp" TabIndex="4">
                    </telerik:RadTab>
                    <telerik:RadTab Text="Training Detail" PageViewID="pgvTrainingDetail" TabIndex="6">
                    </telerik:RadTab>
                </Tabs>
            </telerik:RadTabStrip>
            <telerik:RadMultiPage ID="rdmulpagedetails" runat="server" SelectedIndex="0" Height="350px">
                <telerik:RadPageView ID="pgvQualification" runat="server" SkinID="HR_RadPageView_Without_Border">
                    <telerik:RadGrid ID="grdQualification" runat="server" SkinID="HR_Grid_Without_Height"
                        OnPreRender="grdQualification_PreRender" OnNeedDataSource="grdQualification_NeedDataSource"
                        ClientSettings-Scrolling-SaveScrollPosition="false" OnItemDataBound="grdQualification_ItemDataBound"
                        OnItemCommand="grdQualification_ItemCommand" OnItemCreated="grdQualification_ItemCreated"
                        Height="340px">
                        <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                            <%--   <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdQualification)" TabIndex="3">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblFixedColumnText" Text="Selected Qualification : " runat="server"
                                    SkinID="No_Skin"></asp:Label>
                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                            </CommandItemTemplate>
                          --%>
                            <CommandItemTemplate>
                                <table id="tblCommandItem" runat="server">
                                    <tr>
                                        <td>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdQualification)" TabIndex="3">
                                            </asp:LinkButton>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="lblFixedColumnText" Text="Selected Qualification : " runat="server"
                                                SkinID="NoSkin"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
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
                                <telerik:GridNumericColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true"
                                    HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" NumericType="Number" Visible="false" />
                                <telerik:GridNumericColumn DataField="QualificationID" UniqueName="QualificationID"
                                    Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="QualificationUserDefineTypeID" UniqueName="QualificationUserDefineTypeID#"
                                    Visible="false" NumericType="Number" />
                                <telerik:GridBoundColumn DataField="QualificationUserDefineTypeCode" UniqueName="QualificationUserDefineTypeCode@"
                                    HeaderText="Qualification Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="QualificationUserDefineType" UniqueName="QualificationUserDefineType$"
                                    HeaderText="Qualification" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridNumericColumn DataField="InstitutionUserDefineTypeID" UniqueName="InstitutionUserDefineTypeID"
                                    Visible="false" NumericType="Number" />
                                <telerik:GridBoundColumn DataField="InstitutionUserDefineTypeCode" UniqueName="InstitutionUserDefineTypeCode@"
                                    HeaderText="Institution Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="InstitutionUserDefineType" UniqueName="InstitutionUserDefineType"
                                    HeaderText="Institution" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridDropDownColumn DataField="QualificationNatureID" UniqueName="QualificationNatureID"
                                    HeaderText="Qualification Nature" HeaderStyle-Width="200px" DataType="System.Byte"
                                    ListTextField="Description" ListValueField="QualificationNatureID" DataSourceID="dsQualificationNature">
                                </telerik:GridDropDownColumn>
                                <telerik:GridNumericColumn DataField="Percentage" UniqueName="Percentage" HeaderText="Percentage"
                                    DataType="System.Decimal" HeaderStyle-Width="150px" NumericType="Percent" ItemStyle-HorizontalAlign="Right"
                                    ItemStyle-VerticalAlign="Middle" />
                                <telerik:GridDropDownColumn DataField="QualificationClassID" UniqueName="QualificationClassID"
                                    HeaderText="Qualification Class" HeaderStyle-Width="200px" DataType="System.Byte"
                                    ListTextField="Description" ListValueField="QualificationClassID" DataSourceID="dsQualificationClass">
                                </telerik:GridDropDownColumn>
                                <telerik:GridDateTimeColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="FromDate" UniqueName="FromDate"
                                    HeaderText="From Date" DataType="System.DateTime" HeaderStyle-Width="150px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridDateTimeColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="ToDate" UniqueName="ToDate"
                                    HeaderText="To Date" DataType="System.DateTime" HeaderStyle-Width="150px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org. Lang.)"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridTemplateColumn UniqueName="Language" HeaderText="Lang.." HeaderStyle-Width="100px"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <EditItemTemplate>
                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridNumericColumn DataField="QualificationUserDefineTypeID_Old" UniqueName="QualificationUserDefineTypeID_Old"
                                    Visible="false" NumericType="Number" />
                                <telerik:GridNumericColumn DataField="InstitutionUserDefineTypeID_Old" UniqueName="InstitutionUserDefineTypeID_Old"
                                    Visible="false" NumericType="Number" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvWorkExp" runat="server" SkinID="HR_RadPageView_Without_Border">
                    <telerik:RadGrid ID="grdWorkExp" runat="server" OnPreRender="grdWorkExp_PreRender"
                        SkinID="HR_Grid_Without_Height" OnNeedDataSource="grdWorkExp_NeedDataSource"
                        OnItemDataBound="grdWorkExp_ItemDataBound" OnItemCommand="grdWorkExp_ItemCommand"
                        ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCreated="grdWorkExp_ItemCreated"
                        Height="340px">
                        <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                            <%--  <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdWorkExp)" TabIndex="5">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblFixedColumnText" Text="Selected Organization : " runat="server"
                                    SkinID="No_Skin"></asp:Label>
                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                            </CommandItemTemplate>
                            --%>
                            <CommandItemTemplate>
                                <table id="tblCommandItem" runat="server">
                                    <tr>
                                        <td>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdWorkExp)" TabIndex="5">
                                            </asp:LinkButton>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="lblFixedColumnText" Text="Selected Organization : " runat="server"
                                                SkinID="NoSkin"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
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
                                <telerik:GridNumericColumn DataField="SerialNo" UniqueName="SerialNo" ReadOnly="true"
                                    HeaderText="Sr.No." DataType="System.Int16" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle" NumericType="Number" Visible="false" />
                                <telerik:GridNumericColumn DataField="WorkExperienceID" UniqueName="WorkExperienceID"
                                    Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="Organization" UniqueName="Organization#" HeaderText="Organization"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="Organization1" UniqueName="Organization1" HeaderText="Organization(Org. Lang.)"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridDateTimeColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="FromDate" UniqueName="FromDate#"
                                    HeaderText="From Date" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridDateTimeColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="ToDate" UniqueName="ToDate#"
                                    HeaderText="To Date" HeaderStyle-Font-Bold="true" DataType="System.DateTime"
                                    HeaderStyle-Width="150px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridNumericColumn DataField="IndustryTypeUserDefineTypeID" UniqueName="IndustryTypeUserDefineTypeID"
                                    Visible="false" DataType="System.Int32" NumericType="Number" />
                                <telerik:GridBoundColumn DataField="IndustryTypeUserDefineTypeCode" UniqueName="IndustryTypeUserDefineTypeCode@"
                                    HeaderText="Industry Type Code" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="IndustryTypeUserDefineType" UniqueName="IndustryTypeUserDefineType"
                                    HeaderText="Industry Type" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridNumericColumn DataField="GrossAnnualRemuneration" UniqueName="GrossAnnualRemuneration"
                                    HeaderText="Gross Annual Remuneration" DataType="System.Decimal" HeaderStyle-Width="200px"
                                    NumericType="Number" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle" />
                                <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID" HeaderText="Currency"
                                    HeaderStyle-Width="200px" DataType="System.Byte" ListTextField="Description"
                                    ListValueField="CurrencyID" DataSourceID="dsCurrency">
                                </telerik:GridDropDownColumn>
                                <telerik:GridBoundColumn DataField="ReasonForChange" UniqueName="ReasonForChange"
                                    HeaderText="Reason For Change" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                <telerik:GridBoundColumn DataField="ReasonForChange1" UniqueName="ReasonForChange1"
                                    HeaderText="Reason For Change(Org. Lang.)" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />
                                <telerik:GridTemplateColumn UniqueName="Language" HeaderText="Lang.." HeaderStyle-Width="100px"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <EditItemTemplate>
                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                                <telerik:GridNumericColumn DataField="IndustryTypeUserDefineTypeID_Old" UniqueName="IndustryTypeUserDefineTypeID_Old"
                                    Visible="false" DataType="System.Int32" NumericType="Number" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
                <telerik:RadPageView ID="pgvTrainingDetail" runat="server" SkinID="HR_RadPageView_Without_Border">
                    <telerik:RadGrid ID="grdTrainingAttended" runat="server" OnPreRender="grdTrainingAttended_PreRender"
                        OnNeedDataSource="grdTrainingAttended_NeedDataSource" SkinID="HR_Grid_Without_Height"
                        ClientSettings-Scrolling-SaveScrollPosition="false" OnItemDataBound="grdTrainingAttended_ItemDataBound"
                        OnItemCommand="grdTrainingAttended_ItemCommand" Height="340px">
                        <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                            <%-- <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                    onkeydown="AddNewRow(grdTrainingAttended)" TabIndex="7">
                                </asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblFixedColumnText" Text="Selected training : " runat="server" SkinID="No_Skin"></asp:Label>
                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                            </CommandItemTemplate>--%>
                            <CommandItemTemplate>
                                <table id="tblCommandItem" runat="server">
                                    <tr>
                                        <td>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        </td>
                                        <td>
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdTrainingAttended)" TabIndex="7">
                                            </asp:LinkButton>
                                        </td>
                                        <td>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:Label ID="lblFixedColumnText" Text="Selected training : " runat="server" SkinID="No_Skin"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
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
                                <telerik:GridNumericColumn DataField="TrainingDetailID" UniqueName="TrainingDetailID"
                                    Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />
                                <telerik:GridBoundColumn DataField="TrainingName" UniqueName="TrainingName#" HeaderText="Training Name"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="TrainingName1" UniqueName="TrainingName1" HeaderText="Training Name(Org. Lang.)"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="Location" UniqueName="Location" HeaderText="Location"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Location1" UniqueName="Location1" HeaderText="Location(Org. Lang.)"
                                    HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridBoundColumn DataField="Comments" UniqueName="Comments" HeaderText="Comments"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Comments1" UniqueName="Comments1" HeaderText="Comments(Org. Lang.)"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridDateTimeColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="FromDate" UniqueName="FromDate"
                                    HeaderText="From Date" DataType="System.DateTime" HeaderStyle-Width="150px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridDateTimeColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="ToDate" UniqueName="ToDate"
                                    HeaderText="To Date" DataType="System.DateTime" HeaderStyle-Width="150px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />
                                <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org. Lang.)"
                                    HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" Visible="false" />
                                <telerik:GridTemplateColumn UniqueName="Language" HeaderText="Lang.." HeaderStyle-Width="100px"
                                    ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    <EditItemTemplate>
                                        <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="~/Image/Language.gif" />
                                    </EditItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadPageView>
            </telerik:RadMultiPage>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        SkinID="HR_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                        CommandName="Save" TabIndex="8" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" SkinID="HR_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete"
                        TabIndex="9" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="HR_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                        TabIndex="10" />
                    <%-- <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="11" />--%>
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
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="MetaCube_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:HiddenField ID="hdfFixedColumnText2" runat="server" Value="1" />
    <asp:HiddenField ID="hdfFixedColumnText3" runat="server" Value="1" />
    <asp:SqlDataSource ID="dsQualificationNature" runat="server" OnInit="dsQualificationNature_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dsQualificationClass" runat="server" OnInit="dsQualificationClass_Init">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="dsCurrency" runat="server" OnInit="dsCurrency_Init"></asp:SqlDataSource>
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
