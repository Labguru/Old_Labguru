<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_TInternalRedo.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning1.pg_PP_TInternalRedo" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInternalRedo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlInternalRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInternalRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlInternalRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInternalRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInternalRedo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInternalRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInternalRedo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="INTERNAL REDO" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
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
                <asp:Panel ID="pnlInternalRedo" runat="server">
                    <table class="PanelTable" border="0">

                        <tr>
                            <td></td>
                            <td></td>
                            <td>
                                <asp:Label ID="lblFromdate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpFromDate" runat="server" TabIndex="1">
                                </telerik:RadDatePicker>
                            </td>
                             <td>
                                <asp:Label ID="lblTodate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpToDate" runat="server" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    TabIndex="3" OnClick="btnGetDetail_Click" />
                            </td>
                            <td></td>
                            <td></td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label3" runat="server" Text="Detail Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdInternalRedo" runat="server" OnNeedDataSource="grdInternalRedo_NeedDataSource"
                                SkinID="Pages_Grid_Without_Height" OnPreRender="grdInternalRedo_PreRender" OnItemCommand="grdInternalRedo_ItemCommand" ExportSettings-ExportOnlyData="true"
                                OnItemDataBound="grdInternalRedo_ItemDataBound" OnItemCreated="grdInternalRedo_ItemCreated" Height="450px" ExportSettings-IgnorePaging="true">
                                <ExportSettings FileName="Internal Redo">
                                    <Excel FileExtension="xls"   />
                                    <Pdf PageTitle="Report" Title="Report" />
                                </ExportSettings>
                                <MasterTableView CommandItemDisplay="Top" GridLines="Both">                                    
                                    <CommandItemTemplate>
                                        <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                            Text="Export to Excel" OnClick="btnExport_Click" />
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdInternalRedo)" TabIndex="23">
                                        </asp:LinkButton>

                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                            EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                        <telerik:GridNumericColumn DataField="InternalRedoID" UniqueName="InternalRedoID"
                                            Visible="false" ReadOnly="true" NumericType="Number" HeaderStyle-Width="150px" />
                                        <telerik:GridDateTimeColumn DataField="In_Datetime" UniqueName="In_Datetime#" HeaderText="In DateTime"
                                            HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:dd-MM-yyyy hh:mm tt}" PickerType="DateTimePicker" />
                                        <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="JobEntryNo" UniqueName="JobEntryNo#" HeaderText="Imp. No."
                                            HeaderStyle-Width="80px" DataType="System.String" Visible="true" HeaderStyle-Font-Bold="true" />
                                         <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID"
                                            Visible="false" NumericType="Number" />
                                         <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code"
                                            HeaderStyle-Width="80px" DataType="System.String" Visible="true" HeaderStyle-Font-Italic="true" />
                                         <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Product"
                                            HeaderStyle-Width="125px" DataType="System.String" Visible="true" HeaderStyle-Font-Italic="true"  />
                                        <telerik:GridBoundColumn DataField="Client" UniqueName="Client" HeaderText="Customer"
                                            HeaderStyle-Width="200px" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Unit" UniqueName="Unit" HeaderText="Unit"
                                            HeaderStyle-Width="40px" DataType="System.String" HeaderStyle-Font-Italic="true" />

                                        <telerik:GridTemplateColumn DataField="TrayColor" HeaderStyle-Width="85px" HeaderStyle-Font-Bold="true"
                                            UniqueName="TrayColor" HeaderText="Days Color">
                                            <ItemTemplate>
                                                <div id="DaysColor1" style='width: 70px; height: 16px; background-color: <%# Eval("TrayColor") %>'></div>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <telerik:RadColorPicker runat="server" ID="cpDaysColor"
                                                    Preset="Web216" NoColorText="" PaletteModes="HSV"
                                                    ShowIcon="True" Width="100px">
                                                </telerik:RadColorPicker>
                                            </EditItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridDropDownColumn DataField="FromProcessID" HeaderText="From Process" UniqueName="FromProcessID#"
                                            DataType="System.String" HeaderStyle-Width="170px" ListTextField="Description"
                                            ListValueField="ProcessID" DataSourceID="dsFromProcess" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridDropDownColumn DataField="ToProcessID" HeaderText="To Process" UniqueName="ToProcessID#"
                                            DataType="System.String" HeaderStyle-Width="170px" ListTextField="Description"
                                            ListValueField="ProcessID" DataSourceID="dsToProcess" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridNumericColumn DataField="FromTechnicianNameID" UniqueName="FromTechnicianNameID" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="FromTechnicianCode" UniqueName="FromTechnicianCode#" HeaderText="From Tech. Code"
                                            HeaderStyle-Width="80px" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="FromTechnicianName" UniqueName="FromTechnicianName" HeaderText="From Tech. Name"
                                            HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" DataType="System.String" />
                                        <telerik:GridDropDownColumn DataField="MistakeProcessID" HeaderText="Mistake Process" UniqueName="MistakeProcessID#"
                                            DataType="System.String" HeaderStyle-Width="170px" ListTextField="Description"
                                            ListValueField="ProcessID" DataSourceID="dsMistakeProcess" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridNumericColumn DataField="MistakeTechnicianNameID" UniqueName="MistakeTechnicianNameID" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="MistakeTechnicianCode" UniqueName="MistakeTechnicianCode#" HeaderText="Mistake Tech. Code"
                                            HeaderStyle-Width="80px" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="MistakeTechnicianName" UniqueName="MistakeTechnicianName" HeaderText="Mistake Tech. Name"
                                            HeaderStyle-Width="200px" HeaderStyle-Font-Italic="true" DataType="System.String" />
                                        <telerik:GridNumericColumn DataField="MistakeReasonIDUserDefineTypeID" UniqueName="MistakeReasonIDUserDefineTypeID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="MistakeReasonIDUserDefineTypeCode" runat="server" UniqueName="MistakeReasonIDUserDefineTypeCode"
                                            HeaderStyle-Font-Bold="true" HeaderText="Reason Code" HeaderStyle-Width="150px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            ItemStyle-Width="70px" Visible="false" />
                                        <telerik:GridBoundColumn DataField="MistakeReasonIDUserDefineType" UniqueName="MistakeReasonIDUserDefineType#"
                                            HeaderText="Mistake Reason" HeaderStyle-Font-Bold="true" HeaderStyle-Width="150px" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                        <telerik:GridDropDownColumn DataField="TypeID" HeaderText="C/R" UniqueName="TypeID#"
                                            DataType="System.String" HeaderStyle-Width="100px" ListTextField="Description"
                                            ListValueField="TypeID" DataSourceID="dsType" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridDateTimeColumn DataField="Out_Datetime" UniqueName="Out_Datetime" HeaderText="Out DateTime"
                                            HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.DateTime" DataFormatString="{0:dd-MM-yyyy hh:mm tt}" PickerType="DateTimePicker" 
                                            />
                                        <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Ageing"
                                            HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Note"
                                            HeaderStyle-Width="170px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="110px" Visible="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" Visible="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="110px" Visible="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            Visible="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true" DataType="System.DateTime"
                                            HeaderStyle-Width="150px" />
                                          <telerik:GridBoundColumn DataField="TrayColor1" UniqueName="TrayColor1" HeaderText="Code"
                                            HeaderStyle-Width="80px" DataType="System.String" Visible="false"  />

                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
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
                <telerik:RadToolTip ID="tltpPageLoadMessage" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
           
            <table>
                <tr>
                    <td></td>
                    <td></td>
                </tr>

            </table>
            <table class="PanelTable" border="0">
               

             
                 <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="1">
                            <tr>
                                <td align="center"><span class="blinking" style="color:red; font-weight: bold; font-size: 20px">&#9888; Warning!!! &#9888;</span></td>
                            </tr>

                           <%--  <tr style="color:red; font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <span>
                                        <label  id="PageLoadMsg" runat="server"></label>
                                     </span>

                                </td>
                            </tr>--%>

                            <tr style="color:blue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;background-color: gold;">
                                <td>

                                    <h4><span><span>Dear Labguru Users,</span></span></h4>
                                    <h4><span> 
                                        
                                      This page will not be available from 1st Jan. 2022 please login into new labguru updated version on below URL :
                                        <br />
                                       
                                        <asp:HyperLink id="HyperLiveUrl" 
                                             
                                              Target="_new"
                                              runat="server"
                                            style="color: blue;
                                                font-family: 'Arial, Helvetica, sans-serif';
                                                font-size: 20px;
                                                font-weight: bolder;"/>  

                                     </span></h4>
                                          <h4> <span>
                                       
                                           Your user credentials remain the same.<br />
                                              <br />
                                          If you have any question please contact Labguru Team - 9702844758  <h4><span><span>
                                          </span></span></h4>
                                </td>
                            </tr>
                            <tr style="color:deepskyblue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <h4><span> 
                                        Thanks for your kind support </span>
                                        <span> 
                                            <br />
                                            TEAM LABGURU.&nbsp;</span></h4>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                
                
            </table>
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

            </div>
        </div>
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:SqlDataSource ID="dsType" runat="server" OnInit="dsType_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsFromProcess" runat="server" OnInit="dsFromProcess_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsToProcess" runat="server" OnInit="dsToProcess_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsMistakeProcess" runat="server" OnInit="dsMistakeProcess_Init"></asp:SqlDataSource>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>

