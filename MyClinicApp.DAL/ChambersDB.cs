using MyClinicApp.BO;
using System;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.IO;

namespace MyClinicApp.DAL;

internal class ChambersDB
{
	public static Chambers GetItem(int chamberid)
	{
		Chambers chambers = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Chambers_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Chambersid", chamberid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					chambers = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return chambers;
	}

	public static ChamberCollection GetList()
	{
		ChamberCollection tempList = new ChamberCollection();
        
        using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Chambers_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new ChamberCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static ChamberCollection GetList(Chambers chamberCriteria)
	{
		ChamberCollection tempList = new ChamberCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Chambers_Search, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			if (!string.IsNullOrEmpty(chamberCriteria.ChamberName))
			{
				myCommand.Parameters.AddWithValue("@ChamberName", chamberCriteria.ChamberName);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@ChamberName", "-1");
			}
			if (!string.IsNullOrEmpty(chamberCriteria.ChamberInfo))
			{
				myCommand.Parameters.AddWithValue("@ChamberInfo", chamberCriteria.ChamberInfo);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@ChamberInfo", "-1");
			}
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new ChamberCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(Chambers chamberDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
            var maxChamberId = 1;
            using (OleDbCommand myCommand = new OleDbCommand("Select Max(ChamberId) as MaxChamberId from tblChambers", myConnection))
			{
				myCommand.CommandType = CommandType.Text;
                myConnection.Open();				
                using (OleDbDataReader myReader = myCommand.ExecuteReader())
				{					
					myReader.Read();
					maxChamberId = myReader.GetInt32(myReader.GetOrdinal("MaxChamberId"));
					maxChamberId = maxChamberId == -1 ? 1 : maxChamberId + 1; 
					myReader.Close();
                }
			}
			using (OleDbCommand myCommand = new OleDbCommand("insert into tblChambers values( @chamberID,@ChamberName, @ChamberInfo)", myConnection))
			{
                myCommand.CommandType = CommandType.Text;
                myCommand.Parameters.AddWithValue("@chamberID", maxChamberId);
				myCommand.Parameters.AddWithValue("@ChamberName", chamberDetails.ChamberName);
				myCommand.Parameters.AddWithValue("@ChamberInfo", chamberDetails.ChamberInfo);
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update Chambers as it has been updated by someone else");
				}
				result = numberOfRecordsAffected; 
			}
            myConnection.Close();
		}
		return result;
	}

	public static bool Update(Chambers chamberDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Chambers_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@ChamberName", chamberDetails.ChamberName);
				myCommand.Parameters.AddWithValue("@ChamberInfo", chamberDetails.ChamberInfo);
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

	public static bool Delete(int chambersid)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Chambers_Delete, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Chamberid", chambersid);
				myConnection.Open();
				result = myCommand.ExecuteNonQuery();
			}
			myConnection.Close();
		}
		return result > 0;
	}

	private static Chambers FillDataRecord(IDataRecord myDataRecord)
	{
		Chambers chambers = new Chambers();
		chambers.ChamberId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("ChamberId"));
		chambers.ChamberName = myDataRecord.GetString(myDataRecord.GetOrdinal("ChamberName"));
		chambers.ChamberInfo = myDataRecord.GetString(myDataRecord.GetOrdinal("ChamberInfo"));
		return chambers;
	}
}
