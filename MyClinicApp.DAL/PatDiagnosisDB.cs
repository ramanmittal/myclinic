using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class PatDiagnosisDB
{
	public static PatDiagnosis GetItem(int patdiagnosisid)
	{
		PatDiagnosis patdiagnosis = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PatDiagnosis_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@PatDiagnosisId", patdiagnosisid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					patdiagnosis = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return patdiagnosis;
	}

	public static PatDiagnosisCollection GetList(int PatId)
	{
		PatDiagnosisCollection tempList = new PatDiagnosisCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.PatDiagnosis_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@PatId", PatId);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PatDiagnosisCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(PatDiagnosis patdiagnosisDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PatDiagnosis_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PatId", patdiagnosisDetails.PatId);
				myCommand.Parameters.AddWithValue("@DiagnosisId", patdiagnosisDetails.DiagnosisId);
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update Patient Diagnosis as it has been updated by someone else");
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Update(PatDiagnosis patdiagnosisDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.PatDiagnosis_Update, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@DiagnosisId", patdiagnosisDetails.DiagnosisId);
				myCommand.Parameters.AddWithValue("@PatDiagnosisId", patdiagnosisDetails.PatDiagnosisId);
				myConnection.Open();
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update patient diagnosis as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	private static PatDiagnosis FillDataRecord(IDataRecord myDataRecord)
	{
		PatDiagnosis patdiagnosis = new PatDiagnosis();
		patdiagnosis.PatDiagnosisId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PatDiagnosisId"));
		patdiagnosis.PatId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PatId"));
		patdiagnosis.DiagnosisId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("DiagnosisId"));
		return patdiagnosis;
	}
}
