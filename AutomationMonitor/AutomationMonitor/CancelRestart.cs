//using SoftPro.OrderTracking.Client.Orders;
//using SoftPro.Select.Client;
//using SoftPro.Select.Client.Automation;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net.Mail;
//using System.Reflection;
//using System.Text;
//using System.Threading.Tasks;

//namespace Automation_Queue_Manager
//{
//    class CancelRestart
//    {
//        public static void CancelAndRestartProcess(List<IProcessInstanceInfo> ExpiredIdleProcesses)
//        {

//            IProcessManager processMgr =Connection.Server.GetService<IProcessManager>();
//            IProcessInstance processInstanceMgr =Connection.Server.GetService<IProcessInstance>();
//            IProcessInstanceHistory processHistory =Connection.Server.GetService<IProcessInstanceHistory>();

//            List<string> Errors = new List<string>();
//            foreach (IProcessInstanceInfo instance in ExpiredIdleProcesses)
//            {
//                try
//                {
//                    processMgr.Cancel(instance);
//                }
//                catch (Exception ex)
//                {
//                    continue;
//                }

//                // Wait to register as canceled
//                System.Threading.Thread.Sleep(5000);
                
//                try
//                {
//                    processMgr.Restart(instance);
//                }
//                catch (Exception ex)
//                {
//                    Log.log($"Error Restarting: {instance.Process.Name} | {instance.ContextName}");
//                    Errors.Add($"Error Restarting: {instance.Process.Name} | {instance.ContextName}");
//                }
//            }

//            Email.SendEmail(Errors);
//        }
//    }
//}


