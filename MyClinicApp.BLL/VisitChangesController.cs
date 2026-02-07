using System;
using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class VisitChangesController
{
	public static VisitChanges GetVisitChanges(int VisitChangesId)
	{
		return VisitChangesDB.GetItem(VisitChangesId);
	}

	public static VisitChangesCollection GetVisitChangesList(int VisitId)
	{
		return VisitChangesDB.GetList(VisitId);
	}

	public static int Insert(int VisitId, int PatId, DateTime VisitDt, int PaymentModeId, string PaidAmount, string UpdateDate, string Complaint)
	{
		VisitChanges visitChanges = new VisitChanges();
		visitChanges.VisitId = VisitId;
		visitChanges.PatId = PatId;
		visitChanges.VisitDt = VisitDt;
		visitChanges.PaymentModeId = PaymentModeId;
		if (PaidAmount.Trim() != string.Empty)
		{
			visitChanges.PaidAmount = Convert.ToInt32(PaidAmount);
		}
		else
		{
			visitChanges.PaidAmount = 0;
		}
		if (UpdateDate.Trim() != string.Empty)
		{
			visitChanges.UpdateDate = Convert.ToDateTime(UpdateDate);
		}
		else
		{
			visitChanges.UpdateDate = Convert.ToDateTime("01/01/1900");
		}
		visitChanges.Complaint = Complaint;
		return VisitChangesDB.Insert(visitChanges);
	}

	public static bool Update(int VisitChangesId, int VisitId, int PatId, DateTime VisitDt, int PaymentModeId, string PaidAmount, string UpdateDate, string Complaints)
	{
		VisitChanges visitchanges = new VisitChanges();
		visitchanges.VisitChangesId = VisitChangesId;
		visitchanges.VisitId = VisitId;
		visitchanges.PatId = PatId;
		visitchanges.VisitDt = VisitDt;
		visitchanges.PaymentModeId = PaymentModeId;
		if (PaidAmount.Trim() != string.Empty)
		{
			visitchanges.PaidAmount = Convert.ToInt32(PaidAmount);
		}
		else
		{
			visitchanges.PaidAmount = 0;
		}
		if (UpdateDate.Trim() != string.Empty)
		{
			visitchanges.UpdateDate = Convert.ToDateTime(UpdateDate);
		}
		else
		{
			visitchanges.UpdateDate = Convert.ToDateTime("01/01/1900");
		}
		visitchanges.Complaint = Complaints;
		return VisitChangesDB.Update(visitchanges);
	}
}
