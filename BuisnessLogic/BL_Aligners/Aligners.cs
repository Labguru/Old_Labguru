using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_Aligners
{
    public class Aligners
    {
        #region Property_Variable_Declaration

        private static SA_TPatientEntry varClsSA_TPatientEntry;

        #endregion



        #region Property_Declaration

        public static SA_TPatientEntry ClsSA_TPatientEntry
        {
            get
            {
                return varClsSA_TPatientEntry;
            }
        }

        #endregion
        public static void Initialize_ClsSA_TPatientEntry()
        {
            varClsSA_TPatientEntry = new SA_TPatientEntry();
        }

    }
}
