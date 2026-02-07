namespace MyClinicApp.BO;

internal class PrescriptionperVisit
{
	public int PresciptionId { get; set; }

	public int PatId { get; set; }

	public int VisitId { get; set; }

	public int PrescripId { get; set; }

	public int MedId { get; set; }

	public string MedCode { get; set; }

	public string MedName { get; set; }

	public string Dose { get; set; }

	public PrescriptionperVisit()
	{
	}

	public PrescriptionperVisit(int prescriptionid, int patid, int visitid, int prescripid, int medid, string dose)
	{
		PresciptionId = prescriptionid;
		PatId = patid;
		VisitId = visitid;
		PrescripId = prescripid;
		MedId = medid;
		Dose = dose;
		MedCode = string.Empty;
		MedName = string.Empty;
	}

	public PrescriptionperVisit(int prescriptionid, int patid, int visitid, int prescripid, int medid, string dose, string medcode, string medname)
	{
		PresciptionId = prescriptionid;
		PatId = patid;
		VisitId = visitid;
		PrescripId = prescripid;
		MedId = medid;
		Dose = dose;
		MedCode = medcode;
		MedName = medname;
	}
}
