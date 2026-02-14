using MyClinicApp.BO;
using System;
using System.Data;
using System.Data.OleDb;

namespace MyClinicApp.DAL;

internal class MedicineDB
{
	public static Medicine GetItem(int id)
	{
		Medicine med = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Medicine_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Medid", id);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					med = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return med;
	}

	public static MedicineCollection GetList()
	{
		MedicineCollection tempList = new MedicineCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Medicine_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new MedicineCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static MedicineCollection GetListWithCode()
	{
		MedicineCollection tempList = new MedicineCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Medicine_GetlistWithCode, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new MedicineCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecordWithCode(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static MedicineCollection GetListAll()
	{
		MedicineCollection tempList = new MedicineCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Medicine_Getlist_All, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new MedicineCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static MedicineCollection GetList(Medicine medicineCriteria)
	{
		MedicineCollection tempList = new MedicineCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Medicine_Search, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			if (!string.IsNullOrEmpty(medicineCriteria.MedCode))
			{
				myCommand.Parameters.AddWithValue("@MedCode", medicineCriteria.MedCode);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@MedCode", "-1");
			}
			if (!string.IsNullOrEmpty(medicineCriteria.MedName))
			{
				myCommand.Parameters.AddWithValue("@MedDesc", medicineCriteria.MedName);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@MedDesc", "-1");
			}
			if (!string.IsNullOrEmpty(medicineCriteria.Company))
			{
				myCommand.Parameters.AddWithValue("@Company", medicineCriteria.Company);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Company", "-1");
			}
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new MedicineCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(Medicine medDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Medicine_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@MedCode", medDetails.MedCode);
				myCommand.Parameters.AddWithValue("@MedDesc", medDetails.MedName);
				myCommand.Parameters.AddWithValue("@Price", medDetails.Price);
				myCommand.Parameters.AddWithValue("@Quantity", medDetails.Quantity);
				myCommand.Parameters.AddWithValue("@MedType", medDetails.MedType);
				myCommand.Parameters.AddWithValue("@Company", medDetails.Company);
				myCommand.Parameters.AddWithValue("@DeActTag", medDetails.DeActTag);
				myCommand.Parameters.AddWithValue("@DeActDate", medDetails.DeActDate);
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update medicine as it has been updated by someone else");
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Update(Medicine medDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			var script = @"UPDATE tblMedlist SET MedCode = @MedCode, MedDesc = @MedDesc, Price = @Price, Quantity = @Quantity, MedType = @MedType, Company = @Company, DeActDate = @DeActDate, DeActTag = @DeActTag WHERE MedId = @MedId;";            
            using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@MedCode", medDetails.MedCode);
				myCommand.Parameters.AddWithValue("@MedDesc", medDetails.MedName);
				myCommand.Parameters.AddWithValue("@Price", medDetails.Price);
				myCommand.Parameters.AddWithValue("@Quantity", medDetails.Quantity);
				myCommand.Parameters.AddWithValue("@MedType", medDetails.MedType);
				myCommand.Parameters.AddWithValue("@Company", medDetails.Company);
				myCommand.Parameters.AddWithValue("@DeActDate", medDetails.DeActDate.Date);
                myCommand.Parameters.AddWithValue("@DeActTag", medDetails.DeActTag);
				myCommand.Parameters.AddWithValue("@MedId", medDetails.MedId);
				myConnection.Open();
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update medicine as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool UpdateQty(string MedId, string Quantity)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Medicine_Update_Qty, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Quantity", Quantity);
				myCommand.Parameters.AddWithValue("@MedId", MedId);
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Delete(int id)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Medicine_Delete, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Medid", id);
				myConnection.Open();
				result = myCommand.ExecuteNonQuery();
			}
			myConnection.Close();
		}
		return result > 0;
	}

	private static Medicine FillDataRecord(IDataRecord myDataRecord)
	{
		Medicine Med = new Medicine();
		if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("MedId")))
		{
			Med.MedId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("MedId"));
		}
		if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("MedCode")))
		{
			Med.MedCode = myDataRecord.GetString(myDataRecord.GetOrdinal("MedCode"));
		}
		if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("MedDesc")))
		{
			Med.MedName = myDataRecord.GetString(myDataRecord.GetOrdinal("MedDesc"));
		}
		if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("MedType")))
		{
			Med.MedType = myDataRecord.GetString(myDataRecord.GetOrdinal("MedType"));
		}
		if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Price")))
		{
			Med.Price = myDataRecord.GetDecimal(myDataRecord.GetOrdinal("Price"));
		}
		if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Quantity")))
		{
			Med.Quantity = myDataRecord.GetDecimal(myDataRecord.GetOrdinal("Quantity"));
		}
		if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Company")))
		{
			Med.Company = myDataRecord.GetString(myDataRecord.GetOrdinal("Company"));
		}
		if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("DeActTag")))
		{
			Med.DeActTag = myDataRecord.GetBoolean(myDataRecord.GetOrdinal("DeActTag"));
		}
		if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("DeActDate")))
		{
			Med.DeActDate = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("DeActDate"));
		}
		return Med;
	}

	private static Medicine FillDataRecordWithCode(IDataRecord myDataRecord)
	{
		Medicine Med = new Medicine();
		Med.MedId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("MedId"));
		Med.MedName = myDataRecord.GetString(myDataRecord.GetOrdinal("MedCodeDesc"));
		return Med;
	}
}
