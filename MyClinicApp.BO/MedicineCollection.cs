using System.Collections.Generic;

namespace MyClinicApp.BO;

public class MedicineCollection : BusinessCollectionBase<Medicine>
{
	public MedicineCollection()
	{
	}

	public MedicineCollection(IList<Medicine> initialList)
		: base(initialList)
	{
	}
}
