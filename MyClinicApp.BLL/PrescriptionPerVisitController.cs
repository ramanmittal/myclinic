using System.Linq;
using MyClinicApp.BO;
using MyClinicApp.DAL;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp.BLL;

internal class PrescriptionPerVisitController
{
	public static PrescriptionperVisit GetPrescriptionperVisit(int PrescripId)
	{
		return PrescriptionperVisitDB.GetItem(PrescripId);
	}

	public static PrescriptionPerVisitCollection GetPrescriptionperVisit(int PatId, int VisitId)
	{
		return PrescriptionperVisitDB.GetList(PatId, VisitId);
	}

	public static PrescriptionPerVisitCollection GetPrescriptionAllVisit(int PatId)
	{
		return PrescriptionperVisitDB.GetList(PatId);
	}

	public static string ConvertListToString(PrescriptionPerVisitCollection prescriptionlist)
	{
		string strPrescription = "";
		string strSeparator = " , ";
		foreach (PrescriptionperVisit prescrip in prescriptionlist)
		{
			Medicine medicine = MedicineController.GetMedicine(prescrip.MedId);
			strPrescription = ((!(Main_Form.MedicineDisplay == "Code")) ? (strPrescription + medicine.MedName.Trim() + " -> " + prescrip.Dose.ToString().Trim() + strSeparator) : (strPrescription + medicine.MedCode.Trim() + " -> " + prescrip.Dose.ToString().Trim() + strSeparator));
		}
		if (strPrescription.Length > 0 && strPrescription.EndsWith(strSeparator))
		{
			strPrescription = strPrescription.Substring(0, strPrescription.Length - strSeparator.Length);
		}
		return strPrescription;
	}

	public static string ConvertListWithMedToString(PrescriptionPerVisitCollection prescriptionlist, int VisitId)
	{
		string strPrescription = "";
		string strSeparator = " , ";
		foreach (PrescriptionperVisit prescrip in prescriptionlist.Where((PrescriptionperVisit ivist) => ivist.VisitId == VisitId))
		{
			strPrescription = ((!(Main_Form.MedicineDisplay == "Code")) ? (strPrescription + prescrip.MedName.Trim() + " -> " + prescrip.Dose.ToString().Trim() + strSeparator) : (strPrescription + prescrip.MedCode.Trim() + " -> " + prescrip.Dose.ToString().Trim() + strSeparator));
		}
		if (strPrescription.Length > 0 && strPrescription.EndsWith(strSeparator))
		{
			strPrescription = strPrescription.Substring(0, strPrescription.Length - strSeparator.Length);
		}
		return strPrescription;
	}

	public static int Insert(int PrescriptionId, int PatId, int MedId, int VisitId, string Dose)
	{
		PrescriptionperVisit pvDetails = new PrescriptionperVisit();
		pvDetails.PresciptionId = PrescriptionId;
		pvDetails.PatId = PatId;
		pvDetails.MedId = MedId;
		pvDetails.VisitId = VisitId;
		pvDetails.Dose = Dose;
		return PrescriptionperVisitDB.Insert(pvDetails);
	}

	public static int Insert(PrescriptionperVisit pvDetails)
	{
		return PrescriptionperVisitDB.Insert(pvDetails);
	}

	public static bool Update(int PrescripId, int PrescriptionId, int PatId, int MedId, int VisitId)
	{
		PrescriptionperVisit pvDetails = new PrescriptionperVisit();
		pvDetails.PrescripId = PrescripId;
		pvDetails.PresciptionId = PrescriptionId;
		pvDetails.PatId = PatId;
		pvDetails.MedId = MedId;
		pvDetails.VisitId = VisitId;
		return PrescriptionperVisitDB.Update(pvDetails);
	}

	public static bool Delete(int PrescripId)
	{
		return PrescriptionperVisitDB.Delete(PrescripId);
	}

	public static bool DeleteAllMedforVisit(int VisitId)
	{
		return PrescriptionperVisitDB.DeleteAllMedforVisit(VisitId);
	}
}
