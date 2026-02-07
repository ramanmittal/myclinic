using System;

namespace MyClinicApp.BO;

public class Medicine
{
	public int MedId { get; set; }

	public string MedCode { get; set; }

	public string MedName { get; set; }

	public string MedType { get; set; }

	public decimal Price { get; set; }

	public decimal Quantity { get; set; }

	public string Company { get; set; }

	public bool DeActTag { get; set; }

	public DateTime DeActDate { get; set; }
}
