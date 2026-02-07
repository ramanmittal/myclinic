using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class VisitsCollection : BusinessCollectionBase<Visits>
{
	public VisitsCollection()
	{
	}

	public VisitsCollection(IList<Visits> initialList)
		: base(initialList)
	{
	}
}
