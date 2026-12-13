using UnityEngine;

public class GameAsset : MonoBehaviour
{
    private static GameAsset _i;

    public static GameAsset i {
        get {
            if (_i == null)
                _i = (Instantiate(Resources.Load("GameAsset")) as GameObject).GetComponent<GameAsset>();

            return _i;
        }
    }

    [Header ("Vehicle Status")]
    public Sprite OnPatrol;
    public Sprite Standby;
    public Sprite OnRoute;
    public Sprite OnScene;

    [Header ("Vehicle Type")]
    public Sprite PoliceCar;
    public Sprite PoliceVan;
    public Sprite PoliceHelicopter;
    public Sprite MedicalCar;
    public Sprite Ambulance;
    public Sprite MedicalHelicopter;
    public Sprite FireTruck;
    public Sprite FiremanHelicopter;

    [Header ("Incident Type")]
    public Sprite Police;
    public Sprite Medical;
    public Sprite Fire;
}
