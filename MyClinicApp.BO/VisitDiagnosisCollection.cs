using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class VisitDiagnosisCollection : BusinessCollectionBase<VisitDiagnosis>
{
	public VisitDiagnosisCollection()
	{
	}

	public VisitDiagnosisCollection(IList<VisitDiagnosis> initialList)
		: base(initialList)
	{
	}
}
