namespace MyClinicApp.BO;

internal class PatDiagnosis
{
	public int PatDiagnosisId { get; set; }

	public int PatId { get; set; }

	public int DiagnosisId { get; set; }

	public PatDiagnosis()
	{
	}

	public PatDiagnosis(int patdigid, int patid, int digid)
	{
		PatDiagnosisId = patdigid;
		PatId = patid;
		DiagnosisId = digid;
	}
}
