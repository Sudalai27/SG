using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prosol.Core.Model
{
    public class Prosol_ActionHistory
    {
        public string CODA_REF { get; set; }
        public string CNX_REF { get; set; }
        public string Plant { get; set; }
        public string Unit { get; set; }
        public DateTime CreatedOn { get; set; }
        public int New_C { get; set; }
        public int New_P { get; set; }
        public int CLF_C { get; set; }
        public int CLF_P { get; set; }
        public int Update_C { get; set; }
        public int Update_P { get; set; }
        public int Issue_C { get; set; }
        public int Issue_P { get; set; }
        //
        public int New_Off_C { get; set; }
        public int New_Off_P { get; set; }
        public int Clf_Off_C { get; set; }
        public int Clf_Off_P { get; set; }
        public int New_Ofh_C { get; set; }
        public int New_Ofh_P { get; set; }
        //
        public int Pending { get; set; }
        public int Completed { get; set; }
        public int total { get; set; }
        public int Clarification { get; set; }
        public string Username { get; set; }

    }
}
