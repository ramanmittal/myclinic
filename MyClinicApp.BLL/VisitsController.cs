using System;
using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class VisitsController
{
	public static Visits GetVisit(int VisitId)
	{
		return VisitsDB.GetItem(VisitId);
	}

	public static VisitsCollection GetVisits(int PatId)
	{
		return VisitsDB.GetList(PatId);
	}

	public static int GetBalanceAmount(int VisitId, int PatId)
	{
		return VisitsDB.GetTotalBalance(VisitId, PatId);
	}

	public static string GetVisitsDailyReport(DateTime StartDate, DateTime EndDate)
	{
		return VisitsDB.GetVisitsDailyReport(StartDate, EndDate);
	}

	public static int Insert(int PatId, int VisitNo, DateTime VisitDt, string INVESTIGAT, string COMPLAINTS, string COMPLAINTS_Search, string NextDt, string MED_Prc, string PAT_Prc, string SUG_Prc, string CONSUL_Prc, string FASTING, string POST_P, string RANDOM, string WT, string BP, string TEMPR, int OB_KENT, string COMMENTS, DateTime TIME, string CLINIC_COD, string Audio_Path, string Pic_Path, string Video_Path, int PaymentModeID, string PaidAmount)
	{
		Visits visitDetails = new Visits();
		visitDetails.PatId = PatId;
		visitDetails.VisitNo = VisitNo;
		visitDetails.VisitDt = VisitDt;
		visitDetails.INVESTIGAT = INVESTIGAT;
		visitDetails.COMPLAINTS = COMPLAINTS;
		visitDetails.COMPLAINTS_Search = COMPLAINTS_Search;
		if (NextDt.Trim() != string.Empty)
		{
			visitDetails.NextDt = Convert.ToDateTime(NextDt);
		}
		else
		{
			visitDetails.NextDt = Convert.ToDateTime("01/01/1900");
		}
		if (MED_Prc.Trim() != string.Empty)
		{
			visitDetails.MED_Prc = Convert.ToInt32(MED_Prc);
		}
		else
		{
			visitDetails.MED_Prc = -1;
		}
		if (PAT_Prc.Trim() != string.Empty)
		{
			visitDetails.PAT_Prc = Convert.ToInt32(PAT_Prc);
		}
		else
		{
			visitDetails.PAT_Prc = -1;
		}
		if (SUG_Prc.Trim() != string.Empty)
		{
			visitDetails.SUG_Prc = Convert.ToInt32(SUG_Prc);
		}
		else
		{
			visitDetails.SUG_Prc = -1;
		}
		if (CONSUL_Prc.Trim() != string.Empty)
		{
			visitDetails.CONSUL_Prc = Convert.ToInt32(CONSUL_Prc);
		}
		else
		{
			visitDetails.CONSUL_Prc = -1;
		}
		if (FASTING.Trim() != string.Empty)
		{
			visitDetails.FASTING = Convert.ToInt32(FASTING);
		}
		else
		{
			visitDetails.FASTING = -1;
		}
		if (POST_P.Trim() != string.Empty)
		{
			visitDetails.POST_P = Convert.ToInt32(POST_P);
		}
		else
		{
			visitDetails.POST_P = -1;
		}
		if (RANDOM.Trim() != string.Empty)
		{
			visitDetails.RANDOM = Convert.ToInt32(RANDOM);
		}
		else
		{
			visitDetails.RANDOM = -1;
		}
		if (WT.Trim() != string.Empty)
		{
			visitDetails.WT = Convert.ToInt32(WT);
		}
		else
		{
			visitDetails.WT = -1m;
		}
		visitDetails.BP = BP;
		visitDetails.TEMPR = TEMPR;
		visitDetails.OB_KENT = OB_KENT;
		visitDetails.COMMENTS = COMMENTS;
		visitDetails.TIME = TIME;
		visitDetails.CLINIC_COD = CLINIC_COD;
		visitDetails.Audio_Path = Audio_Path;
		visitDetails.Pic_Path = Pic_Path;
		visitDetails.Video_Path = Video_Path;
		visitDetails.PaymentModeId = PaymentModeID;
		if (PaidAmount.Trim() != string.Empty)
		{
			visitDetails.PaidAmount = Convert.ToInt32(PaidAmount);
		}
		else
		{
			visitDetails.PaidAmount = 0;
		}
		return VisitsDB.Insert(visitDetails);
	}

	public static bool Update(int PatId, int VisitNo, DateTime VisitDt, string INVESTIGAT, string COMPLAINTS, string COMPLAINTS_Search, DateTime NextDt, int MED_Prc, int PAT_Prc, int SUG_Prc, int CONSUL_Prc, int FASTING, int POST_P, int RANDOM, int WT, string BP, string TEMPR, int OB_KENT, string COMMENTS, DateTime TIME, string CLINIC_COD, string Audio_Path, string Pic_Path, string Video_Path, int PaymentModeID, string PaidAmount)
	{
		Visits visitDetails = new Visits();
		visitDetails.PatId = PatId;
		visitDetails.VisitNo = VisitNo;
		visitDetails.VisitDt = VisitDt;
		visitDetails.INVESTIGAT = INVESTIGAT;
		visitDetails.COMPLAINTS = COMPLAINTS;
		visitDetails.COMPLAINTS_Search = COMPLAINTS_Search;
		visitDetails.NextDt = NextDt;
		visitDetails.MED_Prc = MED_Prc;
		visitDetails.PAT_Prc = PAT_Prc;
		visitDetails.SUG_Prc = SUG_Prc;
		visitDetails.CONSUL_Prc = CONSUL_Prc;
		visitDetails.FASTING = FASTING;
		visitDetails.POST_P = POST_P;
		visitDetails.RANDOM = RANDOM;
		visitDetails.WT = WT;
		visitDetails.BP = BP;
		visitDetails.TEMPR = TEMPR;
		visitDetails.OB_KENT = OB_KENT;
		visitDetails.COMMENTS = COMMENTS;
		visitDetails.TIME = TIME;
		visitDetails.CLINIC_COD = CLINIC_COD;
		visitDetails.Audio_Path = Audio_Path;
		visitDetails.Pic_Path = Pic_Path;
		visitDetails.Video_Path = Video_Path;
		visitDetails.PaymentModeId = PaymentModeID;
		if (PaidAmount.Trim() != string.Empty)
		{
			visitDetails.PaidAmount = Convert.ToInt32(PaidAmount);
		}
		else
		{
			visitDetails.PaidAmount = 0;
		}
		return VisitsDB.Update(visitDetails);
	}

	public static bool UpdatePaymentDetails(int VisitId, string PaidAmount, int PaymentModeID, string Complaint)
	{
		int iPaidAmount = ((PaidAmount.Trim() != string.Empty) ? Convert.ToInt32(PaidAmount) : 0);
		return VisitsDB.UpdatePaymentDetails(VisitId, iPaidAmount, PaymentModeID, Complaint);
	}
}
