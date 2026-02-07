using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class PatientCollection : BusinessCollectionBase<Patient>
{
	public PatientCollection()
	{
	}

	public PatientCollection(IList<Patient> initialList)
		: base(initialList)
	{
	}
}
