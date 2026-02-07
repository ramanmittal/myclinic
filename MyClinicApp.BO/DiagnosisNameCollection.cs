using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class DiagnosisNameCollection : BusinessCollectionBase<DiagnosisName>
{
	public DiagnosisNameCollection()
	{
	}

	public DiagnosisNameCollection(IList<DiagnosisName> initialList)
		: base(initialList)
	{
	}
}
