using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class PaymentModeCollection : BusinessCollectionBase<PaymentMode>
{
	public PaymentModeCollection()
	{
	}

	public PaymentModeCollection(IList<PaymentMode> initialList)
		: base(initialList)
	{
	}
}
