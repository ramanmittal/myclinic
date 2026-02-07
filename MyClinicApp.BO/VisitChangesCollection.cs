using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class VisitChangesCollection : BusinessCollectionBase<VisitChanges>
{
	public VisitChangesCollection()
	{
	}

	public VisitChangesCollection(IList<VisitChanges> initialList)
		: base(initialList)
	{
	}
}
