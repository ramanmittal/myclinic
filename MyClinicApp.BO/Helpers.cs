using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Management;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace MyClinicApp.BO;

internal class Helpers
{
	public static string ConnectionString = "";

	public static string Caption = "My Clinic App";

	public static string Medicine_GetItem = "usp_Medlist_GetItem";

	public static string Medicine_Getlist = "usp_Medlist_Getlist";

	public static string Medicine_GetlistWithCode = "usp_Medlist_GetlistWithCode";

	public static string Medicine_Getlist_All = "usp_Medlist_Getlist_All";

	public static string Medicine_Insert = "usp_Medlist_Insert";

	public static string Medicine_Update = "usp_Medlist_Update";

	public static string Medicine_Update_Qty = "usp_Medlist_Update_Qty";

	public static string Medicine_Delete = "usp_Medlist_Delete";

	public static string Medicine_Search = "usp_Medlist_Search";

	public static string Patient_GetItem = "usp_Patient_GetItem";

	public static string Patient_Getlist = "usp_Patient_Getlist";

	public static string Patient_Search = "usp_Patient_Search";

	public static string Patient_Getlist_All = "usp_Patient_Getlist_All";

	public static string Patient_Insert = "Execute usp_Patient_Insert";

	public static string Patient_Update = "usp_Patient_Update";

	public static string Patient_Delete = "usp_Patient_Delete";

	public static string Patient_NewID = "usp_Patient_NewID";

	public static string Chambers_GetItem = "usp_Chambers_GetItem";

	public static string Chambers_Getlist = "usp_Chambers_Getlist";

	public static string Chambers_Insert = "usp_Chambers_Insert";

	public static string Chambers_Update = "usp_Chambers_Update";

	public static string Chambers_Delete = "usp_Chambers_Delete";

	public static string Chambers_Search = "usp_Chambers_Search";

	public static string PaymentMode_GetItem = "usp_PaymentMode_GetItem";

	public static string PaymentMode_Getlist = "usp_PaymentMode_Getlist";

	public static string PaymentMode_Insert = "usp_PaymentMode_Insert";

	public static string PaymentMode_Update = "usp_PaymentMode_Update";

	public static string PaymentMode_Delete = "usp_PaymentMode_Delete";

	public static string PaymentMode_Search = "usp_PaymentMode_Search";

	public static string Misc_GetItem = "usp_Misc_GetItem";

	public static string Misc_Getlist = "usp_Misc_Getlist";

	public static string Misc_Search = "usp_Misc_Search";

	public static string Misc_Update = "usp_Misc_Update";

	public static string PrescriptionperVisit_GetItem = "usp_PrescriptionperVisit_GetItem";

	public static string PrescriptionperVisit_GetAllVisits = "usp_PrescriptionperVisit_GetAllVisits";

	public static string PrescriptionperVisit_Getlist = "usp_PrescriptionperVisit_Getlist";

	public static string PrescriptionperVisit_Insert = "Execute usp_PrescriptionperVisit_Insert";

	public static string PrescriptionperVisit_Update = "Execute usp_PrescriptionperVisit_Update";

	public static string PrescriptionperVisit_Delete = "Execute usp_PrescriptionperVisit_Delete";

	public static string PrescriptionperVisit_DeleteAllMedForVisit = "usp_PrescriptionperVisit_DeleteAllMedForVisit";

	public static string PrescriptionperVisitChanges_GetItem = "usp_PrescriptionperVisitChanges_GetItem";

	public static string PrescriptionperVisitChanges_GetAllVisits = "usp_PrescriptionperVisitChanges_GetAllVisits";

	public static string PrescriptionperVisitChanges_Getlist = "usp_PrescriptionperVisitChanges_Getlist";

	public static string PrescriptionperVisitChanges_Insert = "Execute usp_PrescriptionperVisitChanges_Insert";

	public static string PrescriptionperVisitChanges_Update = "Execute usp_PrescriptionperVisitChanges_Update";

	public static string PrescriptionperVisitChanges_Delete = "Execute usp_PrescriptionperVisitChanges_Delete";

