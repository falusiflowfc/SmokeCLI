using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokeCLI
{
    internal class Ethnicity
    {
        public int EthnicityID { get; set; }
        public string EthnicityName { get; set; }

        public Ethnicity(int ethnicityID, string ethnicityName)
        {
            EthnicityID = ethnicityID;
            EthnicityName = ethnicityName;
        }

        public override string ToString() => EthnicityName;
    }
}
