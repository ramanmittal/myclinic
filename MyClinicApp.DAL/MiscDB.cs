using System;
using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class MiscDB
{
	public static Misc GetItem(Misc miscCriteria)
	{
		Misc miscll = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Misc_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				if (!string.IsNullOrEmpty(Convert.ToString(miscCriteria.Id)) && miscCriteria.Id > 0)
				{
					myCommand.Parameters.AddWithValue("@Id", miscCriteria.Id);
				}
				else
				{
					myCommand.Parameters.AddWithValue("@Id", "-1");
				}
				if (!string.IsNullOrEmpty(miscCriteria.Key))
				{
					myCommand.Parameters.AddWithValue("@Key", miscCriteria.Key);
				}
				else
				{
					myCommand.Parameters.AddWithValue("@Key", "-1");
				}
				if (!string.IsNullOrEmpty(miscCriteria.Value))
				{
					myCommand.Parameters.AddWithValue("@Value", miscCriteria.Value);
				}
				else
				{
					myCommand.Parameters.AddWithValue("@Value", "-1");
				}
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					miscll = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return miscll;
	}

	public static MiscCollection GetList()
	{
		MiscCollection tempList = new MiscCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Misc_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new MiscCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static DataTable GetDailyDetailsByVisits(DateTime StartDate, DateTime EndDate)
	{
		DataTable dtTable = new DataTable();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Visit_DailyDetailsVisits, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@StartDate", StartDate);
			myCommand.Parameters.AddWithValue("@EndDate", EndDate);
			myConnection.Open();
			using OleDbDataAdapter myAdapter = new OleDbDataAdapter(myCommand);
			myAdapter.Fill(dtTable);
		}
		return dtTable;
	}

	public static DataTable GetDailyDetailsByName(DateTime StartDate, DateTime EndDate)
	{
		DataTable dtTable = new DataTable();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Visit_DailyDetailsName, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@StartDate", StartDate);
			myCommand.Parameters.AddWithValue("@EndDate", EndDate);
			myConnection.Open();
			using OleDbDataAdapter myAdapter = new OleDbDataAdapter(myCommand);
			myAdapter.Fill(dtTable);
		}
		return dtTable;
	}

	public static DataTable GetYearlyDetails(DateTime StartDate, DateTime EndDate)
	{
		DataTable dtTable = new DataTable();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Visit_Yearly_Accounting, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@StartDate", StartDate);
			myCommand.Parameters.AddWithValue("@EndDate", EndDate);
			myConnection.Open();
			using OleDbDataAdapter myAdapter = new OleDbDataAdapter(myCommand);
			myAdapter.Fill(dtTable);
		}
		return dtTable;
	}

	public static DataTable GetYearlyPayModeDetails(DateTime StartDate, DateTime EndDate)
	{
		DataTable dtTable = new DataTable();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Visit_Yearly_PayMode_Accounting, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@StartDate", StartDate);
			myCommand.Parameters.AddWithValue("@EndDate", EndDate);
			myConnection.Open();
			using OleDbDataAdapter myAdapter = new OleDbDataAdapter(myCommand);
			myAdapter.Fill(dtTable);
		}
		return dtTable;
	}

	public static MiscCollection GetList(Misc miscCriteria)
	{
		MiscCollection tempList = new MiscCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Misc_Search, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			if (!string.IsNullOrEmpty(miscCriteria.Key))
			{
				myCommand.Parameters.AddWithValue("@Key", miscCriteria.Key);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Key", "-1");
			}
			if (!string.IsNullOrEmpty(miscCriteria.Value))
			{
				myCommand.Parameters.AddWithValue("@Value", miscCriteria.Value);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Value", "-1");
			}
			if (!string.IsNullOrEmpty(Convert.ToString(miscCriteria.Id)) && miscCriteria.Id > 0)
			{
				myCommand.Parameters.AddWithValue("@Id", miscCriteria.Id);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Id", "-1");
			}
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new MiscCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static bool Update(Misc miscDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Misc_Update, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Key", miscDetails.Key);
				myCommand.Parameters.AddWithValue("@Value", miscDetails.Value);
				myCommand.Parameters.AddWithValue("@Id", miscDetails.Id);
				myConnection.Open();
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update Chambers as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	private static Misc FillDataRecord(IDataRecord myDataRecord)
	{
		Misc miscll = new Misc();
		miscll.Id = myDataRecord.GetInt32(myDataRecord.GetOrdinal("Id"));
		miscll.Key = myDataRecord.GetString(myDataRecord.GetOrdinal("Key"));
		miscll.Value = myDataRecord.GetString(myDataRecord.GetOrdinal("Value"));
		miscll.Active = myDataRecord.GetBoolean(myDataRecord.GetOrdinal("Active"));
		return miscll;
	}
}
