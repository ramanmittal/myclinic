using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class HolidayCollection : BusinessCollectionBase<Holiday>
{
	public HolidayCollection()
	{
	}

	public HolidayCollection(IList<Holiday> initialList)
		: base(initialList)
	{
	}
}
