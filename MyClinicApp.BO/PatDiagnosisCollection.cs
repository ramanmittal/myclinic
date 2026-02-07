using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class PatDiagnosisCollection : BusinessCollectionBase<PatDiagnosis>
{
	public PatDiagnosisCollection()
	{
	}

	public PatDiagnosisCollection(IList<PatDiagnosis> initialList)
		: base(initialList)
	{
	}
}
