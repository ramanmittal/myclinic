using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class PrescriptionperVisitDB
{
	public static PrescriptionperVisit GetItem(int prescriptionid)
	{
		PrescriptionperVisit prescriptionpervisit = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisit_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@PrescriptionId", prescriptionid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					prescriptionpervisit = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return prescriptionpervisit;
	}

	public static PrescriptionPerVisitCollection GetList(int PatId, int VisitId)
	{
		PrescriptionPerVisitCollection tempList = new PrescriptionPerVisitCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisit_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@PatId", PatId);
			myCommand.Parameters.AddWithValue("@VisitId", VisitId);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PrescriptionPerVisitCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static PrescriptionPerVisitCollection GetList(int PatId)
	{
		PrescriptionPerVisitCollection tempList = new PrescriptionPerVisitCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisit_GetAllVisits, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@PatId", PatId);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PrescriptionPerVisitCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(PrescriptionperVisit PrescripPerVisitDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisit_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PatId", PrescripPerVisitDetails.PatId);
				myCommand.Parameters.AddWithValue("@VisitId", PrescripPerVisitDetails.VisitId);
				myCommand.Parameters.AddWithValue("@PrescripId", PrescripPerVisitDetails.PrescripId);
				myCommand.Parameters.AddWithValue("@MedId", PrescripPerVisitDetails.MedId);
				myCommand.Parameters.AddWithValue("@Dose", PrescripPerVisitDetails.Dose);
				if (myConnection.State == ConnectionState.Closed)
				{
					myConnection.Open();
				}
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

	public static bool Update(PrescriptionperVisit PrescripPerVisitDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisit_Update, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@PrescriptionperVisit", PrescripPerVisitDetails.PrescripId);
				myCommand.Parameters.AddWithValue("@MedId", PrescripPerVisitDetails.MedId);
				myCommand.Parameters.AddWithValue("@PatId", PrescripPerVisitDetails.PatId);
				myCommand.Parameters.AddWithValue("@PresciptionId", PrescripPerVisitDetails.PresciptionId);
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

	public static bool Delete(int Precripid)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisit_Delete, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Prescripid", Precripid);
				myConnection.Open();
				result = myCommand.ExecuteNonQuery();
			}
			myConnection.Close();
		}
		return result > 0;
	}

	public static bool DeleteAllMedforVisit(int VisitId)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisit_DeleteAllMedForVisit, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@VisitId", VisitId);
				myConnection.Open();
				result = myCommand.ExecuteNonQuery();
			}
			myConnection.Close();
		}
		return result > 0;
	}

	private static PrescriptionperVisit FillDataRecord(IDataRecord myDataRecord)
	{
		PrescriptionperVisit prescriptions = new PrescriptionperVisit();
		int iField = 0;
		for (iField = 0; iField <= myDataRecord.FieldCount - 1; iField++)
		{
			switch (myDataRecord.GetName(iField).ToLower())
			{
			case "presciptionid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PresciptionId")))
				{
					prescriptions.PresciptionId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PresciptionId"));
				}
				break;
			case "patid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PatId")))
				{
					prescriptions.PatId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PatId"));
				}
				break;
			case "visitid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("VisitId")))
				{
					prescriptions.VisitId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("VisitId"));
				}
				break;
			case "prescripid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PrescripId")))
				{
					prescriptions.PrescripId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PrescripId"));
				}
				break;
			case "medid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("MedId")))
				{
					prescriptions.MedId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("MedId"));
				}
				break;
			case "dose":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Dose")))
				{
					prescriptions.Dose = myDataRecord.GetString(myDataRecord.GetOrdinal("Dose"));
				}
				break;
			case "medcode":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("MedCode")))
				{
					prescriptions.MedCode = myDataRecord.GetString(myDataRecord.GetOrdinal("MedCode"));
				}
				break;
			case "medname":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("MedName")))
				{
					prescriptions.MedName = myDataRecord.GetString(myDataRecord.GetOrdinal("MedName"));
				}
				break;
			}
		}
		return prescriptions;
	}
}
