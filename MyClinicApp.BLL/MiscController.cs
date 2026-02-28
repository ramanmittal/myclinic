using MyClinicApp.BO;
using MyClinicApp.DAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MyClinicApp.BLL;

internal class MiscController
{
	private static Dictionary<string, string> list = new Dictionary<string, string>();
    static MiscController()
    {
        var myClinicPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\MyClinic";
        list.Add("Database Path", myClinicPath + "\\ClinicDB.mdb" );
        list.Add("Backup_Path", myClinicPath );
        list.Add("AudioPath", myClinicPath );
        list.Add("VideoPath", myClinicPath );
        list.Add("ProfilePicPath", myClinicPath );
        list.Add("CertificateTemplatePath", myClinicPath );
        list.Add("BillTemplatePath", myClinicPath );
        list.Add("SchoolCertificate", "School.docx" );
        list.Add("OfficeCertificate", "Office.docx" );
        list.Add("SchoolCertificateFitness", "SchoolFitness.docx" );
        list.Add("OfficeCertificateFitness", "OfficeFitness.docx" );
        list.Add("BillDocumentName", "PatientBill.docx" );
    }
    public static Misc GetMiscItem(Misc details)
	{
        var value = list[details.Key];
        return new Misc { Key = details.Key, Value = value };
	}

	public static Misc GetMiscItem(string Key)
	{
        var value = list[Key];
        return new Misc { Key = Key, Value = value };
	}

	public static MiscCollection GetMiscList()
	{
		return MiscDB.GetList();
	}

    public static List<MiscItem> GetMiscItems()
    {
        return list.Select(x => new MiscItem { Key = x.Key, Value = x.Value }).ToList();
    }

    public static MiscCollection GetMiscList(Misc details)
	{
		return MiscDB.GetList(details);
	}

	public static bool Update(string key, string value, int Id)
	{
		Misc miscDetails = new Misc();
		miscDetails.Key = key;
		miscDetails.Value = value;
		miscDetails.Id = Id;
		return MiscDB.Update(miscDetails);
	}
}
