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
}
