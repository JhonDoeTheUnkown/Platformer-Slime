using UnityEngine;

public class GoalManager : MonoBehaviour
{
    public static GoalManager singelton;
    public int holyWaterNeeded; 
    public int holyWaterCollected;
    public bool canEnter; 
    void Awake()
    {
        singelton = this; 
    }

    public void CollectHolyWater()
    {
        holyWaterCollected++;
        if(holyWaterCollected >= holyWaterNeeded)
        {
            canEnter = true; 
        }
    }

}
