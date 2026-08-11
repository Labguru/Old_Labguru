using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using BL_Common;

namespace BL_ProductionPlanning
{
    public class PP_TJobEntry_Preference
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlTransaction SQL_MyTran; //Grid New Code       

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


                //DataTable dtTable = new DataTable();
                //if (returnDataSet != null)
                //    dtTable = returnDataSet.Tables[0];
                //List<SMSTransationDTO> SMSTransationDTOList = dtTable.DataTableToList<SMSTransationDTO>();

                //return SMSTransationDTOList;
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
        //Grid New Code

        public int SaveDetailInformation
               (
                int varCustomerID,
                int varBarnchCustomerID,
                int varDoctorID,
                int varCreatedID,
                List<BL_Common.PP_TJobEntry_Preference1> Pref_List
               )
        {
            int returnVal = 0;
            SQL_MyCommand_Detail_Information = new SqlCommand();
            SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand_Detail_Information.Connection.Open();
            }

            SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
            try
            {

                DataTable dt =  BL_Common.Helper.ToDataTable(Pref_List);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (((int)dt.Rows[i]["JobEntryPrefID"] == 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_PP_TJobEntry_Preference";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerBranchID", varBarnchCustomerID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DoctorID", varDoctorID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LoginReferenceID", dt.Rows[i]["ReferenceID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@JobEntryNo", dt.Rows[i]["JobEntryNo"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Shoulder", dt.Rows[i]["Shoulder"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DeepChamper", dt.Rows[i]["DeepChamper"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LightChamfer", dt.Rows[i]["LightChamfer"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Chamfer", dt.Rows[i]["Chamfer"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ShoulderWithBevel", dt.Rows[i]["ShoulderWithBevel"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FeatherEdge", dt.Rows[i]["FeatherEdge"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TrayIn", dt.Rows[i]["TrayIn"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BisqueBake", dt.Rows[i]["BisqueBake"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CopingTryIn", dt.Rows[i]["CopingTryIn"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PMMATryIn", dt.Rows[i]["PMMATryIn"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Final", dt.Rows[i]["Final"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TrayIn_Other", dt.Rows[i]["TrayIn_Other"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TrayIn_Remarks", dt.Rows[i]["TrayIn_Remarks"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ImpressionUL", dt.Rows[i]["ImpressionUL"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Bite", dt.Rows[i]["Bite"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModuleUL", dt.Rows[i]["ModuleUL"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Photos", dt.Rows[i]["Photos"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Enclosed_Other", dt.Rows[i]["Enclosed_Other"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Enclosed_Remarks", dt.Rows[i]["Enclosed_Remarks"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Light", dt.Rows[i]["Light"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Medium", dt.Rows[i]["Medium"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Heavy", dt.Rows[i]["Heavy"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FollRelief", dt.Rows[i]["FollRelief"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PositiveContact", dt.Rows[i]["PositiveContact"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalOcculusal", dt.Rows[i]["MetalOcculusal"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReductionCoping", dt.Rows[i]["ReductionCoping"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AdjustOpposite", dt.Rows[i]["AdjustOpposite"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Broad_CE", dt.Rows[i]["Broad_CE"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Light_CE", dt.Rows[i]["Light_CE"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Tight_CE", dt.Rows[i]["Tight_CE"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Facial180", dt.Rows[i]["Facial180"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AllAround360", dt.Rows[i]["AllAround360"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifiedRidge", dt.Rows[i]["ModifiedRidge"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FullRidge", dt.Rows[i]["FullRidge"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Sanitary", dt.Rows[i]["Sanitary"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Ovate", dt.Rows[i]["Ovate"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NoMetalCollar", dt.Rows[i]["NoMetalCollar"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalLingualCollar", dt.Rows[i]["MetalLingualCollar"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalCollar360", dt.Rows[i]["MetalCollar360"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalOccusal", dt.Rows[i]["MetalOccusal_Lingual"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalIsland", dt.Rows[i]["MetalIsland"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OtherInstructions", dt.Rows[i]["OtherInstructions"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ImpressionLower", dt.Rows[i]["ImpressionLower"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModelsLower", dt.Rows[i]["ModelsLower"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Photos_Email", dt.Rows[i]["Photos_Email"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Photos_Case", dt.Rows[i]["Photos_Case"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Photos_Rx", dt.Rows[i]["Photos_Rx"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Dark", dt.Rows[i]["Dark"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Staining_Pan", dt.Rows[i]["Staining_Pan"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Tobacco", dt.Rows[i]["Tobacco"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Florocis", dt.Rows[i]["Florocis"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Occlusal_Others", dt.Rows[i]["Occlusal_Others"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Occlusal_Remarks", dt.Rows[i]["Occlusal_Remarks"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CloseEmbrasures", dt.Rows[i]["CloseEmbrasures"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DiastemaCloseMesial", dt.Rows[i]["DiastemaCloseMesial"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CloseDistal", dt.Rows[i]["CloseDistal"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Bullet", dt.Rows[i]["Bullet"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalCollar180", dt.Rows[i]["MetalCollar180"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@pointMetalColor", dt.Rows[i]["pointMetalColor"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GumsMargin", dt.Rows[i]["GumsMargin"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DeepMargin", dt.Rows[i]["DeepMargin"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@StudyModel", dt.Rows[i]["StudyModel"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PD", dt.Rows[i]["PD"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ShoulderPorcelain", dt.Rows[i]["ShoulderPorcelain"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PinkPorcelain", dt.Rows[i]["PinkPorcelain"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BiteRaise5mm", dt.Rows[i]["BiteRaise5mm"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BiteRaise6mm", dt.Rows[i]["BiteRaise6mm"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BiteRaise7mm", dt.Rows[i]["BiteRaise7mm"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Jig", dt.Rows[i]["Jig"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BallTop", dt.Rows[i]["BallTop"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ImpressionPostScrew", dt.Rows[i]["ImpressionPostScrew"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Analog", dt.Rows[i]["Analog"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GingivalMask", dt.Rows[i]["GingivalMask"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Abutment", dt.Rows[i]["Abutment"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CementRetained", dt.Rows[i]["CementRetained"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ScrewRetained", dt.Rows[i]["ScrewRetained"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CRWithScrewAccessHole", dt.Rows[i]["CRWithScrewAccessHole"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AbutmentFinishLine", dt.Rows[i]["AbutmentFinishLine"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GingivalFinishLine", dt.Rows[i]["GingivalFinishLine"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Supragingival", dt.Rows[i]["Supragingival"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Dot5mm_Subgingival", dt.Rows[i]["Dot5mm_Subgingival"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Equigingival", dt.Rows[i]["Equigingival"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OnemmSubgingival", dt.Rows[i]["OnemmSubgingival"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TripleTray", dt.Rows[i]["TripleTray"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TripleTray_Color", dt.Rows[i]["TripleTray_Color"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NoHighPoint", dt.Rows[i]["NoHighPoint"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SmallScrew", dt.Rows[i]["SmallScrew"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SmallScrew_Qty", dt.Rows[i]["SmallScrew_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Abutment_Qty", dt.Rows[i]["Abutment_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GingivalMask_Qty", dt.Rows[i]["GingivalMask_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Analog_Qty", dt.Rows[i]["Analog_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ImpPostScrew_Qty", dt.Rows[i]["ImpPostScrew_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BallTop_Qty", dt.Rows[i]["BallTop_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Jig_Qty", dt.Rows[i]["Jig_Qty"]);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                    else
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_Update_PP_TJobEntry_Preference";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@JobEntryPrefID", dt.Rows[i]["JobEntryPrefID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReferenceID", dt.Rows[i]["ReferenceID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@JobEntryNo", dt.Rows[i]["JobEntryNo"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Shoulder", dt.Rows[i]["Shoulder"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DeepChamper", dt.Rows[i]["DeepChamper"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LightChamfer", dt.Rows[i]["LightChamfer"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Chamfer", dt.Rows[i]["Chamfer"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ShoulderWithBevel", dt.Rows[i]["ShoulderWithBevel"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FeatherEdge", dt.Rows[i]["FeatherEdge"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TrayIn", dt.Rows[i]["TrayIn"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BisqueBake", dt.Rows[i]["BisqueBake"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CopingTryIn", dt.Rows[i]["CopingTryIn"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PMMATryIn", dt.Rows[i]["PMMATryIn"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Final", dt.Rows[i]["Final"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TrayIn_Other", dt.Rows[i]["TrayIn_Other"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TrayIn_Remarks", dt.Rows[i]["TrayIn_Remarks"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ImpressionUL", dt.Rows[i]["ImpressionUL"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Bite", dt.Rows[i]["Bite"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModuleUL", dt.Rows[i]["ModuleUL"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Photos", dt.Rows[i]["Photos"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Enclosed_Other", dt.Rows[i]["Enclosed_Other"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Enclosed_Remarks", dt.Rows[i]["Enclosed_Remarks"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Light", dt.Rows[i]["Light"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Medium", dt.Rows[i]["Medium"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Heavy", dt.Rows[i]["Heavy"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FollRelief", dt.Rows[i]["FollRelief"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PositiveContact", dt.Rows[i]["PositiveContact"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalOcculusal", dt.Rows[i]["MetalOcculusal"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ReductionCoping", dt.Rows[i]["ReductionCoping"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AdjustOpposite", dt.Rows[i]["AdjustOpposite"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Broad_CE", dt.Rows[i]["Broad_CE"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Light_CE", dt.Rows[i]["Light_CE"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Tight_CE", dt.Rows[i]["Tight_CE"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Facial180", dt.Rows[i]["Facial180"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AllAround360", dt.Rows[i]["AllAround360"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifiedRidge", dt.Rows[i]["ModifiedRidge"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FullRidge", dt.Rows[i]["FullRidge"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Sanitary", dt.Rows[i]["Sanitary"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Ovate", dt.Rows[i]["Ovate"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NoMetalCollar", dt.Rows[i]["NoMetalCollar"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalLingualCollar", dt.Rows[i]["MetalLingualCollar"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalCollar360", dt.Rows[i]["MetalCollar360"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalOccusal", dt.Rows[i]["MetalOccusal_Lingual"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalIsland", dt.Rows[i]["MetalIsland"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OtherInstructions", dt.Rows[i]["OtherInstructions"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ImpressionLower", dt.Rows[i]["ImpressionLower"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModelsLower", dt.Rows[i]["ModelsLower"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Photos_Email", dt.Rows[i]["Photos_Email"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Photos_Case", dt.Rows[i]["Photos_Case"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Photos_Rx", dt.Rows[i]["Photos_Rx"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Dark", dt.Rows[i]["Dark"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Staining_Pan", dt.Rows[i]["Staining_Pan"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Tobacco", dt.Rows[i]["Tobacco"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Florocis", dt.Rows[i]["Florocis"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Occlusal_Others", dt.Rows[i]["Occlusal_Others"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Occlusal_Remarks", dt.Rows[i]["Occlusal_Remarks"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CloseEmbrasures", dt.Rows[i]["CloseEmbrasures"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DiastemaCloseMesial", dt.Rows[i]["DiastemaCloseMesial"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CloseDistal", dt.Rows[i]["CloseDistal"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Bullet", dt.Rows[i]["Bullet"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MetalCollar180", dt.Rows[i]["MetalCollar180"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@pointMetalColor", dt.Rows[i]["pointMetalColor"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GumsMargin", dt.Rows[i]["GumsMargin"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DeepMargin", dt.Rows[i]["DeepMargin"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@StudyModel", dt.Rows[i]["StudyModel"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PD", dt.Rows[i]["PD"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ShoulderPorcelain", dt.Rows[i]["ShoulderPorcelain"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PinkPorcelain", dt.Rows[i]["PinkPorcelain"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BiteRaise5mm", dt.Rows[i]["BiteRaise5mm"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BiteRaise6mm", dt.Rows[i]["BiteRaise6mm"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BiteRaise7mm", dt.Rows[i]["BiteRaise7mm"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Jig", dt.Rows[i]["Jig"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BallTop", dt.Rows[i]["BallTop"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ImpressionPostScrew", dt.Rows[i]["ImpressionPostScrew"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Analog", dt.Rows[i]["Analog"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GingivalMask", dt.Rows[i]["GingivalMask"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Abutment", dt.Rows[i]["Abutment"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CementRetained", dt.Rows[i]["CementRetained"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ScrewRetained", dt.Rows[i]["ScrewRetained"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CRWithScrewAccessHole", dt.Rows[i]["CRWithScrewAccessHole"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AbutmentFinishLine", dt.Rows[i]["AbutmentFinishLine"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GingivalFinishLine", dt.Rows[i]["GingivalFinishLine"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Supragingival", dt.Rows[i]["Supragingival"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Dot5mm_Subgingival", dt.Rows[i]["Dot5mm_Subgingival"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Equigingival", dt.Rows[i]["Equigingival"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OnemmSubgingival", dt.Rows[i]["OnemmSubgingival"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TripleTray", dt.Rows[i]["TripleTray"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@TripleTray_Color", dt.Rows[i]["TripleTray_Color"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NoHighPoint", dt.Rows[i]["NoHighPoint"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SmallScrew", dt.Rows[i]["SmallScrew"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SmallScrew_Qty", dt.Rows[i]["SmallScrew_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Abutment_Qty", dt.Rows[i]["Abutment_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@GingivalMask_Qty", dt.Rows[i]["GingivalMask_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Analog_Qty", dt.Rows[i]["Analog_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ImpPostScrew_Qty", dt.Rows[i]["ImpPostScrew_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BallTop_Qty", dt.Rows[i]["BallTop_Qty"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Jig_Qty", dt.Rows[i]["Jig_Qty"]);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                    }
                }
                SQL_MyCommand_Detail_Information.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand_Detail_Information.Connection.Dispose();
            }

            return returnVal;
        }
        //Grid New Code

        public bool Check_Availability_Rule_Exists(short varSoftwareSubComponentID, int varModuleID, int varCompanyID, int varExcludeModuleID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Common_AvailabilityRule_Exists](" + varSoftwareSubComponentID + "," + varModuleID + "," + varCompanyID + "," + varExcludeModuleID + ")";


                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }

            catch (Exception)
            {
                varRetValue = true;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }
    }
}
