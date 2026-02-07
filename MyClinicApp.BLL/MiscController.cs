using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class MiscController
{
	public static Misc GetMiscItem(Misc details)
	{
		return MiscDB.GetItem(details);
	}

	public static Misc GetMiscItem(string Key)
	{
		Misc details = new Misc();
		details.Key = Key;
		return MiscDB.GetItem(details);
	}

	public static MiscCollection GetMiscList()
	{
		return MiscDB.GetList();
	}

	public static MiscCollection GetMiscList(Misc details)
	{
		return MiscDB.GetList(details);
	}

	public static bool Update(string key, string value, int Id)
	{
		Misc miscDetails = new Misc();
		miscDetails.Key = key;
		miscDetails.Value = value;
		miscDetails.Id = Id;
		return MiscDB.Update(miscDetails);
	}
}
