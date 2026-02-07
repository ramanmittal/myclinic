using System;

namespace MyClinicApp.BO;

internal class Visits
{
	public int VisitId { get; set; }

	public int PatId { get; set; }

	public int VisitNo { get; set; }

	public DateTime VisitDt { get; set; }

	public string INVESTIGAT { get; set; }

	public string Prescription { get; set; }

	public string COMPLAINTS { get; set; }

	public string COMPLAINTS_Search { get; set; }

	public DateTime NextDt { get; set; }

	public int MED_Prc { get; set; }

	public int PAT_Prc { get; set; }

	public int SUG_Prc { get; set; }

	public int CONSUL_Prc { get; set; }

	public int FASTING { get; set; }

	public int POST_P { get; set; }

	public int RANDOM { get; set; }

	public decimal WT { get; set; }

	public string BP { get; set; }

	public string TEMPR { get; set; }

	public int OB_KENT { get; set; }

	public string KentDesc { get; set; }

	public string COMMENTS { get; set; }

	public DateTime TIME { get; set; }

	public string CLINIC_COD { get; set; }

	public string Audio_Path { get; set; }

	public string Pic_Path { get; set; }

	public string Video_Path { get; set; }

	public int PaymentModeId { get; set; }

	public string PaymentModeDesc { get; set; }

	public int PaidAmount { get; set; }

	public Visits()
	{
		VisitId = 0;
		PatId = 0;
		VisitNo = 0;
		VisitDt = Convert.ToDateTime("01/01/1900");
		INVESTIGAT = "";
		Prescription = "";
		COMPLAINTS = "";
		COMPLAINTS_Search = "";
		NextDt = Convert.ToDateTime("01/01/1900");
		MED_Prc = 0;
		PAT_Prc = 0;
		SUG_Prc = 0;
		CONSUL_Prc = 0;
		FASTING = 0;
		POST_P = 0;
		RANDOM = 0;
		WT = 0m;
		BP = "";
		TEMPR = "";
		OB_KENT = 0;
		KentDesc = "";
		COMMENTS = "";
		TIME = Convert.ToDateTime("01/01/1900");
		CLINIC_COD = "";
		Audio_Path = "";
		Pic_Path = "";
		Video_Path = "";
		PaymentModeId = 1;
		PaymentModeDesc = "";
		PaidAmount = 0;
	}
}
