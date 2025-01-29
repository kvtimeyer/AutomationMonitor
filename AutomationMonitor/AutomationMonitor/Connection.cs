using SoftPro.Select.Client;
using SoftPro.Select.Client.Profiles;
using System;
using System.Linq;
using System.Configuration;

namespace AutomationMonitor
{
    class Connection
    {
        // Enviorments
        public static Uri currentUri = new Uri($"{Properties.Settings.Default.SelectURI}");
        public static SelectServer Server { get; set; }

        public static void connect()
        {
            try
            {
                Log.log($"Connecting to {currentUri}");
                Server = new SelectServer(currentUri);
                Server.ChooseProfile += new EventHandler<ChooseProfileEventArgs> (ss_ChooseProfile);
                Environment.SetEnvironmentVariable("SPS_DISABLECERTPIN", "1", EnvironmentVariableTarget.Process);
                Server.EnsureAuthenticated();

            }
            catch (Exception ex)
            {
                Log.log($"Could not connect: \n{ex}");
                Console.ReadLine();
                Environment.Exit(0);
            }
        }

        private static void ss_ChooseProfile(object sender, ChooseProfileEventArgs e)
        {
            // Log into Select under my work profile.
            IProfileInfo Iprofile = e.AvailableProfiles.Where(t => t.Path == $@"{Properties.Settings.Default.SelectProfile}").FirstOrDefault();
            if (Iprofile != null) { e.SelectedProfile = Iprofile; }
        }
    }
}
