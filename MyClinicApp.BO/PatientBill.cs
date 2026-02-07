using System;

namespace MyClinicApp.BO;

internal class PatientBill
{
	public int BillId { get; set; }

	public int BillNo { get; set; }

	public int PatId { get; set; }

	public DateTime BillDate { get; set; }

	public DateTime BillFrom { get; set; }

	public DateTime BillTo { get; set; }

	public int BillAmount { get; set; }

	public string So_Wo_Do { get; set; }

	public string Disease { get; set; }

	public string Remarks { get; set; }

	public bool Duplicate { get; set; }
}
