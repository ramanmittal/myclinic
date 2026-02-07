using System;

namespace MyClinicApp.BO;

internal class Patient
{
	public int PatId { get; set; }

	public string PatCode { get; set; }

	public string ChamberInfo { get; set; }

	public DateTime EntryDate { get; set; }

	public string Gender { get; set; }

	public DateTime DoB { get; set; }

	public int Age { get; set; }

	public string First_Name { get; set; }

	public string Last_Name { get; set; }

	public string Address_1 { get; set; }

	public string Address_2 { get; set; }

	public string Address_3 { get; set; }

	public string Address_4 { get; set; }

	public string Address_5 { get; set; }

	public string Phone { get; set; }

	public string email { get; set; }

	public string Allergies { get; set; }

	public string Allergies1 { get; set; }

	public string PatHistory { get; set; }

	public string Diagnosis1 { get; set; }

	public string Diagnosis2 { get; set; }

	public string Diet { get; set; }

	public string Occupation { get; set; }

	public string CompanyName { get; set; }

	public string Designation { get; set; }

	public DateTime NextDt { get; set; }

	public string ProfilePic { get; set; }

	public bool DeActTag { get; set; }

	public DateTime DeActDate { get; set; }
}
