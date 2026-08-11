using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace BL_Common
{

    public class Florida
    {
        SqlDataAdapter SQL_MyDataAdapter;
        private SqlConnection con;
        SqlTransaction SQL_MyTran;
        private void connection()
        {
            string constr = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString"].ToString();
            con = new SqlConnection(constr);

        }


        //public int SyncJobEntry(PP_TJobEntry insertJobEntryDTO,
        //    List<PP_TJobEntryDetail> insertPP_TJobEntryDetailDTO,
        //    PP_TJobEntry_DesignDetail insertJobEntry_DesignDetailDTO,
        //    List<PP_TJobEntry_DesignDetail> insertJobEntry_DesignDetailDTO1,
        //    List<PP_TJobEntry_ToothDetail> insertJobEntry_ToothDetailDTO,
        //    List<PP_TJobEntry_OtherInfoDTO> insertJobEntry_OtherInfoDTO)
        //{
        //    var result = -1;

        //    InsertPP_TJobEntry(insertJobEntryDTO);
        //    InsertPP_TJobEntryDetail(insertPP_TJobEntryDetailDTO, insertJobEntry_DesignDetailDTO1);
        //    InsertPP_TJobEntry_DesignDetail(insertJobEntry_DesignDetailDTO);
        //    InsertPP_TJobEntry_ToothDetail(insertJobEntry_ToothDetailDTO);
        //    InsertPP_TJobEntry_OtherInfoDTO(insertJobEntry_OtherInfoDTO);

        //    return result;
        //}



        public int InsertPP_TJobEntry(PP_TJobEntry insertJobEntryDTO)
        {
            var result = -1;
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                //SqlTransaction transaction = conn.BeginTransaction();
                var p = new DynamicParameters();
                p.Add(name: "@SoftwareSubComponentID", value: insertJobEntryDTO.SoftwareSubComponentID);
                p.Add(name: "@LoginRoleTypeID", value: insertJobEntryDTO.LoginRoleTypeID);
                p.Add(name: "@LoginOrganizationUnitID", value: insertJobEntryDTO.LoginOrganizationUnitID);
                p.Add(name: "@LoginReferenceID", value: insertJobEntryDTO.LoginReferenceID);
                p.Add(name: "@LoginLanguageID", value: insertJobEntryDTO.LoginLanguageID);
                p.Add(name: "@JobTypeSoftwareSubComponentID", value: insertJobEntryDTO.JobTypeSoftwareSubComponentID);
                p.Add(name: "@NumberingsystemDetailID", value: insertJobEntryDTO.NumberingsystemDetailID);
                p.Add(name: "@Transactionnumber", value: insertJobEntryDTO.Transactionnumber);
                p.Add(name: "@Transactiondate", value: insertJobEntryDTO.Transactiondate);
                p.Add(name: "@ReferenceEntryNo", value: insertJobEntryDTO.ReferenceEntryNo);
                p.Add(name: "@EntryDate", value: insertJobEntryDTO.EntryDate);
                p.Add(name: "@ReferenceJobEntryID", value: insertJobEntryDTO.ReferenceJobEntryID);
                p.Add(name: "@ReferenceJobEntryReferenceID", value: insertJobEntryDTO.ReferenceJobEntryReferenceID);
                p.Add(name: "@Patient", value: insertJobEntryDTO.Patient);
                p.Add(name: "@ExpectedDeliveryDate", value: insertJobEntryDTO.ExpectedDeliveryDate);
                p.Add(name: "@CustomerID", value: insertJobEntryDTO.CustomerID);
                p.Add(name: "@ReferenceCustomerID", value: insertJobEntryDTO.ReferenceCustomerID);
                p.Add(name: "@ShadeGuideID", value: insertJobEntryDTO.ShadeGuideID);
                p.Add(name: "@BranchID", value: insertJobEntryDTO.BranchID);
                p.Add(name: "@IncomingAWBNo", value: insertJobEntryDTO.IncomingAWBNo);
                p.Add(name: "@CourierID", value: insertJobEntryDTO.CourierID);
                p.Add(name: "@Remark", value: insertJobEntryDTO.Remark);
                p.Add(name: "@InvoiceGenerated", value: insertJobEntryDTO.InvoiceGenerated);
                p.Add(name: "@EmergencyJob", value: insertJobEntryDTO.RepeatJob);
                p.Add(name: "@BadJobEntry", value: insertJobEntryDTO.BadJobEntry);
                p.Add(name: "@BadReasionID", value: insertJobEntryDTO.BadReasionID);
                p.Add(name: "@RedoReasionID", value: insertJobEntryDTO.RedoReasionID);
                p.Add(name: "@CorrectionReasionID", value: insertJobEntryDTO.CorrectionReasionID);
                p.Add(name: "@DoctorID", value: insertJobEntryDTO.DoctorID);
                p.Add(name: "@FullAndFinal", value: insertJobEntryDTO.FullAndFinal);
                p.Add(name: "@CreatedbyID", value: 1);
                p.Add(name: "@ModifyByID", value: 1);
                p.Add(name: "@AutomaticNumberingSystem", value: insertJobEntryDTO.AutomaticNumberingSystem);
                p.Add(name: "@Gender", value: insertJobEntryDTO.Gender);
                p.Add(name: "@ThirdPartylab", value: insertJobEntryDTO.ThirdPartylab);
                p.Add(name: "@OneDayRush", value: insertJobEntryDTO.OneDyRus);
                p.Add(name: "@TwoDayRush", value: insertJobEntryDTO.TwoDyRus);
                p.Add(name: "@LabRedo", value: insertJobEntryDTO.LabRedo);
                p.Add(name: "@LabRedoReasonID", value: insertJobEntryDTO.LabRedoReasonID);
                p.Add(name: "@DoctorRedo", value: insertJobEntryDTO.DoctorRedo);
                p.Add(name: "@DoctorRedoReasonID", value: insertJobEntryDTO.DoctorRedoReasonID);
                p.Add(name: "@RedoAttempt", value: insertJobEntryDTO.RedoAttempID);
                p.Add(name: "@OneDayExtra", value: insertJobEntryDTO.OneDayExtra);
                p.Add(name: "@ApprovedByID", value: insertJobEntryDTO.ApprovedBy);
                p.Add(name: "@IsDigitalCase", value: insertJobEntryDTO.IsDigitalCase);
                p.Add(name: "@JobEntryLocationID", value: insertJobEntryDTO.JobEntryLocationID);

                //Output Parameter
                p.Add("@JobEntryTransactionNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: -1);
                p.Add("@JobEntryID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                p.Add("@JobEntryReferenceID", dbType: DbType.Int32, direction: ParameterDirection.Output);

                result = conn.Execute("usp_insert_PP_TJobEntry", p, commandType: CommandType.StoredProcedure, commandTimeout: 500);
                //transaction.Commit();
                insertJobEntryDTO.JobEntryTransactionNumber = p.Get<string>("@JobEntryTransactionNumber");
                insertJobEntryDTO.JobEntryID = p.Get<int>("@JobEntryID");
                insertJobEntryDTO.JobEntryReferenceID = p.Get<int>("@JobEntryReferenceID");

            }
            return result;

        }

        public int InsertPP_TJobEntryDetail(List<PP_TJobEntryDetail> insertJobEntryDetailDTO, List<PP_TJobEntry_DesignDetail> insertJobEntry_DesignDetailDTO, List<PP_TJobEntry_ToothDetail> insertJobEntry_ToothDetailDTO, List<PP_TJobEntry_OtherInfoDTO> pP_TJobEntry_OtherInfoDTO)
        {
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                var result = -1;
                try
                {
                    var p = new DynamicParameters();
                    for (int i = 0; i < insertJobEntryDetailDTO.Count; i++)
                    {

                        p.Add(name: "@ModuleSSCID", value: insertJobEntryDetailDTO[i].ModuleSSCID);
                        p.Add(name: "@ModuleReferenceID", value: insertJobEntryDetailDTO[i].ModuleReferenceID);
                        p.Add(name: "@JobEntryID", value: insertJobEntryDetailDTO[i].JobEntryID);
                        p.Add(name: "@JobEntryReferenceID", value: insertJobEntryDetailDTO[i].JobEntryReferenceID);
                        p.Add(name: "@ModuleID", value: insertJobEntryDetailDTO[i].ModuleID);
                        p.Add(name: "@ProductID", value: insertJobEntryDetailDTO[i].ProductID);
                        p.Add(name: "@ProcessPlanID", value: insertJobEntryDetailDTO[i].ProcessPlanID);
                        p.Add(name: "@Latest", value: insertJobEntryDetailDTO[i].Latest);
                        p.Add(name: "@RequiredDesignWise", value: insertJobEntryDetailDTO[i].RequiredDesignWise);
                        p.Add(name: "@AlloyID", value: insertJobEntryDetailDTO[i].AlloyID);
                        p.Add(name: "@Weight", value: insertJobEntryDetailDTO[i].Weight);
                        p.Add(name: "@Price", value: insertJobEntryDetailDTO[i].Price);
                        p.Add(name: "@PriceListPrice", value: insertJobEntryDetailDTO[i].PriceListPrice);
                        p.Add(name: "@CreatedbyID", value: insertJobEntryDetailDTO[i].CreatedbyID);
                        p.Add(name: "@ModifybyID", value: insertJobEntryDetailDTO[i].ModifybyID);
                        p.Add(name: "@RefPrice", value: insertJobEntryDetailDTO[i].RefPrice);
                        p.Add(name: "@RefPriceListPrice", value: insertJobEntryDetailDTO[i].RefPriceListPrice);
                        p.Add(name: "@CouponCode", value: insertJobEntryDetailDTO[i].CouponCode);

                        //Output Parameter
                        p.Add("@JobEntryDetailID", dbType: DbType.Int32, direction: ParameterDirection.Output);

                        result = conn.Execute("usp_insert_PP_TJobEntryDetail", p, commandType: CommandType.StoredProcedure, commandTimeout: 500);

                        insertJobEntryDetailDTO[i].JobEntryDetailID = p.Get<int>("@JobEntryDetailID");

                        if (result == -1)
                        {
                            insertJobEntry_DesignDetailDTO[i].JobEntryDetailID = insertJobEntryDetailDTO[i].JobEntryDetailID;
                            result = InsertPP_TJobEntry_DesignDetail(insertJobEntry_DesignDetailDTO[i], insertJobEntry_ToothDetailDTO);
                        }
                    }
                    if (result == -1)
                    {
                        InsertPP_TJobEntry_OtherInfoDTO(pP_TJobEntry_OtherInfoDTO);
                    }

                    result = -1;
                }
                catch (Exception ex)
                {
                    result = 1;
                    throw ex;
                }
                return result;
            }
        }

        public int InsertPP_TJobEntry_DesignDetail(PP_TJobEntry_DesignDetail insertJobEntry_DesignDetailDTO, List<PP_TJobEntry_ToothDetail> insertJobEntry_ToothDetailDTO)
        {
            var result = -1;
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                try
                {
                    var p = new DynamicParameters();
                    p.Add(name: "@SoftwareSubComponentID", value: insertJobEntry_DesignDetailDTO.SoftwareSubComponentID);
                    p.Add(name: "@ModuleReferenceID", value: insertJobEntry_DesignDetailDTO.ModuleReferenceID);
                    p.Add(name: "@JobEntryDetailID", value: insertJobEntry_DesignDetailDTO.JobEntryDetailID);
                    p.Add(name: "@JobDesignID", value: insertJobEntry_DesignDetailDTO.JobDesignID);
                    p.Add(name: "@NoOfUnit", value: insertJobEntry_DesignDetailDTO.NoOfUnit);
                    p.Add(name: "@Remark", value: insertJobEntry_DesignDetailDTO.Remark);
                    p.Add(name: "@CreatedbyID", value: insertJobEntry_DesignDetailDTO.CreatedbyID);
                    p.Add(name: "@ModifyByID", value: insertJobEntry_DesignDetailDTO.ModifyByID);
                    p.Add(name: "@Weight", value: insertJobEntry_DesignDetailDTO.Weight);

                    //Output Parameter
                    p.Add("@JobEntryDesignDetailID", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    connection();
                    con.Open();
                    result = conn.Execute("usp_insert_PP_TJobEntry_DesignDetail", p, commandType: CommandType.StoredProcedure, commandTimeout: 500);
                    //con.Close();

                    insertJobEntry_DesignDetailDTO.JobEntryDesignDetailID = p.Get<int>("@JobEntryDesignDetailID");

                    if (result == -1)
                    {

                        List<PP_TJobEntry_ToothDetail> pP_TJobEntry_ToothDetail = new List<PP_TJobEntry_ToothDetail>();
                        pP_TJobEntry_ToothDetail = insertJobEntry_ToothDetailDTO.Where(x => x.ProductID == insertJobEntry_DesignDetailDTO.ProductID && x.JobDesignID == insertJobEntry_DesignDetailDTO.JobDesignID).ToList();
                        foreach (var item1 in pP_TJobEntry_ToothDetail)
                        {
                            item1.JobEntryDesignDetailID = insertJobEntry_DesignDetailDTO.JobEntryDesignDetailID;
                            result = InsertPP_TJobEntry_ToothDetail(item1);
                        }
                    }
                }
                catch (Exception ex)
                {
                    result = 0;
                    throw ex;
                }
                return result;
            }
        }

        public int InsertPP_TJobEntry_ToothDetail(PP_TJobEntry_ToothDetail insertJobEntry_ToothDetailDTO)
        {
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                var result = -1;
                try
                {
                    var p = new DynamicParameters();
                    p.Add(name: "@SoftwareSubComponentID", value: insertJobEntry_ToothDetailDTO.SoftwareSubComponentID);
                    p.Add(name: "@ModuleReferenceID", value: insertJobEntry_ToothDetailDTO.ModuleReferenceID);
                    p.Add(name: "@JobEntryDesignDetailID", value: insertJobEntry_ToothDetailDTO.JobEntryDesignDetailID);
                    p.Add(name: "@JobEntryDesignDetailReferenceID", value: insertJobEntry_ToothDetailDTO.JobEntryDesignDetailReferenceID);
                    p.Add(name: "@ModuleSSCID", value: insertJobEntry_ToothDetailDTO.SoftwareSubComponentID);
                    p.Add(name: "@ModuleID", value: insertJobEntry_ToothDetailDTO.ModuleID);
                    p.Add(name: "@ToothNumberSequenceID", value: insertJobEntry_ToothDetailDTO.ToothNumberSequenceID);
                    p.Add(name: "@ShortClose", value: false);
                    p.Add(name: "@ShadeID", value: insertJobEntry_ToothDetailDTO.ShadeID);
                    p.Add(name: "@JobPreferenceID", value: insertJobEntry_ToothDetailDTO.JobPreferenceID);
                    p.Add(name: "@HasMultipalShade", value: insertJobEntry_ToothDetailDTO.HasMultipalShade);
                    p.Add(name: "@Latest", value: true);
                    p.Add(name: "@PrevModuleSSCID", value: insertJobEntry_ToothDetailDTO.PrevModuleSSCID);
                    p.Add(name: "@PrevModuleID", value: insertJobEntry_ToothDetailDTO.PrevModuleID);
                    p.Add(name: "@PrevModuleReferenceID", value: insertJobEntry_ToothDetailDTO.PrevModuleReferenceID);
                    p.Add(name: "@CreatedbyID", value: insertJobEntry_ToothDetailDTO.CreatedbyID);
                    p.Add(name: "@ModifyByID", value: insertJobEntry_ToothDetailDTO.ModifyByID);

                    //Output Parameter
                    p.Add("@ToothDetailID", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    result = conn.Execute("usp_insert_PP_TJobEntry_ToothDetail", p, commandType: CommandType.StoredProcedure);
                    insertJobEntry_ToothDetailDTO.ToothDetailID = p.Get<int>("@ToothDetailID");

                }
                catch (Exception ex)
                {
                    result = 0;
                    throw ex;
                }
                return result;
            }
        }

        public int InsertPP_TJobEntry_OtherInfoDTO(List<PP_TJobEntry_OtherInfoDTO> insertJobEntry_OtherInfoDTO)
        {
            var result = -1;
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                try
                {
                    var p = new DynamicParameters();
                    for (int i = 0; i < insertJobEntry_OtherInfoDTO.Count; i++)
                    {
                        p.Add(name: "@LoginReferenceID", value: insertJobEntry_OtherInfoDTO[i].ReferenceID);
                        p.Add(name: "@JobEntryID", value: insertJobEntry_OtherInfoDTO[i].JobEntryID);
                        p.Add(name: "@JobEntryReferenceID", value: insertJobEntry_OtherInfoDTO[i].ReferenceID);
                        p.Add(name: "@ProductID", value: insertJobEntry_OtherInfoDTO[i].ProductID);
                        p.Add(name: "@DesignID", value: insertJobEntry_OtherInfoDTO[i].JobDesignID);
                        p.Add(name: "@JobEntryNo", value: insertJobEntry_OtherInfoDTO[i].JobEntryNo);
                        p.Add(name: "@Shoulder", value: insertJobEntry_OtherInfoDTO[i].Shoulder);
                        p.Add(name: "@DeepChamper", value: insertJobEntry_OtherInfoDTO[i].DeepChamper);
                        p.Add(name: "@LightChamfer", value: insertJobEntry_OtherInfoDTO[i].LightChamfer);
                        p.Add(name: "@Chamfer", value: insertJobEntry_OtherInfoDTO[i].Chamfer);
                        p.Add(name: "@ShoulderWithBevel", value: insertJobEntry_OtherInfoDTO[i].ShoulderWithBevel);
                        p.Add(name: "@FeatherEdge", value: insertJobEntry_OtherInfoDTO[i].FeatherEdge);
                        p.Add(name: "@TrayIn", value: insertJobEntry_OtherInfoDTO[i].TrayIn);
                        p.Add(name: "@BisqueBake", value: insertJobEntry_OtherInfoDTO[i].BisqueBake);
                        p.Add(name: "@CopingTryIn", value: insertJobEntry_OtherInfoDTO[i].CopingTryIn);
                        p.Add(name: "@PMMATryIn", value: insertJobEntry_OtherInfoDTO[i].PMMATryIn);
                        p.Add(name: "@Final", value: insertJobEntry_OtherInfoDTO[i].Final);
                        p.Add(name: "@TrayIn_Other", value: insertJobEntry_OtherInfoDTO[i].TrayIn_Other);
                        p.Add(name: "@TrayIn_Remarks", value: insertJobEntry_OtherInfoDTO[i].TrayIn_Remarks);
                        p.Add(name: "@ImpressionUL", value: insertJobEntry_OtherInfoDTO[i].ImpressionUL);


                        p.Add(name: "@Bite", value: insertJobEntry_OtherInfoDTO[i].Bite);
                        p.Add(name: "@ModuleUL", value: insertJobEntry_OtherInfoDTO[i].ModuleUL);
                        p.Add(name: "@Photos", value: insertJobEntry_OtherInfoDTO[i].Photos);
                        p.Add(name: "@Enclosed_Other", value: insertJobEntry_OtherInfoDTO[i].Enclosed_Other);
                        p.Add(name: "@Enclosed_Remarks", value: insertJobEntry_OtherInfoDTO[i].Enclosed_Remarks);
                        p.Add(name: "@Light", value: insertJobEntry_OtherInfoDTO[i].Light);
                        p.Add(name: "@Medium", value: insertJobEntry_OtherInfoDTO[i].Medium);
                        p.Add(name: "@Heavy", value: insertJobEntry_OtherInfoDTO[i].Heavy);
                        p.Add(name: "@FollRelief", value: insertJobEntry_OtherInfoDTO[i].FollRelief);
                        p.Add(name: "@PositiveContact", value: insertJobEntry_OtherInfoDTO[i].PositiveContact);
                        p.Add(name: "@MetalOcculusal", value: insertJobEntry_OtherInfoDTO[i].MetalOcculusal);
                        p.Add(name: "@ReductionCoping", value: insertJobEntry_OtherInfoDTO[i].ReductionCoping);
                        p.Add(name: "@AdjustOpposite", value: insertJobEntry_OtherInfoDTO[i].AdjustOpposite);
                        p.Add(name: "@Broad_CE", value: insertJobEntry_OtherInfoDTO[i].Broad_CE);
                        p.Add(name: "@Light_CE", value: insertJobEntry_OtherInfoDTO[i].Light_CE);
                        p.Add(name: "@Tight_CE", value: insertJobEntry_OtherInfoDTO[i].Tight_CE);
                        p.Add(name: "@Facial180", value: insertJobEntry_OtherInfoDTO[i].Facial180);
                        p.Add(name: "@AllAround360", value: insertJobEntry_OtherInfoDTO[i].AllAround360);
                        p.Add(name: "@ModifiedRidge", value: insertJobEntry_OtherInfoDTO[i].ModifiedRidge);
                        p.Add(name: "@FullRidge", value: insertJobEntry_OtherInfoDTO[i].FullRidge);
                        p.Add(name: "@Sanitary", value: insertJobEntry_OtherInfoDTO[i].Sanitary);
                        p.Add(name: "@Ovate", value: insertJobEntry_OtherInfoDTO[i].Ovate);
                        p.Add(name: "@NoMetalCollar", value: insertJobEntry_OtherInfoDTO[i].NoMetalCollar);
                        p.Add(name: "@MetalLingualCollar", value: insertJobEntry_OtherInfoDTO[i].MetalLingualCollar);
                        p.Add(name: "@MetalCollar360", value: insertJobEntry_OtherInfoDTO[i].MetalCollar360);
                        p.Add(name: "@MetalOccusal", value: insertJobEntry_OtherInfoDTO[i].MetalOccusal_Lingual);
                        p.Add(name: "@MetalIsland", value: insertJobEntry_OtherInfoDTO[i].MetalIsland);
                        p.Add(name: "@OtherInstructions", value: insertJobEntry_OtherInfoDTO[i].OtherInstructions);
                        p.Add(name: "@CreatedbyID", value: 1);
                        p.Add(name: "@ModifyByID", value: 1);
                        p.Add(name: "@ImpressionLower", value: insertJobEntry_OtherInfoDTO[i].ImpressionLower);
                        p.Add(name: "@ModelsLower", value: insertJobEntry_OtherInfoDTO[i].ModelsLower);


                        p.Add(name: "@Photos_Email", value: insertJobEntry_OtherInfoDTO[i].Photos_Email);
                        p.Add(name: "@Photos_Case", value: insertJobEntry_OtherInfoDTO[i].Photos_Case);
                        p.Add(name: "@Photos_Rx", value: insertJobEntry_OtherInfoDTO[i].Photos_Rx);
                        p.Add(name: "@Dark", value: insertJobEntry_OtherInfoDTO[i].Dark);
                        p.Add(name: "@Staining_Pan", value: insertJobEntry_OtherInfoDTO[i].Staining_Pan);
                        p.Add(name: "@Tobacco", value: insertJobEntry_OtherInfoDTO[i].Tobacco);
                        p.Add(name: "@Florocis", value: insertJobEntry_OtherInfoDTO[i].Florocis);
                        p.Add(name: "@Occlusal_Others", value: insertJobEntry_OtherInfoDTO[i].Occlusal_Others);
                        p.Add(name: "@Occlusal_Remarks", value: insertJobEntry_OtherInfoDTO[i].Occlusal_Remarks);
                        p.Add(name: "@CloseEmbrasures", value: insertJobEntry_OtherInfoDTO[i].CloseEmbrasures);
                        p.Add(name: "@DiastemaCloseMesial", value: insertJobEntry_OtherInfoDTO[i].DiastemaCloseMesial);
                        p.Add(name: "@CloseDistal", value: insertJobEntry_OtherInfoDTO[i].CloseDistal);
                        p.Add(name: "@Bullet", value: insertJobEntry_OtherInfoDTO[i].Bullet);
                        p.Add(name: "@MetalCollar180", value: insertJobEntry_OtherInfoDTO[i].MetalCollar180);
                        p.Add(name: "@pointMetalColor", value: insertJobEntry_OtherInfoDTO[i].pointMetalColor);
                        p.Add(name: "@GumsMargin", value: insertJobEntry_OtherInfoDTO[i].GumsMargin);
                        p.Add(name: "@DeepMargin", value: insertJobEntry_OtherInfoDTO[i].DeepMargin);
                        p.Add(name: "@StudyModel", value: insertJobEntry_OtherInfoDTO[i].StudyModel);
                        p.Add(name: "@PD", value: insertJobEntry_OtherInfoDTO[i].PD);
                        p.Add(name: "@ShoulderPorcelain", value: insertJobEntry_OtherInfoDTO[i].ShoulderPorcelain);
                        p.Add(name: "@PinkPorcelain", value: insertJobEntry_OtherInfoDTO[i].PinkPorcelain);
                        p.Add(name: "@BiteRaise5mm", value: insertJobEntry_OtherInfoDTO[i].BiteRaise5mm);
                        p.Add(name: "@BiteRaise6mm", value: insertJobEntry_OtherInfoDTO[i].BiteRaise6mm);
                        p.Add(name: "@BiteRaise7mm", value: insertJobEntry_OtherInfoDTO[i].BiteRaise7mm);
                        p.Add(name: "@Jig", value: insertJobEntry_OtherInfoDTO[i].Jig);
                        p.Add(name: "@BallTop", value: insertJobEntry_OtherInfoDTO[i].BallTop);
                        p.Add(name: "@ImpressionPostScrew", value: insertJobEntry_OtherInfoDTO[i].ImpressionPostScrew);
                        p.Add(name: "@Analog", value: insertJobEntry_OtherInfoDTO[i].Analog);
                        p.Add(name: "@GingivalMask", value: insertJobEntry_OtherInfoDTO[i].GingivalMask);
                        p.Add(name: "@Abutment", value: insertJobEntry_OtherInfoDTO[i].Abutment);
                        p.Add(name: "@CementRetained", value: insertJobEntry_OtherInfoDTO[i].CementRetained);
                        p.Add(name: "@ScrewRetained", value: insertJobEntry_OtherInfoDTO[i].ScrewRetained);
                        p.Add(name: "@CRWithScrewAccessHole", value: insertJobEntry_OtherInfoDTO[i].CRWithScrewAccessHole);
                        p.Add(name: "@AbutmentFinishLine", value: insertJobEntry_OtherInfoDTO[i].AbutmentFinishLine);
                        p.Add(name: "@GingivalFinishLine", value: insertJobEntry_OtherInfoDTO[i].GingivalFinishLine);
                        p.Add(name: "@Supragingival", value: insertJobEntry_OtherInfoDTO[i].Supragingival);
                        p.Add(name: "@Dot5mm_Subgingival", value: insertJobEntry_OtherInfoDTO[i].Dot5mm_Subgingival);
                        p.Add(name: "@Equigingival", value: insertJobEntry_OtherInfoDTO[i].Equigingival);
                        p.Add(name: "@OnemmSubgingival", value: insertJobEntry_OtherInfoDTO[i].OnemmSubgingival);

                        p.Add(name: "@TripleTray", value: insertJobEntry_OtherInfoDTO[i].TripleTray);
                        p.Add(name: "@TripleTray_Color", value: insertJobEntry_OtherInfoDTO[i].TripleTray_Color);
                        p.Add(name: "@NoHighPoint", value: insertJobEntry_OtherInfoDTO[i].NoHighPoint);
                        p.Add(name: "@SmallScrew", value: insertJobEntry_OtherInfoDTO[i].SmallScrew);

                        p.Add(name: "@SmallScrew_Qty", value: insertJobEntry_OtherInfoDTO[i].SmallScrew_Qty);
                        p.Add(name: "@Abutment_Qty", value: insertJobEntry_OtherInfoDTO[i].Abutment_Qty);
                        p.Add(name: "@GingivalMask_Qty", value: insertJobEntry_OtherInfoDTO[i].GingivalMask_Qty);
                        p.Add(name: "@Analog_Qty", value: insertJobEntry_OtherInfoDTO[i].Analog_Qty);
                        p.Add(name: "@ImpPostScrew_Qty", value: insertJobEntry_OtherInfoDTO[i].ImpPostScrew_Qty);
                        p.Add(name: "@BallTop_Qty", value: insertJobEntry_OtherInfoDTO[i].BallTop_Qty);
                        p.Add(name: "@Jig_Qty", value: insertJobEntry_OtherInfoDTO[i].Jig_Qty);

                        p.Add(name: "@FullArch", value: insertJobEntry_OtherInfoDTO[i].FullArch);
                        p.Add(name: "@HalfArch", value: insertJobEntry_OtherInfoDTO[i].HalfArch);
                        p.Add(name: "@FullArch_Qty", value: insertJobEntry_OtherInfoDTO[i].FullArch_Qty);
                        p.Add(name: "@HalfArch_Qty", value: insertJobEntry_OtherInfoDTO[i].HalfArch_Qty);

                        p.Add(name: "@TTFullArch", value: insertJobEntry_OtherInfoDTO[i].TTFullArch);
                        p.Add(name: "@TTHalfArch", value: insertJobEntry_OtherInfoDTO[i].TTHalfArch);
                        p.Add(name: "@TTFullArch_Qty", value: insertJobEntry_OtherInfoDTO[i].TTFullArch_Qty);
                        p.Add(name: "@TTHalfArch_Qty", value: insertJobEntry_OtherInfoDTO[i].TTHalfArch_Qty);
                        p.Add(name: "@SettingTry", value: insertJobEntry_OtherInfoDTO[i].SettingTry);
                        p.Add(name: "@DesignCPD", value: insertJobEntry_OtherInfoDTO[i].DesignCPD);
                        p.Add(name: "@JIGGtry", value: insertJobEntry_OtherInfoDTO[i].JIGGtry);
                        p.Add(name: "@Articulator", value: insertJobEntry_OtherInfoDTO[i].Articulator);
                        p.Add(name: "@Articulator_Qty", value: insertJobEntry_OtherInfoDTO[i].Articulator_Qty);

                        result = conn.Execute("usp_insert_PP_TJobEntry_OtherInfo", p, commandType: CommandType.StoredProcedure);
                        conn.Close();
                        result = -1;
                    }

                }
                catch (Exception ex)
                {
                    result = 0;
                    throw ex;
                }
                return result;
            }
        }


        public int Update_pp_tjobentry_Units(string varTransactionnumber)
        {
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                var result = -1;
                try
                {
                    var p = new DynamicParameters();
                    p.Add(name: "@Transactionnumber", value: varTransactionnumber);
                    result = conn.Execute("usp_update_pp_tjobentry_Units", p, commandType: CommandType.StoredProcedure);
                }
                catch (Exception ex)
                {
                    result = 0;
                    throw ex;
                }
                return result;
            }
        }

        public DataSet DDS_Login_Configuration(int SituationID, int CaseID, string Error, string Source, string Teeth, string Shade, int CustomerID)
        {
            DataSet returnDataSet = new DataSet();
            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_DDS_Login_Configuration";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", SituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CaseID", CaseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Error", Error);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Source", Source);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Teeth", Teeth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Shade", Shade);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", CustomerID);


                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }

        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString_West_India"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(query, conn);

            DataTable myDataTable = new DataTable();

            conn.Open();
            try
            {
                adapter.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }

            return myDataTable;
        }

        public int UpdateDataTable(string query)
        {
            int Return = 0;
            using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["DentaSoftConnectionString_West_India"].ToString()))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                    connection.Close();
                    command.Parameters.Clear();
                }
            }

            return Return;
        }

        public int Insert_PP_TCaseEntry(PP_TCaseEntryUSADTO ppTCaseEntryDTO, out int CaseEntryID, out string CaseEntryTransactionNumber, out string BranchAddress)
        {
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                var p = new DynamicParameters();
                p.Add("@CustomerPortalID", ppTCaseEntryDTO.CustomerPortalID);
                p.Add("@StatusID", ppTCaseEntryDTO.StatusID);
                p.Add("@CaseTypeID", ppTCaseEntryDTO.CaseTypeID);
                p.Add("@TransactionNumber", ppTCaseEntryDTO.TransactionNumber);
                p.Add("@AlternateNumber", ppTCaseEntryDTO.AlternateNumber);
                p.Add("@CustomerID", ppTCaseEntryDTO.CustomerID);
                p.Add("@Doctor", ppTCaseEntryDTO.Doctor);
                p.Add("@PatientFName", ppTCaseEntryDTO.PatientFName);
                p.Add("@PatientLName", ppTCaseEntryDTO.PatientLName);
                p.Add("@Gender", ppTCaseEntryDTO.Gender);
                p.Add("@Instructions", ppTCaseEntryDTO.Instructions);
                p.Add("@CreatedByID", ppTCaseEntryDTO.CreatedbyID);
                p.Add("@AttachmentID", ppTCaseEntryDTO.AttachmentID);
                p.Add("@BranchID", ppTCaseEntryDTO.BranchID);
                p.Add("@CaseEntryTransactionNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 50);
                p.Add("@CaseEntryID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                p.Add("@BranchAddress", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                p.Add("@TryinFinish", Convert.ToInt32(ppTCaseEntryDTO.TryinFinish == "" ? "0" : ppTCaseEntryDTO.TryinFinish));

                conn.Execute("usp_insert_PP_TCaseEntry", p, commandType: CommandType.StoredProcedure, commandTimeout: 500);
                CaseEntryTransactionNumber = p.Get<String>("@CaseEntryTransactionNumber");
                CaseEntryID = p.Get<Int32>("@CaseEntryID");
                BranchAddress = p.Get<String>("@BranchAddress");

                if (ppTCaseEntryDTO.detailedList != null && ppTCaseEntryDTO.detailedList.Count > 0)
                {
                    foreach (var item in ppTCaseEntryDTO.detailedList)
                    {
                        item.CaseEntryID = CaseEntryID;
                        item.CreatedbyID = ppTCaseEntryDTO.CreatedbyID;
                        item.ModifyByID = ppTCaseEntryDTO.CreatedbyID;
                        detailListInsertUpdate(item, ppTCaseEntryDTO.AlternateNumber);
                    }
                }
                if (ppTCaseEntryDTO.AttachedFiles != null && ppTCaseEntryDTO.AttachedFiles.Count > 0)
                {
                    foreach (var item1 in ppTCaseEntryDTO.AttachedFiles)
                    {
                        item1.TransactionNumber = CaseEntryTransactionNumber;
                        item1.EmailAttachmentsID = ppTCaseEntryDTO.AttachmentID;
                        SaveOrUpdateCustomerFeedbackFiles(item1);
                    }
                }
            }
            return 1;
        }

        public int SaveOrUpdateCustomerFeedbackFiles(Document_FilesDTO document_FilesDTO)
        {
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                return conn.Execute(sql: "usp_insert_Document_Files",
                    param: new
                    {
                        @DocumentID = document_FilesDTO.DocumentID,
                        @VersionNumber = document_FilesDTO.VersionNumber,
                        @FolderId = document_FilesDTO.FolderId,
                        @StatusID = document_FilesDTO.StatusID,
                        @Description = document_FilesDTO.Description,
                        @CreatedBy = document_FilesDTO.CreatedBy,
                        @LastUpdatedBy = document_FilesDTO.LastUpdatedBy,
                        @PublishOn = document_FilesDTO.PublishOn,
                        @ExpirationOn = document_FilesDTO.ExpirationOn,
                        @RelatedVersionID = document_FilesDTO.RelatedVersionID,
                        @FileName = document_FilesDTO.FileName,
                        @UploadedFileName = document_FilesDTO.UploadedFileName,
                        @FileSize = document_FilesDTO.FileSize,
                        @FileType = document_FilesDTO.FileType,
                        @VirtualFilePath = document_FilesDTO.VirtualFilePath,
                        @PhysicalFilePath = document_FilesDTO.PhysicalFilePath,
                        @TransactionNumber = document_FilesDTO.TransactionNumber,
                        @EmailAttachmentsID = document_FilesDTO.EmailAttachmentsID,
                        @IsDeleted = document_FilesDTO.IsDeleted
                    },
                    commandType: CommandType.StoredProcedure, commandTimeout: 500);
            }

        }

        void detailListInsertUpdate(PP_TCaseEntryDetailDTO ppTCaseEntryDetailDTO, string AlternateNumber)
        {
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                int CaseEntryDetailID = 0;
                if (ppTCaseEntryDetailDTO.CaseEntryDetailID == 0)
                {
                    try
                    {
                        var p = new DynamicParameters();
                        p.Add("@CaseEntryID", ppTCaseEntryDetailDTO.CaseEntryID);
                        p.Add("@ProductID", ppTCaseEntryDetailDTO.ProductID);
                        p.Add("@DesignID", ppTCaseEntryDetailDTO.DesignID);
                        p.Add("@ToothNo", ppTCaseEntryDetailDTO.ToothNo);
                        p.Add("@Units", ppTCaseEntryDetailDTO.Units);
                        p.Add("@CreatedbyID", ppTCaseEntryDetailDTO.CreatedbyID);
                        p.Add("@ProductCategoryID", ppTCaseEntryDetailDTO.ProductCategoryID);
                        p.Add("@IsGlazeApplicable", ppTCaseEntryDetailDTO.IsGlazeApplicable);
                        p.Add("@IsRushApplicable", ppTCaseEntryDetailDTO.IsRushApplicable);
                        p.Add("@Amount", ppTCaseEntryDetailDTO.Amount);
                        p.Add("@Shade", ppTCaseEntryDetailDTO.Shade);
                        p.Add("@CaseEntryDetailID", dbType: DbType.Int32, direction: ParameterDirection.Output);

                        conn.Execute("usp_insert_PP_TCaseEntryDetail", p, commandType: CommandType.StoredProcedure, commandTimeout: 500);
                        CaseEntryDetailID = p.Get<Int32>("@CaseEntryDetailID");

                        if (ppTCaseEntryDetailDTO.ponticDesigns != null && ppTCaseEntryDetailDTO.ponticDesigns.Count > 0)
                        {
                            foreach (var item in ppTCaseEntryDetailDTO.ponticDesigns)
                            {
                                item.CaseEntryDetailID = CaseEntryDetailID;

                                designDetailInsertUpdate(item);
                            }
                        }
                        // DDS_Login_Configuration(2, Convert.ToInt32(AlternateNumber), "");
                    }
                    catch (Exception ex)
                    {
                        ///  DDS_Login_Configuration(2, Convert.ToInt32(AlternateNumber), ex.Message);
                        throw;
                    }
                }
            }
        }

        void designDetailInsertUpdate(CaseEntryDesignDetailDTO caseEntryDesignDetailDTO)
        {
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                if (caseEntryDesignDetailDTO.CaseEntryDesignDetailID == 0)
                {
                    if (caseEntryDesignDetailDTO.IsDeleted == false)
                    {
                        conn.Execute("usp_insert_CaseEntryDesignDetail",
                                        new
                                        {
                                            @CaseEntryDetailID = caseEntryDesignDetailDTO.CaseEntryDetailID,
                                            @PonticToothNo = caseEntryDesignDetailDTO.PonticToothNo,
                                            @PonticDesignID = caseEntryDesignDetailDTO.PonticDesignID
                                        },
                                        commandType: CommandType.StoredProcedure, commandTimeout: 500);
                    }
                }
            }

        }


        public List<BL_Common.PP_TJobEntry_Preference1> Search_Detail_Information
            (
            int varCustomerID,
            int varBarchCustomerID,
            int varDoctorID

            )
        {
            DataSet returnDataSet = new DataSet();
            List<BL_Common.PP_TJobEntry_Preference1> objOtherInfoDTO = new List<BL_Common.PP_TJobEntry_Preference1>();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TJobEntry_Preference";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varBarchCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyDataAdapter.Fill(returnDataSet);

                DataTable dtTable = new DataTable();

                if (returnDataSet != null)
                    dtTable = returnDataSet.Tables[0];
                objOtherInfoDTO = dtTable.DataTableToList<BL_Common.PP_TJobEntry_Preference1>();
                return objOtherInfoDTO;
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public int Insert_RollBack()
        {
            using (SqlConnection conn = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                var p = new DynamicParameters();
                //p.Add("@CustomerPortalID", ppTCaseEntryDTO.CustomerPortalID);              
                conn.Execute("Usp_delete_All_From_DDS_SyncDetail", p, commandType: CommandType.StoredProcedure, commandTimeout: 500);
            }
            return 1;
        }



        [Serializable]
        public class PP_TJobEntry
        {
            public short SoftwareSubComponentID { get; set; }
            public byte LoginRoleTypeID { get; set; }
            public int LoginOrganizationUnitID { get; set; }
            public int LoginReferenceID { get; set; }
            public byte LoginLanguageID { get; set; }
            public short JobTypeSoftwareSubComponentID { get; set; }
            public int NumberingsystemDetailID { get; set; }
            public string Transactionnumber { get; set; }
            public DateTime Transactiondate { get; set; }
            public string ReferenceEntryNo { get; set; }
            public DateTime EntryDate { get; set; }
            public int ReferenceJobEntryID { get; set; }
            public int ReferenceJobEntryReferenceID { get; set; }
            public string Patient { get; set; }
            public DateTime ExpectedDeliveryDate { get; set; }
            public int CustomerID { get; set; }
            public int ReferenceCustomerID { get; set; }
            public string Branch { get; set; }
            public int BranchID { get; set; }
            public int DoctorID { get; set; }
            public int ShadeGuideID { get; set; }
            public string IncomingAWBNo { get; set; }
            public string Courier { get; set; }
            public int CourierID { get; set; }
            public string Remark { get; set; }
            public bool InvoiceGenerated { get; set; }
            public bool RepeatJob { get; set; }
            public bool OneDyRus { get; set; }
            public bool TwoDyRus { get; set; }
            public bool BadJobEntry { get; set; }
            public bool FullAndFinal { get; set; }
            public int BadReasionID { get; set; }
            public int RedoReasionID { get; set; }
            public int CorrectionReasionID { get; set; }
            public short CreatedbyID { get; set; }
            public short ModifyByID { get; set; }
            public bool AutomaticNumberingSystem { get; set; }
            public string Gender { get; set; }
            public int ThirdPartylab { get; set; }
            public int ApprovedBy { get; set; }
            public bool IsDigitalCase { get; set; }
            public int JobEntryLocationID { get; set; }
            public string OUName { get; set; }
            public bool LabRedo { get; set; }
            public int LabRedoReasonID { get; set; }
            public bool DoctorRedo { get; set; }
            public int DoctorRedoReasonID { get; set; }
            public byte RedoAttempID { get; set; }
            public bool OneDayExtra { get; set; }
            public string JobEntryTransactionNumber { get; set; }
            public int JobEntryID { get; set; }
            public int JobEntryReferenceID { get; set; }

        }
        [Serializable]
        public class PP_TJobEntryDetail
        {
            public short ModuleSSCID { get; set; }
            public int ModuleReferenceID { get; set; }
            public int JobEntryID { get; set; }
            public int JobEntryReferenceID { get; set; }
            public int ModuleID { get; set; }
            public int ProductID { get; set; }
            public int ProcessPlanID { get; set; }
            public bool Latest { get; set; }
            public bool RequiredDesignWise { get; set; }
            public int AlloyID { get; set; }
            public decimal Weight { get; set; }
            public decimal Price { get; set; }
            public decimal PriceListPrice { get; set; }
            public short CreatedbyID { get; set; }
            public short ModifybyID { get; set; }
            public decimal RefPrice { get; set; }
            public decimal RefPriceListPrice { get; set; }
            public string CouponCode { get; set; }
            public int JobEntryDetailID { get; set; }

        }

        [Serializable]
        public class PP_TJobEntry_DesignDetail
        {
            public short SoftwareSubComponentID { get; set; }
            public int ModuleReferenceID { get; set; }
            public int JobEntryDetailID { get; set; }
            public int JobDesignID { get; set; }
            public int ProductID { get; set; }
            public decimal NoOfUnit { get; set; }
            public string Remark { get; set; }
            public int CreatedbyID { get; set; }
            public int ModifyByID { get; set; }
            public string Weight { get; set; }
            public int JobEntryDesignDetailID { get; set; }
        }

        [Serializable]
        public class PP_TJobEntry_ToothDetail
        {
            public short SoftwareSubComponentID { get; set; }
            public int ModuleReferenceID { get; set; }
            public int JobEntryDesignDetailID { get; set; }
            public int JobEntryDesignDetailReferenceID { get; set; }
            public int ModuleSSCID { get; set; }
            public int ModuleID { get; set; }
            public int ToothNumberSequenceID { get; set; }
            public bool ShortClose { get; set; }
            public int ShadeID { get; set; }
            public int JobPreferenceID { get; set; }
            public bool HasMultipalShade { get; set; }
            public bool Latest { get; set; }
            public int PrevModuleSSCID { get; set; }
            public int PrevModuleID { get; set; }
            public int PrevModuleReferenceID { get; set; }
            public int CreatedbyID { get; set; }
            public int ModifyByID { get; set; }
            public int ToothDetailID { get; set; }
            public int JobDesignID { get; set; }
            public int ProductID { get; set; }

        }

        [Serializable]
        public class PP_TJobEntry_OtherInfoDTO
        {
            public int OtherInfoID { get; set; }
            public int ReferenceID { get; set; }
            public int LoginReferenceID { get; set; }
            public int JobEntryID { get; set; }
            public int JobEntryReferenceID { get; set; }
            public int ProductID { get; set; }
            public int JobDesignID { get; set; }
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

            public bool FullArch { get; set; }
            public bool HalfArch { get; set; }
            public bool Articulator { get; set; }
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
            public string Articulator_Qty { get; set; } = "";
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
        }

    }
}
