using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class PrescripNameCollection : BusinessCollectionBase<PrescriptionName>
{
	public PrescripNameCollection()
	{
	}

	public PrescripNameCollection(IList<PrescriptionName> initialList)
		: base(initialList)
	{
	}
}
