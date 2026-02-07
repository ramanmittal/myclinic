using MyClinicApp.BO;
using MyClinicApp.DAL;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp.BLL;

internal class PrescriptionPerVisitChangesController
{
	public static PrescriptionperVisitChanges GetPrescriptionperVisit(int PrescripId)
	{
		return PrescriptionperVisitChangesDB.GetItem(PrescripId);
	}

	public static PrescriptionPerVisitChangesCollection GetPrescriptionperVisit(int PatId, int VisitId)
	{
		return PrescriptionperVisitChangesDB.GetList(PatId, VisitId);
	}

	public static PrescriptionPerVisitChangesCollection GetPrescriptionAllVisit(int PatId)
	{
		return PrescriptionperVisitChangesDB.GetList(PatId);
	}

	public static string ConvertListToString(PrescriptionPerVisitChangesCollection prescriptionlist)
	{
		string strPrescription = "";
		string strSeparator = " , ";
		foreach (PrescriptionperVisitChanges prescrip in prescriptionlist)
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

	public static string ConvertListWithMedToString(PrescriptionPerVisitChangesCollection prescriptionlist, int VisitId)
	{
		string strPrescription = "";
		string strSeparator = " , ";
		foreach (PrescriptionperVisitChanges prescrip in prescriptionlist)
		{
			strPrescription = ((!(Main_Form.MedicineDisplay == "Code")) ? (strPrescription + prescrip.MedName.Trim() + " -> " + prescrip.Dose.ToString().Trim() + strSeparator) : (strPrescription + prescrip.MedCode.Trim() + " -> " + prescrip.Dose.ToString().Trim() + strSeparator));
		}
		if (strPrescription.Length > 0 && strPrescription.EndsWith(strSeparator))
		{
			strPrescription = strPrescription.Substring(0, strPrescription.Length - strSeparator.Length);
		}
		return strPrescription;
	}

	public static int Insert(int PrescriptionId, int PatId, int MedId, int VisitChangesId, string Dose)
	{
		PrescriptionperVisitChanges pvDetails = new PrescriptionperVisitChanges();
		pvDetails.PresciptionId = PrescriptionId;
		pvDetails.PatId = PatId;
		pvDetails.MedId = MedId;
		pvDetails.VisitChangesId = VisitChangesId;
		pvDetails.Dose = Dose;
		return PrescriptionperVisitChangesDB.Insert(pvDetails);
	}

	public static int Insert(PrescriptionperVisitChanges pvDetails)
	{
		return PrescriptionperVisitChangesDB.Insert(pvDetails);
	}

	public static bool Update(int PrescripId, int PrescriptionId, int PatId, int MedId, int VisitChangesId)
	{
		PrescriptionperVisitChanges pvDetails = new PrescriptionperVisitChanges();
		pvDetails.PrescripId = PrescripId;
		pvDetails.PresciptionId = PrescriptionId;
		pvDetails.PatId = PatId;
		pvDetails.MedId = MedId;
		pvDetails.VisitChangesId = VisitChangesId;
		return PrescriptionperVisitChangesDB.Update(pvDetails);
	}

	public static bool Delete(int PrescripId)
	{
		return PrescriptionperVisitChangesDB.Delete(PrescripId);
	}
}
