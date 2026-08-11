using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BL_General
{
    public static class General
    {
        #region Property_Variable_Declaration

        private static Common_AvailiblityRule varClsCommon_AvailiblityRule;
        private static General_Material_Info varClsGeneral_Material_Info;
        private static Common_TCD_Detail varClsCommon_TCD_Detail;
        private static General_MScanClassDetailInformation varClsGeneral_MScanClassDetailInformation;
        private static Common_CommunicationRule varClsCommon_CommunicationRule;
        private static Common_CostCenterDetail varClsCommon_CostCenterDetail;

        #endregion

        #region Property_Declaration

        public static Common_CommunicationRule ClsCommon_CommunicationRule
        {
            get
            {
                return varClsCommon_CommunicationRule;
            }
        }
        public static Common_AvailiblityRule ClsCommon_AvailiblityRule
        {
            get
            {
                return varClsCommon_AvailiblityRule;
            }
        }
        public static General_Material_Info ClsGeneral_Material_Info
        {
            get
            {
                return varClsGeneral_Material_Info;
            }
        }
        public static Common_TCD_Detail ClsCommon_TCD_Detail
        {
            get
            {
                return varClsCommon_TCD_Detail;
            }
        }

        public static General_MScanClassDetailInformation ClsGeneral_MScanClassDetailInformation
        {
            get
            {
                return varClsGeneral_MScanClassDetailInformation;
            }
        }
        //sudhir
        public static Common_CostCenterDetail ClsCommon_CostCenterDetail
        {
            get
            {
                return varClsCommon_CostCenterDetail;
            }
        }

        #endregion

        #region Class_Initialization

        public static void Initialize_ClsCommon_CommunicationRule()
        {
            varClsCommon_CommunicationRule = new Common_CommunicationRule();
        }

        public static void Initialize_ClsCommon_CostCenterDetail()
        {
            varClsCommon_CostCenterDetail = new Common_CostCenterDetail();
        }
        public static void Initialize_ClsCommon_AvailiblityRule()
        {
            varClsCommon_AvailiblityRule = new Common_AvailiblityRule();
        }

        public static void Initialize_ClsGeneral_Material_Info()
        {
            varClsGeneral_Material_Info = new General_Material_Info();
        }

        public static void Initialize_ClsCommon_TCD_Detail()
        {
            varClsCommon_TCD_Detail = new Common_TCD_Detail();
        }

        public static void Initialize_ClsGeneral_MScanClassDetailInformation()
        {
            varClsGeneral_MScanClassDetailInformation  = new General_MScanClassDetailInformation();
        }

        #endregion
    }
}
