using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BL_Admin
{
    public static class Admin
    {
        #region Property_Variable_Declaration

            private static Admin_MCalendar varClsAdmin_MCalendar;
            private static Admin_MClassAttribute varClsAdmin_MClassAttribute;
            private static Admin_MAuthorizationGroup varClsAdmin_MAuthorizationGroup;
            private static Admin_MClassManagement varClsAdmin_MClassManagement;
            private static Admin_MCompany varClsAdmin_MCompany;
            private static Admin_TExploreVoucherStatus varClsAdmin_TExploreVoucherStatus;
            private static Admin_MNumberingSystem varClsAdmin_MNumberingSystem;
            private static Admin_MOrganization varClsAdmin_MOrganization;
            private static Admin_MImportInformation varClsAdmin_MImportInformation;
            private static Admin_MOrganizationUnit varClsAdmin_MOrganizationUnit;
            private static Admin_MRole varClsAdmin_MRole;
            private static Admin_MRolePrivilege varClsAdmin_MRolePrivilege;
            private static Admin_MUser varClsAdmin_MUser;
            private static Admin_MUserDefinedType varClsAdmin_MUserDefinedType;
            private static Admin_MDataBaseBackUp varClsAdmin_MDataBaseBackUp;
            private static Admin_UPhase varClsAdmin_UPhase;
            private static Admin_ChangePassword varClsAdmin_ChangePassword;
            private static Admin_TProductCorrection varClsAdmin_TProductCorrection;
            private static Admin_USystemConfiguration varClsAdmin_USystemConfiguration;
            private static Admin_TCity_Mapping varClsAdmin_TCity_Mapping;
            private static Admin_USystemConfiguration_HRConfig varClsAdmin_USystemConfiguration_HRConfig;
            private static Admin_USystemConfiguration_SDConfig varClsAdmin_USystemConfiguration_SDConfig;
                   
        #endregion
        
        #region Property_Declaration

            public static Admin_TProductCorrection ClsAdmin_TProductCorrection
            {
                get
                {
                    return varClsAdmin_TProductCorrection;
                }
            }
            public static Admin_ChangePassword ClsAdmin_ChangePassword
            {
                get
                {
                    return varClsAdmin_ChangePassword;
                }
            }
            public static Admin_UPhase ClsAdmin_UPhase
            {
                get
                {
                    return varClsAdmin_UPhase;
                }
            }
            public static Admin_MDataBaseBackUp ClsAdmin_MDataBaseBackUp
            {
                get
                {
                    return varClsAdmin_MDataBaseBackUp;
                }
            }
            public static Admin_MCompany ClsFI_MCompany
            {
                get
                {
                    return varClsAdmin_MCompany;
                }
            }
            public static Admin_MCalendar ClsAdmin_MCalendar
            {
                get
                {
                    return varClsAdmin_MCalendar;
                }
            }

            public static Admin_MAuthorizationGroup ClsAdmin_MAuthorizationGroup
            {
                get
                {
                    return varClsAdmin_MAuthorizationGroup;
                }
            }


            public static Admin_MClassAttribute ClsAdmin_MClassAttribute
            {
                get
                {
                    return varClsAdmin_MClassAttribute;
                }
            }
            
            public static Admin_MClassManagement ClsAdmin_MClassManagement
            {
                get
                {
                    return varClsAdmin_MClassManagement;
                }
            }

            public static Admin_MCompany ClsAdmin_MCompany
            {
                get
                {
                    return varClsAdmin_MCompany;
                }
            }

            public static Admin_MNumberingSystem ClsAdmin_MNumberingSystem
            {
                get
                {
                    return varClsAdmin_MNumberingSystem;
                }
            }

            public static Admin_TExploreVoucherStatus ClsAdmin_TExploreVoucherStatus
            {
                get
                {
                    return varClsAdmin_TExploreVoucherStatus;

                }
            }

            public static Admin_MOrganization ClsAdmin_MOrganization
            {
                get
                {
                    return varClsAdmin_MOrganization;
                }
            }

            public static Admin_MImportInformation ClsAdmin_MImportInformation
            {
                get
                {
                    return varClsAdmin_MImportInformation;
                }
            }

            public static Admin_MOrganizationUnit ClsAdmin_MOrganizationUnit
            {
                get
                {
                    return varClsAdmin_MOrganizationUnit;
                }
            }

            public static Admin_MRole ClsAdmin_MRole
            {
                get
                {
                    return varClsAdmin_MRole;
                }
            }
            
            public static Admin_MRolePrivilege ClsAdmin_MRolePrivilege
            {
                get
                {
                    return varClsAdmin_MRolePrivilege;
                }
            }

            public static Admin_MUser ClsAdmin_MUser
            {
                get
                {
                    return varClsAdmin_MUser;
                }
            }

            public static Admin_MUserDefinedType ClsAdmin_MUserDefinedType
            {
                get
                {
                    return varClsAdmin_MUserDefinedType;
                }
            }
        //sudhir
            public static Admin_USystemConfiguration ClsAdmin_USystemConfiguration
            {
                get
                {
                    return varClsAdmin_USystemConfiguration;
                }
            }

            public static Admin_TCity_Mapping ClsAdmin_TCity_Mapping
            {
                get
                {
                    return varClsAdmin_TCity_Mapping;
                }
            }

            public static Admin_USystemConfiguration_HRConfig ClsAdmin_USystemConfiguration_HRConfig
            {
                get
                {
                    return varClsAdmin_USystemConfiguration_HRConfig;
                }
            }
            //public static Admin_MCompany ClsAdmin_MCompany
            //{
            //    get
            //    {
            //        return varClsAdmin_MCompany;
            //    }
            //}
            public static Admin_USystemConfiguration_SDConfig ClsAdmin_USystemConfiguration_SDConfig
            {
                get
                {
                    return varClsAdmin_USystemConfiguration_SDConfig;
                }
            }

        #endregion

        #region Class_Initialization

            public static void Initialize_ClsAdmin_TProductCorrection()
            {
                varClsAdmin_TProductCorrection = new Admin_TProductCorrection();
            }
            public static void Initialize_ClsAdmin_ChangePassword()
            {
                varClsAdmin_ChangePassword = new Admin_ChangePassword();
            }
            public static void Initialize_ClsAdmin_UPhase()
            {
                varClsAdmin_UPhase = new Admin_UPhase();
            }

            public static void Initialize_ClsAdmin_MDataBaseBackUp()
            {
                varClsAdmin_MDataBaseBackUp = new Admin_MDataBaseBackUp();
            }

            public static void Initialize_ClsAdmin_MCalendar()
            {
                varClsAdmin_MCalendar = new Admin_MCalendar();
            }

            public static void Initialize_ClsAdmin_MAuthorizationGroup()
            {
                varClsAdmin_MAuthorizationGroup = new Admin_MAuthorizationGroup();
            }

            public static void Initialize_ClsAdmin_MClassAttribute()
            {
                varClsAdmin_MClassAttribute = new Admin_MClassAttribute();
            }
            
            public static void Initialize_ClsAdmin_MClassManagement()
            {
                varClsAdmin_MClassManagement = new Admin_MClassManagement();
            }
            
             
            public static void Initialize_ClsAdmin_MCompany()
            {
                varClsAdmin_MCompany = new Admin_MCompany();
            }

            public static void Initialize_ClsAdmin_MNumberingSystem()
            {
                varClsAdmin_MNumberingSystem = new Admin_MNumberingSystem();
            }
            public static void Initialize_ClsAdmin_TExploreVoucherStatus()
            {
                varClsAdmin_TExploreVoucherStatus = new Admin_TExploreVoucherStatus();
            }

            public static void Initialize_ClsAdmin_MOrganization()
            {
                varClsAdmin_MOrganization = new Admin_MOrganization();
            }

            public static void Initialize_ClsAdmin_MImportInformation()
            {
                varClsAdmin_MImportInformation = new Admin_MImportInformation();
            }

            public static void Initialize_ClsAdmin_MOrganizationUnit()
            {
                varClsAdmin_MOrganizationUnit = new Admin_MOrganizationUnit();
            }
            
            public static void Initialize_ClsAdmin_MRole()
            {
                varClsAdmin_MRole = new Admin_MRole();
            }
            
            public static void Initialize_ClsAdmin_MRolePrivilege()
            {
                varClsAdmin_MRolePrivilege = new Admin_MRolePrivilege();
            }

            public static void Initialize_ClsAdmin_MUser()
            {
                varClsAdmin_MUser = new Admin_MUser();
            }

            public static void Initialize_ClsAdmin_MUserDefinedType()
            {
                varClsAdmin_MUserDefinedType = new Admin_MUserDefinedType();
            }
            public static void Initialize_ClsAdmin_USystemConfiguration()
            {
                varClsAdmin_USystemConfiguration = new Admin_USystemConfiguration();
            }
            public static void Initialize_ClsAdmin_TCity_Mapping()
            {
                varClsAdmin_TCity_Mapping = new Admin_TCity_Mapping();
            }
            public static void Initialize_ClsAdmin_USystemConfiguration_HRConfig()
            {
                varClsAdmin_USystemConfiguration_HRConfig = new Admin_USystemConfiguration_HRConfig();
            }
            //public static void Initialize_ClsAdmin_USystemConfiguration()
            //{
            //    varClsAdmin_USystemConfiguration = new Admin_USystemConfiguration();
            //}
            public static void Initialize_ClsFI_MCompany()
            {
                varClsAdmin_MCompany = new Admin_MCompany();
            }
            public static void Initialize_ClsAdmin_USystemConfiguration_SDConfig()
            {
                varClsAdmin_USystemConfiguration_SDConfig = new Admin_USystemConfiguration_SDConfig();
            }
            //public static void Initialize_ClsAdmin_MUploadScanDocument()
            //{
            //    varClsAdmin_MUploadScanDocument = new Admin_MUploadScanDocument();
            //}

        #endregion
    }
}
