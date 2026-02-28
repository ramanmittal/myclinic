using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class PrescriptionperVisitChangesDB
{
	public static PrescriptionperVisitChanges GetItem(int prescriptionid)
	{
		PrescriptionperVisitChanges prescriptionpervisit = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisitChanges_GetItem, myConnection))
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

	public static PrescriptionPerVisitChangesCollection GetList(int PatId, int VisitChangesId)
	{
		PrescriptionPerVisitChangesCollection tempList = new PrescriptionPerVisitChangesCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisitChanges_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@PatId", PatId);
			myCommand.Parameters.AddWithValue("@VisitChangesId", VisitChangesId);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PrescriptionPerVisitChangesCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static PrescriptionPerVisitChangesCollection GetList(int PatId)
	{
		PrescriptionPerVisitChangesCollection tempList = new PrescriptionPerVisitChangesCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisitChanges_GetAllVisits, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@PatId", PatId);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PrescriptionPerVisitChangesCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(PrescriptionperVisitChanges PrescripPerVisitDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
//			var script = @"
//INSERT INTO tblPrecriptionperVisitChanges ( PatId, VisitChangesId, PrescripId, MedId, Dose )
//SELECT [@PatId] AS Expr1, [@VisitChangesId] AS Expr2, [@PrescripId] AS Expr3, [@MedId] AS Expr4, [@Dose] AS Expr5;
//";
            var script = @"
INSERT INTO tblPrecriptionperVisitChanges ( PatId, PrescripId, MedId, Dose )
SELECT [@PatId] AS Expr1, [@PrescripId] AS Expr3, [@MedId] AS Expr4, [@Dose] AS Expr5;
";
            using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PatId", PrescripPerVisitDetails.PatId);
				//myCommand.Parameters.AddWithValue("@VisitChangesId", PrescripPerVisitDetails.VisitChangesId);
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

	public static bool Update(PrescriptionperVisitChanges PrescripPerVisitDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisitChanges_Update, myConnection))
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
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PrescriptionperVisitChanges_Delete, myConnection))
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

	private static PrescriptionperVisitChanges FillDataRecord(IDataRecord myDataRecord)
	{
		PrescriptionperVisitChanges prescriptions = new PrescriptionperVisitChanges();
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
			case "visitchangesid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("VisitChangesId")))
				{
					prescriptions.VisitChangesId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("VisitChangesId"));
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
