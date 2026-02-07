using System;
using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class CertificateController
{
	public static Certificate GetCertificate(int CertificateId)
	{
		return CertificateDB.GetItem(CertificateId);
	}

	public static CertificateCollection GetCertificates(int PatId)
	{
		return CertificateDB.GetList(PatId);
	}

	public static Certificate GetLastCertificate(int PatId)
	{
		Certificate certificateDetails = new Certificate();
		return CertificateDB.GetLastCertificate(PatId);
	}

	public static int Insert(int PatId, string CertificateFor, string CertificateType, DateTime IssueDate, DateTime LastCertDate, string Title, string FirstName, string LastName, string F_H_D_S_Name, string Class, string DiseaseName, DateTime TreatmentFrom, DateTime TreatmentTo, DateTime PatFitnessDate)
	{
		Certificate CertificateDetails = new Certificate();
		CertificateDetails.PatId = PatId;
		CertificateDetails.CertificateFor = CertificateFor;
		CertificateDetails.CertificateType = CertificateType;
		CertificateDetails.IssueDate = IssueDate;
		CertificateDetails.LastCertDate = LastCertDate;
		CertificateDetails.Title = Title;
		CertificateDetails.FirstName = FirstName;
		CertificateDetails.LastName = LastName;
		CertificateDetails.F_H_D_S_Name = F_H_D_S_Name;
		CertificateDetails.Class = Class;
		CertificateDetails.DiseaseName = DiseaseName;
		CertificateDetails.TreatmentFrom = TreatmentFrom;
		CertificateDetails.TreatmentTo = TreatmentTo;
		CertificateDetails.PatFitnessDate = PatFitnessDate;
		return CertificateDB.Insert(CertificateDetails);
	}

	public static bool Update(int PatId, string CertificateFor, string CertificateType, DateTime IssueDate, DateTime LastCertDate, string Title, string FirstName, string LastName, string F_H_D_S_Name, string Class, string DiseaseName, DateTime TreatmentFrom, DateTime TreatmentTo, DateTime PatFitnessDate)
	{
		Certificate CertificateDetails = new Certificate();
		CertificateDetails.PatId = PatId;
		CertificateDetails.CertificateFor = CertificateFor;
		CertificateDetails.CertificateType = CertificateType;
		CertificateDetails.IssueDate = IssueDate;
		CertificateDetails.LastCertDate = LastCertDate;
		CertificateDetails.Title = Title;
		CertificateDetails.FirstName = FirstName;
		CertificateDetails.LastName = LastName;
		CertificateDetails.F_H_D_S_Name = F_H_D_S_Name;
		CertificateDetails.Class = Class;
		CertificateDetails.DiseaseName = DiseaseName;
		CertificateDetails.TreatmentFrom = TreatmentFrom;
		CertificateDetails.TreatmentTo = TreatmentTo;
		CertificateDetails.PatFitnessDate = PatFitnessDate;
		return CertificateDB.Update(CertificateDetails);
	}
}
