using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokeCLI
{
    internal class Nationality
    {
        public int NationalityID { get; set; }
        public string NationalityName { get; set; }

        public Nationality(int nationalityID, string nationalityName)
        {
            NationalityID = nationalityID;
            NationalityName = nationalityName;
        }

        public override string ToString() => NationalityName;
    }
}

