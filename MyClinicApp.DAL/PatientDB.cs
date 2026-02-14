using System;
using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class PatientDB
{
	public static Patient GetItem(int patientid)
	{
		Patient patient = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Patient_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Patid", patientid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					patient = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return patient;
	}

	public static PatientCollection GetList()
	{
		PatientCollection tempList = new PatientCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Patient_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PatientCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static PatientCollection SearchPatient(string PatName, string PatAddress, string PatPhone, string ChamberId, string PatStatus)
	{
		PatientCollection tempList = new PatientCollection();
		string FirstName = string.Empty;
		string LastName = string.Empty;
		string[] tempstr = PatName.Split(' ');
		if (tempstr.Length > 0)
		{
			FirstName = tempstr[0];
			if (tempstr.Length > 1)
			{
				LastName = tempstr[1];
			}
		}
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Patient_Search, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			if (!string.IsNullOrEmpty(FirstName))
			{
				myCommand.Parameters.AddWithValue("@First_Name", FirstName);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@First_Name", "-1");
			}
			if (!string.IsNullOrEmpty(LastName))
			{
				myCommand.Parameters.AddWithValue("@Last_Name", LastName);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Last_Name", "-1");
			}
			if (!string.IsNullOrEmpty(PatAddress))
			{
				myCommand.Parameters.AddWithValue("@Address", PatAddress);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Address", "-1");
			}
			if (!string.IsNullOrEmpty(PatPhone))
			{
				myCommand.Parameters.AddWithValue("@Phone", PatPhone);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@Phone", "-1");
			}
			if (!string.IsNullOrEmpty(ChamberId))
			{
				myCommand.Parameters.AddWithValue("@ChamberId", ChamberId);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@ChamberId", "-1");
			}
			if (PatStatus == "0")
			{
				myCommand.Parameters.AddWithValue("@PatientStatus", "0");
			}
			else if (PatStatus == "1")
			{
				myCommand.Parameters.AddWithValue("@PatientStatus", "-1");
			}
			else
			{
				myCommand.Parameters.AddWithValue("@PatientStatus", "-100");
			}
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PatientCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static PatientCollection GetList(Patient patientCriteria)
	{
		PatientCollection tempList = new PatientCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Patient_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			if (!string.IsNullOrEmpty(patientCriteria.PatCode))
			{
				myCommand.Parameters.AddWithValue("@PatCode", patientCriteria.PatCode);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@PatCode", "-1");
			}
			if (patientCriteria.PatId > 0)
			{
				myCommand.Parameters.AddWithValue("@PatId", patientCriteria.PatId);
			}
			else
			{
				myCommand.Parameters.AddWithValue("@PatId", "-1");
			}
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new PatientCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(Patient patientDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Patient_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@ChamberInfo", Helpers.ValidateValues(patientDetails.ChamberInfo));
				myCommand.Parameters.AddWithValue("@EntryDate", Helpers.ValidateValues(patientDetails.EntryDate));
				myCommand.Parameters.AddWithValue("@Gender", Helpers.ValidateValues(patientDetails.Gender));
				myCommand.Parameters.AddWithValue("@DoB", Helpers.ValidateValues(patientDetails.DoB));
				myCommand.Parameters.AddWithValue("@Age", Helpers.ValidateValues(patientDetails.Age));
				myCommand.Parameters.AddWithValue("@First_Name", Helpers.ValidateValues(patientDetails.First_Name));
				myCommand.Parameters.AddWithValue("@Last_Name", Helpers.ValidateValues(patientDetails.Last_Name));
				myCommand.Parameters.AddWithValue("@Address_1", Helpers.ValidateValues(patientDetails.Address_1));
				myCommand.Parameters.AddWithValue("@Address_2", Helpers.ValidateValues(patientDetails.Address_2));
				myCommand.Parameters.AddWithValue("@Address_3", Helpers.ValidateValues(patientDetails.Address_3));
				myCommand.Parameters.AddWithValue("@Address_4", Helpers.ValidateValues(patientDetails.Address_4));
				myCommand.Parameters.AddWithValue("@Address_5", Helpers.ValidateValues(patientDetails.Address_5));
				myCommand.Parameters.AddWithValue("@Allergies", Helpers.ValidateValues(patientDetails.Allergies));
				myCommand.Parameters.AddWithValue("@Allergies1", Helpers.ValidateValues(patientDetails.Allergies1));
				myCommand.Parameters.AddWithValue("@Phone", Helpers.ValidateValues(patientDetails.Phone));
				myCommand.Parameters.AddWithValue("@email", Helpers.ValidateValues(patientDetails.email));
				myCommand.Parameters.AddWithValue("@PatHistory", Helpers.ValidateValues(patientDetails.PatHistory));
				myCommand.Parameters.AddWithValue("@Diet", Helpers.ValidateValues(patientDetails.Diet));
				myCommand.Parameters.AddWithValue("@Occupation", Helpers.ValidateValues(patientDetails.Occupation));
				myCommand.Parameters.AddWithValue("@CompanyName", Helpers.ValidateValues(patientDetails.CompanyName));
				myCommand.Parameters.AddWithValue("@Designation", Helpers.ValidateValues(patientDetails.Designation));
				myCommand.Parameters.AddWithValue("@NextDt", Helpers.ValidateValues(patientDetails.NextDt));
				myCommand.Parameters.AddWithValue("@ProfilePic", Helpers.ValidateValues(patientDetails.ProfilePic));
				myCommand.Parameters.AddWithValue("@DeActTag", Helpers.ValidateValues(patientDetails.DeActTag));
				myCommand.Parameters.AddWithValue("@DeActDate", Helpers.ValidateValues(patientDetails.DeActDate));
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update Patients as it has been updated by someone else");
				}
				using (OleDbCommand cmdNewPatId = new OleDbCommand(Helpers.Patient_NewID, myConnection))
				{
					cmdNewPatId.CommandType = CommandType.StoredProcedure;
					numberOfRecordsAffected = Convert.ToInt32(cmdNewPatId.ExecuteScalar());
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Update(Patient patientDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Patient_Update, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@PatCode", Helpers.ValidateValues(patientDetails.PatCode));
				myCommand.Parameters.AddWithValue("@ChamberInfo", Helpers.ValidateValues(patientDetails.ChamberInfo));
				myCommand.Parameters.AddWithValue("@EntryDate", Helpers.ValidateValues(patientDetails.EntryDate));
				myCommand.Parameters.AddWithValue("@Gender", Helpers.ValidateValues(patientDetails.Gender));
				myCommand.Parameters.AddWithValue("@DoB", Helpers.ValidateValues(patientDetails.DoB));
				myCommand.Parameters.AddWithValue("@Age", Helpers.ValidateValues(patientDetails.Age));
				myCommand.Parameters.AddWithValue("@First_Name", Helpers.ValidateValues(patientDetails.First_Name));
				myCommand.Parameters.AddWithValue("@Last_Name", Helpers.ValidateValues(patientDetails.Last_Name));
				myCommand.Parameters.AddWithValue("@Address_1", Helpers.ValidateValues(patientDetails.Address_1));
				myCommand.Parameters.AddWithValue("@Address_2", Helpers.ValidateValues(patientDetails.Address_2));
				myCommand.Parameters.AddWithValue("@Address_3", Helpers.ValidateValues(patientDetails.Address_3));
				myCommand.Parameters.AddWithValue("@Address_4", Helpers.ValidateValues(patientDetails.Address_4));
				myCommand.Parameters.AddWithValue("@Address_5", Helpers.ValidateValues(patientDetails.Address_5));
				myCommand.Parameters.AddWithValue("@Allergies", Helpers.ValidateValues(patientDetails.Allergies));
				myCommand.Parameters.AddWithValue("@Allergies1", Helpers.ValidateValues(patientDetails.Allergies1));
				myCommand.Parameters.AddWithValue("@Phone", Helpers.ValidateValues(patientDetails.Phone));
				myCommand.Parameters.AddWithValue("@email", Helpers.ValidateValues(patientDetails.email));
				myCommand.Parameters.AddWithValue("@PatHistory", Helpers.ValidateValues(patientDetails.PatHistory));
				myCommand.Parameters.AddWithValue("@Diet", Helpers.ValidateValues(patientDetails.Diet));
				myCommand.Parameters.AddWithValue("@Occupation", Helpers.ValidateValues(patientDetails.Occupation));
				myCommand.Parameters.AddWithValue("@CompanyName", Helpers.ValidateValues(patientDetails.CompanyName));
				myCommand.Parameters.AddWithValue("@Designation", Helpers.ValidateValues(patientDetails.Designation));
				myCommand.Parameters.AddWithValue("@NextDt", Helpers.ValidateValues(patientDetails.NextDt));
				myCommand.Parameters.AddWithValue("@ProfilePic", Helpers.ValidateValues(patientDetails.ProfilePic));
				myCommand.Parameters.AddWithValue("@DeActTag", Helpers.ValidateValues(patientDetails.DeActTag));
				myCommand.Parameters.AddWithValue("@DeActDate", Helpers.ValidateValues(patientDetails.DeActDate));
				myCommand.Parameters.AddWithValue("@PatId", Helpers.ValidateValues(patientDetails.PatId));
				if (myConnection.State == ConnectionState.Closed)
				{
					myConnection.Open();
				}
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update Patients as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Delete(int patientid)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Patient_Delete, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Patid", patientid);
				myConnection.Open();
				result = myCommand.ExecuteNonQuery();
			}
			myConnection.Close();
		}
		return result > 0;
	}

	private static Patient FillDataRecord(IDataRecord myDataRecord)
	{
		Patient patients = new Patient();
		patients.PatId = 0;
		patients.PatCode = string.Empty;
		patients.ChamberInfo = string.Empty;
		patients.EntryDate = Convert.ToDateTime("01/01/1900");
		patients.Gender = string.Empty;
		patients.DoB = Convert.ToDateTime("01/01/1900");
		patients.Age = 0;
		patients.First_Name = string.Empty;
		patients.Last_Name = string.Empty;
		patients.Address_1 = string.Empty;
		patients.Address_2 = string.Empty;
		patients.Address_3 = string.Empty;
		patients.Address_4 = string.Empty;
		patients.Address_5 = string.Empty;
		patients.Phone = string.Empty;
		patients.email = string.Empty;
		patients.Allergies = string.Empty;
		patients.Allergies1 = string.Empty;
		patients.PatHistory = string.Empty;
		patients.Diagnosis1 = string.Empty;
		patients.Diagnosis2 = string.Empty;
		patients.Diet = string.Empty;
		patients.Occupation = string.Empty;
		patients.CompanyName = string.Empty;
		patients.Designation = string.Empty;
		patients.NextDt = Convert.ToDateTime("01/01/1900");
		patients.ProfilePic = string.Empty;
		patients.DeActTag = false;
		patients.DeActDate = Convert.ToDateTime("01/01/1900");
		int iField = 0;
		for (iField = 0; iField <= myDataRecord.FieldCount - 1; iField++)
		{
			switch (myDataRecord.GetName(iField).ToLower())
			{
			case "patid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PatId")))
				{
					patients.PatId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PatId"));
				}
				break;
			case "patcode":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PatCode")))
				{
					patients.PatCode = myDataRecord.GetString(myDataRecord.GetOrdinal("PatCode"));
				}
				break;
			case "chamberinfo":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("ChamberInfo")))
				{
					patients.ChamberInfo = myDataRecord.GetString(myDataRecord.GetOrdinal("ChamberInfo"));
				}
				break;
			case "entrydate":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("EntryDate")))
				{
					patients.EntryDate = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("EntryDate"));
				}
				break;
			case "gender":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Gender")))
				{
					patients.Gender = myDataRecord.GetString(myDataRecord.GetOrdinal("Gender"));
				}
				break;
			case "dob":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("DoB")))
				{
					patients.DoB = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("DoB"));
				}
				break;
			case "age":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Age")))
				{
					patients.Age = myDataRecord.GetInt32(myDataRecord.GetOrdinal("Age"));
				}
				break;
			case "first_name":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("First_Name")))
				{
					patients.First_Name = myDataRecord.GetString(myDataRecord.GetOrdinal("First_Name"));
				}
				break;
			case "last_name":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Last_Name")))
				{
					patients.Last_Name = myDataRecord.GetString(myDataRecord.GetOrdinal("Last_Name"));
				}
				break;
			case "address_1":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Address_1")))
				{
					patients.Address_1 = myDataRecord.GetString(myDataRecord.GetOrdinal("Address_1"));
				}
				break;
			case "address_2":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Address_2")))
				{
					patients.Address_2 = myDataRecord.GetString(myDataRecord.GetOrdinal("Address_2"));
				}
				break;
			case "address_3":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Address_3")))
				{
					patients.Address_3 = myDataRecord.GetString(myDataRecord.GetOrdinal("Address_3"));
				}
				break;
			case "address_4":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Address_4")))
				{
					patients.Address_4 = myDataRecord.GetString(myDataRecord.GetOrdinal("Address_4"));
				}
				break;
			case "address_5":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Address_5")))
				{
					patients.Address_5 = myDataRecord.GetString(myDataRecord.GetOrdinal("Address_5"));
				}
				break;
			case "allergies":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Allergies")))
				{
					patients.Allergies = myDataRecord.GetString(myDataRecord.GetOrdinal("Allergies"));
				}
				break;
			case "allergies1":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Allergies1")))
				{
					patients.Allergies1 = myDataRecord.GetString(myDataRecord.GetOrdinal("Allergies1"));
				}
				break;
			case "phone":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Phone")))
				{
					patients.Phone = myDataRecord.GetString(myDataRecord.GetOrdinal("Phone"));
				}
				break;
			case "email":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("email")))
				{
					patients.email = myDataRecord.GetString(myDataRecord.GetOrdinal("email"));
				}
				break;
			case "pathistory":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PatHistory")))
				{
					patients.PatHistory = myDataRecord.GetString(myDataRecord.GetOrdinal("PatHistory"));
				}
				break;
			case "diagnosis1":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Diagnosis1")))
				{
					patients.Diagnosis1 = myDataRecord.GetString(myDataRecord.GetOrdinal("Diagnosis1"));
				}
				break;
			case "diagnosis2":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Diagnosis2")))
				{
					patients.Diagnosis2 = myDataRecord.GetString(myDataRecord.GetOrdinal("Diagnosis2"));
				}
				break;
			case "diet":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Diet")))
				{
					patients.Diet = myDataRecord.GetString(myDataRecord.GetOrdinal("Diet"));
				}
				break;
			case "occupation":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Occupation")))
				{
					patients.Occupation = myDataRecord.GetString(myDataRecord.GetOrdinal("Occupation"));
				}
				break;
			case "companyname":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("CompanyName")))
				{
					patients.CompanyName = myDataRecord.GetString(myDataRecord.GetOrdinal("CompanyName"));
				}
				break;
			case "designation":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Designation")))
				{
					patients.Designation = myDataRecord.GetString(myDataRecord.GetOrdinal("Designation"));
				}
				break;
			case "nextdt":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("NextDt")))
				{
					patients.NextDt = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("NextDt"));
				}
				break;
			case "profilepic":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("ProfilePic")))
				{
					patients.ProfilePic = myDataRecord.GetString(myDataRecord.GetOrdinal("ProfilePic"));
				}
				break;
			case "deacttag":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("DeActTag")))
				{
					patients.DeActTag = myDataRecord.GetBoolean(myDataRecord.GetOrdinal("DeActTag"));
				}
				break;
			case "deactdate":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("DeActDate")))
				{
					patients.DeActDate = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("DeActDate"));
				}
				break;
			}
		}
		return patients;
	}
}
