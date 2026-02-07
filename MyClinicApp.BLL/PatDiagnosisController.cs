using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class PatDiagnosisController
{
	public static PatDiagnosis GetPatDiagnosisItem(int patdiagnosisid)
	{
		return PatDiagnosisDB.GetItem(patdiagnosisid);
	}

	public static PatDiagnosisCollection GetPatDiagnosisList(int PatId)
	{
		return PatDiagnosisDB.GetList(PatId);
	}

	public static string ConvertListToString(PatDiagnosisCollection patdiagnosislist)
	{
		string strPatdig = "";
		foreach (PatDiagnosis patdig in patdiagnosislist)
		{
			DiagnosisName dignm = DiagnosisNameController.GetDiagnosisName(patdig.DiagnosisId);
			strPatdig = strPatdig + dignm.Diagnosis_Name + ",";
		}
		if (strPatdig.Length > 0 && strPatdig[strPatdig.Length - 1].ToString() == ",")
		{
			strPatdig = strPatdig.Substring(0, strPatdig.Length - 1);
		}
		return strPatdig;
	}

	public static int Insert(int PatId, int DiagnosisId)
	{
		PatDiagnosis pvDetails = new PatDiagnosis();
		pvDetails.PatId = PatId;
		pvDetails.DiagnosisId = DiagnosisId;
		return PatDiagnosisDB.Insert(pvDetails);
	}

	public static int Insert(PatDiagnosis pvDetails)
	{
		return PatDiagnosisDB.Insert(pvDetails);
	}

	public static bool Update(int PatDiagnosisId, int PatId, int DiagnosisId)
	{
		PatDiagnosis pvDetails = new PatDiagnosis();
		pvDetails.PatDiagnosisId = PatDiagnosisId;
		pvDetails.PatId = PatId;
		pvDetails.DiagnosisId = DiagnosisId;
		return PatDiagnosisDB.Update(pvDetails);
	}

	public static bool Update(PatDiagnosis pvDetails)
	{
		return PatDiagnosisDB.Update(pvDetails);
	}
}
