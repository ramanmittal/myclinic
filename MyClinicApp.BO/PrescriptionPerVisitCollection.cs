using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class PrescriptionPerVisitCollection : BusinessCollectionBase<PrescriptionperVisit>
{
	public PrescriptionPerVisitCollection()
	{
	}

	public PrescriptionPerVisitCollection(IList<PrescriptionperVisit> initialList)
		: base(initialList)
	{
	}
}
