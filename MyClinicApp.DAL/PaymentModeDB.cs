using System;
using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class PaymentModeDB
{
	public static PaymentMode GetItem(int PaymentModeid)
	{
		PaymentMode objpaymentmode = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Chambers_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@PaymentModeid", PaymentModeid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					objpaymentmode = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return objpaymentmode;
	}

	public static PaymentModeCollection GetList()
	{
		PaymentModeCollection tempList = new PaymentModeCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.PaymentMode_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PaymentModeCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static PaymentModeCollection GetList(PaymentMode paymentmodeCriteria)
	{
		PaymentModeCollection tempList = new PaymentModeCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.PaymentMode_Search, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			if (!string.IsNullOrEmpty(paymentmodeCriteria.PaymentModeCode))
			{
				myCommand.Parameters.AddWithValue("@PaymentModeCode", paymentmodeCriteria.PaymentModeCode);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@PaymentModeCode", "");
			}
			if (!string.IsNullOrEmpty(paymentmodeCriteria.PaymentModeDesc))
			{
				myCommand.Parameters.AddWithValue("@PaymentModeDesc", paymentmodeCriteria.PaymentModeDesc);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@PaymentModeDesc", "");
			}
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PaymentModeCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(PaymentMode paymentmodeDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{

			var script = @"insert into tblPaymentMode (PaymentModeCode,PaymentModeDesc) Values(@PaymentModeCode, @PaymentModeDesc)";
			using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PaymentModeCode", paymentmodeDetails.PaymentModeCode);
				myCommand.Parameters.AddWithValue("@PaymentModeDesc", paymentmodeDetails.PaymentModeDesc);
				myConnection.Open();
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

	public static bool Update(PaymentMode paymentDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PaymentMode_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@PaymentModeCode", paymentDetails.PaymentModeCode);
				myCommand.Parameters.AddWithValue("@PaymentModeDesc", paymentDetails.PaymentModeDesc);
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

	public static bool Delete(int paymentmodeid)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			var script = @"delete from tblPaymentMode where PaymentModeID = @PaymentModeid";
			using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PaymentModeid", paymentmodeid);
				myConnection.Open();
				result = myCommand.ExecuteNonQuery();
			}
			myConnection.Close();
		}
		return result > 0;
	}

	private static PaymentMode FillDataRecord(IDataRecord myDataRecord)
	{
		PaymentMode paymentmode = new PaymentMode();
		paymentmode.PaymentModeId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PaymentModeId"));
		paymentmode.PaymentModeCode = myDataRecord.GetString(myDataRecord.GetOrdinal("PaymentModeCode"));
		paymentmode.PaymentModeDesc = myDataRecord.GetString(myDataRecord.GetOrdinal("PaymentModeDesc"));
		return paymentmode;
	}
}
