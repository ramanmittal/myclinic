using System;
using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class PatientController
{
	public static Patient GetPatient(int PatId)
	{
		return PatientDB.GetItem(PatId);
	}

	public static PatientCollection GetPatient(bool GetAll)
	{
		if (GetAll)
		{
			return PatientDB.GetList();
		}
		return PatientDB.GetList();
	}

	public static PatientCollection SearchPatient(string Name, string Address, string Phone, string ChamberId, string PatientStatus)
	{
		return PatientDB.SearchPatient(Name, Address, Phone, ChamberId, PatientStatus);
	}

	public static PatientCollection GetPatient(string PatCode, string ChamberInfo, string First_Name, string Last_Name, string Address)
	{
		Patient patDetails = new Patient();
		patDetails.PatCode = PatCode;
		patDetails.ChamberInfo = ChamberInfo;
		patDetails.First_Name = First_Name;
		patDetails.Last_Name = Last_Name;
		patDetails.Address_1 = Address;
		return PatientDB.GetList(patDetails);
	}

	public static int Insert(string PatCode, string ChamberInfo, DateTime EntryDate, string Gender, DateTime DoB, int Age, string First_Name, string Last_Name, string Address_1, string Address_2, string Address_3, string Address_4, string Address_5, string Allergies, string Allergies1, string Phone, string email, string PatHistory, string Diagnosis1, string Diagnosis2, string Diet, string Occupation, string CompanyName, string Designation, DateTime NextDt, string ProfilePic, bool DeActTag, DateTime DeActDate)
	{
		Patient patientDetails = new Patient();
		patientDetails.PatCode = PatCode;
		patientDetails.ChamberInfo = ChamberInfo;
		patientDetails.EntryDate = EntryDate;
		patientDetails.Gender = Gender;
		patientDetails.DoB = DoB;
		patientDetails.Age = Age;
		patientDetails.First_Name = First_Name;
		patientDetails.Last_Name = Last_Name;
		patientDetails.Address_1 = Address_1;
		patientDetails.Address_2 = Address_2;
		patientDetails.Address_3 = Address_3;
		patientDetails.Address_4 = Address_4;
		patientDetails.Address_5 = Address_5;
		patientDetails.Allergies = Allergies;
		patientDetails.Allergies1 = Allergies1;
		patientDetails.Phone = Phone;
		patientDetails.email = email;
		patientDetails.PatHistory = PatHistory;
		patientDetails.Diagnosis1 = Diagnosis1;
		patientDetails.Diagnosis2 = Diagnosis2;
		patientDetails.Diet = Diet;
		patientDetails.Occupation = Occupation;
		patientDetails.CompanyName = CompanyName;
		patientDetails.Designation = Designation;
		patientDetails.NextDt = NextDt;
		patientDetails.ProfilePic = ProfilePic;
		patientDetails.DeActTag = DeActTag;
		patientDetails.DeActDate = DeActDate;
		return PatientDB.Insert(patientDetails);
	}

	public static bool Update(int PatientId, string PatCode, string ChamberInfo, DateTime EntryDate, string Gender, DateTime DoB, int Age, string First_Name, string Last_Name, string Address_1, string Address_2, string Address_3, string Address_4, string Address_5, string Allergies, string Allergies1, string Phone, string email, string PatHistory, string Diagnosis1, string Diagnosis2, string Diet, string Occupation, string CompanyName, string Designation, DateTime NextDt, string ProfilePic, bool DeActTag, DateTime DeActDate)
	{
		Patient patientDetails = new Patient();
		patientDetails.PatCode = PatCode;
		patientDetails.ChamberInfo = ChamberInfo;
		patientDetails.EntryDate = EntryDate;
		patientDetails.Gender = Gender;
		patientDetails.DoB = DoB;
		patientDetails.Age = Age;
		patientDetails.First_Name = First_Name;
		patientDetails.Last_Name = Last_Name;
		patientDetails.Address_1 = Address_1;
		patientDetails.Address_2 = Address_2;
		patientDetails.Address_3 = Address_3;
		patientDetails.Address_4 = Address_4;
		patientDetails.Address_5 = Address_5;
		patientDetails.Allergies = Allergies;
		patientDetails.Allergies1 = Allergies1;
		patientDetails.Phone = Phone;
		patientDetails.email = email;
		patientDetails.PatHistory = PatHistory;
		patientDetails.Diagnosis1 = Diagnosis1;
		patientDetails.Diagnosis2 = Diagnosis2;
		patientDetails.Diet = Diet;
		patientDetails.Occupation = Occupation;
		patientDetails.CompanyName = CompanyName;
		patientDetails.Designation = Designation;
		patientDetails.NextDt = NextDt;
		patientDetails.ProfilePic = ProfilePic;
		patientDetails.DeActTag = DeActTag;
		patientDetails.DeActDate = DeActDate;
		patientDetails.PatId = PatientId;
		return PatientDB.Update(patientDetails);
	}

	public static bool Update(Patient patientDetails)
	{
		return PatientDB.Update(patientDetails);
	}

	public static bool Delete(int PatId)
	{
		return PatientDB.Delete(PatId);
	}
}
