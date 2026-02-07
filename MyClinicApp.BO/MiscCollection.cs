using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class MiscCollection : BusinessCollectionBase<Misc>
{
	public MiscCollection()
	{
	}

	public MiscCollection(IList<Misc> initialList)
		: base(initialList)
	{
	}
}
