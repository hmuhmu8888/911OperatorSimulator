using UnityEngine;
using System.Collections.Generic;

public enum VehicleStatus
{
	OnPatrol, Standby, OnRoute, OnScene
}
public enum UnitType
{
    Police, Medical, Fire
}
public enum VehicleType
{
    PoliceCar, PoliceVan, PoliceHelicopter,   MedicalCar, Ambulance, MedicalHelicopter,   FireTruck, FiremanHelicopter
}

public class GameAssetControl : MonoBehaviour
{

    public static Sprite GetVehicleStatusSprite(VehicleStatus vehicleStatus)
    {
        switch (vehicleStatus)
        {
            default:
            case VehicleStatus.OnPatrol:        return GameAsset.i.OnPatrol;
            case VehicleStatus.Standby:         return GameAsset.i.Standby;
            case VehicleStatus.OnRoute:         return GameAsset.i.OnRoute;
            case VehicleStatus.OnScene:         return GameAsset.i.OnScene;
        }
    }

    public static Sprite GetVehicleTypeSprite(VehicleType vehicleType)
    {
        switch (vehicleType)
        {
            default:
            case VehicleType.PoliceCar:             return GameAsset.i.PoliceCar;
            case VehicleType.PoliceVan:             return GameAsset.i.PoliceVan;
            case VehicleType.PoliceHelicopter:      return GameAsset.i.PoliceHelicopter;
            case VehicleType.MedicalCar:            return GameAsset.i.MedicalCar;
            case VehicleType.Ambulance:             return GameAsset.i.Ambulance;
            case VehicleType.MedicalHelicopter:     return GameAsset.i.MedicalHelicopter;
            case VehicleType.FireTruck:             return GameAsset.i.FireTruck;
            case VehicleType.FiremanHelicopter:     return GameAsset.i.FiremanHelicopter;
        }
    }

    public static int GetVehicleTypeCost(VehicleType vehicleType)
    {
        switch (vehicleType)
        {
            default:
            case VehicleType.PoliceCar:             return 1500;
            case VehicleType.PoliceVan:             return 2500;
            case VehicleType.PoliceHelicopter:      return 8000;
            case VehicleType.MedicalCar:            return 1800;
            case VehicleType.Ambulance:             return 3000;
            case VehicleType.MedicalHelicopter:     return 9000;
            case VehicleType.FireTruck:             return 4000;
            case VehicleType.FiremanHelicopter:     return 9000;
        }
    }

    // Heli nhanh nhất, Truck PickTruck Car Bike 6-7-8-9-10
    public static int GetVehicleSpeed(VehicleType vehicleType)
    {
        switch (vehicleType)
        {
            default:
            case VehicleType.PoliceCar:             return 1;
            case VehicleType.PoliceVan:             return 2;
            case VehicleType.PoliceHelicopter:      return 7;
            case VehicleType.MedicalCar:            return 1;
            case VehicleType.Ambulance:             return 4;
            case VehicleType.MedicalHelicopter:     return 7;
            case VehicleType.FireTruck:             return 4;
            case VehicleType.FiremanHelicopter:     return 7;
        }
    }

    // Truck và Car xử lý nhanh nhất, PickTruck Heli Bike 6-7-8-9-10
    public static int GetTimeResolve(VehicleType vehicleType)
    {
        switch (vehicleType)
        {
            default:
            case VehicleType.PoliceCar:             return 4;
            case VehicleType.PoliceVan:             return 9;
            case VehicleType.PoliceHelicopter:      return 7;
            case VehicleType.MedicalCar:            return 6;
            case VehicleType.Ambulance:             return 4;
            case VehicleType.MedicalHelicopter:     return 9;
            case VehicleType.FireTruck:             return 4;
            case VehicleType.FiremanHelicopter:     return 10;
        }
    }

    public static Sprite GetAccidentIconSprite(UnitType unitType)
    {
        switch (unitType)
        {
            default:
            case UnitType.Police:       return GameAsset.i.Police;
            case UnitType.Medical:      return GameAsset.i.Medical;
            case UnitType.Fire:         return GameAsset.i.Fire;
        }
    }
}
