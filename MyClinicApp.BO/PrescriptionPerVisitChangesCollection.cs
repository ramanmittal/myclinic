using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class PrescriptionPerVisitChangesCollection : BusinessCollectionBase<PrescriptionperVisitChanges>
{
	public PrescriptionPerVisitChangesCollection()
	{
	}

	public PrescriptionPerVisitChangesCollection(IList<PrescriptionperVisitChanges> initialList)
		: base(initialList)
	{
	}
}
