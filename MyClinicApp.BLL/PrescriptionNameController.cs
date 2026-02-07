using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class PrescriptionNameController
{
	public static PrescriptionName GetPrescriptionName(int PrescriptionNameId)
	{
		return PrescriptionNameDB.GetItem(PrescriptionNameId);
	}

	public static PrescripNameCollection GetPrescriptionName(bool GetAll)
	{
		return PrescriptionNameDB.GetList();
	}

	public static int Insert(string Name)
	{
		PrescriptionName prescripnameDetails = new PrescriptionName();
		prescripnameDetails.PrescripName = Name;
		return PrescriptionNameDB.Insert(prescripnameDetails);
	}

	public static bool Update(string Name)
	{
		PrescriptionName prescripnameDetails = new PrescriptionName();
		prescripnameDetails.PrescripName = Name;
		return PrescriptionNameDB.Update(prescripnameDetails);
	}

	public static bool Delete(int PrescripId)
	{
		return PrescriptionNameDB.Delete(PrescripId);
	}
}
