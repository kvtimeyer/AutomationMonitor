using Microsoft.Scripting.Utils;
using SoftPro.Select.Client.Automation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Configuration;
using SoftPro.OrderTracking.Client.Orders;
using System.Collections.Specialized;
using static SoftPro.Select.Client.Constants.Permissions.Automation;

namespace AutomationMonitor
{
    class Program
    {   
        static void Main(string[] args)
        {

            try
            {
                Log.log("------------------ Running Automations script");

                Connection.connect();

                Log.log("Pulling Process info on Stalled and Errored process");

                ErrorIdleProcesses.GetProcesses();

                //foreach (IProcessInstanceInfo Instance in ErrorIdleProcesses.errorIdleInstances)
                //{

                //    Console.WriteLine($"{Instance.Process.Name.Replace(",", "")},{Instance.Status.ToString()},{Instance.CreatedOn.AddHours(-5)},{Instance.CreatedBy},{Instance.ContextName},{Instance.Reason.Split('\n')[0]}");

                //}

                //Console.WriteLine("Pause");
                //Console.ReadLine();

                Log.log("Creating CSV");

                // Create CSV from lists
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Process,Status, CreatedOn, CreatedBy, Context, Reason");
                foreach (IProcessInstanceInfo Instance in ErrorIdleProcesses.errorIdleInstances)
                {
                    sb.AppendLine($"{Instance.Process.Name.Replace(",", "")},{Instance.Status.ToString()},{Instance.CreatedOn.AddHours(-5)},{Instance.CreatedBy},{Instance.ContextName},{Instance.Reason.Split('\n')[0]}"); //{Instance.Reason.ToString().Replace("\n","\r")}
                }

                // Overwrite exisiting
                string path = $"{Properties.Settings.Default.CSVOutputLocation}";
                if (File.Exists(path)) { File.Delete(path); }
                File.WriteAllText(path, sb.ToString());


                Log.log("Emailing");
                string subject = $"Automation Report: {ErrorIdleProcesses.IdleCount} Idle | {ErrorIdleProcesses.ErrorCount} Errors - ";
                string body = "see attached";
                Email.SendEmail(Properties.Settings.Default.EmailList, body, subject, Properties.Settings.Default.CSVOutputLocation);


                Log.log("Custom checks:");
                if (Properties.Settings.Default.CustomSendSimpleFile)
                {
                    Log.log("Post Closing automation Special Check");

                    List<IProcessInstanceInfo> processes = ErrorIdleProcesses.errorInstaces
                        .Where(t => t.Process.Name.ToString().Contains( $"Post Closing - Recording - Add Recordables Required (Escrow)"))
                        .ToList();

                    Log.log($"Has SimpleFile Error: {processes.Count}");

                    if (processes.Count > 0)
                    {
                        StringCollection recipents = new StringCollection();
                        recipents.Add("lcapozzi@kvnational.com");
                        recipents.Add("timeyer@kvnational.com");

                        string message = @"
Warning:Post Closing - Recording - Add Recordables Required (Escrow) showing failures. Order numbers:
";

                        foreach (IProcessInstanceInfo instance in processes) {
                            message = message + $"\n{instance.ContextName}";
                        }

                        Email.SendEmail(recipents, message, "RECORABLES AUTOMATION SHOWING FAILURE", null);
                    }
                }


                if (Properties.Settings.Default.CustomSendORENT)
                {
                    Log.log("ORENT automation Special Check");

                    StringCollection recipents = new StringCollection();
                    recipents.Add("krizzo@kvnational.com");
                    recipents.Add("mglatthaar@kvnational.com");
                    recipents.Add("timeyer@kvnational.com");

                    List<IProcessInstanceInfo> OrentProcesses = ErrorIdleProcesses.errorIdleInstances
                        .Where(t => t.Process.Name.Contains($"ORENT"))
                        .ToList();

                    Log.log($"Has ORENT Error: {OrentProcesses.Count}");
                    if (OrentProcesses.Count > 0) { 
                        
                        string message = @"Warning:ORENT Automation is showing failures. Order numbers:";

                        foreach (IProcessInstanceInfo instance in OrentProcesses)
                        {
                            message = message + $"\n{instance.ContextName}";
                        }

                        Email.SendEmail(recipents, message, "RECORABLES AUTOMATION SHOWING FAILURE", null);

                    }
                }

                Log.log("Finished");

                // End Pause
                if (bool.Parse($"{Properties.Settings.Default.EndPause}") == true) { Log.log("EndPause"); System.Threading.Thread.Sleep(1000); Console.ReadLine(); }

                Connection.Server.Dispose();
            }
            catch (Exception ex){
                Log.log($"{ex.Message}");
                System.Threading.Thread.Sleep(1000);

            }   
        }
    }
}
