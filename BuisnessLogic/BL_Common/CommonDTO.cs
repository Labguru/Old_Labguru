using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BL_Common
{
    class CommonDTO
    {
    }
    //sdrrssfsf
    public class SMSTransationDTO
    {
        //sanjay jj
        public Guid SMSTransactionID { get; set; }
        public int OrganisationUnitID { get; set; }
        public string SituationDescription { get; set; }
        public int CustomerID { get; set; }
        public string TransactionNumber { get; set; }
        public int SMSTypeID { get; set; }
        public string MobileNumber { get; set; }
        public string MessageText { get; set; }
        public DateTime ScheduledOn { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public bool SentStatus { get; set; }
        public DateTime SentOn { get; set; }
        public string SentStatusMessage { get; set; }
        public short SituationCode { get; set; }
        public int BranchID { get; set; }
        public bool IsGroupCustomer { get; set; }
        public string JobEntryNo { get; set; }
        public int DoctorID { get; set; }
        public bool IsManualEmail { get; set; }
        public bool IsManualSMS { get; set; }
        public string FromMonthName { get; set; }
        public int FromYear { get; set; }

        public bool isKarixService { get; set; }

        public string fullAPIURL { get; set; }

    }

    public class SMSTemplateDTO
    {
        public Guid SMSTemplateID { get; set; }
        public Guid ClinicID { get; set; }
        public Guid SituationID { get; set; }
        public int SMSCategoryID { get; set; }
        public string FromPhoneNumber { get; set; }
        public string FromSenderID { get; set; }
        public string Message { get; set; }
        public Guid EffectiveDate { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public string LastUpdatedBy { get; set; }
    }

    public class CommonDisplayDTO
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int SituationID { get; set; }//1. Customer; 2.Employee
        public int ProductID { get; set; }
        public int ReferenceID { get; set; }
        public string ImpNo { get; set; }

    }

    [Serializable]
    public class PP_TJobEntry_OtherInfoDTO
    {
        public int OtherInfoID { get; set; }
        public int ReferenceID { get; set; }
        public int JobEntryID { get; set; }
        public int JobEntryReferenceID { get; set; }
        public int ProductID { get; set; }
        public int JobDesignID { get; set; }
        public string JobEntryNo { get; set; }
        public bool Shoulder { get; set; }
        public bool DeepChamper { get; set; }
        public bool LightChamfer { get; set; }
        public bool ShoulderWithBevel { get; set; }
        public bool FeatherEdge { get; set; }
        public bool Chamfer { get; set; }
        public bool TrayIn { get; set; }
        public bool BisqueBake { get; set; }
        public bool CopingTryIn { get; set; }
        public bool PMMATryIn { get; set; }
        public bool Final { get; set; }
        public bool TrayIn_Other { get; set; }
        public string TrayIn_Remarks { get; set; }
        public bool ImpressionUL { get; set; }
        public bool ImpressionLower { get; set; }

        public bool FullArch { get; set; }
        public bool HalfArch { get; set; }
        public bool Articulator { get; set; }
        public bool Bite { get; set; }
        public bool ModuleUL { get; set; }
        public bool ModelsLower { get; set; }
        public bool Photos { get; set; }
        public bool Enclosed_Other { get; set; }
        public string Enclosed_Remarks { get; set; }
        public bool Light { get; set; }
        public bool Medium { get; set; }
        public bool Heavy { get; set; }
        public bool FollRelief { get; set; }
        public bool PositiveContact { get; set; }
        public bool MetalOcculusal { get; set; }
        public bool ReductionCoping { get; set; }
        public bool AdjustOpposite { get; set; }
        public bool Broad_CE { get; set; }
        public bool Light_CE { get; set; }
        public bool Tight_CE { get; set; }
        public bool Facial180 { get; set; }
        public bool AllAround360 { get; set; }
        public bool ModifiedRidge { get; set; }
        public bool FullRidge { get; set; }
        public bool Sanitary { get; set; }
        public bool Ovate { get; set; }
        public bool NoMetalCollar { get; set; }
        public bool MetalLingualCollar { get; set; }
        public bool MetalCollar360 { get; set; }
        public bool MetalOccusal_Lingual { get; set; }
        public bool MetalIsland { get; set; }
        public string OtherInstructions { get; set; }
        public short CreatedByID { get; set; }
        public DateTime CreationDate { get; set; }
        public short ModifyByID { get; set; }
        public DateTime ModificationDate { get; set; }
        public bool edit { get; set; }
        public bool delete { get; set; }

        //New Options added
        public bool Photos_Email { get; set; }
        public bool Photos_Case { get; set; }
        public bool Photos_Rx { get; set; }
        public bool Dark { get; set; }
        public bool Staining_Pan { get; set; }
        public bool Tobacco { get; set; }
        public bool Florocis { get; set; }
        public bool Occlusal_Others { get; set; }
        public string Occlusal_Remarks { get; set; }
        public bool CloseEmbrasures { get; set; }
        public bool DiastemaCloseMesial { get; set; }
        public bool CloseDistal { get; set; }
        public bool Bullet { get; set; }
        public bool MetalCollar180 { get; set; }
        public bool pointMetalColor { get; set; }
        public bool GumsMargin { get; set; }
        public bool DeepMargin { get; set; }
        public bool StudyModel { get; set; }
        public bool PD { get; set; }
        public bool ShoulderPorcelain { get; set; }
        public bool PinkPorcelain { get; set; }
        public bool BiteRaise5mm { get; set; }
        public bool BiteRaise6mm { get; set; }
        public bool BiteRaise7mm { get; set; }


        public bool Jig { get; set; }
        public bool BallTop { get; set; }
        public bool ImpressionPostScrew { get; set; }
        public bool Analog { get; set; }
        public bool GingivalMask { get; set; }
        public bool Abutment { get; set; }
        public bool CementRetained { get; set; }
        public bool ScrewRetained { get; set; }
        public bool CRWithScrewAccessHole { get; set; }
        public bool AbutmentFinishLine { get; set; }
        public bool GingivalFinishLine { get; set; }
        public bool Supragingival { get; set; }
        public bool Dot5mm_Subgingival { get; set; }
        public bool Equigingival { get; set; }
        public bool OnemmSubgingival { get; set; }

        public bool TripleTray { get; set; }
        public string TripleTray_Color { get; set; }
        public bool NoHighPoint { get; set; }
        public bool SmallScrew { get; set; }
        public bool TTFullArch { get; set; }
        public bool TTHalfArch { get; set; }
        public string Articulator_Qty { get; set; }
        public string FullArch_Qty { get; set; }
        public string HalfArch_Qty { get; set; }
        public string Jig_Qty { get; set; }
        public string BallTop_Qty { get; set; }
        public string ImpPostScrew_Qty { get; set; }
        public string Analog_Qty { get; set; }
        public string GingivalMask_Qty { get; set; }
        public string Abutment_Qty { get; set; }
        public string SmallScrew_Qty { get; set; }
        public string TTFullArch_Qty { get; set; }
        public string TTHalfArch_Qty { get; set; }
        public bool SettingTry { get; set; }
        public bool DesignCPD { get; set; }
        public bool JIGGtry { get; set; }



        public bool FinalImpU { get; set; }
        public bool FinalImpL { get; set; }
        public bool FrontOcclusionView { get; set; }
        public bool RightOcclusionView { get; set; }
        public bool LeftOcclusionView { get; set; }
        public bool UpperOcclusalView { get; set; }
        public bool LowerOcclusalView { get; set; }
        public bool FrontFaceNotSmiling { get; set; }
        public bool FrontFaceSmiling { get; set; }
        public bool ProfileNotSmiling { get; set; }
        public bool ProfileSmiling { get; set; }
        public bool threeFourthFaceSmiling { get; set; }
        public bool OPG { get; set; }
        public bool LatCeph { get; set; }
        public bool CBCT { get; set; }

        public bool Anterior { get; set; }
        public bool FullArchOther { get; set; }
        public string LocalOutstation { get; set; } = "";
        public DateTime OutstationPatientDate { get; set; }
        public string TentativePlan { get; set; } = "";
        public bool AlginateImpression { get; set; }

        public bool finalmodelupper { get; set; }
        public bool finalmodellower { get; set; }

        public int CaseTypeID { get; set; }
        public int DigitalDentistID { get; set; }


        public int FI_Upper_Fr { get; set; }
        public int FI_Upper_To { get; set; }
        public int FI_Lower_Fr { get; set; }
        public int FI_Lower_To { get; set; }

    }

    [Serializable]
    public class PP_TJobEntry_Preference1
    {
        public int JobEntryPrefID { get; set; }
        public int ReferenceID { get; set; }
        public int CustomerID { get; set; }
        public int CustomerBranchID { get; set; }
        public int DoctorID { get; set; }
        public string JobEntryNo { get; set; } = "";
        public bool Shoulder { get; set; }
        public bool DeepChamper { get; set; }
        public bool LightChamfer { get; set; }
        public bool ShoulderWithBevel { get; set; }
        public bool FeatherEdge { get; set; }
        public bool Chamfer { get; set; }
        public bool TrayIn { get; set; }
        public bool BisqueBake { get; set; }
        public bool CopingTryIn { get; set; }
        public bool PMMATryIn { get; set; }
        public bool Final { get; set; }
        public bool TrayIn_Other { get; set; }
        public string TrayIn_Remarks { get; set; } = "";
        public bool ImpressionUL { get; set; }

        public bool ImpressionLower { get; set; }
        public bool Bite { get; set; }
        public bool ModuleUL { get; set; }
        public bool ModelsLower { get; set; }
        public bool Photos { get; set; }
        public bool Enclosed_Other { get; set; }
        public string Enclosed_Remarks { get; set; } = "";
        public bool Light { get; set; }
        public bool Medium { get; set; }
        public bool Heavy { get; set; }
        public bool FollRelief { get; set; }
        public bool PositiveContact { get; set; }
        public bool MetalOcculusal { get; set; }
        public bool ReductionCoping { get; set; }
        public bool AdjustOpposite { get; set; }
        public bool Broad_CE { get; set; }
        public bool Light_CE { get; set; }
        public bool Tight_CE { get; set; }
        public bool Facial180 { get; set; }
        public bool AllAround360 { get; set; }
        public bool ModifiedRidge { get; set; }
        public bool FullRidge { get; set; }
        public bool Sanitary { get; set; }
        public bool Ovate { get; set; }
        public bool NoMetalCollar { get; set; }
        public bool MetalLingualCollar { get; set; }
        public bool MetalCollar360 { get; set; }
        public bool MetalOccusal_Lingual { get; set; }
        public bool MetalIsland { get; set; }
        public string OtherInstructions { get; set; } = "";
        public short CreatedByID { get; set; }
        public DateTime CreationDate { get; set; }
        public short ModifyByID { get; set; }
        public DateTime ModificationDate { get; set; }
        public bool edit { get; set; }
        public bool delete { get; set; }

        //New Options added
        public bool Photos_Email { get; set; }
        public bool Photos_Case { get; set; }
        public bool Photos_Rx { get; set; }
        public bool Dark { get; set; }
        public bool Staining_Pan { get; set; }
        public bool Tobacco { get; set; }
        public bool Florocis { get; set; }
        public bool Occlusal_Others { get; set; }
        public string Occlusal_Remarks { get; set; } = "";
        public bool CloseEmbrasures { get; set; }
        public bool DiastemaCloseMesial { get; set; }
        public bool CloseDistal { get; set; }
        public bool Bullet { get; set; }
        public bool MetalCollar180 { get; set; }
        public bool pointMetalColor { get; set; }
        public bool GumsMargin { get; set; }
        public bool DeepMargin { get; set; }
        public bool StudyModel { get; set; }
        public bool PD { get; set; }
        public bool ShoulderPorcelain { get; set; }
        public bool PinkPorcelain { get; set; }
        public bool BiteRaise5mm { get; set; }
        public bool BiteRaise6mm { get; set; }
        public bool BiteRaise7mm { get; set; }




        public bool FullArch { get; set; }
        public bool HalfArch { get; set; }
        public bool Articulator { get; set; }

        public string Articulator_Qty { get; set; } = "";
        public bool Jig { get; set; }
        public bool BallTop { get; set; }
        public bool ImpressionPostScrew { get; set; }
        public bool Analog { get; set; }
        public bool GingivalMask { get; set; }
        public bool Abutment { get; set; }
        public bool CementRetained { get; set; }
        public bool ScrewRetained { get; set; }
        public bool CRWithScrewAccessHole { get; set; }
        public bool AbutmentFinishLine { get; set; }
        public bool GingivalFinishLine { get; set; }
        public bool Supragingival { get; set; }
        public bool Dot5mm_Subgingival { get; set; }
        public bool Equigingival { get; set; }
        public bool OnemmSubgingival { get; set; }

        public bool TripleTray { get; set; }
        public string TripleTray_Color { get; set; } = "";
        public bool NoHighPoint { get; set; }
        public bool SmallScrew { get; set; }
        public bool TTFullArch { get; set; }
        public bool TTHalfArch { get; set; }


        public string FullArch_Qty { get; set; } = "";
        public string HalfArch_Qty { get; set; } = "";
        public string Jig_Qty { get; set; } = "";
        public string BallTop_Qty { get; set; } = "";
        public string ImpPostScrew_Qty { get; set; } = "";
        public string Analog_Qty { get; set; } = "";
        public string GingivalMask_Qty { get; set; } = "";
        public string Abutment_Qty { get; set; } = "";
        public string SmallScrew_Qty { get; set; } = "";
        public string TTFullArch_Qty { get; set; } = "";
        public string TTHalfArch_Qty { get; set; } = "";
        public bool SettingTry { get; set; }
        public bool DesignCPD { get; set; }
        public bool JIGGtry { get; set; }


        public bool FinalImpU { get; set; }
        public bool FinalImpL { get; set; }
        public bool FrontOcclusionView { get; set; }
        public bool RightOcclusionView { get; set; }
        public bool LeftOcclusionView { get; set; }
        public bool UpperOcclusalView { get; set; }
        public bool LowerOcclusalView { get; set; }
        public bool FrontFaceNotSmiling { get; set; }
        public bool FrontFaceSmiling { get; set; }
        public bool ProfileNotSmiling { get; set; }
        public bool ProfileSmiling { get; set; }
        public bool threeFourthFaceSmiling { get; set; }
        public bool OPG { get; set; }
        public bool LatCeph { get; set; }
        public bool CBCT { get; set; }

        public bool Anterior { get; set; }
        public bool FullArchOther { get; set; }
        public string LocalOutstation { get; set; }
        public DateTime OutstationPatientDate { get; set; }
        public string TentativePlan { get; set; }
        public bool AlginateImpression { get; set; }
        public bool finalmodelupper { get; set; }
        public bool finalmodellower { get; set; }

        public bool chkRubberBase { get; set; }
        public bool chkAlginate { get; set; }


        public int FI_Upper_Fr { get; set; }
        public int FI_Upper_To { get; set; }
        public int FI_Lower_Fr { get; set; }
        public int FI_Lower_To { get; set; }
    }

    public class Document_FilesDTO
    {
        public int ID { get; set; }
        public int DocumentID { get; set; }
        public int VersionNumber { get; set; }
        public int RelatedVersionID { get; set; }
        public int RelatedVersionNumber { get; set; }
        public int FolderId { get; set; }
        public int StatusID { get; set; }
        public string Description { get; set; }
        public string FileName { get; set; }
        public string VirtualFilePath { get; set; }
        public string PhysicalFilePath { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string LastUpdatedBy { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime PublishOn { get; set; }
        public DateTime ExpirationOn { get; set; }
        public string FileSize { get; set; }
        public string FileType { get; set; }
        public string UploadedFileName { get; set; }
        public Guid rowguid { get; set; }
        public string TransactionNumber { get; set; }
        public Guid EmailAttachmentsID { get; set; }
        public bool IsManual { get; set; }
    }

    public class EmailTransactionDTO
    {
        public Guid EmailTransactionID { get; set; }
        //  public Guid ClinicID { get; set; }
        public int EmailTypeID { get; set; }
        public string EmailTo { get; set; }
        public string EmailFrom { get; set; }
        public string EmailCC { get; set; }
        public string EmailBcc { get; set; }
        public string Subject { get; set; }
        public string MessageText { get; set; }
        public Guid EmailAttachmentsID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Status { get; set; }
        public DateTime SentOn { get; set; }
        public bool IsDeleted { get; set; }
        public string EmailFromName { get; set; }
        public string EmailToName { get; set; }
        public DateTime ScheduledOn { get; set; }
        public int OrganisationUnitID { get; set; }
        public string SituationDescription { get; set; }
        public int CustomerID { get; set; }
        public string TransactionNumber { get; set; }
        public short SituationCode { get; set; }
        public int BranchID { get; set; }
        //public List<Attachment> Attachements { get; set; }
        public string ErrorMsg { get; set; }
        public string JobEntryNo { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SenderName { get; set; }
        public string Host { get; set; }
        public string Port { get; set; }
        public int DoctorID { get; set; }
        public bool IsManual { get; set; }
        public string IsTransfer { get; set; }
    }

    public class TM_TTicketRegister_OtherInfoDTO
    {
        public string TransactionNo { get; set; }
        public bool Void { get; set; }
        public bool RepeatImpression { get; set; }
        public bool Mesial { get; set; }
        public bool Distal { get; set; }
        public bool Buccal { get; set; }
        public bool Lingual { get; set; }
        public bool PrepAdjustment { get; set; }
        public bool AdjustOpposing { get; set; }
        public bool MetalSpot { get; set; }
        public bool MetalOcclusionOnly { get; set; }
        public bool Facing { get; set; }
        public bool MetalTryIn { get; set; }
        public bool ReductionCoping { get; set; }
        public bool AdjPrepMarkRed { get; set; }
        public bool ucRepeatImpression { get; set; }
        public bool Abutment { get; set; }
        public bool Analog { get; set; }
        public bool Shade { get; set; }
        public bool StumpShade { get; set; }
        public bool RedoReason { get; set; }
        public bool PhotosRequired { get; set; }
        public bool ConfirmPreperation { get; set; }
        public bool ConfirmBiteRegistration { get; set; }
        public bool BiteRegistrationNeeded { get; set; }
        public bool Labial { get; set; }
        public bool Lingual1 { get; set; }
        public bool Lineangles { get; set; }
        public bool Allwalls { get; set; }
        public bool Blockthecavity { get; set; }
        public bool Useasretention { get; set; }
        public bool Mesial1 { get; set; }
        public bool Distal1 { get; set; }
        public bool Reduceaspermarking { get; set; }
        public bool NA { get; set; }
        public int CreatedByID { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifiedByID { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool Out_or_Arch { get; set; }
        public bool Change_Product { get; set; }
        public bool Product_Confirm { get; set; }
        public bool Need_Models { get; set; }
        public bool Extra_Alloy { get; set; }
        public bool Call_Dr { get; set; }
        public bool Keep_Close_Diastema { get; set; }
        public bool Maintain_The_Diastema { get; set; }
        public bool Extra_Prep { get; set; }
        public bool Other_Query { get; set; }
    }


    [Serializable]
    public class PP_MCustomer_Branch_Doctor_PreferenceDTO
    {
        public int CustomerID { get; set; }
        public int CustomerBranchID { get; set; }
        public int DoctorID { get; set; }
        public DateTime Date { get; set; }
        public string Phone { get; set; }
        public string Cell { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public string State { get; set; }
        public string Website { get; set; }
        public string Office_Hours { get; set; }
        public int AssistPersonMode { get; set; }
        public string AssistantPersonName { get; set; }
        public int AssistContactMode { get; set; }
        public string AssistantContact { get; set; }
        public int MarginPreference { get; set; }
        public string OthersMargin { get; set; }
        public int ContactPreference { get; set; }
        public string OthersContact { get; set; }
        public int OcclusionPreference { get; set; }
        public string OthersOcclusion { get; set; }
        public int PointicDesignPreference { get; set; }
        public string OthersPointicDesign { get; set; }
        public int MetalCollarPreference { get; set; }
        public string OthersMetalCollar { get; set; }
        public int LessClearanceInOcclusionPreference { get; set; }
        public int UndercutsInPrepPreference { get; set; }
        public string OthersUndercuts { get; set; }
        public int ImpressionIssuePreference { get; set; }
        public int CreatedByID { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifyByID { get; set; }
        public DateTime ModificationDate { get; set; }
        public bool IsForView { get; set; }
        public string CustomerName { get; set; }
        public string BranchName { get; set; }
        public string DoctorName { get; set; }
    }

    [Serializable]
    public class PP_MCustomer_Branch_InfoDTO
    {
        public int CustomerBranchID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int CustomerAreaID { get; set; }
        public string ContactPerson { get; set; }
        public List<PP_MCustomer_Branch_DoctorDTO> BranchDoctorList { get; set; }

    }

    [Serializable]
    public class PP_MCustomer_Branch_DoctorDTO
    {
        public int DoctorID { get; set; }
        public int CustomerBranchID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }

    [Serializable]

    public class PP_TCaseEntryDTO
    {
        public int StatusID { get; set; }

        public string TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public string AlternateNumber { get; set; }

        public int CustomerID { get; set; }

        public string Customer { get; set; }

        public string Doctor { get; set; }

        public string Patient { get; set; }

        public int BranchID { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string Product { get; set; }

        public string Type { get; set; }

        public string ToothNo { get; set; }

        public DateTime DownloadTime { get; set; }

        public DateTime UploadTime { get; set; }

        public string TechName { get; set; }

        public string RxFileDownload { get; set; }

        public string Ageing { get; set; }

        public int Units { get; set; }

        public int UploadedFiles { get; set; }

        public int DownloadedFiles { get; set; }

        public string Status { get; set; }

        public string Instructions { get; set; }

        public string EmailID { get; set; }

        public string PortalUser { get; set; }

        public int ProductID { get; set; }

        public int NatureOfBusinessID { get; set; }

        public int LoginUserID { get; set; }

        public int LoginOrganizationUnitID { get; set; }

        public int RTID { get; set; }

        public int RoleID { get; set; }

        public int ServiceTypeID { get; set; }
    }

    public class Attendance
    {
        public int CID { get; set; }
        public int GtNo { get; set; }
        public string EmpID { get; set; }
        public string CardID { get; set; }
        public DateTime dt { get; set; }
        public string Empname { get; set; }
        public string location { get; set; }
    }

    #region Job Entry AutoComplete
    [Serializable]
    public class ProductsWithOutputDTO
    {
        public string Message { get; set; }
        public List<ProductsDTO> ProductsList { get; set; }
    }

    [Serializable]
    public class JobDesignDTO
    {
        public int JobDesignID { get; set; }
        public int LanguageId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModificationDate { get; set; }
    }

    [Serializable]
    public class ProductsDTO
    {
        public int ProductID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool RequiredAlloy { get; set; }
        public int AlloyID { get; set; }
        public bool UserCanChangeAlloy { get; set; }
        public string AlloyCode { get; set; }
        public string Alloy { get; set; }
        public int DefaultProcessPlanID { get; set; }
    }

    [Serializable]
    public class ProductDesignDTO
    {
        public ProductsDTO productsDTO { get; set; }
        public JobDesignDTO jobDesignDTO { get; set; }
    }

    [Serializable]
    public class OrganizationUnitWithUserDTO
    {
        public int OrganizationUnitID { get; set; }
        public int CompanyID { get; set; }
        public string CompanyCode { get; set; }
        public string Company { get; set; }
        public string OrganizationUnitCode { get; set; }
        public string OrganizationUnit { get; set; }
        public DateTime OUCalendarStartingDate { get; set; }
        public bool MaintainIndependentStandardCost { get; set; }
        public int RegionalLanguageID { get; set; }
    }

    [Serializable]
    public class PP_MCustomerDTO
    {
        public int CustomerID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int ParentCustomerID { get; set; }
        public string ParentCustomerCode { get; set; }
        public string ParentCustomer { get; set; }
        public bool IsGroupCustomer { get; set; }
        public string Description1 { get; set; }
        public int ProductID { get; set; }
        public string ProductCode { get; set; }
        public string Product { get; set; }
        public int PreferenceFeedBackID { get; set; }
        public int BranchID { get; set; }
        public string BranchCode { get; set; }
        public string Branch { get; set; }
        public int PayTermID { get; set; }
        public string PaytermCode { get; set; }
        public string Payterm { get; set; }
        public int DueDays { get; set; }
        public int CurrencyID { get; set; }
        public string Currency { get; set; }
        public int GroupTCDID { get; set; }
        public string GroupTCDCode { get; set; }
        public string GroupTCD { get; set; }
        public int EmergencyGroupTCDID { get; set; }
        public string EmergencyGroupTCDCode { get; set; }
        public string EmergencyGroupTCD { get; set; }
        public decimal CustomerCreditLimit { get; set; }
        public decimal SingleInvoiceCreditLimit { get; set; }
        public bool OverruleCreditCheck { get; set; }
        public string OverruleReason { get; set; }
        public decimal ShippingCharges { get; set; }
        public bool RateFix { get; set; }
        public decimal RatePerShipment { get; set; }
        public int ShipmentRateSheetID { get; set; }
        public bool ShippingChargeApply { get; set; }
        public int ParentPriceListID { get; set; }
        public string ParentPriceListCode { get; set; }
        public string ParentPriceListDescription { get; set; }
        public string ContactPerson { get; set; }
    }

    [Serializable]
    public class CommonParamDTO
    {
        public int SoftwareSubComponentID { get; set; }
        public int OrganizationLanguageID { get; set; }
        public int LoginLanguageid { get; set; }
        public int DoctorID { get; set; }
        public int CustomerID { get; set; }
        public int CustomerBranchID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool ForQuickSearch { get; set; }
        public int ReasonTypeID { get; set; }
        public int CustomerAreaID { get; set; }
        public int ParentCustomerID { get; set; }
        public bool ShowParentCustomerBranchOnly { get; set; }
    }

    [Serializable]
    public class CourierParamDTO
    {
        public int SoftwareSubComponentID { get; set; }
        public int OrganizationLanguageID { get; set; }
        public int LoginLanguageid { get; set; }
        public int CourierID { get; set; }
        public bool IsDefault { get; set; }
        public bool ShowAll { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string TrackingURLPrefix { get; set; }
        public string TrackingURLSuffix { get; set; }
        public bool ForQuickSearch { get; set; }
    }

    [Serializable]
    public class CourierOutputDTO
    {
        public int CourierID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }

    [Serializable]
    public class DoctorDTO
    {
        public int DoctorID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }

    [Serializable]
    public class BranchDTO
    {
        public int CustomerBranchID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }

    [Serializable]
    public class CommonReasonOutputDTO
    {
        public int ReasonID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }

    [Serializable]
    public class JobEntryParamsDTO
    {
        public int LoginCompanyID { get; set; }
        public int LoginUserID { get; set; }
        public int ExcludeCustomerID { get; set; }
        public int ParentCustomerID { get; set; }
        public int NatureOfBusinessID { get; set; }
        public bool ShowParentCustomer { get; set; }
        public bool IsGroupCustomer { get; set; }
        public bool ShowAll { get; set; }

        public int SoftwareSubComponentID { get; set; }

        public int OrganizationLanguageID { get; set; }

        public int LoginLanguageID { get; set; }

        public string CodeDescription { get; set; }

        public int DepartmentID { get; set; }

        public bool ForQuickSearch { get; set; }

        public string Remarks { get; set; }

        public int OldEmpID { get; set; }

        public string JobEntryNo { get; set; }

        public int LoginReferenceID { get; set; }

        public int ProcessID { get; set; }

        public int LoginOrganizationUnitID { get; set; }

        public int LoginRoleTypeID { get; set; }

    }




    [Serializable]
    public class CUSTOMEROTHERINFO
    {
        public int CustomerID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int LoginCurrencyID { get; set; }
        public int LoginLoginChartOfAccountID { get; set; }
        public int AccountGroupID { get; set; }
        public int varLogingCompanyID { get; set; }
        public int ModifyByID { get; set; }
        public int ControlAccountTypeID { get; set; }
        public int varCustomerAreaID { get; set; }
        public string varErrMsg { get; set; }
        public bool CustomizedPriceList { get; set; }
        public string MobileNO { get; set; }
        public string EmailID { get; set; }
        public int CustomerUserRoleIDPortal { get; set; }
        public int CustomerUserRoleIDMobileApp { get; set; }
        public bool CreateCustomerUser { get; set; }
        public string UserPassword { get; set; }
        public int SaleTypeGroupId {get;set;}
        public  int CostCenterId { get; set; }

    }


    [Serializable]
    public class JobEntry_RelatedInfo
    {
        public DateTime ExpectedDeliveryDate_new { get; set; }
        public int cmbCorrectionTypeID { get; set; }
        public bool chkISImplantCompany { get; set; }
        public bool chkRubberBase { get; set; }
        public bool chkAlginate { get; set; }
        public string txtImpressionPost { get; set; }
        public string txtLabAnalog { get; set; }
        public string txtImplant { get; set; }
        public bool chargeRedoCase { get; set; }
        public int chargeRedoCaseID { get; set; }
        public string PreRxNo { get; set; }
        public int DB_EmployeeID { get; set; }
        public string CaseEntryNo { get; set; }
        public int PlanTypeID { get; set; }
        public bool chkIsProductPriceChange { get; set; }
    }

    #endregion
    #region  Employee Other Info
    [Serializable]
    public class EmployeeOtherInfo
    {
        public int EmployeeID { get; set; }

        public string MiddelName { get; set; }
        public string LastName { get; set; }

        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public int City { get; set; }
        public string Pincode { get; set; }

        public string Parm_Address1 { get; set; }
        public string Parm_Address2 { get; set; }
        public int Parm_StateID { get; set; }
        public int Parm_CityID { get; set; }
        public string Parm_Pincode { get; set; }

        public string MobileNo1 { get; set; }
        public string MobileNo2 { get; set; }
        public string LandlineNumber { get; set; }
        public bool ConsiderForSalary { get; set; }
        public int NumberingsystemDetailID { get; set; }
        public bool IsTransfer { get; set; }
        public bool IsTransferred { get; set; }
        public string Applicable_For { get; set; }
        public int CategoryID { get; set; }
        public bool IsHRManager { get; set; }
        public int IsHRManagerID { get; set; }
        public int Year { get; set; }
        public int Months { get; set; }
        public string ActivityInterest { get; set; }
        public string Brief { get; set; }
        public int WorkStateID { get; set; }
        public int WorkCityID { get; set; }
        public bool PerformanceBonusApplicable { get; set; }
        public decimal PerformanceBonusAmt { get; set; }
        public int SubcategoryID { get; set; }
        public int QualificationID { get; set; }
        public bool HasRejoin { get; set; }
        public bool IsTargetBased { get; set; }
        public string AadhaarCard_Name { get; set; }
        public int ProcessID { get; set; }
        public int Subcategory1ID { get; set; }
        public bool DiwaliBonusApplicable { get; set; }
        public bool LeaveEncashmentApplicable { get; set; }

        public int RegionalHeadID { get; set; }

        public bool IsLeaveApplicable { get; set; }
        public string TransferFrom { get; set; }
        public string TransferTo { get; set; }
        
        public string CityCode { get; set; }
        public string Parm_StateCode { get; set; }
        public string Parm_CityCode { get; set; }
        public bool IsTransferFlag { get; set; }
        public string Qualification { get; set; }

    }

    #endregion


    public class RestrictProcessDTO
    {
        public int JobEntryID { get; set; }
        public int JobEntryReferenceID { get; set; }
        public int ProductID { get; set; }
        public int ProcessID { get; set; }
        public bool Chkval { get; set; }
        public int TotalCount { get; set; }
    }

    public class PP_TCaseEntryUSADTO
    {
        public int CaseEntryID { get; set; }
        public int CustomerPortalID { get; set; }
        public int StatusID { get; set; }
        public short CaseTypeID { get; set; }
        public string TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public string AlternateNumber { get; set; }
        public int CustomerID { get; set; }
        public string Doctor { get; set; }
        public string PatientFName { get; set; }
        public string PatientLName { get; set; }
        public string Gender { get; set; }
        public DateTime DueDate { get; set; }
        public string DueDateString { get; set; }
        public string Instructions { get; set; }
        public int CreatedbyID { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifyByID { get; set; }
        public DateTime ModificationDate { get; set; }
        public List<PP_TCaseEntryDetailDTO> detailedList { get; set; }
        public Guid AttachmentID { get; set; }
        public List<Document_FilesDTO> AttachedFiles { get; set; }
        public List<Document_FilesDTO> DesignCompletedFiles { get; set; }
        public int BranchID { get; set; }
        public DateTime DownloadDateTime { get; set; }
        public DateTime UploadDateTime { get; set; }
        public int DownloadedByID { get; set; }
        public int UploadedByID { get; set; }
        public string BranchCode { get; set; }
        public string Status { get; set; }
        public int UploadedFiles { get; set; }
        public int CompletedFiles { get; set; }
        public string products { get; set; }
        public string files { get; set; }
        public int MillingPlaceID { get; set; }
        public int ProductCategoryID { get; set; }
        public string TrackingNo { get; set; }
        public int DeliveryModeID { get; set; }
        public string TrackingUrl { get; set; }
        public string TryinFinish { get; set; }
    }

    public class PP_TCaseEntryDetailDTO
    {
        public int CaseEntryDetailID { get; set; }
        public int CaseEntryID { get; set; }
        public int ProductID { get; set; }
        public int DesignID { get; set; }
        public string ToothNo { get; set; }
        public decimal Units { get; set; }
        public int CreatedbyID { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifyByID { get; set; }
        public DateTime ModificationDate { get; set; }
        public string ProductString { get; set; }
        public string DesignString { get; set; }
        public bool IsDeleted { get; set; }
        public decimal PriceRate { get; set; }
        public decimal Amount { get; set; }
        public int ProductCategoryID { get; set; }
        public bool IsGlazeApplicable { get; set; }
        public bool IsRushApplicable { get; set; }
        public string Shade { get; set; }
        public List<CaseEntryDesignDetailDTO> ponticDesigns { get; set; }
    }

    public class CaseEntryDesignDetailDTO
    {
        public int CaseEntryDesignDetailID { get; set; }
        public int CaseEntryDetailID { get; set; }
        public string PonticToothNo { get; set; }
        public int PonticDesignID { get; set; }
        public string PonticDesign { get; set; }
        public int ProductID { get; set; }
        public int DesignID { get; set; }
        public bool IsDeleted { get; set; }
    }


    #region  DirectSale Other Info  /* add byrupesh*/
    [Serializable]
    public class DirectSaleOtherInfo
    {
        public int InfoID { get; set; }
        public int SSCID { get; set; }
        public int DirectSaleID { get; set; }
        public int ReferenceID { get; set; }
        public string Consignee { get; set; }
        public string Notify_Party { get; set; }
        public string Buyer_Other_Than_Consignee { get; set; }
        public string FDA_LicenceNo { get; set; }
        public int OriginCountryID { get; set; }
        public int DestinationCountryID { get; set; }
        public string Delivery { get; set; }
        public string Payment { get; set; }
        public string Pre_Carriage { get; set; }
        public string Place_Of_Receipt_Pre_Carriage { get; set; }
        public string Port_Of_Loading { get; set; }
        public string Port_Of_Discharge { get; set; }
        public string Final_Destination { get; set; }
        public string Marks_And_Nos { get; set; }
        public string No_And_Kind_Pkg { get; set; }
        public string Lot_No { get; set; }
        public string Manufacturing_Date { get; set; }
        public string Expiry_Date { get; set; }
        public string Net_Weight { get; set; }
        public string Gross_Weight { get; set; }
        public int CreatedbyID { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifyByID { get; set; }
        public DateTime ModificationDate { get; set; }
        public string MailID { get; set; }
        public string WebSite { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }


        public string ConsigneeName { get; set; }
        public string ConsigneeAddress { get; set; }
        public string ConsigneeContactPerson { get; set; }
        public string ConsigneeEmailID { get; set; }
        public string ConsigneeTaxID { get; set; }
        public string NotifyPartyName { get; set; }
        public string NotifyPartyAddress { get; set; }
        public string NotifyPartyContactPerson { get; set; }
        public string NotifyPartyEmailID { get; set; }
        public string NotifyPartyTaxID { get; set; }
        public string BuyerName { get; set; }
        public string BuyerAddress { get; set; }
        public string BuyerContactPerson { get; set; }
        public string BuyerEmailID { get; set; }
        public string BuyerTaxID { get; set; }


        public string ConsigneeContactNo{ get; set; }
        public string NotifyPartyContactNo { get; set; }
        public string BuyerContactNo { get; set; }
        public int AddressID { get; set; }
        public int PaymentID { get; set; }

        public string Quantity { get; set; }
        

    }

    #endregion


    [Serializable]
    public class PatientEntry_PreferenceDetailsDTO
    {
        public int PreferenceDetailsID { get; set; }
        public int PatientID { get; set; }
        public int ReferenceID { get; set; }
        public bool ImpressionUL { get; set; }
        public bool Bite { get; set; }
        public bool ModuleUL { get; set; }
        public bool ImpressionLower { get; set; }
        public bool ModelsLower { get; set; }
        public bool FullArch { get; set; }
        public string FullArch_Qty { get; set; }
        public bool FinalImpU { get; set; }
        public bool FinalImpL { get; set; }
        public bool FrontOcclusionView { get; set; }
        public bool RightOcclusionView { get; set; }
        public bool LeftOcclusionView { get; set; }
        public bool UpperOcclusalView { get; set; }
        public bool LowerOcclusalView { get; set; }
        public bool FrontFaceNotSmiling { get; set; }
        public bool FrontFaceSmiling { get; set; }
        public bool ProfileNotSmiling { get; set; }
        public bool ProfileSmiling { get; set; }
        public bool threeFourthFaceSmiling { get; set; }
        public bool OPG { get; set; }
        public bool LatCeph { get; set; }
        public bool CBCT { get; set; }
        public bool Anterior { get; set; }
        public bool FullArchOther { get; set; }
        public string LocalOutstation { get; set; } = "";
        public DateTime OutstationPatientDate { get; set; }
        public string TentativePlan { get; set; } = "";
        public bool finalmodelupper { get; set; }
        public bool finalmodellower { get; set; }
        public int CreatedbyID { get; set; }
        public DateTime CreationDate { get; set; }
        public int ModifyByID { get; set; }
        public DateTime ModificationDate { get; set; }
        public int Age { get; set; }
    }


    public class SMSTransation_NewDTO
    {
        //sanjay jj
        public int SoftwareSubComponentID { get; set; }
        public int ModuleID { get; set; }
        public int ModuleReferenceID { get; set; }
        public int EventID { get; set; }
        public int ProductID { get; set; }
        public int CustomerID { get; set; }
        public int OrganisationUnitID { get; set; }
        public string ModuleNumber { get; set; }
    }

    public class DesignUplaodDTO
    {
        public int CaseEntryID { get; set; }
        public int JobEntryID { get; set; }
        public int JobEntryReferenceID { get; set; }
        public int ModuleSSCID { get; set; }
        public int ModuleID { get; set; }
        public int ModuleReferenceID { get; set; }
        public string TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public int PortalStatusID { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public int LastActionByID { get; set; }
        public string LastActionDate { get; set; }
    }
}
