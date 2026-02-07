using System;
using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class PatientBillController
{
	public static PatientBill GetPatientBill(int BillId)
	{
		return PatientBillDB.GetItem(BillId);
	}

	public static PatientBillCollection GetPatientBills(int PatId)
	{
		return PatientBillDB.GetList(PatId);
	}

	public static PatientBill GetLastPatientBill(int PatId)
	{
		PatientBill billDetails = new PatientBill();
		return PatientBillDB.GetLastPatientBill(PatId);
	}

	public static int GetLastBillNo()
	{
		int billno = 0;
		return PatientBillDB.GetLastBillNo();
	}

	public static int Insert(int PatId, int BillNo, DateTime BillDate, DateTime BillFrom, DateTime BillTo, int BillAmount, string So_Wo_Do, string Disease, string Remarks, bool Duplicate)
	{
		PatientBill BillDetails = new PatientBill();
		BillDetails.BillNo = BillNo;
		BillDetails.PatId = PatId;
		BillDetails.BillDate = BillDate;
		BillDetails.BillFrom = BillFrom;
		BillDetails.BillTo = BillTo;
		BillDetails.BillAmount = BillAmount;
		BillDetails.So_Wo_Do = So_Wo_Do;
		BillDetails.Disease = Disease;
		BillDetails.Remarks = Remarks;
		BillDetails.Duplicate = Duplicate;
		return PatientBillDB.Insert(BillDetails);
	}
}
