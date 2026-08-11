<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TJobProcessNew3.aspx.cs"
    Inherits="DentaSoft.pg_pp_TJobProcessNew3" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns='http://www.w3.org/1999/xhtml'>
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <style type="text/css">
        .off {
            background: #ccc;
            cursor: pointer;
            border-top: solid 2px #eaeaea;
            border-left: solid 2px #eaeaea;
            border-bottom: solid 2px #777;
            border-right: solid 2px #777;
            padding: 5px 5px;
        }

        .on {
            background: #bbb;
            border-top: solid 2px #777;
            border-left: solid 2px #777;
            border-bottom: solid 2px #eaeaea;
            border-right: solid 2px #eaeaea;
            cursor: pointer;
        }
    </style>
    <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function EnterKeyPressed(sender, eventArgs) {
                debugger;
                var c = eventArgs.get_keyCode();
                if (c == 13)
                    eventArgs.set_cancel(true);
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmProcess" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdSkipped" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnCancel">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                     </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmpCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmpCode" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="HiddenField1" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="txtEmp" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                     </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtImpressionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdfOUID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtConfirmEmpCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtImpressionNo" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="hdfOUID" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMain" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                      </UpdatedControls>
                </telerik:AjaxSetting>




                <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobProcessInformation" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="grdSkipped" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="grdJobProcessInformation" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="grdSkipped" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProcessCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobProcessInformation" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="grdSkipped" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProcessCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabJobProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProcessCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProcessID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobProcessInformation" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>
                        <telerik:AjaxUpdatedControl ControlID="grdSkipped" UpdatePanelRenderMode="Inline"></telerik:AjaxUpdatedControl>

                    </UpdatedControls>
                </telerik:AjaxSetting>


            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>

                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="JOB PROCESS"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                    <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="100px" DropDownWidth="150px" ID="cmblocation" runat="server" TabIndex="-1">
                    </telerik:RadComboBox>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <telerik:RadAjaxLoadingPanel ID="LoadingPanel1" runat="server">
        </telerik:RadAjaxLoadingPanel>

        <asp:Panel ID="pnlMain" runat="server">

            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1"></td>
                    <td class="TD2"></td>
                    <td class="TD3"></td>
                    <td class="TD4"></td>
                    <td class="TD5"></td>
                    <td class="TD6"></td>
                </tr>

                <tr>

                    <td>
                        <asp:Label ID="lblDept" runat="server" Text="DEPARTMENT:" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtDepartmentCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                            AutoPostBack="true" OnTextChanged="txtDepartmentCode_TextChanged" TabIndex="1">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnDepartmentCode_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                    </td>
                    <td>

                        <asp:Label ID="lblProcess" runat="server" Text="PROCESS:" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtProcessCode" runat="server" AutoCompleteType="Disabled"
                            SkinID="Pages_Text_Mid" AutoPostBack="true" OnTextChanged="txtProcessCode_TextChanged"
                            TabIndex="2">
                        </telerik:RadTextBox>
                        <asp:ImageButton ID="imgbtnProcessCode" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnProcessCode_Click" TabIndex="-1" />
                        <asp:HiddenField ID="hdfProcessID" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblFirst" runat="server" Text="EMPLOYEE:" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtEmpCode" runat="server" AutoCompleteType="None" SkinID="Pages_Text_Mid"
                            AutoPostBack="true" OnTextChanged="txtEmployeeCode_TextChanged" TabIndex="3">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                        <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbNumberingType" runat="server" HighlightTemplatedItems="true"
                            Visible="false">
                            <ItemTemplate>
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                            <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                Visible="false"></asp:Label>
                                            <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </telerik:RadComboBox>

                    </td>
                    <td>
                        <asp:Label ID="lblSecond" runat="server" Text="IMPRESSION NUMBER:" SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtImpressionNo" runat="server" SkinID="Pages_Text_Mid" TabIndex="4"
                            AutoCompleteType="None" AutoPostBack="true" OnTextChanged="txtImpressionNo_textChanged">
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfOUID" runat="server" />

                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <asp:Label ID="Label1" runat="server" Text="CART:"
                            SkinID="RequiredField"></asp:Label>
                    </td>
                    <td colspan="3">
                        <asp:Label ID="Label2" runat="server" Text="SKIP PROCESS:"
                            SkinID="RequiredField"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td colspan="3">

                        <telerik:RadGrid ID="grdJobProcessInformation" runat="server" Visible="true" SkinID="BarCodeGrid"
                            Width="250px" Height="280px" OnItemDataBound="grdJobProcessInformation_ItemDataBound"
                            AutoGenerateColumns="false" OnNeedDataSource="grdJobProcessInformation_NeedDataSource"
                            OnPreRender="grdJobProcessInformation_PreRender" OnItemCommand ="grdJobProcessInformation_ItemCommand">
                            <MasterTableView CommandItemDisplay="None">
                                <Columns>
                                    <telerik:GridEditCommandColumn HeaderText="Update" Visible="false" HeaderStyle-Width="50px" UniqueName="Edit"
                                    ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                    CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                    InsertImageUrl="../Image/AddRecord.gif">
                                    </telerik:GridEditCommandColumn>
                                    <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                    HeaderStyle-Width="45px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-VerticalAlign="Middle">
                                    </telerik:GridButtonColumn>
                                    <telerik:GridBoundColumn DataField="JobEntryNo" HeaderText="Imp. No." DataType="System.String"
                                        HeaderStyle-Width="60px"
                                        UniqueName="JobEntryNo" />
                                  
                                    <telerik:GridNumericColumn DataField="Units" HeaderText="Units" DataType="System.Decimal"
                                        NumericType="Number" AllowRounding="false" DataFormatString="{0:f0}"
                                        HeaderStyle-Width="55px" UniqueName="Units" ItemStyle-VerticalAlign="Middle"
                                        ItemStyle-HorizontalAlign="Center" />

                                    <telerik:GridBoundColumn DataField="Product" HeaderText="Product" DataType="System.String"
                                        HeaderStyle-Width="150px" UniqueName="Product"
                                          />

                                    <telerik:GridBoundColumn DataField="NextStep" HeaderText="Next Process Step" DataType="System.String"
                                        HeaderStyle-Width="200px" UniqueName="NextStep"
                                        ItemStyle-ForeColor="White" />
                                    <telerik:GridBoundColumn DataField="NextStep_Num" HeaderText="NextStep_Num" DataType="System.Int32"
                                        HeaderStyle-Width="1px" UniqueName="NextStep_Num" Visible="false" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>

                    </td>
                    <td colspan="3">
                        <telerik:RadGrid ID="grdSkipped" runat="server" Visible="true" SkinID="BarCodeGrid"
                            Width="250px" Height="280px" AutoGenerateColumns="false" OnPreRender="grdSkipped_PreRender"
                            OnItemDataBound="grdSkipped_ItemDataBound" OnNeedDataSource="grdSkipped_NeedDataSource">
                            <MasterTableView CommandItemDisplay="None">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Transactionnumber" HeaderText="Imp. No." UniqueName="Transactionnumber"
                                        DataType="System.String"
                                        HeaderStyle-Width="100px" />
                                    <telerik:GridBoundColumn DataField="Department" HeaderText="Department" UniqueName="Department"
                                        DataType="System.String"
                                        HeaderStyle-Width="100px" />
                                    <telerik:GridBoundColumn DataField="Process" HeaderText="Process" DataType="System.String"
                                        HeaderStyle-Width="100px"
                                        UniqueName="Process" />
                                    <telerik:GridBoundColumn DataField="IssueReceipt" HeaderText="Last Action" DataType="System.String"
                                        HeaderStyle-Width="100px" UniqueName="IssueReceipt" />
                                    <telerik:GridBoundColumn DataField="IsMandatory" HeaderText="Is Mandatory" DataType="System.Boolean"
                                        HeaderStyle-Width="90px" UniqueName="IsMandatory" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>

                    </td>
                </tr>
                <tr>

                    <td valign="bottom">
                        <asp:Label ID="lblConfirmEmployee" runat="server" Text="CONFIRM:"
                            SkinID="RequiredField"></asp:Label>
                    </td>
                    <td valign="bottom">
                        <telerik:RadTextBox ID="txtConfirmEmpCode" runat="server" AutoCompleteType="None" TabIndex="5"
                            SkinID="Pages_Text_Mid" AutoPostBack="true" OnTextChanged="txtConfirmEmployeeCode_TextChanged">
                            <ClientEvents OnKeyPress="EnterKeyPressed" />
                        </telerik:RadTextBox>
                        <asp:HiddenField ID="hdfConfirmEmployeeID" runat="server" />
                    </td>
                    <td valign="bottom">
                        <asp:Button ID="btnCancel" runat="server" Text="CANCEL TRANSACTION" Width="200px" BackColor="#009900"
                            OnClick="btnCancel_Click" Style="font-size: medium; color: white;" ValidationGroup="SavingValidation" TabIndex="6"
                            CommandName="Save" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtConfirmEmp" runat="server" Visible="false" AutoCompleteType="None" SkinID="Pages_Text_ReadOnly">
                        </telerik:RadTextBox>


                        <asp:Button ID="btnSave" runat="server" Text="Save" Width="100px" BackColor="Bisque"
                            OnClick="btnSave_Click" Style="font-size: medium;" ValidationGroup="SavingValidation"
                            CommandName="Save" Visible="false" />

                    </td>

                </tr>
            </table>
        </asp:Panel>



        <asp:Panel ID="pnlMessage" runat="server">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1_7"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_6"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_8"></td>
                </tr>
                <tr>
                    <td colspan="8" valign="top" align="center">
                        <asp:Label ID="lblMessage" runat="server" Style="font-weight: 300; color: red; font-size: 25px; animation-direction: unset;"></asp:Label>
                        <asp:Image ID="imgLogo" runat="server" ImageUrl="~/Image/ThumsUp.jpg" Visible="false"
                            Width="45px" Height="35px" Style="font-size: medium;" />
                    </td>
                </tr>

            </table>
        </asp:Panel>

        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="HiddenField1" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>
