using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;

namespace MyClinicApp
{
    [RunInstaller(true)]
    public partial class PermissionInstaller : System.Configuration.Install.Installer
    {
        public PermissionInstaller()
        {
            InitializeComponent();
        }

        public override void Install(System.Collections.IDictionary savedState)
        {
            base.Install(savedState);

            // Your permission code here...
            string targetFolder = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\MyClinic";
            if (string.IsNullOrEmpty(targetFolder) || !Directory.Exists(targetFolder))
                return;

            DirectorySecurity sec = Directory.GetAccessControl(targetFolder);

            var usersSid = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);
            sec.AddAccessRule(new FileSystemAccessRule(
                usersSid,
                FileSystemRights.Modify | FileSystemRights.Synchronize,
                InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                PropagationFlags.None,
                AccessControlType.Allow));

            Directory.SetAccessControl(targetFolder, sec);
        }
    }
}
