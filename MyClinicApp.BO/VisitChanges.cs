using System;

namespace MyClinicApp.BO;

internal class VisitChanges
{
	public int VisitChangesId { get; set; }

	public int VisitId { get; set; }

	public int PatId { get; set; }

	public DateTime VisitDt { get; set; }

	public int PaymentModeId { get; set; }

	public string PaymentModeDesc { get; set; }

	public int PaidAmount { get; set; }

	public DateTime UpdateDate { get; set; }

	public string Complaint { get; set; }

	public VisitChanges()
	{
		VisitChangesId = 0;
		VisitId = 0;
		PatId = 0;
		VisitDt = Convert.ToDateTime("01/01/1900");
		PaymentModeId = 0;
		PaymentModeDesc = "";
		PaidAmount = 0;
		UpdateDate = Convert.ToDateTime("01/01/1900");
		Complaint = "";
	}
}
