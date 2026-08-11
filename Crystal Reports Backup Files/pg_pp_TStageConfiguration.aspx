<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TStageConfiguration.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TStageConfiguration" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function OpenFormForMultipleShade(varSoftwareSubComponentID, varModuleID, varModuleReferenceID, varShadeGuideID, varTeethNumber, varProductID, varJobDesignID, varConfirmMsg) {

                if (confirm(varConfirmMsg)) {

                    var oWnd = radopen("pg_pp_TJobEntry_MultipleShades.aspx?SoftwareSubComponentID= " + varSoftwareSubComponentID + "&ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ShadeGuideID=" + varShadeGuideID + "&ToothNumberSequenceID=" + varTeethNumber + "&ProductID=" + varProductID + "&JobDesignID=" + varJobDesignID, "RadWindow1");

                }
                else {
                    return false;
                }

            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


            function OpenFormForJobPreference(varSoftwareSubComponentID, varModuleID, varModuleReferenceID, varTeethNumber, varProductID, varProductCode, varProduct, varJobDesignID, varJobDesignCode, varJobDesign, varCustomerID, varConfirmMsg) {

                if (confirm(varConfirmMsg)) {

                    var oWnd = radopen("pg_PP_TJobEntry_ToothPreferenceDetail.aspx?SoftwareSubComponentID= " + varSoftwareSubComponentID + "&ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&TeethNumber=" + varTeethNumber + "&ProductID=" + varProductID + "&ProductCode=" + varProductCode + "&Product=" + varProduct + "&JobDesignID=" + varJobDesignID + "&JobDesignCode=" + varJobDesignCode + "&JobDesign=" + varJobDesign + "&CustomerID=" + varCustomerID, "RadWindow1");
                    oWnd.Center();
                }
                else {
                    return false;
                }
            }
            
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTStageConfiguration" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlStageConfigurationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdProductInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="chkFullAndFinal" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdProductInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdProductInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnAdd">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdProductInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlStageConfigurationInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdProductInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTeethNumber" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethRight" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeRight" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkFullAndFinal" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdFreshStageInfo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbImpressionNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdProductInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkFullAndFinal" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="grdProductInformation" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdTeethLeft">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdTeethLeft" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdTeethRight">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdTeethRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdShadeLeft">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdShadeLeft" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdShadeRight">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdShadeRight" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkFullAndFinal">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdFreshStageInfo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="chkFullAndFinal" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="STAGE AND TEETH CONFIGURATION"
                    SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
               <%-- <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />--%>
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlStageConfigurationInformation" runat="server">
                <table class="PanelTable" border="0">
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
                        </td>
                        <td>
                            <asp:Label ID="lblImpressionNo" runat="server" Text="Impression no." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbImpressionNo" runat="server" AutoPostBack="true"
                                HighlightTemplatedItems="true" OnSelectedIndexChanged="cmbImpressionNo_SelectedIndexChanged"
                                TabIndex="2">
                                <ItemTemplate>
                                    <asp:Label ID="lblReferenceID" runat="server" Text='<%#Eval("ReferenceID") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblImpressionNo" runat="server" Text='<%#Eval("TransactionNumber") %>'
                                        Visible="true"></asp:Label>
                                    <asp:Label ID="lblCustomerID" runat="server" Text='<%#Eval("CustomerID") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblShadeGuideID" runat="server" Text='<%#Eval("ShadeGuideID") %>'
                                        Visible="false"></asp:Label>
                                    <asp:Label ID="lblJobInDetailID" runat="server" Text='<%#Eval("JobInDetailID") %>'
                                        Visible="false"></asp:Label>
                                    <asp:Label ID="lblJobInDetailReferenceID" runat="server" Text='<%#Eval("ReferenceID") %>'
                                        Visible="false"></asp:Label>
                                    <asp:Label ID="LBLPreferenceFeedBackID" runat="server" Text='<%#Eval("PreferenceFeedBackID") %>'
                                        Visible="false"></asp:Label>
                                         <asp:Label ID="lblTransactionDate" runat="server" Text='<%#Eval("Transactiondate") %>'
                                        Visible="false"></asp:Label>
                                    <asp:CheckBox ID="chkFullAndFinal" runat="server" Checked='<%# Eval("FullAndFinal")%>'
                                        Visible="false" />
                                        
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <table class="PanelTable" border="0">
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdProductInformation" runat="server" Width="500px" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                            OnItemDataBound="grdProductInformation_ItemDataBound" OnNeedDataSource="grdProductInformation_NeedDataSource"
                            OnItemCommand="grdProductInformation_ItemCommand" OnPreRender="grdProductInformation_PreRender"
                            OnItemCreated="grdProductInformation_ItemCreated" Height="150px">
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%">
                                <Columns>
                                    <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                        ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                        CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                        InsertImageUrl="../Image/AddRecord.gif">
                                    </telerik:GridEditCommandColumn>
                                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" Visible="false"
                                        ButtonType="ImageButton" HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg"
                                        UniqueName="Delete" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                    </telerik:GridButtonColumn>
                                    <telerik:GridNumericColumn DataField="JobEntryDetailID" HeaderStyle-Width="50px"
                                        UniqueName="JobEntryDetailID" Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                        HeaderStyle-Width="50px" Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                                        HeaderStyle-Width="50px" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                        HeaderStyle-Width="50px" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="ProductCode" ReadOnly="true" UniqueName="ProductCode"
                                        HeaderStyle-Font-Italic="true" HeaderText="Product code" DataType="System.String"
                                        HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="Product" ReadOnly="true" UniqueName="Product"
                                        HeaderStyle-Font-Italic="true" HeaderText="Product" DataType="System.String"
                                        HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                                        HeaderStyle-Width="50px" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode@" HeaderText="Job Design Code"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign" HeaderText="Job Design"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="SelectedToothNumber" UniqueName="SelectedToothNumber"
                                        HeaderText="Selected Teeth" ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="ToothNumberSequenceID" UniqueName="ToothNumberSequenceID"
                                        HeaderText="ToothNumberSequenceID" Visible="false" DataType="System.String" HeaderStyle-Width="150px" />
                                    <telerik:GridNumericColumn NumericType="Number" DataField="NoOfUnit" UniqueName="NoOfUnit"
                                        HeaderText="No. Of Teeth" ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" />
                                    <telerik:GridNumericColumn NumericType="Number" DataField="Weight" UniqueName="Weight"
                                        HeaderText="Weight" DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Top" />
                                    <telerik:GridNumericColumn NumericType="Number" DataField="Price" UniqueName="Price"
                                        HeaderText="Price" DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                        ItemStyle-VerticalAlign="Top" />
                                    <telerik:GridNumericColumn DataField="AlloyID" UniqueName="AlloyID" Visible="false"
                                        NumericType="Number" DataType="System.Int32" HeaderStyle-Width="50px" />
                                    <telerik:GridBoundColumn DataField="AlloyCode" UniqueName="AlloyCode@" HeaderText="Alloy Code"
                                        DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="Alloy" UniqueName="Alloy$" HeaderText="Alloy"
                                        DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridCheckBoxColumn DataField="RequiredDesignWise" UniqueName="RequiredDesignWise"
                                        HeaderText="Stage Design Wise" DataType="System.Boolean" HeaderStyle-Width="100px"
                                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" ReadOnly="true">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                        HeaderStyle-Width="500px" DataType="System.String" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="Remark1" Visible="false" UniqueName="Remark1"
                                        HeaderText="Remark (Org. Lang.)" HeaderStyle-Width="500px" DataType="System.String"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modified By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                        ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                                    <telerik:GridCheckBoxColumn DataField="UserCanChangeAlloy" UniqueName="UserCanChangeAlloy"
                                        Visible="false" HeaderStyle-Width="50px" DataType="System.Boolean">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridNumericColumn NumericType="Number" DataField="ProcessPlanID" UniqueName="ProcessPlanID"
                                        Visible="false" DataType="System.String" HeaderStyle-Width="75px" />
                                    <telerik:GridCheckBoxColumn DataField="Latest" UniqueName="Latest" Visible="false"
                                        DataType="System.Boolean" HeaderStyle-Width="50px">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridNumericColumn DataField="JobEntryDesignDetailID" UniqueName="JobEntryDesignDetailID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" HeaderStyle-Width="50px" />
                                </Columns>
                            </MasterTableView>
                            <ClientSettings AllowExpandCollapse="true" EnablePostBackOnRowClick="true">
                                <Selecting AllowRowSelect="true" />
                                <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                <ClientEvents />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <table class="PanelTable" border="0">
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
            <td>
                <asp:CheckBox ID="chkFullAndFinal" Enabled="false" Text="Full and final?" runat="server"
                    AutoPostBack="true" OnCheckedChanged="chkFullAndFinal_CheckChanged" />
            </td>
            <td>
                <asp:Button ID="btnGetDetail" Enabled="false" runat="server" Text="Get Stages" CssClass="btn_TurGreen"
                    ValidationGroup="JobEntryDetail" CommandName="GetDetail" OnClick="btnGetDetail_Click" />
            </td>
        </tr>
    </table>
    <table class="PanelTable" border="0">
        <tr>
            <td valign="top" colspan="3">
                <telerik:RadGrid ID="grdTeethLeft" TabIndex="-1" AllowMultiRowEdit="true" runat="server"
                    AutoGenerateColumns="false" Height="90px" OnPreRender="grdTeethLeft_PreRender"
                    DataSourceID="dsTeeth" OnItemCreated="grdTeethLeft_ItemCreated" OnItemDataBound="grdTeethLeft_ItemDataBound"
                    SkinID="Pages_Grid_Without_Height_AutoResizeFalse">
                    <MasterTableView ShowHeader="true" EditMode="InPlace" CommandItemDisplay="None" HeaderStyle-Font-Bold="true"
                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                        <Columns>
                            <telerik:GridBoundColumn ReadOnly="True" HeaderText="N" DataField="Header" HeaderStyle-Font-Bold="true"
                                ItemStyle-Font-Bold="true" HeaderStyle-Width="4%">
                            </telerik:GridBoundColumn>
                            <telerik:GridCheckBoxColumn DataField="a" UniqueName="1" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="b" UniqueName="2" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="c" UniqueName="3" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="d" UniqueName="4" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="e" UniqueName="5" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="f" UniqueName="6" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="g" UniqueName="7" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="h" UniqueName="8" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridBoundColumn HeaderStyle-Font-Bold="true" HeaderText="" DataField="Blank"
                                HeaderStyle-Width="1%">
                            </telerik:GridBoundColumn>
                            <telerik:GridCheckBoxColumn DataField="a" UniqueName="9" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="b" UniqueName="10" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="c" UniqueName="11" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="d" UniqueName="12" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="e" UniqueName="13" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="f" UniqueName="14" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="g" UniqueName="15" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="h" UniqueName="16" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                        </Columns>
                    </MasterTableView>
                    <ClientSettings>
                        <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                    </ClientSettings>
                </telerik:RadGrid>
                <telerik:RadGrid ID="grdShadeLeft" TabIndex="-1" AllowMultiRowEdit="true" runat="server"
                    AutoGenerateColumns="false" OnPreRender="grdShadeLeft_PreRender" Height="60px"
                    DataSourceID="dsShade" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                    OnItemDataBound="grdShadeLeft_ItemDataBound" OnItemCreated="grdShadeLeft_ItemCreated">
                    <MasterTableView ShowHeader="false" EditMode="InPlace" CommandItemDisplay="None"
                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle">
                        <Columns>
                            <telerik:GridBoundColumn ReadOnly="True" ItemStyle-Font-Bold="true" HeaderText="N"
                                DataField="Header" HeaderStyle-Width="4%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="a" UniqueName="1" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="b" UniqueName="2" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="c" UniqueName="3" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="d" UniqueName="4" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="e" UniqueName="5" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="f" UniqueName="6" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="g" UniqueName="7" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="h" UniqueName="8" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn ReadOnly="True" HeaderStyle-Font-Bold="true" HeaderText=""
                                DataField="Blank" HeaderStyle-Width="1%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="i" UniqueName="9" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="j" UniqueName="10" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="k" UniqueName="11" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="l" UniqueName="12" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="m" UniqueName="13" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="n" UniqueName="14" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="o" UniqueName="15" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="p" UniqueName="16" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                    <ClientSettings>
                        <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                    </ClientSettings>
                </telerik:RadGrid>
            </td>
            <td style="width: 30px">
                <asp:ImageButton ID="imgbtnAdd" OnClick="imgbtnAdd_Click" ValidationGroup="JobEntryDetail"
                    runat="server" ImageUrl="../Image/Up.gif" Height="10px" Width="35px" ToolTip="Click to add Product detail" />
            </td>
            <td valign="top" colspan="2" rowspan="2">
                <telerik:RadGrid ID="grdFreshStageInfo" Width="51%" runat="server" AllowMultiRowEdit="true"
                    OnPreRender="grdFreshStageInfo_PreRender" OnItemDataBound="grdFreshStageInfo_ItemDataBound"
                    OnNeedDataSource="grdFreshStageInfo_NeedDataSource" Height="300px" SkinID="Pages_Grid_Without_Height_NoAddRow">
                    <MasterTableView EditMode="InPlace" TableLayout="Auto">
                        <Columns>
                            <telerik:GridCheckBoxColumn DataField="Select" HeaderText="Select" DataType="System.Boolean"
                                ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle" UniqueName="Select" />
                            <telerik:GridBoundColumn DataField="ProcessCode" ReadOnly="true" UniqueName="ProcessCode@"
                                HeaderText="Process Code" DataType="System.String" HeaderStyle-Width="150px"
                                HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="Process" ReadOnly="true" UniqueName="Process"
                                HeaderText="Process" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                            <telerik:GridBoundColumn DataField="ProcessID" UniqueName="ProcessID" HeaderText="ProcessID"
                                Visible="false" DataType="System.Int32" HeaderStyle-Width="150px" />
                            <telerik:GridDateTimeColumn DataField="DueDate" UniqueName="DueDate" HeaderText="Due Date"
                                DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px" />
                            <telerik:GridDateTimeColumn DataField="SendDate" UniqueName="SendDate" HeaderText="Send Date"
                                DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px" />
                            <telerik:GridDateTimeColumn DataField="ReceiveDate" UniqueName="ReceiveDate" HeaderText="Receive Date"
                                DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="150px" />
                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                DataType="System.String" HeaderStyle-Width="250px" />
                            <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org Lang.)"
                                DataType="System.String" HeaderStyle-Width="250px" />
                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" />
                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" />
                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" />
                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="Modification Date"
                                ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px" />
                            <telerik:GridBoundColumn DataField="ProcessPlanID" UniqueName="ProcessPlanID" HeaderText="ProcessPlanID"
                                DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />
                            <telerik:GridBoundColumn DataField="JobStageID" UniqueName="JobStageID" HeaderText="JobStageID"
                                DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />
                            <telerik:GridBoundColumn DataField="ProductID" UniqueName="ProductID" HeaderText="ProductID"
                                DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />
                            <telerik:GridBoundColumn DataField="JobDesignID" UniqueName="JobDesignID" HeaderText="JobDesignID"
                                DataType="System.Int32" Visible="false" HeaderStyle-Width="150px" />
                        </Columns>
                    </MasterTableView>
                    <ClientSettings AllowExpandCollapse="true">
                        <Selecting AllowRowSelect="true" />
                        <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                        <ClientEvents />
                    </ClientSettings>
                </telerik:RadGrid>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="3">
                <telerik:RadGrid ID="grdTeethRight" TabIndex="-1" AllowMultiRowEdit="true" runat="server"
                    Visible="true" AutoGenerateColumns="false" Height="90px" DataSourceID="dsTeeth"
                    OnItemCreated="grdTeethRight_ItemCreated" OnPreRender="grdTeethRight_PreRender"
                    OnItemDataBound="grdTeethRight_ItemDataBound" SkinID="Pages_Grid_Without_Height_AutoResizeFalse">
                    <MasterTableView ShowHeader="true" EditMode="InPlace" CommandItemDisplay="None" HeaderStyle-Font-Bold="true"
                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center">
                        <Columns>
                            <telerik:GridBoundColumn ReadOnly="True" HeaderText="N" DataField="Header" HeaderStyle-Font-Bold="true"
                                ItemStyle-Font-Bold="true" HeaderStyle-Width="4%">
                            </telerik:GridBoundColumn>
                            <telerik:GridCheckBoxColumn DataField="a" UniqueName="17" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="b" UniqueName="18" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="c" UniqueName="19" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="d" UniqueName="20" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="e" UniqueName="21" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="f" UniqueName="22" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="g" UniqueName="23" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="h" UniqueName="24" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridBoundColumn ReadOnly="True" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle" HeaderText="" DataField="Blank" HeaderStyle-Width="1%"
                                ItemStyle-Width="1%">
                            </telerik:GridBoundColumn>
                            <telerik:GridCheckBoxColumn DataField="a" UniqueName="25" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="b" UniqueName="26" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="c" UniqueName="27" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="d" UniqueName="28" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="e" UniqueName="29" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="f" UniqueName="30" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="g" UniqueName="31" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridCheckBoxColumn DataField="h" UniqueName="32" DataType="System.Boolean"
                                HeaderStyle-Width="6%">
                            </telerik:GridCheckBoxColumn>
                        </Columns>
                    </MasterTableView>
                    <ClientSettings>
                        <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                    </ClientSettings>
                </telerik:RadGrid>
                <telerik:RadGrid ID="grdShadeRight" TabIndex="-1" Visible="true" AllowMultiRowEdit="true"
                    DataSourceID="dsShade" runat="server" AutoGenerateColumns="false" OnPreRender="grdShadeRight_PreRender"
                    Height="60px" OnItemDataBound="grdShadeRight_ItemDataBound" OnItemCreated="grdShadeRight_ItemCreated"
                    SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow">
                    <MasterTableView ShowHeader="false" EditMode="InPlace" CommandItemDisplay="None"
                        ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle">
                        <Columns>
                            <telerik:GridBoundColumn ReadOnly="True" ItemStyle-Font-Bold="true" HeaderText="N"
                                DataField="Header" HeaderStyle-Width="4%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="1" UniqueName="17" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="2" UniqueName="18" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="3" UniqueName="19" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="4" UniqueName="20" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="5" UniqueName="21" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="6" UniqueName="22" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="7" UniqueName="23" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="8" UniqueName="24" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn ReadOnly="True" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle" HeaderText="" DataField="Blank" HeaderStyle-Width="1%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="9" UniqueName="25" DataType="System.String" HeaderStyle-Width="6%"
                                ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="10" UniqueName="26" DataType="System.String"
                                HeaderStyle-Width="6%" ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="11" UniqueName="27" DataType="System.String"
                                HeaderStyle-Width="6%" ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="12" UniqueName="28" DataType="System.String"
                                HeaderStyle-Width="6%" ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="13" UniqueName="29" DataType="System.String"
                                HeaderStyle-Width="6%" ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="14" UniqueName="30" DataType="System.String"
                                HeaderStyle-Width="6%" ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="15" UniqueName="31" DataType="System.String"
                                HeaderStyle-Width="6%" ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="16" UniqueName="32" DataType="System.String"
                                HeaderStyle-Width="6%" ItemStyle-Width="6%">
                            </telerik:GridBoundColumn>
                        </Columns>
                    </MasterTableView>
                    <ClientSettings>
                        <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                    </ClientSettings>
                </telerik:RadGrid>
            </td>
        </tr>
    </table>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click"
                        TabIndex="10" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="12" />
                </asp:Panel>
            </td>
        </tr>
    </table>
    <%-------------------------------------------------pnlmessage-----------------------------------------%>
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
  
    <%--------------------------------------tool tip-------------------------------------%>
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Some Text To be Put in over Here...."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="Move, Close"
        DestroyOnClose="true" Modal="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfShadeIndex" runat="server" />
    <asp:HiddenField ID="hdftxtShadeID" runat="server" />
    <asp:HiddenField ID="hdfShadeGuide" runat="server" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfShadeID" runat="server" />
    <asp:SqlDataSource ID="dsTeeth" runat="server" ConnectionString="<%$ ConnectionStrings:DentaSoftConnectionString %>"
        SelectCommand="select * from Auto_PP_JobEntry_Teeth"></asp:SqlDataSource>
    <asp:SqlDataSource ID="dsShade" runat="server" ConnectionString="<%$ ConnectionStrings:DentaSoftConnectionString %>"
        SelectCommand="select * from Auto_PP_JobEntry_Shade"></asp:SqlDataSource>
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvImpressionNo" runat="server" ControlToValidate="cmbImpressionNo"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>
