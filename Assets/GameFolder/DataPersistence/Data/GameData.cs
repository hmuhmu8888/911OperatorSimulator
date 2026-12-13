using UnityEngine;

[System.Serializable]
public class GameData
{
    public float cash;
    public int reputation;
    public int resolved;
    public int unresolve;
    public int day;
    public Vector3 unitPosition;

    public GameData()
    {
        this.cash = 500;
        this.reputation = 0;
        this.resolved = 0;
        this.unresolve = 0;
        this.day = 0;
    }
}
