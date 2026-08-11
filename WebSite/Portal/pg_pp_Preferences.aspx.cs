using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_Preferences : System.Web.UI.Page
    {
        int custId = 0;
        public List<BL_Common.PP_MCustomer_Branch_InfoDTO> ViewStateBranchList
        {
            get { return ViewState["BranchList"] as List<BL_Common.PP_MCustomer_Branch_InfoDTO>; }
            set { ViewState["BranchList"] = value; }
        }

        public List<BL_Common.PP_MCustomer_Branch_DoctorDTO> ViewStateBranchDoctorList
        {
            get { return ViewState["BranchDoctorList"] as List<BL_Common.PP_MCustomer_Branch_DoctorDTO>; }
            set { ViewState["BranchDoctorList"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (Request.QueryString["ViewFromMenu"] != null && Convert.ToInt32(Request.QueryString["ViewFromMenu"]) == 1)
                {
                    txtCustomerCode.Visible = true;
                    txtBranchCode.Visible = false;
                    txtCustomerName.Visible = false;
                    ddlBranchList.Visible = true;
                    hdnFromMenuRedirect.Value = "1";
                }
                else
                {
                    try
                    {
                        //custId = Convert.ToInt32(Request.QueryString["cid"]);
                        if (Request.QueryString["ViewPref"] != null && Convert.ToInt32(Request.QueryString["ViewPref"]) == 1)
                        {
                            int varCustomerID, varCustomerBranchID, varDoctorID;
                            varCustomerID = Convert.ToInt32(Request.QueryString["CustomerID"]);
                            varCustomerBranchID = Convert.ToInt32(Request.QueryString["CustomerBranchID"]);
                            varDoctorID = Convert.ToInt32(Request.QueryString["DoctorID"]);
                            if (varDoctorID > 0 && varCustomerBranchID > 0 && varCustomerID > 0)
                            {
                                SetDoctorPreferences(varCustomerID, varCustomerBranchID, varDoctorID, true);
                                //Disable All the input 
                                txtDoctorName.Visible = true;
                                ddlDoctorList.Visible = false;
                                txtBranchName.Visible = true;
                                ddlBranchList.Visible = false;
                                //btnSubmit.Visible = false;
                                //btnClose.Visible = false;
                                txtDoctorName.ReadOnly = true;
                                txtBranchName.ReadOnly = true;
                                txtCustomerName.ReadOnly = true;
                                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "UpdatePanelDiv", "onUpdatePanelcall();", true);
                                ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "UpdatePanelDiv", "onUpdatePanelcall();", true);
                                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "disableCntrl", "$('#form1 :input').prop('disabled', true);", true);
                                if ((Request.QueryString["ViewOnly"]) != null && Convert.ToInt32(Request.QueryString["ViewOnly"]) == 1)
                                    btnSubmit.Visible = false;
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Close_Window", "CloseThisPage();", true);
                            }
                        }
                        else
                        {
                            try
                            {
                                custId = objLogin_Information.LoginCustomerID;
                                txtCustomerName.Attributes.Add("CustomerID", custId.ToString());
                                txtCustomerCode.Attributes.Add("CustomerID", custId.ToString());
                                if (objLogin_Information.IsParentCustomer)
                                {
                                    GetCustomerList(custId);
                                    txtCustomerName.Visible = false;
                                }
                            }
                            catch
                            {
                                custId = 0;
                            }
                            finally
                            {
                                if (!objLogin_Information.IsParentCustomer)
                                    GetDoctorPreferences(custId);
                            }
                        }
                    }
                    catch
                    {
                    }
                }

            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                List<BL_Common.PP_MCustomer_Branch_InfoDTO> BranchInfoList = new BL_Common.Form_Common_Method().Get_CustomerBranch_Info(txtCustomerCode.Text.Trim());
                ddlBranchList.Items.Clear();
                ddlDoctorList.Items.Clear();
                ClearAllSelection();
                if (BranchInfoList != null && BranchInfoList.Count > 0)
                {
                    ViewStateBranchList = BranchInfoList;
                    ddlBranchList.DataSource = ViewStateBranchList;
                    ddlBranchList.DataBind();
                    ddlBranchList.Items.Insert(0, new ListItem("-- Select Branch --", ""));
                    txtCustomerName.Attributes.Add("CustomerID", ViewStateBranchList[0].CustomerID.ToString());
                    txtCustomerCode.Attributes.Add("CustomerID", ViewStateBranchList[0].CustomerID.ToString());
                    txtCustomerCode.ToolTip = ViewStateBranchList[0].CustomerName.ToString();

                    //ddlDoctorList.DataSource = ViewStateBranchList[0].BranchDoctorList;
                    //ddlDoctorList.DataBind();
                }
                else
                {
                    txtCustomerName.Attributes.Remove("CustomerID");
                    txtCustomerCode.Attributes.Remove("CustomerID");
                    txtCustomerCode.ToolTip = "";
                    txtCustomerCode.Text = "";
                }

                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "UpdatePanelDiv", "onUpdatePanelcall();", true);
                ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "UpdatePanelDiv", "onUpdatePanelcall();", true);
                if (ViewStateBranchList.Count == 1)
                {
                    ddlBranchList.SelectedValue = ViewStateBranchList[0].CustomerBranchID.ToString();
                    ddlBranchList_SelectedIndexChanged(null, null);
                }
            }
            catch { }
        }

        private void GetSelectedDoctorPreferences(int varCustomerID, int varCustomerBranchID, int varDoctorID)
        {
            List<BL_Common.PP_MCustomer_Branch_InfoDTO> BranchInfoList = new BL_Common.Form_Common_Method().Get_CustomerBranchInfo(new BL_Common.PP_MCustomer_Branch_InfoDTO() { CustomerID = varCustomerID, CustomerBranchID = varCustomerBranchID });
            ViewStateBranchList = BranchInfoList;
            if (ViewStateBranchList != null && ViewStateBranchList.Count > 0)
                txtCustomerName.Text = ViewStateBranchList[0].CustomerName;
            ddlBranchList.DataSource = ViewStateBranchList;
            ddlBranchList.DataBind();
            ddlDoctorList.DataSource = ViewStateBranchList[0].BranchDoctorList;
            ddlDoctorList.DataBind();
            ddlDoctorList.SelectedValue = varDoctorID.ToString();
        }

        private void GetCustomerList(int custId)
        {
            List<BL_Common.PP_MCustomer_Branch_InfoDTO> CustomerInfoList = new BL_Common.Form_Common_Method().Get_CustomerInfo(new BL_Common.PP_MCustomer_Branch_InfoDTO() { CustomerID = custId });
            //ViewStateBranchList = CustomerInfoList;
            if (CustomerInfoList != null && CustomerInfoList.Count > 0)
            {
                ddlCustomerList.DataSource = CustomerInfoList;
                ddlCustomerList.DataBind();
                ddlCustomerList.Items.Insert(0, new ListItem("-- Select Customer --", ""));
                ddlCustomerList.Visible = true;
            }
        }

        protected void ddlCustomerList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCustomerList.SelectedIndex > 0)
            {
                int customerID = Convert.ToInt32(ddlCustomerList.SelectedValue);
                GetDoctorPreferences(customerID);
            }
            else
            {
                ddlBranchList.Items.Clear();
                ddlDoctorList.Items.Clear();
                ClearAllSelection();
            }
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "UpdatePanelDiv", "onUpdatePanelcall();", true);
            ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "UpdatePanelDiv", "onUpdatePanelcall();", true);
        }

        private void GetDoctorPreferences(int customerId)
        {
            try
            {
                // Clear all the fields before setting up the control
                ClearAllSelection();

                List<BL_Common.PP_MCustomer_Branch_InfoDTO> BranchInfoList = new BL_Common.Form_Common_Method().Get_CustomerBranchInfo(new BL_Common.PP_MCustomer_Branch_InfoDTO() { CustomerID = customerId });
                ViewStateBranchList = BranchInfoList;
                if (ViewStateBranchList != null && ViewStateBranchList.Count > 0)
                    txtCustomerName.Text = ViewStateBranchList[0].CustomerName;
                ddlBranchList.Items.Clear();
                ddlDoctorList.Items.Clear();
                ddlBranchList.DataSource = ViewStateBranchList;

                ddlBranchList.DataBind();
                ddlBranchList.Items.Insert(0, new ListItem("-- Select Branch --", ""));
            }
            catch
            {
            }
        }

        protected void ddlBranchList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlDoctorList.Items.Clear();
            ClearAllSelection();
            if (ddlBranchList.SelectedIndex > 0)
            {
                foreach (var item in ViewStateBranchList)
                {
                    if (item.CustomerBranchID == Convert.ToInt32(ddlBranchList.SelectedValue))
                    {
                        ViewStateBranchDoctorList = (List<BL_Common.PP_MCustomer_Branch_DoctorDTO>)item.BranchDoctorList.Where(s => s.CustomerBranchID == Convert.ToInt32(ddlBranchList.SelectedValue)).ToList();

                        ddlDoctorList.Items.Clear();
                        ddlDoctorList.DataSource = ViewStateBranchDoctorList;

                        ddlDoctorList.DataBind();
                        ddlDoctorList.Items.Insert(0, new ListItem("-- Select Doctor --", ""));
                    }
                }
            }

            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "UpdatePanelDiv", "onUpdatePanelcall();", true);
            ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "UpdatePanelDiv", "onUpdatePanelcall();", true);
            if (ViewStateBranchDoctorList.Count == 1)
            {
                ddlDoctorList.SelectedValue = ViewStateBranchDoctorList[0].DoctorID.ToString();
                ddlDoctorList_SelectedIndexChanged(null, null);
            }
        }

        protected void ddlDoctorList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearAllSelection();
            if (ddlDoctorList.SelectedIndex > 0 && ddlBranchList.SelectedIndex > 0)
            {
                //List<BL_Common.PP_MCustomer_Branch_Doctor_PreferenceDTO> doctorPreferenceDTOList = new List<BL_Common.PP_MCustomer_Branch_Doctor_PreferenceDTO>();
                //custId = Convert.ToInt32(txtCustomerName.Attributes["CustomerID"]);
                custId = (!String.IsNullOrEmpty(txtCustomerName.Attributes["CustomerID"])) ? Convert.ToInt32(txtCustomerName.Attributes["CustomerID"]) : (!String.IsNullOrEmpty(txtCustomerCode.Attributes["CustomerID"])) ? Convert.ToInt32(txtCustomerCode.Attributes["CustomerID"]) : 0;
                int doctorId = Convert.ToInt32(ddlDoctorList.SelectedValue);
                int custBranchId = Convert.ToInt32(ddlBranchList.SelectedValue);
                SetDoctorPreferences(custId, custBranchId, doctorId, false);
                //doctorPreferenceDTOList = new BL_Common.Form_Common_Method().Get_Doctor_PreferenceDTO(new BL_Common.PP_MCustomer_Branch_Doctor_PreferenceDTO() { CustomerID = custId, DoctorID = doctorId, CustomerBranchID = custBranchId });
                //if (doctorPreferenceDTOList != null && doctorPreferenceDTOList.Count > 0)
                //{
                //    if (doctorPreferenceDTOList[0].Date != null && doctorPreferenceDTOList[0].Date != DateTime.MinValue)
                //    {
                //        txtDate.Text = doctorPreferenceDTOList[0].Date.ToString("MM'/'dd'/'yyyy", System.Globalization.CultureInfo.InvariantCulture);
                //    }
                //    txtPhone.Text = doctorPreferenceDTOList[0].Phone;
                //    txtCell.Text = doctorPreferenceDTOList[0].Cell;
                //    txtAddress.Text = doctorPreferenceDTOList[0].Address;
                //    txtCity.Text = doctorPreferenceDTOList[0].City;
                //    txtEmail.Text = doctorPreferenceDTOList[0].Email;
                //    txtState.Text = doctorPreferenceDTOList[0].State;
                //    txtWebsite.Text = doctorPreferenceDTOList[0].Website;
                //    txtOfficeHrs.Text = doctorPreferenceDTOList[0].Office_Hours;
                //    if (doctorPreferenceDTOList[0].AssistPersonMode == 1)
                //        rbDoctor.Checked = true;
                //    else
                //        rbAssistant.Checked = true;

                //    txtAssistPerson.Text = doctorPreferenceDTOList[0].AssistantPersonName;
                //    if (doctorPreferenceDTOList[0].AssistContactMode == 1)
                //        rbAsistEmail.Checked = true;
                //    else
                //        rbAsistText.Checked = true;
                //    txtAssistContact.Text = doctorPreferenceDTOList[0].AssistantContact;

                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref1", "setRadioButtonValue('rbgMargin','" + doctorPreferenceDTOList[0].MarginPreference + "');", true);
                //    txtOtherMargin.Text = doctorPreferenceDTOList[0].OthersMargin;
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref2", "setRadioButtonValue('rbgContact','" + doctorPreferenceDTOList[0].ContactPreference + "');", true);
                //    txtOtherContact.Text = doctorPreferenceDTOList[0].OthersContact;
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref3", "setRadioButtonValue('rbgOcclusion','" + doctorPreferenceDTOList[0].OcclusionPreference + "');", true);
                //    txtOtherOcclusion.Text = doctorPreferenceDTOList[0].OthersOcclusion;
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref4", "setRadioButtonValue('rbgPointicDesign','" + doctorPreferenceDTOList[0].PointicDesignPreference + "');", true);
                //    txtOtherPointicDesign.Text = doctorPreferenceDTOList[0].OthersPointicDesign;
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref5", "setRadioButtonValue('rbgMetalCollar','" + doctorPreferenceDTOList[0].MetalCollarPreference + "');", true);
                //    txtOtherMetalCollar.Text = doctorPreferenceDTOList[0].OthersMetalCollar;
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref6", "setRadioButtonValue('rbgLessClrInOcclusion','" + doctorPreferenceDTOList[0].LessClearanceInOcclusionPreference + "');", true);
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref7", "setRadioButtonValue('rbgUndercuts','" + doctorPreferenceDTOList[0].UndercutsInPrepPreference + "');", true);
                //    txtOtherUndercut.Text = doctorPreferenceDTOList[0].OthersUndercuts;
                //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref8", "setRadioButtonValue('rbgImpression','" + doctorPreferenceDTOList[0].ImpressionIssuePreference + "');", true);

                //}
                //else
                //{
                //    ClearAllSelection();
                //}
            }
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "UpdatePanelDiv", "onUpdatePanelcall();", true);
            ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "UpdatePanelDiv", "onUpdatePanelcall();", true);
        }

        private void ClearAllSelection()
        {
            txtDate.Text = "";
            txtPhone.Text = "";
            txtCell.Text = "";
            txtAddress.Text = "";
            txtCity.Text = "";
            txtEmail.Text = "";
            txtState.Text = "";
            txtWebsite.Text = "";
            txtOfficeHrs.Text = "";
            rbDoctor.Checked = false;
            rbAssistant.Checked = false;
            txtAssistPerson.Text = "";
            rbAsistEmail.Checked = false;
            rbAsistText.Checked = false;
            txtAssistContact.Text = "";

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref1", "sellRadioButtonUnchecked('rbgMargin');", true);
            txtOtherMargin.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref2", "sellRadioButtonUnchecked('rbgContact');", true);
            txtOtherContact.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref3", "sellRadioButtonUnchecked('rbgOcclusion');", true);
            txtOtherOcclusion.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref4", "sellRadioButtonUnchecked('rbgPointicDesign');", true);
            txtOtherPointicDesign.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref5", "sellRadioButtonUnchecked('rbgMetalCollar');", true);
            txtOtherMetalCollar.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref6", "sellRadioButtonUnchecked('rbgLessClrInOcclusion');", true);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref7", "sellRadioButtonUnchecked('rbgUndercuts');", true);
            txtOtherUndercut.Text = "";
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Pref8", "sellRadioButtonUnchecked('rbgImpression');", true);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Result;
            try
            {
                BL_Common.PP_MCustomer_Branch_Doctor_PreferenceDTO Doctor_PreferenceDTO = new BL_Common.PP_MCustomer_Branch_Doctor_PreferenceDTO();
                int varCustomerID = 0, varCustomerBranchID = 0, varDoctorID = 0;
                if (Request.QueryString["ViewPref"] != null && Convert.ToInt32(Request.QueryString["ViewPref"]) == 1)
                {
                    //In Case of viewing from Doctor Information Tab

                    varCustomerID = Convert.ToInt32(Request.QueryString["CustomerID"]);
                    varCustomerBranchID = Convert.ToInt32(Request.QueryString["CustomerBranchID"]);
                    varDoctorID = Convert.ToInt32(Request.QueryString["DoctorID"]);

                    Doctor_PreferenceDTO.CustomerID = varCustomerID;
                    Doctor_PreferenceDTO.DoctorID = varDoctorID;
                    Doctor_PreferenceDTO.CustomerBranchID = varCustomerBranchID;

                    //Ends here
                }

                custId = (!String.IsNullOrEmpty(txtCustomerName.Attributes["CustomerID"])) ? Convert.ToInt32(txtCustomerName.Attributes["CustomerID"]) : (!String.IsNullOrEmpty(txtCustomerCode.Attributes["CustomerID"])) ? Convert.ToInt32(txtCustomerCode.Attributes["CustomerID"]) : 0;
                if (custId > 0 && ddlBranchList.SelectedIndex > 0 && ddlDoctorList.SelectedIndex > 0)
                {
                    Doctor_PreferenceDTO.CustomerID = custId;
                    Doctor_PreferenceDTO.DoctorID = Convert.ToInt32(ddlDoctorList.SelectedValue);
                    Doctor_PreferenceDTO.CustomerBranchID = Convert.ToInt32(ddlBranchList.SelectedValue);//ViewStateBranchDoctorList.Where(s => s.DoctorID == Convert.ToInt32(ddlDoctorList.SelectedValue)).FirstOrDefault().CustomerBranchID;
                }
                if ((custId > 0 && ddlBranchList.SelectedIndex > 0 && ddlDoctorList.SelectedIndex > 0) || (varDoctorID > 0 && varCustomerBranchID > 0 && varCustomerID > 0))
                {
                    if (!String.IsNullOrEmpty(txtDate.Text))
                    {
                        //DateTime Prefer_Date = DateTime.Parse(Request.Form[txtDate.UniqueID]);
                        //IFormatProvider culture = new System.Globalization.CultureInfo("en-US", true);
                        //DateTime Prefer_Date = DateTime.Parse(txtDate.Text, culture, System.Globalization.DateTimeStyles.AssumeLocal);
                        DateTime Prefer_Date = Convert.ToDateTime(txtDate.Text, System.Globalization.CultureInfo.InvariantCulture);
                        Doctor_PreferenceDTO.Date = Prefer_Date;
                    }
                    else
                        Doctor_PreferenceDTO.Date = DateTime.Now.Date;
                    Doctor_PreferenceDTO.Phone = txtPhone.Text;
                    Doctor_PreferenceDTO.Cell = txtCell.Text;
                    Doctor_PreferenceDTO.Address = txtAddress.Text;
                    Doctor_PreferenceDTO.City = txtCity.Text;
                    Doctor_PreferenceDTO.Email = txtEmail.Text;
                    Doctor_PreferenceDTO.State = txtState.Text;
                    Doctor_PreferenceDTO.Website = txtWebsite.Text;
                    Doctor_PreferenceDTO.Office_Hours = txtOfficeHrs.Text;
                    Doctor_PreferenceDTO.AssistPersonMode = (rbDoctor.Checked) ? 1 : (rbAssistant.Checked) ? 2 : 0;
                    Doctor_PreferenceDTO.AssistantPersonName = txtAssistPerson.Text;
                    Doctor_PreferenceDTO.AssistContactMode = (rbAsistEmail.Checked) ? 1 : (rbAsistText.Checked) ? 2 : 0;
                    Doctor_PreferenceDTO.AssistantContact = txtAssistContact.Text;
                    Doctor_PreferenceDTO.MarginPreference = (rbShoulderMargin.Checked) ? 1 : (rbShoulderWithBevelMargin.Checked) ? 2 : (rbChamferMargin.Checked) ? 3 : (rbFeatherMargin.Checked) ? 4 : (rbOtherMargin.Checked) ? 5 : 0;
                    Doctor_PreferenceDTO.OthersMargin = txtOtherMargin.Text;
                    Doctor_PreferenceDTO.ContactPreference = (rbBroadContact.Checked) ? 1 : (rbLightContact.Checked) ? 2 : (rbTightContact.Checked) ? 3 : (rbOtherContact.Checked) ? 4 : 0;
                    Doctor_PreferenceDTO.OthersContact = txtOtherContact.Text;
                    Doctor_PreferenceDTO.OcclusionPreference = (rbPositiveOcclusion.Checked) ? 1 : (rbOutOfOcclusion.Checked) ? 2 : (rbSlightlyOutOcclusion.Checked) ? 3 : (rbOtherOcclusion.Checked) ? 4 : 0;
                    Doctor_PreferenceDTO.OthersOcclusion = txtOtherOcclusion.Text;
                    Doctor_PreferenceDTO.PointicDesignPreference = (rbFullRidgeLapPointicDesign.Checked) ? 1 : (rbModifiedRidgeLapPointicDesign.Checked) ? 2 : (rbOvatePointicDesign.Checked) ? 3 : (rbBulletPointicDesign.Checked) ? 4 : (rbSanitaryPointicDesign.Checked) ? 5 : (rbOtherPointicDesign.Checked) ? 6 : 0;
                    Doctor_PreferenceDTO.OthersPointicDesign = txtOtherPointicDesign.Text;
                    Doctor_PreferenceDTO.MetalCollarPreference = (rbNoMetalCollar.Checked) ? 1 : (rbLingualMetalCollar.Checked) ? 2 : (rb180DegMetalCollar.Checked) ? 3 : (rb360DegMetalCollar.Checked) ? 4 : (rbOtherPointicDesign.Checked) ? 5 : 0;
                    Doctor_PreferenceDTO.OthersMetalCollar = txtOtherMetalCollar.Text;
                    Doctor_PreferenceDTO.LessClearanceInOcclusionPreference = (rbCallDoctorLessClrInOcclusion.Checked) ? 1 : (rbTrimOpposingLessClrInOcclusion.Checked) ? 2 : (rbTrimPrepWithRedCopingLessClrInOcclusion.Checked) ? 3 : (rbTrimPrepWithoutRedCopingLessClrInOcclusion.Checked) ? 4 : (rbMetalOcclusionLessClrInOcclusion.Checked) ? 5 : (rbMetalIslandLessClrInOcclusion.Checked) ? 6 : 0;
                    Doctor_PreferenceDTO.UndercutsInPrepPreference = (rbCallDoctorUndercut.Checked) ? 1 : (rbTrimPrepWithRedCopingUndercut.Checked) ? 2 : (rbAdjPrepWithRedCopingMarkInRedUndercut.Checked) ? 3 : (rbOtherUndercut.Checked) ? 4 : 0;
                    Doctor_PreferenceDTO.OthersUndercuts = txtOtherUndercut.Text;
                    Doctor_PreferenceDTO.ImpressionIssuePreference = (rbCallDoctorImpression.Checked) ? 1 : (rbGoAheadImpression.Checked) ? 2 : 0;
                    Doctor_PreferenceDTO.CreatedByID = objLogin_Information.LoginUserID;
                    Doctor_PreferenceDTO.ModifyByID = objLogin_Information.LoginUserID;

                    Result = new BL_Common.Form_Common_Method().Save_Doctor_Preference(Doctor_PreferenceDTO);
                    if (Result == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "SuccessDiv", "ShowDivOnSuccess();", true);
                    }
                    else
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "ErrorDiv", "ShowDivOnError();", true);
                }
                else
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "WarningDiv", "ShowDivOnWarning();", true);

            }
            catch
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "ErrorDiv", "ShowDivOnError();", true);
            }
            finally
            {
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "UpdatePanelDiv", "onUpdatePanelcall();", true);
                ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "UpdatePanelDiv", "onUpdatePanelcall();", true);
            }
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Close_Window", "CloseThisPage();", true);
            ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "Close_Window", "CloseThisPage();", true);
        }

        public void SetDoctorPreferences(int custId, int custBranchId, int doctorId, bool IsForView)
        {
            try
            {
                List<BL_Common.PP_MCustomer_Branch_Doctor_PreferenceDTO> doctorPreferenceDTOList = new List<BL_Common.PP_MCustomer_Branch_Doctor_PreferenceDTO>();

                doctorPreferenceDTOList = new BL_Common.Form_Common_Method().Get_Doctor_PreferenceDTO(new BL_Common.PP_MCustomer_Branch_Doctor_PreferenceDTO() { CustomerID = custId, DoctorID = doctorId, CustomerBranchID = custBranchId, IsForView = IsForView });
                if (doctorPreferenceDTOList != null && doctorPreferenceDTOList.Count > 0)
                {
                    if (doctorPreferenceDTOList[0].Date != null && doctorPreferenceDTOList[0].Date != DateTime.MinValue)
                    {
                        txtDate.Text = doctorPreferenceDTOList[0].Date.ToString("MM'/'dd'/'yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    }
                    txtCustomerName.Text = doctorPreferenceDTOList[0].CustomerName;
                    txtBranchName.Text = doctorPreferenceDTOList[0].BranchName;
                    txtDoctorName.Text = doctorPreferenceDTOList[0].DoctorName;
                    txtPhone.Text = doctorPreferenceDTOList[0].Phone;
                    txtCell.Text = doctorPreferenceDTOList[0].Cell;
                    txtAddress.Text = doctorPreferenceDTOList[0].Address;
                    txtCity.Text = doctorPreferenceDTOList[0].City;
                    txtEmail.Text = doctorPreferenceDTOList[0].Email;
                    txtState.Text = doctorPreferenceDTOList[0].State;
                    txtWebsite.Text = doctorPreferenceDTOList[0].Website;
                    txtOfficeHrs.Text = doctorPreferenceDTOList[0].Office_Hours;
                    if (doctorPreferenceDTOList[0].AssistPersonMode == 1)
                        rbDoctor.Checked = true;
                    else
                        rbAssistant.Checked = true;

                    txtAssistPerson.Text = doctorPreferenceDTOList[0].AssistantPersonName;
                    if (doctorPreferenceDTOList[0].AssistContactMode == 1)
                        rbAsistEmail.Checked = true;
                    else
                        rbAsistText.Checked = true;
                    txtAssistContact.Text = doctorPreferenceDTOList[0].AssistantContact;

                    ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "Pref1", "setRadioButtonValue('rbgMargin','" + doctorPreferenceDTOList[0].MarginPreference + "');", true);
                    txtOtherMargin.Text = doctorPreferenceDTOList[0].OthersMargin;
                    ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "Pref2", "setRadioButtonValue('rbgContact','" + doctorPreferenceDTOList[0].ContactPreference + "');", true);
                    txtOtherContact.Text = doctorPreferenceDTOList[0].OthersContact;
                    ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "Pref3", "setRadioButtonValue('rbgOcclusion','" + doctorPreferenceDTOList[0].OcclusionPreference + "');", true);
                    txtOtherOcclusion.Text = doctorPreferenceDTOList[0].OthersOcclusion;
                    ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "Pref4", "setRadioButtonValue('rbgPointicDesign','" + doctorPreferenceDTOList[0].PointicDesignPreference + "');", true);
                    txtOtherPointicDesign.Text = doctorPreferenceDTOList[0].OthersPointicDesign;
                    ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "Pref5", "setRadioButtonValue('rbgMetalCollar','" + doctorPreferenceDTOList[0].MetalCollarPreference + "');", true);
                    txtOtherMetalCollar.Text = doctorPreferenceDTOList[0].OthersMetalCollar;
                    ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "Pref6", "setRadioButtonValue('rbgLessClrInOcclusion','" + doctorPreferenceDTOList[0].LessClearanceInOcclusionPreference + "');", true);
                    ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "Pref7", "setRadioButtonValue('rbgUndercuts','" + doctorPreferenceDTOList[0].UndercutsInPrepPreference + "');", true);
                    txtOtherUndercut.Text = doctorPreferenceDTOList[0].OthersUndercuts;
                    ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "Pref8", "setRadioButtonValue('rbgImpression','" + doctorPreferenceDTOList[0].ImpressionIssuePreference + "');", true);

                    ScriptManager.RegisterStartupScript(this.upnlContent, typeof(UpdatePanel), "ShowUpnlOtherTextBoxes", "ShowOthersTextboxes();", true);

                }
                else
                {
                    ClearAllSelection();
                }
            }
            catch { }
        }

    }
}
