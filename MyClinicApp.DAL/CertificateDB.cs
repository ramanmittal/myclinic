using System;
using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class CertificateDB
{
	public static Certificate GetItem(int Certificateid)
	{
		Certificate certificates = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Certificate_GetItem, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Certificateid", Certificateid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					certificates = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return certificates;
	}

	public static Certificate GetLastCertificate(int Patid)
	{
		Certificate certificates = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Certificate_GetLastOne, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@Patid", Patid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					certificates = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return certificates;
	}

	public static CertificateCollection GetList(int Patid)
	{
		CertificateCollection tempList = new CertificateCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Certificate_Getlist, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@Patid", Patid);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new CertificateCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(Certificate CertificateDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Certificate_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PatId", CertificateDetails.PatId);
				myCommand.Parameters.AddWithValue("@CertificateFor", CertificateDetails.CertificateFor);
				myCommand.Parameters.AddWithValue("@CertificateType", CertificateDetails.CertificateType);
				myCommand.Parameters.AddWithValue("@IssueDate", CertificateDetails.IssueDate);
				myCommand.Parameters.AddWithValue("@LastCertDate", CertificateDetails.LastCertDate);
				myCommand.Parameters.AddWithValue("@Title", CertificateDetails.Title);
				myCommand.Parameters.AddWithValue("@FirstName", CertificateDetails.FirstName);
				myCommand.Parameters.AddWithValue("@LastName", CertificateDetails.LastName);
				myCommand.Parameters.AddWithValue("@F_H_D_S_Name", CertificateDetails.F_H_D_S_Name);
				myCommand.Parameters.AddWithValue("@Class", CertificateDetails.Class);
				myCommand.Parameters.AddWithValue("@DiseaseName", CertificateDetails.DiseaseName);
				myCommand.Parameters.AddWithValue("@TreatmentFrom", CertificateDetails.TreatmentFrom);
				myCommand.Parameters.AddWithValue("@TreatmentTo", CertificateDetails.TreatmentTo);
				myCommand.Parameters.AddWithValue("@PatFitnessDate", CertificateDetails.PatFitnessDate);
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update Certificate as it has been updated by someone else");
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Update(Certificate CertificateDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Certificate_Update, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@CertificateID", CertificateDetails.CertificateID);
				myCommand.Parameters.AddWithValue("@PatId", CertificateDetails.PatId);
				myCommand.Parameters.AddWithValue("@CertificateFor", CertificateDetails.CertificateFor);
				myCommand.Parameters.AddWithValue("@CertificateType", CertificateDetails.CertificateType);
				myCommand.Parameters.AddWithValue("@IssueDate", CertificateDetails.IssueDate);
				myCommand.Parameters.AddWithValue("@LastCertDate", CertificateDetails.LastCertDate);
				myCommand.Parameters.AddWithValue("@Title", CertificateDetails.Title);
				myCommand.Parameters.AddWithValue("@FirstName", CertificateDetails.FirstName);
				myCommand.Parameters.AddWithValue("@LastName", CertificateDetails.LastName);
				myCommand.Parameters.AddWithValue("@F_H_D_S_Name", CertificateDetails.F_H_D_S_Name);
				myCommand.Parameters.AddWithValue("@Class", CertificateDetails.Class);
				myCommand.Parameters.AddWithValue("@DiseaseName", CertificateDetails.DiseaseName);
				myCommand.Parameters.AddWithValue("@TreatmentFrom", CertificateDetails.TreatmentFrom);
				myCommand.Parameters.AddWithValue("@TreatmentTo", CertificateDetails.TreatmentTo);
				myCommand.Parameters.AddWithValue("@PatFitnessDate", CertificateDetails.PatFitnessDate);
				myConnection.Open();
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update Certificate as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	private static Certificate FillDataRecord(IDataRecord myDataRecord)
	{
		Certificate certificates = new Certificate();
		int iField = 0;
		for (iField = 0; iField <= myDataRecord.FieldCount - 1; iField++)
		{
			switch (myDataRecord.GetName(iField).ToLower())
			{
			case "certificateid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("CertificateId")))
				{
					certificates.CertificateID = myDataRecord.GetInt32(myDataRecord.GetOrdinal("CertificateId"));
				}
				break;
			case "patid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PatId")))
				{
					certificates.PatId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PatId"));
				}
				break;
			case "certificatefor":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("CertificateFor")))
				{
					certificates.CertificateFor = myDataRecord.GetString(myDataRecord.GetOrdinal("CertificateFor"));
				}
				break;
			case "certificatetype":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("CertificateType")))
				{
					certificates.CertificateType = myDataRecord.GetString(myDataRecord.GetOrdinal("CertificateType"));
				}
				break;
			case "issuedate":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("IssueDate")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("IssueDate")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					certificates.IssueDate = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("IssueDate"));
				}
				break;
			case "lastcertdate":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("LastCertDate")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("LastCertDate")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					certificates.LastCertDate = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("LastCertDate"));
				}
				break;
			case "title":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Title")))
				{
					certificates.Title = myDataRecord.GetString(myDataRecord.GetOrdinal("Title"));
				}
				break;
			case "firstname":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("FirstName")))
				{
					certificates.FirstName = myDataRecord.GetString(myDataRecord.GetOrdinal("FirstName"));
				}
				break;
			case "lastname":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("LastName")))
				{
					certificates.LastName = myDataRecord.GetString(myDataRecord.GetOrdinal("LastName"));
				}
				break;
			case "f_h_d_s_name":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("F_H_D_S_Name")))
				{
					certificates.F_H_D_S_Name = myDataRecord.GetString(myDataRecord.GetOrdinal("F_H_D_S_Name"));
				}
				break;
			case "class":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Class")))
				{
					certificates.Class = myDataRecord.GetString(myDataRecord.GetOrdinal("Class"));
				}
				break;
			case "diseasename":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("DiseaseName")))
				{
					certificates.DiseaseName = myDataRecord.GetString(myDataRecord.GetOrdinal("DiseaseName"));
				}
				break;
			case "treatmentfrom":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("TreatmentFrom")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("TreatmentFrom")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					certificates.TreatmentFrom = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("TreatmentFrom"));
				}
				break;
			case "treatmentto":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("TreatmentTo")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("TreatmentTo")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					certificates.TreatmentTo = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("TreatmentTo"));
				}
				break;
			case "patfitnessdate":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PatFitnessDate")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("PatFitnessDate")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					certificates.PatFitnessDate = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("PatFitnessDate"));
				}
				break;
			}
		}
		return certificates;
	}
}
