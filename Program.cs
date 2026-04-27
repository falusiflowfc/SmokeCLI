using System.Text;

namespace SmokeCLI
{
    internal class Program
    {
        static void Main(string[] args)
        {

            const string SmokingTxt = @"..\..\..\SRC\smoking.txt";
            const string WalesTxt = @"..\..\..\SRC\wales.txt";
            List<Resident> residents = new List<Resident>();

            using StreamReader sr = new(SmokingTxt, Encoding.UTF8);
            _ = sr.ReadLine(); // Skip header line
            int idCounter = 1;
            while (!sr.EndOfStream)
            {
                residents.Add(new(idCounter, sr.ReadLine()!));
                idCounter++;
            }



            Console.WriteLine("5.feladat");
            for (int i = 0; i < 10; i++) Console.WriteLine($"{residents[i]}\n");

            Console.WriteLine("6.feladat");
            var f6a = residents.Where(
                r => r.Smoke == "Yes" &&
                r.Nationality.NationalityName == "British" &&
                r.MaritalStatus == "Married" &&
                r.Gender == "Male" &&
                r.GrossIncome.Contains(" to "));
            //vagy r.GrossIncome.Split(" ").Length == 3


            var f6b = f6a.Max(r => int.Parse(r.GrossIncome.Split(" to ")[1]));
            foreach (var r in f6a) Console.WriteLine($"{r}\n");

            Console.WriteLine($"\nleszurt lakosok max jovedelme: {f6b} GBP");

            var f7 = residents.Where(r => 
            r.Age >= 25 && r.Age <= 30 &&
            r.Smoke == "No" &&
            r.Region == "Wales")
                .Select(r => new {r.Age, r.Gender, r.Qualification}).OrderByDescending(a => a.Age);

            using StreamWriter sw = new(@"..\..\..\SRC\wales.txt", false, Encoding.UTF8);
            foreach (var a in f7) sw.WriteLine($"{a.Age} {a.Gender} {a.Qualification}");

            Console.WriteLine($"\n7.feladat: {WalesTxt} kész!");
        }

    }
}
