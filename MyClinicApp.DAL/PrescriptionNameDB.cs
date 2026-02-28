using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class PrescriptionNameDB
{
	public static PrescriptionName GetItem(int prescriptionid)
	{
		PrescriptionName prescriptionname = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionName_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Prescripid", prescriptionid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					prescriptionname = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return prescriptionname;
	}

	public static PrescripNameCollection GetList()
	{
		PrescripNameCollection tempList = new PrescripNameCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionName_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PrescripNameCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(PrescriptionName prescriptionDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			var script = @"insert into tblPrescriptionName (PrescripName) values (@PrescripName)";
			using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PrescripName", prescriptionDetails.PrescripName);
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update PrescriptionName as it has been updated by someone else");
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Update(PrescriptionName prescriptionDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionName_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@PrescripName", prescriptionDetails.PrescripName);
				myConnection.Open();
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update PrescriptionName as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Delete(int prescriptionid)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
            var script = @"delete from tblPrescriptionName where PrescripId = @Prescripid";
            using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@Prescripid", prescriptionid);
				myConnection.Open();
				result = myCommand.ExecuteNonQuery();
			}
			myConnection.Close();
		}
		return result > 0;
	}

	private static PrescriptionName FillDataRecord(IDataRecord myDataRecord)
	{
		PrescriptionName prescriptions = new PrescriptionName();
		prescriptions.PrescripId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PrescripId"));
		prescriptions.PrescripName = myDataRecord.GetString(myDataRecord.GetOrdinal("PrescripName"));
		return prescriptions;
	}
}
