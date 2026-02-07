using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class KentObservationDB
{
	public static KentObservation GetItem(int kentid)
	{
		KentObservation observation = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.KentObservation_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Kentid", kentid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					observation = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return observation;
	}

	public static KentObservationCollection GetList()
	{
		KentObservationCollection tempList = new KentObservationCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.KentObservation_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new KentObservationCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	private static KentObservation FillDataRecord(IDataRecord myDataRecord)
	{
		KentObservation observations = new KentObservation();
		int iField = 0;
		for (iField = 0; iField <= myDataRecord.FieldCount - 1; iField++)
		{
			switch (myDataRecord.GetName(iField))
			{
			case "KentId":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("KentId")))
				{
					observations.KentId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("KentId"));
				}
				break;
			case "KentDesc":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("KentDesc")))
				{
					observations.KentDesc = myDataRecord.GetString(myDataRecord.GetOrdinal("KentDesc"));
				}
				break;
			case "Inference":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Inference")))
				{
					observations.Inference = myDataRecord.GetString(myDataRecord.GetOrdinal("Inference"));
				}
				break;
			case "NextStep":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("NextStep")))
				{
					observations.NextStep = myDataRecord.GetString(myDataRecord.GetOrdinal("NextStep"));
				}
				break;
			case "Remarks":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Remarks")))
				{
					observations.Remarks = myDataRecord.GetString(myDataRecord.GetOrdinal("Remarks"));
				}
				break;
			}
		}
		return observations;
	}
}