	public static string PrescriptionName_GetItem = "usp_PrescriptionName_GetItem";

	public static string PrescriptionName_Getlist = "usp_PrescriptionName_Getlist";

	public static string PrescriptionName_Insert = "Execute usp_PrescriptionName_Insert";

	public static string PrescriptionName_Update = "Execute usp_PrescriptionName_Update";

	public static string PrescriptionName_Delete = "Execute usp_PrescriptionName_Delete";

	public static string Visit_GetItem = "usp_Visit_GetItem";

	public static string Visit_GetlastVisit = "usp_Visit_GetLastVisit";

	public static string Visit_Getlist_All = "usp_Visit_Getlist_All";

	public static string Visit_Insert = "Execute usp_Visit_Insert";

	public static string Visit_DailyReport = "usp_Rpt_Visit_Count_Fee";

	public static string Visit_DailyDetailsVisits = "usp_Rpt_Visit_Daily_Visits";

	public static string Visit_DailyDetailsName = "usp_Rpt_Visit_Daily_Name";

	public static string Visit_Yearly_Accounting = "usp_Rpt_Yearly_Accounting";

	public static string Visit_Yearly_PayMode_Accounting = "usp_Rpt_Yearly_PayMode_Accounting";

	public static string Visit_UpdatePaymentDetails = "usp_Visit_Update_Payment";

	public static string Visit_Total_Balance = "usp_Visit_Total_Balance";

	public static string VisitChanges_GetItem = "usp_VisitChanges_GetItem";

	public static string VisitChanges_GetlastVisit = "usp_VisitChanges_GetLastVisit";

	public static string VisitChanges_Getlist_All = "usp_VisitChanges_Getlist_All";

	public static string VisitChanges_Insert = "Execute usp_VisitChanges_Insert";

	public static string VisitChanges_Update = "usp_VisitChanges_Update";

	public static string KentObservation_GetItem = "usp_KentObservation_GetItem";

	public static string KentObservation_Getlist = "usp_KentObservation_Getlist";

	public static string KentObservationKey = "KentDesc";

	public static string KentObservationValue = "KentId";

	public static string PatDiagnosis_GetItem = "usp_PatDiagnosis_GetItem";

	public static string PatDiagnosis_Getlist = "usp_PatDiagnosis_Getlist";

	public static string PatDiagnosis_Insert = "Execute usp_PatDiagnosis_Insert";

	public static string PatDiagnosis_Update = "Execute usp_PatDiagnosis_Update";

	public static string VisitDiagnosis_GetItem = "usp_VisitDiagnosis_GetItem";

	public static string VisitDiagnosis_Getlist = "usp_VisitDiagnosis_Getlist";

	public static string VisitDiagnosis_Insert = "Execute usp_VisitDiagnosis_Insert";

	public static string VisitDiagnosis_Update = "Execute usp_VisitDiagnosis_Update";

	public static string DiagnosisName_GetItem = "usp_DiagnosisName_GetItem";

	public static string DiagnosisName_Getlist = "usp_DiagnosisName_Getlist";

	public static string Holiday_GetItem = "usp_Holiday_GetItem";

	public static string Holiday_Getlist = "usp_Holiday_Getlist";

	public static string Holiday_Insert = "Execute usp_Holiday_Insert";

	public static string Holiday_Update = "Execute usp_Holiday_Update";

	public static string Holiday_Delete = "Execute usp_Holiday_Delete";

	public static string Holiday_Search = "usp_Holiday_Search";

	public static string Holiday_GetDay = "usp_Holiday_GetDay";

	public static string Certificate_GetLastOne = "usp_Certificate_GetLastOne";

	public static string Certificate_Getlist = "usp_Certificate_Getlist";

	public static string Certificate_GetItem = "usp_Certificate_GetItem";

	public static string Certificate_Insert = "Execute usp_Certificate_Insert";

	public static string Certificate_Update = "Execute usp_Certificate_Update";

	public static string PatientBill_GetLastOne = "usp_PatientBill_GetLastOne";

