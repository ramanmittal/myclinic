using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;
using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Xml;

namespace MyClinicApp;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
        
		var clinicDirectory = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\MyClinic";
		string userDB = Path.Combine(clinicDirectory, "ClinicDB.mdb");
		if (!File.Exists(userDB))
		{
			if (!Directory.Exists(clinicDirectory))
			{
				Directory.CreateDirectory(clinicDirectory);
			}
			var data = File.ReadAllBytes("MyClinic.MDB");
			File.WriteAllBytes(userDB, data);
		}
        // Clone the current culture to get a writable instance
        CultureInfo customCulture = (CultureInfo)Thread.CurrentThread.CurrentCulture.Clone();

        // Set the desired short date pattern (e.g., "yyyy-MM-dd")
        customCulture.DateTimeFormat.ShortDatePattern = "dd-MM-yyyy";

        // Assign the custom culture back to the current thread
        Thread.CurrentThread.CurrentCulture = customCulture;
        Thread.CurrentThread.CurrentUICulture = customCulture;
        createconnection();
        Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.Run(new Main_Form());
	}

	private static void createconnection()
	{
		FileStream filestream = new FileStream("McA.xml", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		string filepath = filestream.Name.ToString();
		filestream.Close();
		string provider = string.Empty;
		string security = string.Empty;
		
		string password = string.Empty;
		XmlDocument doc = new XmlDocument();
		doc.Load(filepath);
		XmlNodeList aNodes = doc.SelectNodes("/Equipment/DataCollections/Data");
		foreach (XmlNode aNode in aNodes)
		{
			if (aNode != null)
			{
				switch (aNode.Attributes["id"].Value.ToString().ToLower())
				{
				case "provider":
					provider = aNode.Attributes["value"].Value.ToString();
					break;
				//case "datasource":
				//	datasource = aNode.Attributes["value"].Value.ToString();
				//	break;
				case "persistsecurityinfo":
					security = aNode.Attributes["value"].Value.ToString();
					break;
				case "pwdstring":
					password = aNode.Attributes["value"].Value.ToString();
					break;
				}
			}
		}
        string datasource = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\MyClinic\\ClinicDB.mdb";
        string data = "";
		data = "Provider=" + provider + "; Data Source=" + datasource + ";Persist Security Info=" + security + "; " + password;
		Helpers.ConnectionString = data;
	}
}
