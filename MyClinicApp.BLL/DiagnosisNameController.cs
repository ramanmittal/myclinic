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
}
