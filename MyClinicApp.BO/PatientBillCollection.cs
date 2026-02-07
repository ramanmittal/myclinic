using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class PatientBillCollection : BusinessCollectionBase<PatientBill>
{
	public PatientBillCollection()
	{
	}

	public PatientBillCollection(IList<PatientBill> initialList)
		: base(initialList)
	{
	}
}
