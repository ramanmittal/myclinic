using System;
using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class HolidayDB
{
	public static Holiday GetItem(int id)
	{
		Holiday holiday = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Holiday_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Holidayid", id);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					holiday = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return holiday;
	}

	public static HolidayCollection GetList()
	{
		HolidayCollection tempList = new HolidayCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Holiday_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new HolidayCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static HolidayCollection GetList(Holiday holidayCriteria)
	{
		HolidayCollection tempList = new HolidayCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Holiday_Search, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			if (!string.IsNullOrEmpty(holidayCriteria.HolidayId.ToString()) && holidayCriteria.HolidayId > 0)
			{
				myCommand.Parameters.AddWithValue("@Holiday_ID", holidayCriteria.HolidayId);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Holiday_ID", "-1");
			}
			if (!string.IsNullOrEmpty(holidayCriteria.HolidayName))
			{
				myCommand.Parameters.AddWithValue("@Holiday_Name", holidayCriteria.HolidayName);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Holiday_Name", "-1");
			}
			if (!string.IsNullOrEmpty(holidayCriteria.HolidayDate.ToString()))
			{
				myCommand.Parameters.AddWithValue("@Holiday_Date", holidayCriteria.HolidayDate.ToShortDateString());
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Holiday_Date", "-1");
			}
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new HolidayCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(Holiday holDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Holiday_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@Holiday_Name", holDetails.HolidayName);
				myCommand.Parameters.AddWithValue("@Holiday_Date", holDetails.HolidayDate);
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update holiday as it has been updated by someone else");
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Update(Holiday holDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Holiday_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Holiday_Name", holDetails.HolidayName);
				myCommand.Parameters.AddWithValue("@Holiday_Date", holDetails.HolidayDate);
				myConnection.Open();
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update holiday as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Delete(int id)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Holiday_Delete, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Holiday_Id", id);
				myConnection.Open();
				result = myCommand.ExecuteNonQuery();
			}
			myConnection.Close();
		}
		return result > 0;
	}

	public static bool IsHoliday(DateTime nextDay)
	{
		bool Isholiday = true;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Holiday_GetDay, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@NextDay", nextDay);
				myConnection.Open();
				Isholiday = myCommand.ExecuteScalar() == null;
			}
			myConnection.Close();
		}
		return Isholiday;
	}

	private static Holiday FillDataRecord(IDataRecord myDataRecord)
	{
		Holiday holidy = new Holiday();
		holidy.HolidayId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("Holiday_ID"));
		holidy.HolidayName = myDataRecord.GetString(myDataRecord.GetOrdinal("Holiday_Name"));
		holidy.HolidayDate = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("Holiday_Date"));
		return holidy;
	}
}
