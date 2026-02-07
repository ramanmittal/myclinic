using System;
using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class PatientBillDB
{
	public static PatientBill GetItem(int Billid)
	{
		PatientBill bill = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PatientBill_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Billid", Billid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					bill = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return bill;
	}

	public static PatientBill GetLastPatientBill(int Patid)
	{
		PatientBill bill = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PatientBill_GetLastOne, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Patid", Patid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					bill = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return bill;
	}

	public static int GetLastBillNo()
	{
		int billno = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PatientBill_GetLastBillNo, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myConnection.Open();
				billno = ((!(Convert.ToString(myCommand.ExecuteScalar()) == "")) ? Convert.ToInt32(myCommand.ExecuteScalar()) : 0);
			}
			myConnection.Close();
		}
		return billno;
	}

	public static PatientBillCollection GetList(int Patid)
	{
		PatientBillCollection tempList = new PatientBillCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.PatientBill_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@Patid", Patid);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PatientBillCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(PatientBill BillDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PatientBill_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@BillNo", BillDetails.BillNo);
				myCommand.Parameters.AddWithValue("@PatId", BillDetails.PatId);
				myCommand.Parameters.AddWithValue("@BillDate", BillDetails.BillDate);
				myCommand.Parameters.AddWithValue("@BillFrom", BillDetails.BillFrom);
				myCommand.Parameters.AddWithValue("@BillTo", BillDetails.BillTo);
				myCommand.Parameters.AddWithValue("@BillAmount", BillDetails.BillAmount);
				myCommand.Parameters.AddWithValue("@So_Wo_Do", BillDetails.So_Wo_Do);
				myCommand.Parameters.AddWithValue("@Disease", BillDetails.Disease);
				myCommand.Parameters.AddWithValue("@Remarks", BillDetails.Remarks);
				myCommand.Parameters.AddWithValue("@Duplicate", BillDetails.Duplicate);
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update Certificate as it has been updated by someone else");
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	private static PatientBill FillDataRecord(IDataRecord myDataRecord)
	{
		PatientBill bill = new PatientBill();
		int iField = 0;
		for (iField = 0; iField <= myDataRecord.FieldCount - 1; iField++)
		{
			switch (myDataRecord.GetName(iField).ToLower())
			{
			case "billid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("BillId")))
				{
					bill.BillId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("BillId"));
				}
				break;
			case "billno":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("BillNo")))
				{
					bill.BillNo = myDataRecord.GetInt32(myDataRecord.GetOrdinal("BillNo"));
				}
				break;
			case "patid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PatId")))
				{
					bill.PatId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PatId"));
				}
				break;
			case "billdate":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("BillDate")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("BillDate")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					bill.BillDate = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("BillDate"));
				}
				break;
			case "billfrom":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("BillFrom")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("BillFrom")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					bill.BillFrom = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("BillFrom"));
				}
				break;
			case "billto":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("BillTo")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("BillTo")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					bill.BillTo = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("BillTo"));
				}
				break;
			case "billamount":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("BillAmount")))
				{
					bill.BillAmount = myDataRecord.GetInt32(myDataRecord.GetOrdinal("BillAmount"));
				}
				break;
			case "so_wo_do":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("So_Wo_Do")))
				{
					bill.So_Wo_Do = myDataRecord.GetString(myDataRecord.GetOrdinal("So_Wo_Do"));
				}
				break;
			case "disease":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Disease")))
				{
					bill.Disease = myDataRecord.GetString(myDataRecord.GetOrdinal("Disease"));
				}
				break;
			case "remarks":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Remarks")))
				{
					bill.Remarks = myDataRecord.GetString(myDataRecord.GetOrdinal("Remarks"));
				}
				break;
			case "duplicate":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Duplicate")))
				{
					bill.Duplicate = myDataRecord.GetBoolean(myDataRecord.GetOrdinal("Duplicate"));
				}
				break;
			}
		}
		return bill;
	}
}