	public static string PatientBill_Getlist = "usp_PatientBill_Getlist";

	public static string PatientBill_GetItem = "usp_PatientBill_GetItem";

	public static string PatientBill_Insert = "Execute usp_PatientBill_Insert";

	public static string PatientBill_GetLastBillNo = "usp_PatientBill_GetLastBillNo";

	private static string streamToPrint;

	public static Dictionary<string, string> GetMedicineTypes()
	{
		return GetEnumMembers(typeof(MedicineType));
	}

	public static Dictionary<string, string> GetDietTypes()
	{
		return GetEnumMembers(typeof(DietType));
	}

	public static Dictionary<string, string> GetPatientStatus()
	{
		return GetEnumMembers(typeof(PatientStatus));
	}

	public static Dictionary<string, string> GetPrintingOptions()
	{
		return GetEnumMembers(typeof(PrintingOptions));
	}

	private static Dictionary<string, string> GetEnumMembers(Type theType)
	{
		Dictionary<string, string> dItem = new Dictionary<string, string>();
		FieldInfo[] myEnumFields = theType.GetFields();
		FieldInfo[] array = myEnumFields;
		foreach (FieldInfo myField in array)
		{
			if (!myField.IsSpecialName && myField.Name.ToLower() != "none")
			{
				object value = Enum.Parse(theType, myField.Name);
				dItem.Add(myField.Name, Convert.ToInt32(value).ToString());
			}
		}
		return dItem;
	}

	public static string CreateConstitution(string History)
	{
		string Const = string.Empty;
		bool begin = false;
		if (History != null)
		{
			foreach (char ConsChar in History)
			{
				if (ConsChar == '*' && !begin)
				{
					begin = true;
				}
				else if (ConsChar == '*' && begin)
				{
					begin = false;
					Const += Environment.NewLine;
				}
				if (begin && ConsChar != '*')
				{
					Const += ConsChar;
				}
			}
		}
		return Const;
	}

	public static object ValidateValues(object value)
	{
		if (value == null)
		{
			return DBNull.Value;
		}
		if (value.GetType().Name == "String")
		{
			if (Convert.ToString(value) == string.Empty)
			{
				return DBNull.Value;
			}
			return value;
		}
		if (value.GetType().Name == "DateTime")
		{
			if (Convert.ToString(value) == "01/01/1900")
			{
				return DBNull.Value;
			}
			return value;
		}
		if (value.GetType().Name == "Int32")
		{
			if (Convert.ToInt32(value) == -1)
			{
				return DBNull.Value;
			}
			return value;
		}
		if (value.GetType().Name == "Integer")
		{
			if (Convert.ToString(value) == string.Empty)
			{
				return DBNull.Value;
			}
			return value;
		}
		return value;
	}

	public static void ErrorHandler(Exception excep)
	{
		MessageBox.Show("Technical detail:" + excep.Message + Environment.NewLine + "Stack Trace: " + excep.StackTrace, Caption, MessageBoxButtons.OK);
	}

	public static string ToTitleCase(string Value)
	{
		string NewValue = Value.ToUpper();
		if (Value.Length > 1)
		{
			NewValue = Value.Substring(0, 1).ToUpper() + Value.Substring(1).ToLower();
		}
		return NewValue;
	}

	public static string CalculateAge(DateTime date1, DateTime date2)
	{
		int age = date2.Year - date1.Year;
		string Agewithmonth = string.Empty;
		if (date2.Month < date1.Month || (date2.Month == date1.Month && date2.Day < date1.Day))
		{
			age--;
		}
		Agewithmonth = age.ToString();
		age = ((date2.Month >= date1.Month) ? (date2.Month - date1.Month) : (12 + (date2.Month - date1.Month)));
		if (date2.Day < date1.Day)
		{
			age--;
		}
		if (age > 0)
		{
			Agewithmonth = Agewithmonth + "." + age;
		}
		return Agewithmonth;
	}

