using SoftPro.Select.Client.Automation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutomationMonitor
{
    public static class ErrorIdleProcesses
    {
        public static List<IProcessInstanceInfo> errorIdleInstances = new List<IProcessInstanceInfo>();
        public static List<IProcessInstanceInfo> idleInstances = new List<IProcessInstanceInfo>();
        public static List<IProcessInstanceInfo> errorInstaces = new List<IProcessInstanceInfo>();
        public static int IdleCount = 0;
        public static int ErrorCount = 0;

        public static void GetProcesses()
        {
            IProcessManager processMgr = Connection.Server.GetService<IProcessManager>();
            var now = DateTime.Now;

            idleInstances = processMgr.Instances.Where(
                t => t.Status == ProcessInstanceStatus.Idle 
                && t.LastRunOn < now.AddHours(-24)
            ).ToList();

           

            errorInstaces = processMgr.Instances.Where(
                t => t.Status == ProcessInstanceStatus.Faulted && 
                t.CreatedOn > now.AddHours(-24)
            ).ToList();

            errorIdleInstances.AddRange(idleInstances);
            errorIdleInstances.AddRange(errorInstaces);
            IdleCount = idleInstances.Count;
            ErrorCount = errorInstaces.Count;
        }
    }
}