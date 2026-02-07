using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class ChamberCollection : BusinessCollectionBase<Chambers>
{
	public ChamberCollection()
	{
	}

	public ChamberCollection(IList<Chambers> initialList)
		: base(initialList)
	{
	}
}