	public static bool ValidateDate(object value)
	{
		bool valid = true;
		string CurrentFormat = Application.CurrentCulture.DateTimeFormat.ShortDatePattern.Replace("/", Application.CurrentCulture.DateTimeFormat.DateSeparator);
		DateTime Test;
		return DateTime.TryParseExact(value.ToString(), CurrentFormat, null, DateTimeStyles.None, out Test);
	}

	public static void printText(string TexttoPrint)
	{
		try
		{
			PrintDialog printDlg = new PrintDialog();
			PrintDocument printDoc = new PrintDocument();
			printDoc.DocumentName = "Print Document";
			printDlg.Document = printDoc;
			streamToPrint = TexttoPrint;
			printDlg.AllowSelection = true;
			printDlg.AllowSomePages = true;
			printDoc.PrintPage += pd_PrintPage;
			if (printDlg.ShowDialog() == DialogResult.OK)
			{
				printDoc.Print();
			}
		}
		catch (Exception excep)
		{
			ErrorHandler(excep);
		}
	}

	private static void pd_PrintPage(object sender, PrintPageEventArgs ev)
	{
		float yPos = 0f;
		float leftMargin = ev.MarginBounds.Left;
		float topMargin = ev.MarginBounds.Top;
		string line = null;
		Font printFont = new Font("Arial", 10f);
		yPos = topMargin;
		line = streamToPrint;
		ev.Graphics.DrawString(line, printFont, Brushes.Black, leftMargin, yPos, new StringFormat());
	}

	public static string PullSysSett()
	{
		try
		{
			StringBuilder builder = new StringBuilder();
			StringBuilder builders = new StringBuilder();
			string query = "SELECT * FROM Win32_BIOS";
			ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);
			foreach (ManagementObject item in searcher.Get())
			{
				object obj = item["Manufacturer"];
				builders.Append(Convert.ToString(obj));
				builders.Append(':');
				obj = item["SerialNumber"];
				builder.Append(Convert.ToString(obj));
				if (Convert.ToString(obj) != string.Empty)
				{
					break;
				}
			}
			query = "SELECT * FROM Win32_DiskDrive";
			builder.Append("::");
			searcher = new ManagementObjectSearcher(query);
			foreach (ManagementObject item in searcher.Get())
			{
				object obj = item["Manufacturer"];
				builders.Append(Convert.ToString(obj));
				builders.Append(':');
				obj = item["SerialNumber"];
				builder.Append(Convert.ToString(obj));
				if (Convert.ToString(obj) != string.Empty)
				{
					break;
				}
			}
			return builder.ToString();
		}
		catch (Exception excep)
		{
			ErrorHandler(excep);
			return string.Empty;
		}
	}

	public static string Encrypt(string clearText)
	{
		string EncryptionKey = "MAKV2SPBNI99212";
		byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
		using (Aes encryptor = Aes.Create())
		{
			Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[13]
			{
				73, 118, 97, 110, 32, 77, 101, 100, 118, 101,
				100, 101, 118
			});
			encryptor.Key = pdb.GetBytes(32);
			encryptor.IV = pdb.GetBytes(16);
			using MemoryStream ms = new MemoryStream();
			using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
			{
				cs.Write(clearBytes, 0, clearBytes.Length);
				cs.Close();
			}
			clearText = Convert.ToBase64String(ms.ToArray());
		}
		return clearText;
	}

	public static string Decrypt(string cipherText)
	{
		string EncryptionKey = "MAKV2SPBNI99212";
		byte[] cipherBytes = Convert.FromBase64String(cipherText);
		using (Aes encryptor = Aes.Create())
		{
			Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[13]
			{
				73, 118, 97, 110, 32, 77, 101, 100, 118, 101,
				100, 101, 118
			});
			encryptor.Key = pdb.GetBytes(32);
			encryptor.IV = pdb.GetBytes(16);
			using MemoryStream ms = new MemoryStream();
			using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
			{
				cs.Write(cipherBytes, 0, cipherBytes.Length);
				cs.Close();
			}
			cipherText = Encoding.Unicode.GetString(ms.ToArray());
		}
		return cipherText;
	}
}
