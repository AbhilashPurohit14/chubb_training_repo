using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class ReportService
    {
        //public void Generate(string reportType)
        //{
        //    if (reportType == "PDF")
        //    {
        //        Console.WriteLine("Generating PDF report");
        //    }
        //    else if (reportType == "Excel")
        //    {
        //        Console.WriteLine("Generating Excel report");
        //    } 
        //    // for adding new functionality, the entire code is being changed -> this breaks OCP
        //    else if(reportType == "CSV")
        //    {
        //        Console.WriteLine("Generating CSV report");
        //    }
        //}

        public void GenerateReport(IReport report)
        {
            report.Generate();
        }
    }
}
