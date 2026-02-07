using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MyClinicApp.BO;

public class BusinessCollectionBase<T> : Collection<T>
{
	public BusinessCollectionBase()
	{
	}

	public BusinessCollectionBase(IList<T> initialList)
		: base(initialList)
	{
	}

	public void Sort(IComparer<T> comparer)
	{
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer", "Comparer is null.");
		}
		if (base.Items is List<T> list)
		{
			list.Sort(comparer);
		}
	}
}
