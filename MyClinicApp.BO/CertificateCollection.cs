using System.Collections.Generic;

namespace MyClinicApp.BO;

internal class CertificateCollection : BusinessCollectionBase<Certificate>
{
	public CertificateCollection()
	{
	}

	public CertificateCollection(IList<Certificate> initialList)
		: base(initialList)
	{
	}
}
