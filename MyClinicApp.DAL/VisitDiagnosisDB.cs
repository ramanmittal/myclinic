using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class VisitDiagnosisDB
{
	public static VisitDiagnosis GetItem(int visitdiagnosisid)
	{
		VisitDiagnosis visitdiagnosis = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.VisitDiagnosis_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@VisitDiagnosisId", visitdiagnosisid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					visitdiagnosis = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return visitdiagnosis;
	}

	public static VisitDiagnosisCollection GetList(int VisitId)
	{
		VisitDiagnosisCollection tempList = new VisitDiagnosisCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.VisitDiagnosis_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@VisitId", VisitId);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new VisitDiagnosisCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(VisitDiagnosis visitdiagnosisDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.VisitDiagnosis_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PatId", visitdiagnosisDetails.PatId);
				myCommand.Parameters.AddWithValue("@DiagnosisId", visitdiagnosisDetails.DiagnosisId);
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update Visit Diagnosis as it has been updated by someone else");
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Update(VisitDiagnosis visitdiagnosisDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.VisitDiagnosis_Update, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PatId", visitdiagnosisDetails.PatId);
				myCommand.Parameters.AddWithValue("@DiagnosisId", visitdiagnosisDetails.DiagnosisId);
				myCommand.Parameters.AddWithValue("@VisitId", visitdiagnosisDetails.VisitId);
				myCommand.Parameters.AddWithValue("@VisitDiagnosisId", visitdiagnosisDetails.VisitDiagnosisId);
				myConnection.Open();
				myCommand.ExecuteNonQuery();
                //if (myCommand.ExecuteNonQuery() == 0)
                //{
                //	throw new DBConcurrencyException("Can't update visit diagnosis as it has been updated by someone else");
                //}
                result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	private static VisitDiagnosis FillDataRecord(IDataRecord myDataRecord)
	{
		VisitDiagnosis visitdiagnosis = new VisitDiagnosis();
		visitdiagnosis.VisitDiagnosisId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("VisitDiagnosisId"));
		visitdiagnosis.PatId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PatId"));
		visitdiagnosis.VisitId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("VisitId"));
		visitdiagnosis.DiagnosisId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("DiagnosisId"));
		return visitdiagnosis;
	}
}
