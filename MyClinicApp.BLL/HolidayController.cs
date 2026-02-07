using System;
using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class HolidayController
{
	public static Holiday GetHoliday(int holidayId)
	{
		return HolidayDB.GetItem(holidayId);
	}

	public static HolidayCollection GetHoliday(bool GetAll)
	{
		return HolidayDB.GetList();
	}

	public static bool IsHoliday(DateTime nextDate)
	{
		return HolidayDB.IsHoliday(nextDate);
	}

	public static DateTime NextWorkingDay(DateTime currentDate, int days)
	{
		Holiday hDetails = new Holiday();
		DateTime newDate = currentDate;
		HolidayCollection hList;
		do
		{
			newDate = (hDetails.HolidayDate = newDate.AddDays(days));
			hList = HolidayDB.GetList(hDetails);
			days = 1;
		}
		while (hList.Count > 0);
		return newDate;
	}

	public static HolidayCollection GetHoliday(int HolidayId, string HolidayName, DateTime HolidayDate)
	{
		Holiday hDetails = new Holiday();
		hDetails.HolidayId = HolidayId;
		hDetails.HolidayName = HolidayName;
		hDetails.HolidayDate = HolidayDate;
		return HolidayDB.GetList(hDetails);
	}

	public static int Insert(string holidayName, DateTime holidayDate)
	{
		Holiday hDetails = new Holiday();
		hDetails.HolidayName = holidayName;
		hDetails.HolidayDate = Convert.ToDateTime("01/01/1900");
		return HolidayDB.Insert(hDetails);
	}

	public static bool Update(string holidayName, DateTime holidayDate)
	{
		Holiday hDetails = new Holiday();
		hDetails.HolidayName = holidayName;
		hDetails.HolidayDate = Convert.ToDateTime("01/01/1900");
		return HolidayDB.Update(hDetails);
	}

	public static bool Delete(int holidayId)
	{
		return HolidayDB.Delete(holidayId);
	}
}
