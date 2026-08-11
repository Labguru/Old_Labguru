using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BL_CallCenter
{
    public static class CallCenter
    {
        #region Property_Variable_Declaration

        private static CC_MRequiredClientConfirmation varCC_MRequiredClientConfirmation;

        #endregion

        #region Property_Declaration

        public static CC_MRequiredClientConfirmation ClsCC_MRequiredClientConfirmation
        {
            get
            {
                return varCC_MRequiredClientConfirmation;
            }
        }

        #endregion

        #region Class_Initialization

            public static void Initialize_ClsCC_MRequiredClientConfirmation()
            {
                varCC_MRequiredClientConfirmation = new CC_MRequiredClientConfirmation();
            }

        #endregion

    }
}
