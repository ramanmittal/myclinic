using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class DiagnosisNameDB
{
	public static DiagnosisName GetItem(int diagnosisid)
	{
		DiagnosisName diagnosisname = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.DiagnosisName_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@DiagnosisId", diagnosisid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					diagnosisname = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return diagnosisname;
	}

	public static DiagnosisNameCollection GetList()
	{
		DiagnosisNameCollection tempList = new DiagnosisNameCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.DiagnosisName_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new DiagnosisNameCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	private static DiagnosisName FillDataRecord(IDataRecord myDataRecord)
	{
		DiagnosisName diagnosis = new DiagnosisName();
		diagnosis.DiagnosisId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("DiagnosisId"));
		diagnosis.Diagnosis_Name = myDataRecord.GetString(myDataRecord.GetOrdinal("DiagnosisName"));
		return diagnosis;
	}

    public static int Insert(DiagnosisName diagnosisDetails)
    {
        int result = 0;
        using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
        {
            var script = @"INSERT INTO tblDiagnosis (DiagnosisName) VALUES (@DiagnosisName)";
            using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
            {
                myCommand.CommandType = CommandType.Text;
                myCommand.Parameters.AddWithValue("@DiagnosisName", diagnosisDetails.Diagnosis_Name ?? string.Empty);
                myConnection.Open();
                int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
                if (numberOfRecordsAffected == 0)
                {
                    throw new DBConcurrencyException("Insert failed for DiagnosisName");
                }
                result = numberOfRecordsAffected;
            }
            myConnection.Close();
        }
        return result;
    }

    public static bool Delete(int diagnosisId)
    {
        int result = 0;
        using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
        {
            var script = @"DELETE FROM tblDiagnosis WHERE DiagnosisId = @DiagnosisId";
            using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
            {
                myCommand.CommandType = CommandType.Text;
                myCommand.Parameters.AddWithValue("@DiagnosisId", diagnosisId);
                myConnection.Open();
                result = myCommand.ExecuteNonQuery();
            }
            myConnection.Close();
        }
        return result > 0;
    }
}
