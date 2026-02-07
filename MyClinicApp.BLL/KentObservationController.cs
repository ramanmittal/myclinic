using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.BLL;

internal class KentObservationController
{
	public static KentObservation GetObservation(int KentId)
	{
		return KentObservationDB.GetItem(KentId);
	}

	public static KentObservationCollection GetObservations()
	{
		return KentObservationDB.GetList();
	}
}
