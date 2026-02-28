using System;
using System.Data;
using System.Data.OleDb;
using MyClinicApp.BO;

namespace MyClinicApp.DAL;

internal class VisitsDB
{
	public static Visits GetItem(int visitid)
	{
		Visits visit = null;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			var script = @"
SELECT tblVisits.VisitId, tblVisits.PatId, tblVisits.VisitNo,tblVisits.INVESTIGAT, tblVisits.COMPLAINTS, tblVisits.NextDt, tblVisits.MED_Prc, tblVisits.PAT_Prc, tblVisits.SUG_Prc, tblVisits.CONSUL_Prc, tblVisits.FASTING, tblVisits.POST_P, tblVisits.RANDOM, tblVisits.WT, tblVisits.BP, tblVisits.TEMPR, tblVisits.OB_KENT,  tblVisits.COMMENTS, tblVisits.TIME, tblVisits.CLINIC_COD, tblVisits.Audio_Path, tblVisits.Pic_Path, tblVisits.Video_Path, tblVisits.PaymentModeID,tblVisits.VisitDt,FORMAT(tblVisits.VisitDt,""dd/mm/yyyy"") & "" "" & FORMAT(tblVisits.TIME,""hh:mm:ss"")  AS VisitDt
,tblKentObservation.KentDesc ,tblPaymentMode.PaymentModeDesc,Summary.TotalPaidAmount AS PaidAmount
FROM (
  (
    tblVisits 
    LEFT JOIN tblKentObservation ON tblVisits.OB_Kent = tblKentObservation.KentId
  ) 
  LEFT JOIN tblPaymentMode ON tblVisits.PaymentModeID = tblPaymentMode.PaymentModeID
) 
LEFT JOIN (
    SELECT 
        VisitID, 
        COUNT(PaymentModeID) AS PayModeCount, 
        SUM(PaidAmount) AS TotalPaidAmount
    FROM tblVisitChanges
    GROUP BY VisitID
) AS Summary ON tblVisits.VisitId = Summary.VisitID
Where tblVisits.VisitID=@Visitid;
";
			using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@Visitid", visitid);
				myConnection.Open();
				using OleDbDataReader myReader = myCommand.ExecuteReader();
				if (myReader.Read())
				{
					visit = FillDataRecord(myReader);
				}
				myReader.Close();
			}
			myConnection.Close();
		}
		return visit;
	}

	public static VisitsCollection GetList(int PatId)
	{
		VisitsCollection tempList = new VisitsCollection();
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Visit_Getlist_All, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@PatId", PatId);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				tempList = new VisitsCollection();
				while (myReader.Read())
				{
					tempList.Add(FillDataRecord(myReader));
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int GetTotalBalance(int visitid, int patid)
	{
		int totalAmount = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			var script = @"
SELECT IIf(ISNULL(SUM(tblVisits.MED_Prc)),0,SUM(tblVisits.MED_Prc)) + IIf(ISNULL(SUM(tblVisits.PAT_Prc)),0,SUM(tblVisits.PAT_Prc)) + IIf(ISNULL(SUM(tblVisits.SUG_Prc)),0,SUM(tblVisits.SUG_Prc)) +
IIf(ISNULL(SUM(tblVisits.CONSUL_Prc)),0,SUM(tblVisits.CONSUL_Prc)) -
(SELECT IIf(ISNULL(SUM(tblVisitChanges.PaidAmount)),0,SUM(tblVisitChanges.PaidAmount)) AS TotalPaidAmount
FROM tblVisitChanges
WHERE tblVisitChanges.VisitID <=@visitID AND tblVisitChanges.PatID=@patID
) AS PaidAmount
FROM tblVisits
WHERE tblVisits.VisitId<=@visitID AND tblVisits.PatID=@patID;
";
			using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@VisitId", visitid);
				myCommand.Parameters.AddWithValue("@PatId", patid);
				myConnection.Open();
				totalAmount = Convert.ToInt32(myCommand.ExecuteScalar());
			}
			myConnection.Close();
		}
		return totalAmount;
	}

	public static string GetVisitsDailyReport(DateTime StartDate, DateTime EndDate)
	{
		string tempList = string.Empty;
		string TotalPatient = string.Empty;
		string MedPrc = string.Empty;
		string PatPrc = string.Empty;
		string SugPrc = string.Empty;
		string ConsulPrc = string.Empty;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using OleDbCommand myCommand = new OleDbCommand(Helpers.Visit_DailyReport, myConnection);
			myCommand.CommandType = CommandType.StoredProcedure;
			myCommand.Parameters.AddWithValue("@StartDate", StartDate);
			myCommand.Parameters.AddWithValue("@EndDate", EndDate);
			myConnection.Open();
			using OleDbDataReader myReader = myCommand.ExecuteReader();
			if (myReader.HasRows)
			{
				while (myReader.Read())
				{
					if (!myReader.IsDBNull(myReader.GetOrdinal("DayType")))
					{
						if (myReader.GetString(myReader.GetOrdinal("DayType")).ToString() == "Current Day")
						{
							TotalPatient = (myReader.IsDBNull(myReader.GetOrdinal("TotalPatient")) ? "No total for patient available." : myReader.GetInt32(myReader.GetOrdinal("TotalPatient")).ToString());
							MedPrc = (myReader.IsDBNull(myReader.GetOrdinal("MedPrc")) ? "0" : myReader.GetDouble(myReader.GetOrdinal("MedPrc")).ToString());
							PatPrc = (myReader.IsDBNull(myReader.GetOrdinal("PatPrc")) ? "0" : myReader.GetDouble(myReader.GetOrdinal("PatPrc")).ToString());
							SugPrc = (myReader.IsDBNull(myReader.GetOrdinal("SugPrc")) ? "0" : myReader.GetDouble(myReader.GetOrdinal("SugPrc")).ToString());
							ConsulPrc = (myReader.IsDBNull(myReader.GetOrdinal("ConsulPrc")) ? "0" : myReader.GetDouble(myReader.GetOrdinal("ConsulPrc")).ToString());
							tempList = tempList + "Current Day: :::Total Patient Visits => " + TotalPatient + " ::: Total Medicine Fees => Rs." + MedPrc + " ::: Total Patent Fees => Rs." + PatPrc + " ::: Total Sugar Test Fees => Rs." + SugPrc + " ::: Total Consultation Fees => Rs." + ConsulPrc + " ::: Medicine Charges => Rs." + (Convert.ToInt32(MedPrc) * 2 + Convert.ToInt32(ConsulPrc)) + " ::: Total  Fees => Rs." + (Convert.ToInt32(MedPrc) * 2 + Convert.ToInt32(PatPrc) + Convert.ToInt32(SugPrc) + Convert.ToInt32(ConsulPrc)) + "::: :::";
						}
						else
						{
							TotalPatient = (myReader.IsDBNull(myReader.GetOrdinal("TotalPatient")) ? "No total for patient available." : myReader.GetInt32(myReader.GetOrdinal("TotalPatient")).ToString());
							MedPrc = (myReader.IsDBNull(myReader.GetOrdinal("MedPrc")) ? "0" : myReader.GetDouble(myReader.GetOrdinal("MedPrc")).ToString());
							PatPrc = (myReader.IsDBNull(myReader.GetOrdinal("PatPrc")) ? "0" : myReader.GetDouble(myReader.GetOrdinal("PatPrc")).ToString());
							SugPrc = (myReader.IsDBNull(myReader.GetOrdinal("SugPrc")) ? "0" : myReader.GetDouble(myReader.GetOrdinal("SugPrc")).ToString());
							ConsulPrc = (myReader.IsDBNull(myReader.GetOrdinal("ConsulPrc")) ? "0" : myReader.GetDouble(myReader.GetOrdinal("ConsulPrc")).ToString());
							tempList = tempList + "Current Month: :::Total Patient Visits => " + TotalPatient + " ::: Total Medicine Fees => Rs." + MedPrc + " ::: Total Patent Fees => Rs." + PatPrc + " ::: Total Sugar Test Fees => Rs." + SugPrc + " ::: Total Consultation Fees => Rs." + ConsulPrc + " ::: Medicine Charges => Rs." + (Convert.ToInt32(MedPrc) * 2 + Convert.ToInt32(ConsulPrc)) + " ::: Total  Fees => Rs." + (Convert.ToInt32(MedPrc) * 2 + Convert.ToInt32(PatPrc) + Convert.ToInt32(SugPrc) + Convert.ToInt32(ConsulPrc)) + "::: :::";
						}
					}
				}
			}
			myReader.Close();
		}
		return tempList;
	}

	public static int Insert(Visits visitDetails)
	{
		int result = 0;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Visit_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PatId", Helpers.ValidateValues(visitDetails.PatId));
				myCommand.Parameters.AddWithValue("@VisitNo", Helpers.ValidateValues(visitDetails.VisitNo));
				myCommand.Parameters.AddWithValue("@VisitDt", Helpers.ValidateValues(visitDetails.VisitDt));
				myCommand.Parameters.AddWithValue("@INVESTIGAT", Helpers.ValidateValues(visitDetails.INVESTIGAT));
				myCommand.Parameters.AddWithValue("@COMPLAINTS", Helpers.ValidateValues(visitDetails.COMPLAINTS));
				myCommand.Parameters.AddWithValue("@COMPLAINTS_Search", Helpers.ValidateValues(visitDetails.COMPLAINTS_Search));
				myCommand.Parameters.AddWithValue("@NextDt", Helpers.ValidateValues(visitDetails.NextDt));
				myCommand.Parameters.AddWithValue("@MED_Prc", Helpers.ValidateValues(visitDetails.MED_Prc));
				myCommand.Parameters.AddWithValue("@PAT_Prc", Helpers.ValidateValues(visitDetails.PAT_Prc));
				myCommand.Parameters.AddWithValue("@SUG_Prc", Helpers.ValidateValues(visitDetails.SUG_Prc));
				myCommand.Parameters.AddWithValue("@CONSUL_Prc", Helpers.ValidateValues(visitDetails.CONSUL_Prc));
				myCommand.Parameters.AddWithValue("@FASTING", Helpers.ValidateValues(visitDetails.FASTING));
				myCommand.Parameters.AddWithValue("@POST_P", Helpers.ValidateValues(visitDetails.POST_P));
				myCommand.Parameters.AddWithValue("@RANDOM", Helpers.ValidateValues(visitDetails.RANDOM));
				myCommand.Parameters.AddWithValue("@WT", Helpers.ValidateValues(visitDetails.WT));
				myCommand.Parameters.AddWithValue("@BP", Helpers.ValidateValues(visitDetails.BP));
				myCommand.Parameters.AddWithValue("@TEMPR", Helpers.ValidateValues(visitDetails.TEMPR));
				myCommand.Parameters.AddWithValue("@OB_KENT", Helpers.ValidateValues(visitDetails.OB_KENT));
				myCommand.Parameters.AddWithValue("@COMMENTS", Helpers.ValidateValues(visitDetails.COMMENTS));
				myCommand.Parameters.AddWithValue("@TIME", Helpers.ValidateValues(visitDetails.TIME));
				myCommand.Parameters.AddWithValue("@CLINIC_COD", Helpers.ValidateValues(visitDetails.CLINIC_COD));
				myCommand.Parameters.AddWithValue("@Audio_Path", Helpers.ValidateValues(visitDetails.Audio_Path));
				myCommand.Parameters.AddWithValue("@Pic_Path", Helpers.ValidateValues(visitDetails.Pic_Path));
				myCommand.Parameters.AddWithValue("@Video_Path", Helpers.ValidateValues(visitDetails.Video_Path));
				myCommand.Parameters.AddWithValue("@PaymentModeId", Helpers.ValidateValues(visitDetails.PaymentModeId));
				myCommand.Parameters.AddWithValue("@PaidAmount", Helpers.ValidateValues(visitDetails.PaidAmount));
				myConnection.Open();
				int numberOfRecordsAffected = myCommand.ExecuteNonQuery();
				if (numberOfRecordsAffected == 0)
				{
					throw new DBConcurrencyException("Can't update Visits as it has been updated by someone else");
				}
				result = numberOfRecordsAffected;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool Update(Visits visitDetails)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			using (OleDbCommand myCommand = new OleDbCommand(Helpers.Visit_Insert, myConnection))
			{
				myCommand.CommandType = CommandType.StoredProcedure;
				myCommand.Parameters.AddWithValue("@PatId", Helpers.ValidateValues(visitDetails.PatId));
				myCommand.Parameters.AddWithValue("@VisitNo", Helpers.ValidateValues(visitDetails.VisitNo));
				myCommand.Parameters.AddWithValue("@VisitDt", Helpers.ValidateValues(visitDetails.VisitDt));
				myCommand.Parameters.AddWithValue("@INVESTIGAT", Helpers.ValidateValues(visitDetails.INVESTIGAT));
				myCommand.Parameters.AddWithValue("@COMPLAINTS", Helpers.ValidateValues(visitDetails.COMPLAINTS));
				myCommand.Parameters.AddWithValue("@COMPLAINTS_Search", Helpers.ValidateValues(visitDetails.COMPLAINTS_Search));
				myCommand.Parameters.AddWithValue("@NextDt", Helpers.ValidateValues(visitDetails.NextDt));
				myCommand.Parameters.AddWithValue("@MED_Prc", Helpers.ValidateValues(visitDetails.MED_Prc));
				myCommand.Parameters.AddWithValue("@PAT_Prc", Helpers.ValidateValues(visitDetails.PAT_Prc));
				myCommand.Parameters.AddWithValue("@SUG_Prc", Helpers.ValidateValues(visitDetails.SUG_Prc));
				myCommand.Parameters.AddWithValue("@CONSUL_Prc", Helpers.ValidateValues(visitDetails.CONSUL_Prc));
				myCommand.Parameters.AddWithValue("@FASTING", Helpers.ValidateValues(visitDetails.FASTING));
				myCommand.Parameters.AddWithValue("@POST_P", Helpers.ValidateValues(visitDetails.POST_P));
				myCommand.Parameters.AddWithValue("@RANDOM", Helpers.ValidateValues(visitDetails.RANDOM));
				myCommand.Parameters.AddWithValue("@WT", Helpers.ValidateValues(visitDetails.WT));
				myCommand.Parameters.AddWithValue("@BP", Helpers.ValidateValues(visitDetails.BP));
				myCommand.Parameters.AddWithValue("@TEMPR", Helpers.ValidateValues(visitDetails.TEMPR));
				myCommand.Parameters.AddWithValue("@OB_KENT", Helpers.ValidateValues(visitDetails.OB_KENT));
				myCommand.Parameters.AddWithValue("@COMMENTS", Helpers.ValidateValues(visitDetails.COMMENTS));
				myCommand.Parameters.AddWithValue("@TIME", Helpers.ValidateValues(visitDetails.TIME));
				myCommand.Parameters.AddWithValue("@CLINIC_COD", Helpers.ValidateValues(visitDetails.CLINIC_COD));
				myCommand.Parameters.AddWithValue("@Audio_Path", Helpers.ValidateValues(visitDetails.Audio_Path));
				myCommand.Parameters.AddWithValue("@Pic_Path", Helpers.ValidateValues(visitDetails.Pic_Path));
				myCommand.Parameters.AddWithValue("@Video_Path", Helpers.ValidateValues(visitDetails.Video_Path));
				myCommand.Parameters.AddWithValue("@PaymentModeId", Helpers.ValidateValues(visitDetails.PaymentModeId));
				myCommand.Parameters.AddWithValue("@PaidAmount", Helpers.ValidateValues(visitDetails.PaidAmount));
				myConnection.Open();
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update Visits as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	public static bool UpdatePaymentDetails(int VisitId, int PaidAmount, int PaymentModeID, string Complaint)
	{
		bool result = false;
		using (OleDbConnection myConnection = new OleDbConnection(Helpers.ConnectionString))
		{
			var script = @"UPDATE tblVisits SET tblVisits.PaymentModeID = [@PaymentModeID], tblVisits.PaidAmount = IIf(ISNULL(tblVisits.PaidAmount),0,tblVisits.PaidAmount)+[@PaidAmount], tblVisits.Complaints = [@Complaint]
WHERE tblVisits.VisitID=[@VisitID]";

            using (OleDbCommand myCommand = new OleDbCommand(script, myConnection))
			{
				myCommand.CommandType = CommandType.Text;
				myCommand.Parameters.AddWithValue("@PaymentModeId", Helpers.ValidateValues(PaymentModeID));
				myCommand.Parameters.AddWithValue("@PaidAmount", Helpers.ValidateValues(PaidAmount));
				myCommand.Parameters.AddWithValue("@Complaint", Helpers.ValidateValues(Complaint));
				myCommand.Parameters.AddWithValue("@VisitId", Helpers.ValidateValues(VisitId));
				myConnection.Open();
				if (myCommand.ExecuteNonQuery() == 0)
				{
					throw new DBConcurrencyException("Can't update Visits as it has been updated by someone else");
				}
				result = true;
			}
			myConnection.Close();
		}
		return result;
	}

	private static Visits FillDataRecord(IDataRecord myDataRecord)
	{
		Visits visit = new Visits();
		int iField = 0;
		for (iField = 0; iField <= myDataRecord.FieldCount - 1; iField++)
		{
			switch (myDataRecord.GetName(iField).ToLower())
			{
			case "visitid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("VisitId")))
				{
					visit.VisitId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("VisitId"));
				}
				break;
			case "patid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PatId")))
				{
					visit.PatId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PatId"));
				}
				break;
			case "visitno":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("VisitNo")))
				{
					visit.VisitNo = myDataRecord.GetInt32(myDataRecord.GetOrdinal("VisitNo"));
				}
				break;
			case "visitdt":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("VisitDt")) && myDataRecord.GetValue(myDataRecord.GetOrdinal("VisitDt")).ToString() != "01/01/1900 00:00:00")
				{
					visit.VisitDt = Convert.ToDateTime(myDataRecord.GetValue(myDataRecord.GetOrdinal("VisitDt")));
				}
				break;
			case "investigat":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("INVESTIGAT")))
				{
					visit.INVESTIGAT = myDataRecord.GetString(myDataRecord.GetOrdinal("INVESTIGAT"));
				}
				break;
			case "complaints":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("COMPLAINTS")))
				{
					visit.COMPLAINTS = myDataRecord.GetString(myDataRecord.GetOrdinal("COMPLAINTS"));
				}
				break;
			case "complaints_search":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("COMPLAINTS_Search")))
				{
					visit.COMPLAINTS_Search = myDataRecord.GetString(myDataRecord.GetOrdinal("COMPLAINTS_Search"));
				}
				break;
			case "nextdt":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("NextDt")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("NextDt")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					visit.NextDt = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("NextDt"));
				}
				break;
			case "med_prc":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("MED_Prc")) && myDataRecord.GetInt32(myDataRecord.GetOrdinal("MED_Prc")) != -1)
				{
					visit.MED_Prc = myDataRecord.GetInt32(myDataRecord.GetOrdinal("MED_Prc"));
				}
				break;
			case "pat_prc":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PAT_Prc")) && myDataRecord.GetInt32(myDataRecord.GetOrdinal("PAT_Prc")) != -1)
				{
					visit.PAT_Prc = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PAT_Prc"));
				}
				break;
			case "sug_prc":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("SUG_Prc")) && myDataRecord.GetInt32(myDataRecord.GetOrdinal("SUG_Prc")) != -1)
				{
					visit.SUG_Prc = myDataRecord.GetInt32(myDataRecord.GetOrdinal("SUG_Prc"));
				}
				break;
			case "consul_prc":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("CONSUL_Prc")) && myDataRecord.GetInt32(myDataRecord.GetOrdinal("CONSUL_Prc")) != -1)
				{
					visit.CONSUL_Prc = myDataRecord.GetInt32(myDataRecord.GetOrdinal("CONSUL_Prc"));
				}
				break;
			case "fasting":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("FASTING")) && myDataRecord.GetInt32(myDataRecord.GetOrdinal("FASTING")) != -1)
				{
					visit.FASTING = myDataRecord.GetInt32(myDataRecord.GetOrdinal("FASTING"));
				}
				break;
			case "post_p":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("POST_P")) && myDataRecord.GetInt32(myDataRecord.GetOrdinal("POST_P")) != -1)
				{
					visit.POST_P = myDataRecord.GetInt32(myDataRecord.GetOrdinal("POST_P"));
				}
				break;
			case "random":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("RANDOM")) && myDataRecord.GetInt32(myDataRecord.GetOrdinal("RANDOM")) != -1)
				{
					visit.RANDOM = myDataRecord.GetInt32(myDataRecord.GetOrdinal("RANDOM"));
				}
				break;
			case "wt":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("WT")) && myDataRecord.GetDecimal(myDataRecord.GetOrdinal("WT")) != -1m)
				{
					visit.WT = myDataRecord.GetDecimal(myDataRecord.GetOrdinal("WT"));
				}
				break;
			case "bp":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("BP")) && myDataRecord.GetString(myDataRecord.GetOrdinal("BP")) != "-1")
				{
					visit.BP = myDataRecord.GetString(myDataRecord.GetOrdinal("BP"));
				}
				break;
			case "tempr":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("TEMPR")) && myDataRecord.GetString(myDataRecord.GetOrdinal("TEMPR")) != "-1")
				{
					visit.TEMPR = myDataRecord.GetString(myDataRecord.GetOrdinal("TEMPR"));
				}
				break;
			case "ob_kent":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("OB_KENT")))
				{
					visit.OB_KENT = myDataRecord.GetInt32(myDataRecord.GetOrdinal("OB_KENT"));
				}
				break;
			case "kentdesc":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("KENTDESC")))
				{
					visit.KentDesc = myDataRecord.GetString(myDataRecord.GetOrdinal("KENTDESC"));
				}
				break;
			case "comments":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("COMMENTS")))
				{
					visit.COMMENTS = myDataRecord.GetString(myDataRecord.GetOrdinal("COMMENTS"));
				}
				break;
			case "time":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("TIME")) && myDataRecord.GetDateTime(myDataRecord.GetOrdinal("TIME")).ToShortDateString() != Convert.ToDateTime("01/01/1900").ToShortDateString())
				{
					visit.TIME = myDataRecord.GetDateTime(myDataRecord.GetOrdinal("TIME"));
				}
				break;
			case "clinic_cod":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("CLINIC_COD")))
				{
					visit.CLINIC_COD = myDataRecord.GetString(myDataRecord.GetOrdinal("CLINIC_COD"));
				}
				break;
			case "audio_path":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Audio_Path")))
				{
					visit.Audio_Path = myDataRecord.GetString(myDataRecord.GetOrdinal("Audio_Path"));
				}
				break;
			case "pic_path":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Pic_Path")))
				{
					visit.Pic_Path = myDataRecord.GetString(myDataRecord.GetOrdinal("Pic_Path"));
				}
				break;
			case "video_path":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("Video_Path")))
				{
					visit.Video_Path = myDataRecord.GetString(myDataRecord.GetOrdinal("Video_Path"));
				}
				break;
			case "paymentmodeid":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PaymentModeId")))
				{
					visit.PaymentModeId = myDataRecord.GetInt32(myDataRecord.GetOrdinal("PaymentModeId"));
				}
				break;
			case "paymentmodedesc":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PaymentModeDesc")))
				{
					visit.PaymentModeDesc = myDataRecord.GetString(myDataRecord.GetOrdinal("PaymentModeDesc"));
				}
				break;
			case "paidamount":
				if (!myDataRecord.IsDBNull(myDataRecord.GetOrdinal("PaidAmount")))
				{
					visit.PaidAmount = Convert.ToInt32(myDataRecord.GetValue(myDataRecord.GetOrdinal("PaidAmount")));
				}
				break;
			}
		}
		return visit;
	}
}
