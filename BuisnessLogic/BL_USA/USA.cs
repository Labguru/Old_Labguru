using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_USA
{
    public class USA
    {
        #region Property_Variable_Declaration
        private static PP_TJobInquiry_USA varClsPP_TJobInquiry_USA;
        #endregion

        #region Property_Declaration
        public static PP_TJobInquiry_USA ClsPP_TJobInquiry_USA
        {
            get
            {
                return varClsPP_TJobInquiry_USA;
            }
        }
        #endregion

        public static void Initialize_ClsPP_TJobInquiry_USA()
        {
            varClsPP_TJobInquiry_USA = new PP_TJobInquiry_USA();
        }

    }
}
