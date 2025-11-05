using System.Security.Cryptography;
using System.Text;

namespace ReportGenerator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("========== Report Generator ==========\n");

            string directory = Directory.GetParent(Directory.GetCurrentDirectory())?.Parent?.Parent?.FullName;

            string marksFile = directory + "\\Read\\Marks.csv";
            string reportFile = directory + "\\Write\\Report.txt";

            try
            {
                var lines = File.ReadAllLines(marksFile);

                if (lines.Length == 0)
                {
                    Console.WriteLine("File has no data");
                    return;
                }

                List<ReportData> reportDatas = new List<ReportData>();
                int lineNum = 0;

                foreach (var row in lines)
                {
                    lineNum++;
                    var line = row.Trim();
                    if (string.IsNullOrWhiteSpace(line) || lineNum == 1) continue;

                    var items = line.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(i=>i.Trim()).ToArray();

                    if (items.Length < 3)
                    {
                        Console.WriteLine($"Skipping line {lineNum}, students hasn't sit for any exam");
                        continue;
                    }

                    if (!int.TryParse(items[0], out int rollId))
                    {
                        Console.WriteLine($"Skipping line {lineNum}, Invalid Roll Id");
                        continue;
                    }

                    string name = items[1].Trim();
                    if (string.IsNullOrEmpty(name))
                    {
                        Console.WriteLine($"Skipping line {lineNum}, No name found");
                        continue;
                    }

                    int sum = 0;
                    int subjects = 0;

                    for (int i = 2; i < items.Length; i++)
                    {
                        if (!int.TryParse(items[2], out int makrs))
                        {
                            continue;
                        }
                        sum += makrs;
                        subjects++;
                    }

                    double percentage = sum / subjects;
                    string grade = Grade(percentage);

                    reportDatas.Add(new ReportData() { 
                         Name = name,
                         Grade = grade,
                         Roll=rollId,
                         Subjects=subjects,
                         Total=sum,
                         Percentage=percentage
                    });
                }

                WriteReport(reportFile, reportDatas);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nReport Generated Successfully: {reportFile}");
                Console.ResetColor();

                Console.WriteLine("Press any key to exit");
                Console.ReadKey();
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"File contains invalid data: {ex.Message}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"File Not Found: {ex.Message}");
            }
            catch(IOException ex)
            {
                Console.WriteLine($"Cannot read from file: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }

            Console.WriteLine("Program Completed...");
        }

        public static string Grade(double percentage)
        {
            if (percentage >= 90) return "A+";
            if (percentage >= 80) return "A";
            if (percentage >= 70) return "B+";
            if (percentage >= 60) return "B";
            if (percentage >= 50) return "C+";
            if (percentage >= 40) return "C";
            if (percentage >= 30) return "D";
            return "F";
        }

        public static void WriteReport(string reportPath, List<ReportData> reportDatas)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Student Report");
            sb.AppendLine(new string('-', 50));
            sb.AppendLine(string.Format("{0,-6} {1,-32} {2,8} {3,8} {4,12} {5,7}"
                ,"Roll","Name","Subjects","Total","Percentage","Grade"));
            sb.AppendLine(new string('-', 50));

            foreach (ReportData reportData in reportDatas)
            {
                sb.AppendLine(string.Format("{0,-6} {1,-32} {2,8} {3,8} {4,11:F2}% {5,7}"
                    ,reportData.Roll, reportData.Name, reportData.Subjects,reportData.Total
                    , reportData.Percentage, reportData.Grade));
            }

            File.WriteAllText(reportPath, sb.ToString());
        }
    }
}