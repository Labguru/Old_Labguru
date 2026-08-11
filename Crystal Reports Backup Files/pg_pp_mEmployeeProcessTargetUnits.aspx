<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_mEmployeeProcessTargetUnits.aspx.cs" Inherits="DentaSoft.ProductionPlanning.pg_pp_mEmployeeProcessTargetUnits"
    Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMProcessTargetUnits" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessTargetUnits" UpdatePanelRenderMode="Inline" /> 
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdProcessTargetUnits">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessTargetUnits" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessTargetUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessTargetUnits" UpdatePanelRenderMode="Inline" /> 
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessTargetUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessTargetUnits" UpdatePanelRenderMode="Inline" /> 
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                  <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessTargetUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessTargetUnits" UpdatePanelRenderMode="Inline" /> 
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlProcessTargetUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdProcessTargetUnits" UpdatePanelRenderMode="Inline" /> 
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE PROCESS TARGET UNITS"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>

            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlProcessTargetUnits" runat="server" Visible="true">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD6"></td>
                            <td class="TD5"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblEmployeeCode" runat="server" Text="Employee"  ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                    OnTextChanged="txtEmployee_TextChanged" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnEmployee" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnEmployee_Click" TabIndex="-1" />
                            </td>

                            <td colspan="2">
                                <telerik:RadTextBox ID="txtEmployeeDesc" runat="server" SkinID="HR_Text_ReadOnly" AutoCompleteType="Disabled"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <table class="PanelTable">
            <tr>
                <td>
                    <telerik:RadGrid ID="grdProcessTargetUnits" runat="server" SkinID="HR_Grid_Without_Height"
                        Height="350px" OnPreRender="grdProcessTargetUnits_PreRender" OnNeedDataSource="grdProcessTargetUnits_NeedDataSource"
                        OnItemCreated="grdProcessTargetUnits_ItemCreated" OnItemDataBound="grdProcessTargetUnits_ItemDataBound"
                        OnItemCommand="grdProcessTargetUnits_ItemCommand" TabIndex="2">
                        <MasterTableView CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                <asp:LinkButton ID="LinkButton2" runat="server" CommandName="InitInsert" Text="Add new record">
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
                                <telerik:GridNumericColumn DataField="TargetID" UniqueName="TargetID"
                                    Visible="false" NumericType="Number" DataType="System.Int32" />

                                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID#" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />

                                <telerik:GridBoundColumn DataField="EmployeeCode" UniqueName="EmployeeCode@" HeaderText="Employee Code"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" HeaderStyle-Font-Bold="true" />

                                <telerik:GridBoundColumn DataField="Employee" UniqueName="Employee$" HeaderText="Employee"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />

                                <telerik:GridNumericColumn DataField="ProcessID" UniqueName="ProcessID#" Visible="false"
                                    NumericType="Number" DataType="System.Int32" />

                                <telerik:GridBoundColumn DataField="ProcessCode" UniqueName="ProcessCode@" HeaderText="Process Code"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" HeaderStyle-Font-Bold="true" />

                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process$" HeaderText="Process"
                                    HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" />


                                <telerik:GridNumericColumn DataField="Units" UniqueName="Units#" HeaderText="Units" HeaderStyle-Width="75px" HeaderStyle-Font-Bold="true"
                                    NumericType="Number" DataType="System.Int32" />

                                <telerik:GridDateTimeColumn DataField="EffectiveFrom" UniqueName="EffectiveFrom#"  DataFormatString="{0:dd-MM-yyyy}" 
                                    HeaderText="Effective From" DataType="System.DateTime" HeaderStyle-Width="110px"
                                    HeaderStyle-Font-Bold="true">
                                </telerik:GridDateTimeColumn>

                                <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo" HeaderText="Effective To" PickerType="DatePicker"  DataFormatString="{0:dd-MM-yyyy}" 
                                    DataType="System.DateTime" HeaderStyle-Width="110px">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="Remarks" HeaderText="Remarks" DataType="System.String"
                                    HeaderStyle-Width="200px" UniqueName="Remarks" HeaderStyle-Font-Bold="true" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                    ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                    HeaderStyle-Font-Italic="true" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </td>
            </tr>
        </table>

        <table class="OperationButton_Table" border="0">
            <tr>

                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                            TabIndex="3" />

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
                                SkinID="MetaCube_vSummary" />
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
        <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
        
    </form>
</body>
</html>
