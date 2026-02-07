using System;

namespace MyClinicApp.BO;

internal class Certificate
{
	public int CertificateID { get; set; }

	public int PatId { get; set; }

	public string CertificateFor { get; set; }

	public string CertificateType { get; set; }

	public DateTime IssueDate { get; set; }

	public DateTime LastCertDate { get; set; }

	public string Title { get; set; }

	public string FirstName { get; set; }

	public string LastName { get; set; }

	public string F_H_D_S_Name { get; set; }

	public string Class { get; set; }

	public string DiseaseName { get; set; }

	public DateTime TreatmentFrom { get; set; }

	public DateTime TreatmentTo { get; set; }

	public DateTime PatFitnessDate { get; set; }
}
