using System;
using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class VisitChangesDB
{
	public static VisitChanges GetItem(int visitchangesid)
	{
		VisitChanges visitchanges = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.VisitChanges_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@VisitChangesid", visitchangesid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					visitchanges = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return visitchanges;
	}

	public static VisitChangesCollection GetList(int VisitId)
	{
		VisitChangesCollection tempList = new VisitChangesCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.VisitChanges_Getlist_All, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@VisitId", VisitId);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new VisitChangesCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(VisitChanges visitchangesDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.VisitChanges_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@VisitID", Helpers.ValidateValues(visitchangesDetails.VisitId));
				myCommand.Parameters.AddWithValue("@PatId", Helpers.ValidateValues(visitchangesDetails.PatId));
				myCommand.Parameters.AddWithValue("@VisitDt", Helpers.ValidateValues(visitchangesDetails.VisitDt));
				myCommand.Parameters.AddWithValue("@PaymentModeID", Helpers.ValidateValues(visitchangesDetails.PaymentModeId));
				myCommand.Parameters.AddWithValue("@PaidAmount", Helpers.ValidateValues(visitchangesDetails.PaidAmount));
				myCommand.Parameters.AddWithValue("@UpdateDate", Helpers.ValidateValues(visitchangesDetails.UpdateDate));
				myCommand.Parameters.AddWithValue("@Complaint", Helpers.ValidateValues(visitchangesDetails.Complaint));
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update Visits as it has been updated by someone else");
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Update(VisitChanges visitchangesDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.VisitChanges_Update, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@PaymentModeID", Helpers.ValidateValues(visitchangesDetails.PaymentModeId));
				myCommand.Parameters.AddWithValue("@PaidAmount", Helpers.ValidateValues(visitchangesDetails.PaidAmount));
				myCommand.Parameters.AddWithValue("@UpdateDate", Helpers.ValidateValues(visitchangesDetails.UpdateDate));
				myCommand.Parameters.AddWithValue("@Complaints", Helpers.ValidateValues(visitchangesDetails.Complaint));
				myCommand.Parameters.AddWithValue("@VisitChangesID", Helpers.ValidateValues(visitchangesDetails.VisitChangesId));
				myConnection.Open();
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update Visits as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	private static VisitChanges FillDataRecord(IDataRecord myDataRecord)
	{
		VisitChanges visitchanges = new VisitChanges();
		int iField = 0;
		for (iField = 0; iField <= myDataRecord.FieldCount - 1; iField++)
		{
			switch (myDataRecord.GetName(iField).ToLower())
			{
			case "visitchangesid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("VisitChangesId")))
				{
					visitchanges.VisitChangesId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("VisitChangesId"));
				}
				break;
			case "visitid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("VisitId")))
				{
					visitchanges.VisitId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("VisitId"));
				}
				break;
			case "patid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PatId")))
				{
					visitchanges.PatId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PatId"));
				}
				break;
			case "visitdt":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("VisitDt")) && myDataRecord.GetValue(myDataRecord.GetOrdinal("VisitDt")).ToString() != "01/01/1900 00:00:00")
				{
					visitchanges.VisitDt = Convert.ToDateTime(myDataRecord.GetValue(myDataRecord.GetOrdinal("VisitDt")));
				}
				break;
			case "paymentmodeid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PaymentModeId")))
				{
					visitchanges.PaymentModeId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PaymentModeId"));
				}
				break;
			case "paymentmodedesc":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PaymentModeDesc")))
				{
					visitchanges.PaymentModeDesc = myDataRecord.GetString(myDataRecord.GetOrdinal("PaymentModeDesc"));
				}
				break;
			case "paidamount":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PaidAmount")))
				{
					visitchanges.PaidAmount = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PaidAmount"));
				}
				break;
			case "updatedate":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("UpdateDate")) && myDataRecord.GetValue(myDataRecord.GetOrdinal("UpdateDate")).ToString() != "01/01/1900 00:00:00")
				{
					visitchanges.UpdateDate = Convert.ToDateTime(myDataRecord.GetValue(myDataRecord.GetOrdinal("UpdateDate")));
				}
				break;
			}
		}
		return visitchanges;
	}
}
