using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.Entities
{
    internal class SeizureLog
    {
       public string LogId { get; set; } = string.Empty;
            public string PatientUsername { get; set; } = string.Empty;
            public string Date { get; set; } = string.Empty;
            public string Time { get; set; } = string.Empty;
            public double DurationMins { get; set; } = 0;
            public string Trigger { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
            public string RecordedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

            public SeizureLog() { }

            public SeizureLog(string logId, string patientUsername, string date,
                              string time, double durationMins, string trigger, string notes)
            {
                LogId = logId;
                PatientUsername = patientUsername;
                Date = date;
                Time = time;
                DurationMins = durationMins;
                Trigger = trigger;
                Notes = notes;
                RecordedAt = DateTime.Now.ToString("yyyy-MM-dd");
            }

            public void Display(int index = 0)
            {
                string prefix = index > 0 ? $"[{index}]" : "   ";
                Console.WriteLine($"  {prefix} Date     : {Date}   Time : {Time}");
                Console.WriteLine($"       Duration : {DurationMins} min(s)");
                Console.WriteLine($"       Trigger  : {Trigger}");
                Console.WriteLine($"       Notes    : {Notes}");
                Console.WriteLine();
            }
        }
    }
