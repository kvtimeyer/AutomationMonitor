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
                    Log.log("Post Closing automation");

                    List<IProcessInstanceInfo> process = ErrorIdleProcesses.errorInstaces
                        .Where(t => t.Process.Name.ToString().Contains( $"Post Closing - Recording - Add Recordables Required (Escrow)"))
                        .ToList();

                    Log.log($"Has SimpleFile Error: {process.Count}");

                    if (process.Count > 0)
                    {
                        StringCollection recipents = new StringCollection();
                        recipents.Add("lcapozzi@kvnational.com");

                        Email.SendEmail(recipents, "Warning:\nPost Closing - Recording - Add Recordables Required (Escrow) showing failure.", "RECORABLES AUTOMATION SHOWING FAILURE", null);
                    }
                }


                if (Properties.Settings.Default.CustomSendORENT)
                {
                    Log.log("ORENT automation");

                    StringCollection recipents = new StringCollection();
                    recipents.Add("krizzo@kvnational.com");
                    recipents.Add("mglatthaar@kvnational.com");

                    List<IProcessInstanceInfo> process = ErrorIdleProcesses.errorInstaces
                        .Where(t => t.Process.Name.ToString().Contains($"Orders - Tasks - Add Order Entry ORENT, Back Title Check BTC"))
                        .ToList();

                    Log.log($"Has SimpleFile Error: {process.Count}");
                    if (process.Count > 0) { Email.SendEmail(recipents, "Warning:\nORENT Automation is showing a failure.", "ORENT EMAIL SHOWING FAILURE", null); }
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
