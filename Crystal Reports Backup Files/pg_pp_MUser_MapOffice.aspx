<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MUser_MapOffice.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MUser_MapOffice" Theme="DentaSoftSkin"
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
            function CheckAll() {
                $(document).ready(function () {
                    $('#cmbBranchDoctors_i0_chkSelectHeader').click(function (event) {  //on click 
                        $('#cmbBranchDoctors_ClientState').val("");
                        $('#cmbBranchDoctors_Input').val('');
                        if (this.checked) { // check select status
                            $('#cmbBranchDoctors_Input input').attr("checked", true);
                        } else {
                            $('#cmbBranchDoctors_Input input').removeAttr("checked");
                        }
                    });
                });
            }
            function clearcmbtext() {
                $('#cmbBranchDoctors_Input').val('');
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMCustAddAdditionalInfo" runat="server" defaultbutton="btnrdwinClose">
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
                       <%--  <telerik:AjaxUpdatedControl ControlID="tltpBranchDoctors" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAddAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerMappingInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAddAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerMappingInfo" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAddAdditionalInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAddAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="tltpBranchDoctors" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdCustomerMappingInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerMappingInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                  <telerik:AjaxSetting AjaxControlID="lnkbtnDoctorsMap">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbBranchDoctors" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="MAPPING OFFICE" SkinID="ScreenInformation"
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
                <table class="PanelTable">

                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdAddAdditionalInformation" runat="server" SkinID="Pages_Grid_Without_Height" Height="398px"
                                OnPreRender="grdAddAdditionalInformation_PreRender" OnNeedDataSource="grdAddAdditionalInformation_NeedDataSource"
                                OnItemDataBound="grdAddAdditionalInformation_ItemDataBound" OnItemCommand="grdAddAdditionalInformation_ItemCommand"
                                OnItemCreated="grdAddAdditionalInformation_ItemCreated">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdAddAdditionalInformation)" TabIndex="6">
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

                                        <telerik:GridNumericColumn DataField="BranchMappingID" UniqueName="BranchMappingID" HeaderText="BranchMappingID" Visible="false"
                                            HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.Int32" HeaderStyle-Font-Bold="true">
                                        </telerik:GridNumericColumn>

                                        <telerik:gridnumericcolumn datafield="BranchID" uniquename="BranchID#" visible="false"
                                            numerictype="number" />
                                      <%--  <telerik:GridBoundColumn DataField="BranchID" UniqueName="BranchID" HeaderText="BranchID"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="false" />--%>
                                        <telerik:GridBoundColumn DataField="BranchCode" UniqueName="BranchCode@" HeaderText="Branch Code"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Top"
                                            DataType="System.String" />

                                        <telerik:GridBoundColumn DataField="Branch" UniqueName="Branch$$" HeaderText="Branch"
                                            HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Top"
                                            DataType="System.String" />

                                        <telerik:GridDropDownColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID#"
                                            HeaderText="Organization Unit" HeaderStyle-Width="160px" DataType="System.Int32"
                                            ListTextField="Description" ListValueField="OrganizationUnitID" DataSourceID="dsOrganizationUnit"
                                            HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Left">
                                        </telerik:GridDropDownColumn>

                                        <telerik:GridCheckBoxColumn DataField="IsDefault" UniqueName="IsDefault" HeaderText="Is Default"
                                            HeaderStyle-Width="90px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridCheckBoxColumn>

                                        <telerik:GridDropDownColumn DataField="PageGroupPortalID" UniqueName="PageGroupPortalID#" HeaderText="Page Group (Portal)"
                                            HeaderStyle-Width="150px" HeaderStyle-Font-Bold="true" DataType="System.String"
                                            ListTextField="Description" ListValueField="PageGroupID" DataSourceID="dsPortal">
                                        </telerik:GridDropDownColumn>

                                        <telerik:GridDropDownColumn DataField="PageGroupMobileID" UniqueName="PageGroupMobileID" HeaderText="Page Group (Mobile)"
                                            HeaderStyle-Width="150px" HeaderStyle-Font-Bold="false" DataType="System.String"
                                            ListTextField="Description" ListValueField="PageGroupID" DataSourceID="dsMobile">
                                        </telerik:GridDropDownColumn>

                                         <telerik:GridTemplateColumn UniqueName="DoctorsMap" HeaderText="Map Doctors" HeaderStyle-Width="75px"
                                                SortExpression="DoctorsMap" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnDoctorsMap" runat="server" Text="MapDoctors"
                                                        OnClick="lnkbtnDoctorsMap_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark" ItemStyle-Wrap="true"
                                            HeaderStyle-Width="300px" ItemStyle-VerticalAlign="Middle" DataType="System.string" HeaderStyle-Font-Bold="true" />

                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true" />

                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            HeaderStyle-Width="150px" DataType="System.DateTime" ReadOnly="true" />

                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            HeaderStyle-Width="100px" ReadOnly="true" DataType="System.String" Visible="false" />

                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            HeaderStyle-Width="150px" ReadOnly="true" DataType="System.DateTime" Visible="false" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdCustomerMappingInfo" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                AllowMultiRowEdit="true" OnPreRender="grdCustomerMappingInfo_PreRender" OnNeedDataSource="grdCustomerMappingInfo_NeedDataSource"
                                OnItemCreated="grdCustomerMappingInfo_ItemCreated" OnItemDataBound="grdCustomerMappingInfo_ItemDataBound"
                                Height="300px" TabIndex="8">
                                <MasterTableView EditMode="InPlace" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                    <Columns>
                                        <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                            ItemStyle-Width="50px" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle" UniqueName="Select" HeaderStyle-Font-Bold="true" />

                                        <telerik:GridNumericColumn DataField="RoleMappingID" HeaderText="RoleMappingID"
                                            UniqueName="RoleMappingID" Visible="false" NumericType="Number" DataType="System.Int32" />

                                        <telerik:GridBoundColumn DataField="RoleType" HeaderText="Role Type"
                                            HeaderStyle-Width="250px" ReadOnly="true" UniqueName="RoleType" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />

                                        <telerik:GridBoundColumn DataField="RoleCode" HeaderText="Role Code" HeaderStyle-Width="150px"
                                            UniqueName="RoleCode" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Bold="true" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Role" HeaderText="Role" HeaderStyle-Width="250px"
                                            UniqueName="Role" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                        <telerik:GridNumericColumn DataField="UserID" HeaderText="User Organization Unit Company ID"
                                            ReadOnly="true" UniqueName="UserID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RoleTypeID" HeaderText="RoleType ID"
                                            UniqueName="RoleTypeID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RoleID" HeaderText="RoleID" UniqueName="RoleID#"
                                            Visible="false" ItemStyle-HorizontalAlign="Right" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                            DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                            DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" HeaderText="Modify By" ReadOnly="true"
                                            DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
       <telerik:RadToolTip ID="tltpBranchDoctors" Position="TopCenter" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="500px" Height="300px"
            BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto">
            <div class="Control_Holder">
                <asp:Panel ID="pnlBranchDoctors" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <div style="border: 2px solid #a1a1a1; padding: 3px 40px; width: 300px; background-color: burlywood; font-weight: bold; border-radius: 25px; margin-left: 8px; text-align: center">
                                    BRANCH DOCTOR
                                </div>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <asp:Table runat="server">
                        <asp:TableRow>
                            <asp:TableCell VerticalAlign="Middle">
                              &nbsp; &nbsp; &nbsp;
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Middle">
                                <asp:Label ID="lblBrachDoctor" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;"
                                    Text="Branch Doctors" Visible="true"></asp:Label>
                            </asp:TableCell>
                            <asp:TableCell VerticalAlign="Middle">
                                <asp:Label ID="lblColon6f" runat="server" Style="color: Black; font-family: Tahoma; font-size: 11px; font-weight: bold;" Text=" :"
                                    Visible="true"></asp:Label>
                            </asp:TableCell>
                           
                            <asp:TableCell VerticalAlign="Middle">
                                <telerik:RadComboBox ID="cmbBranchDoctors" runat="server" SkinID="Pages_Combo_WithoutWidth" TabIndex="1" ZIndex="50001" Style="color: Black; font-family: Tahoma; font-size: 11px; width: 200px;"
                                    AccessibilityMode="true" AutoPostBack="true" Visible="true"  HighlightTemplatedItems="true" MarkFirstMatch="true"  DropDownWidth="200px" Height="190px">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkDoctor" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDoctorID" runat="server" Text='<%# Eval("DoctorID")%>' Visible="false"></asp:Label>
                                                </td>

                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </asp:TableCell>
                             <asp:TableCell VerticalAlign="Middle">
                              &nbsp; &nbsp; &nbsp;
                            </asp:TableCell>
                            <asp:TableCell>
                                <asp:Button ID="btnSaveDoctor" runat="server" Text="Save" CssClass="btn_LightBlue" onclick="btnSaveDoctor_Click" />
                            </asp:TableCell>
                             
                        </asp:TableRow>
                    </asp:Table>
                    <br />
                </asp:Panel>
            </div>
        </telerik:RadToolTip>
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
        <asp:SqlDataSource ID="dsPortal" runat="server" OnInit="dsPortal_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsMobile" runat="server" OnInit="dsMobile_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsOrganizationUnit" runat="server" OnInit="dsOrganizationUnit_Init"></asp:SqlDataSource>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <%--   <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />--%>
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <%-- <asp:RequiredFieldValidator ID="rqfvCustomer" runat="server" ControlToValidate="cmbCustomer"
                Display="None" ErrorMessage="Please select Customer." SetFocusOnError="True" ValidationGroup="SavingValidationGetDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefCustomer" runat="server" ControlToValidate="cmbRefCustomer"
                Display="None" ErrorMessage="Please Select Ref. Customer." SetFocusOnError="True" ValidationGroup="SavingValidationGetDetail"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>

