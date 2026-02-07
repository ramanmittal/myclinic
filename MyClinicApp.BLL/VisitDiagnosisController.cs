using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class VisitDiagnosisController
{
	public static VisitDiagnosis GetVisitDiagnosisItem(int visitdiagnosisid)
	{
		return VisitDiagnosisDB.GetItem(visitdiagnosisid);
	}

	public static VisitDiagnosisCollection GetVisitDiagnosisList(int VisitId)
	{
		return VisitDiagnosisDB.GetList(VisitId);
	}

	public static string ConvertListToString(VisitDiagnosisCollection visitdiagnosislist)
	{
		string strVisitdig = "";
		foreach (VisitDiagnosis visitdig in visitdiagnosislist)
		{
			DiagnosisName dignm = DiagnosisNameController.GetDiagnosisName(visitdig.DiagnosisId);
			strVisitdig = strVisitdig + dignm.Diagnosis_Name + ",";
		}
		if (strVisitdig.Length > 0 && strVisitdig[strVisitdig.Length - 1].ToString() == ",")
		{
			strVisitdig = strVisitdig.Substring(0, strVisitdig.Length - 1);
		}
		return strVisitdig;
	}

	public static int Insert(int PatId, int VisitId, int DiagnosisId)
	{
		VisitDiagnosis pvDetails = new VisitDiagnosis();
		pvDetails.PatId = PatId;
		pvDetails.VisitId = VisitId;
		pvDetails.DiagnosisId = DiagnosisId;
		return VisitDiagnosisDB.Insert(pvDetails);
	}

	public static int Insert(VisitDiagnosis pvDetails)
	{
		return VisitDiagnosisDB.Insert(pvDetails);
	}

	public static bool Update(int VisitDiagnosisId, int VisitId, int PatId, int DiagnosisId)
	{
		VisitDiagnosis pvDetails = new VisitDiagnosis();
		pvDetails.VisitDiagnosisId = VisitDiagnosisId;
		pvDetails.VisitId = VisitId;
		pvDetails.PatId = PatId;
		pvDetails.DiagnosisId = DiagnosisId;
		return VisitDiagnosisDB.Update(pvDetails);
	}

	public static bool Update(VisitDiagnosis pvDetails)
	{
		return VisitDiagnosisDB.Update(pvDetails);
	}
}
