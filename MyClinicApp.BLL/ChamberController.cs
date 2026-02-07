using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class ChamberController
{
	public static Chambers GetChambers(int ChamberId)
	{
		return ChambersDB.GetItem(ChamberId);
	}

	public static ChamberCollection GetChambers()
	{
		return ChambersDB.GetList();
	}

	public static ChamberCollection GetChambers(string ChamberInfo, string ChamberName)
	{
		Chambers chambersDetails = new Chambers();
		chambersDetails.ChamberInfo = ChamberInfo;
		chambersDetails.ChamberName = ChamberName;
		return ChambersDB.GetList(chambersDetails);
	}

	public static int Insert(string ChamberInfo, string ChamberName)
	{
		Chambers chambersDetails = new Chambers();
		chambersDetails.ChamberInfo = ChamberInfo;
		chambersDetails.ChamberName = ChamberName;
		return ChambersDB.Insert(chambersDetails);
	}

	public static bool Update(string ChamberInfo, string ChamberName)
	{
		Chambers chamberDetails = new Chambers();
		chamberDetails.ChamberInfo = ChamberInfo;
		chamberDetails.ChamberName = ChamberName;
		return ChambersDB.Update(chamberDetails);
	}

	public static bool Delete(int chamberId)
	{
		return ChambersDB.Delete(chamberId);
	}
}
