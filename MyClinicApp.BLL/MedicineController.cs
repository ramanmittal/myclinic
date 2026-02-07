using System;
using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class MedicineController
{
	public static Medicine GetMedicine(int MedId)
	{
		return MedicineDB.GetItem(MedId);
	}

	public static MedicineCollection GetMedicine(bool GetAll)
	{
		if (GetAll)
		{
			return MedicineDB.GetListAll();
		}
		return MedicineDB.GetList();
	}

	public static MedicineCollection GetMedicineWithCode()
	{
		return MedicineDB.GetListWithCode();
	}

	public static MedicineCollection GetMedicine(string MedCode, string MedDesc, string Company)
	{
		Medicine medDetails = new Medicine();
		medDetails.MedCode = MedCode;
		medDetails.MedName = MedDesc;
		medDetails.Company = Company;
		return MedicineDB.GetList(medDetails);
	}

	public static int Insert(string Code, string Name, string Type, decimal Price, int Quantity, string Company)
	{
		Medicine medDetails = new Medicine();
		medDetails.MedCode = Code;
		medDetails.MedName = Name;
		medDetails.MedType = Type;
		medDetails.Price = Price;
		medDetails.Quantity = Quantity;
		medDetails.Company = Company;
		medDetails.DeActTag = false;
		medDetails.DeActDate = Convert.ToDateTime("01/01/1900");
		return MedicineDB.Insert(medDetails);
	}

	public static bool Update(int Id, string Code, string Name, string Type, decimal Price, int Quantity, string Company, bool DeActTag, DateTime DeActDate)
	{
		Medicine medDetails = new Medicine();
		medDetails.MedId = Id;
		medDetails.MedCode = Code;
		medDetails.MedName = Name;
		medDetails.MedType = Type;
		medDetails.Price = Price;
		medDetails.Quantity = Quantity;
		medDetails.Company = Company;
		medDetails.DeActTag = DeActTag;
		medDetails.DeActDate = DeActDate;
		return MedicineDB.Update(medDetails);
	}

	public static bool Update_Qty(string MedId, string Quantity)
	{
		return MedicineDB.UpdateQty(MedId, Quantity);
	}

	public static bool Delete(int MedId)
	{
		return MedicineDB.Delete(MedId);
	}
}
