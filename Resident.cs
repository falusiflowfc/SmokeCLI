using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace SmokeCLI
{
    internal class Resident
    {
        public int Age { get; set; }
        public int? AmtWeekdays { get; set; }
        public int? AmtWeekends { get; set; }
        public Ethnicity Ethnicity { get; set; }
        public string Gender { get; set; }
        public string GrossIncome { get; set; }
        public string MaritalStatus { get; set; }
        public Nationality Nationality { get; set; }
        public string Qualification { get; set; }
        public string Region { get; set; }
        public int ResidentId { get; set; }
        public string Smoke { get; set; }
        public string Type { get; set; }

        public string Average
        {
            get
            {
                if (AmtWeekdays is null || AmtWeekends is null) return "NaN";
                return $"{(AmtWeekdays * 5 + AmtWeekends * 2) / 7.0:0.00}";
            }
        }

        public Resident(int id, string sor)
        {
            var data = sor.Split(';');
            ResidentId = id;

            Age = int.Parse(data[0]);
            // Az "NA" szöveget is vizsgálni kell
            AmtWeekdays = (data[1] == "NA" || string.IsNullOrEmpty(data[1])) ? null : int.Parse(data[1]);
            AmtWeekends = (data[2] == "NA" || string.IsNullOrEmpty(data[2])) ? null : int.Parse(data[2]);
            Ethnicity = new Ethnicity(int.Parse(data[3]), data[4]);
            Gender = data[5];
            GrossIncome = data[6];
            MaritalStatus = data[7];
            Nationality = new Nationality(int.Parse(data[8]), data[9]);
            Qualification = data[10];
            Region = data[11];
            Smoke = data[12];
            Type = data[13];
        }

        public override string ToString()
        {
            return $"\tResident ID: {ResidentId}\n" +
            $"\tAge: {Age}\n" +
            $"\tAmtWeekdays: {(AmtWeekdays is null ? "NA" : AmtWeekdays)}\n" +
            $"\tAmtWeekends: {(AmtWeekends is null ? "NA" : AmtWeekends)}\n" +
            $"\tEthnicity: {Ethnicity.EthnicityName}\n" +
            $"\tGender: {Gender}\n" +
            $"\tGross Income: {GrossIncome}\n" +
            $"\tMarital Status: {MaritalStatus}\n" +
            $"\tNationality: {Nationality.NationalityName}\n" +
            $"\tQualification: {Qualification}\n" +
            $"\tRegion: {Region}\n" +
            $"\tSmoke: {Smoke}\n" +
            $"\tType: {Type}\n" +
            $"\tAverage: {Average}";
        }

    }
}
