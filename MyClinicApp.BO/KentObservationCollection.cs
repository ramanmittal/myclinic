using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class KentObservationCollection : BusinessCollectionBase<KentObservation>
{
	public KentObservationCollection()
	{
	}

	public KentObservationCollection(IList<KentObservation> initialList)
		: base(initialList)
	{
	}
}
