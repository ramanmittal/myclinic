namespace MyClinicApp.BO;

internal class PrescriptionperVisitChanges
{
	public int PresciptionId { get; set; }

	public int PatId { get; set; }

	public int VisitChangesId { get; set; }

	public int PrescripId { get; set; }

	public int MedId { get; set; }

	public string MedCode { get; set; }

	public string MedName { get; set; }

	public string Dose { get; set; }

	public PrescriptionperVisitChanges()
	{
	}

	public PrescriptionperVisitChanges(int prescriptionid, int patid, int visitchangesid, int prescripid, int medid, string dose)
	{
		PresciptionId = prescriptionid;
		PatId = patid;
		VisitChangesId = visitchangesid;
		PrescripId = prescripid;
		MedId = medid;
		Dose = dose;
		MedCode = string.Empty;
		MedName = string.Empty;
	}

	public PrescriptionperVisitChanges(int prescriptionid, int patid, int visitchangesid, int prescripid, int medid, string dose, string medcode, string medname)
	{
		PresciptionId = prescriptionid;
		PatId = patid;
		VisitChangesId = visitchangesid;
		PrescripId = prescripid;
		MedId = medid;
		Dose = dose;
		MedCode = medcode;
		MedName = medname;
	}
}
