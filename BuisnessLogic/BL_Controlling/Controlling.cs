using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BL_Controlling
{
   public static class Controlling
   {
        #region Property_Variable_Declaration

            private static Ctrl_MProfitCenterGroup varClsCtrl_MProfitCenterGroup;
            private static Ctrl_MCostCenterGroup varClsCtrl_MCostCenterGroup;
            private static Ctrl_MCostCenter varClsCtrl_MCostCenter;
            private static Ctrl_MControllingArea varClsCtrl_MControllingArea;
            private static Ctrl_TChangeCostCenterHierarchy varClsCtrl_TChangeCostCenterHierarchy;

        #endregion

        #region Property_Declaration
        
            public static Ctrl_MProfitCenterGroup ClsCtrl_MProfitCenterGroup
            {
                get
                {
                    return varClsCtrl_MProfitCenterGroup;
                }
            }

            public static Ctrl_MCostCenterGroup ClsCtrl_MCostCenterGroup
            {
                get
                {
                    return varClsCtrl_MCostCenterGroup;
                }
            }

            public static Ctrl_MCostCenter ClsCtrl_MCostCenter
            {
                get
                {
                    return varClsCtrl_MCostCenter;
                }
            }

            public static Ctrl_MControllingArea ClsCtrl_MControllingArea
            {
                get
                {
                    return varClsCtrl_MControllingArea;
                }
            }
            
            public static Ctrl_TChangeCostCenterHierarchy ClsCtrl_TChangeCostCenterHierarchy
            {
                get
                {
                    return varClsCtrl_TChangeCostCenterHierarchy;
                }
            }
            
        #endregion

        #region Class_Initialization
            
            public static void Initialize_ClsCtrl_MProfitCenterGroup()
            {
                varClsCtrl_MProfitCenterGroup = new Ctrl_MProfitCenterGroup();
            }

            public static void Initialize_ClsCtrl_MCostCenterGroup()
            {
                varClsCtrl_MCostCenterGroup = new Ctrl_MCostCenterGroup();
            }

            public static void Initialize_ClsCtrl_MCostCenter()
            {
                varClsCtrl_MCostCenter = new Ctrl_MCostCenter();
            }

            public static void Initialize_ClsCtrl_MControllingArea()
            {
                varClsCtrl_MControllingArea = new Ctrl_MControllingArea();
            }

            public static void Initialize_ClsCtrl_TChangeCostCenterHierarchy()
            {
                varClsCtrl_TChangeCostCenterHierarchy = new Ctrl_TChangeCostCenterHierarchy();
            }
            
        #endregion
   }
}
