namespace MyClinicApp.BO;

internal class VisitDiagnosis
{
	public int VisitDiagnosisId { get; set; }

	public int VisitId { get; set; }

	public int PatId { get; set; }

	public int DiagnosisId { get; set; }

	public VisitDiagnosis()
	{
	}

	public VisitDiagnosis(int visitdigid, int visitid, int patid, int digid)
	{
		VisitDiagnosisId = visitdigid;
		VisitId = visitid;
		PatId = patid;
		DiagnosisId = digid;
	}
}
