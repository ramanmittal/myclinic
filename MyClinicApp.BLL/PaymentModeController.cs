using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class PaymentModeController
{
	public static PaymentMode GetPaymentMode(int PaymentModeId)
	{
		return PaymentModeDB.GetItem(PaymentModeId);
	}

	public static PaymentModeCollection GetPaymentMode()
	{
		return PaymentModeDB.GetList();
	}

	public static PaymentModeCollection GetPaymentMode(string PaymentModeCode, string PaymentModeDesc)
	{
		PaymentMode PaymentModeDetails = new PaymentMode();
		PaymentModeDetails.PaymentModeCode = PaymentModeCode;
		PaymentModeDetails.PaymentModeDesc = PaymentModeDesc;
		return PaymentModeDB.GetList(PaymentModeDetails);
	}

	public static int Insert(string PaymentModeCode, string PaymentModeDesc)
	{
		PaymentMode PaymentModeDetails = new PaymentMode();
		PaymentModeDetails.PaymentModeCode = PaymentModeCode;
		PaymentModeDetails.PaymentModeDesc = PaymentModeDesc;
		return PaymentModeDB.Insert(PaymentModeDetails);
	}

	public static bool Update(int PaymentModeID, string PaymentModeCode, string PaymentModeDesc)
	{
		PaymentMode PaymentModeDetails = new PaymentMode();
		PaymentModeDetails.PaymentModeId = PaymentModeID;
		PaymentModeDetails.PaymentModeCode = PaymentModeCode;
		PaymentModeDetails.PaymentModeDesc = PaymentModeDesc;
		return PaymentModeDB.Update(PaymentModeDetails);
	}

	public static bool Delete(int PaymentModeId)
	{
		return PaymentModeDB.Delete(PaymentModeId);
	}
}
