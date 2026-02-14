using System;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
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
		string datasource = string.Empty;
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
        datasource = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\MyClinic\\ClinicDB.mdb";
        string data = "";
		data = "Provider=" + provider + "; Data Source=" + datasource + ";Persist Security Info=" + security + "; " + password;
		Helpers.ConnectionString = data;
	}
}
