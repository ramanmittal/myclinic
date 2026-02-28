using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class DiagnosisNameController
{
	public static DiagnosisName GetDiagnosisName(int DiagnosisNameId)
	{
		return DiagnosisNameDB.GetItem(DiagnosisNameId);
	}

	public static DiagnosisNameCollection GetDiagnosisName()
	{
		return DiagnosisNameDB.GetList();
	}

    public static bool Delete(int diagnosisId)
    {
        return DiagnosisNameDB.Delete(diagnosisId);
    }

    public static int Insert(string diagnosisName)
    {
        DiagnosisName diagnosis = new DiagnosisName();
        diagnosis.Diagnosis_Name = diagnosisName;
        return DiagnosisNameDB.Insert(diagnosis);
    }
}
