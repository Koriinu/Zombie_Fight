using UnityEngine;

[CreateAssetMenu(fileName = "GameDatabase", menuName = "ScriptableObjects/GameDatabase")]
public class GameDatabase : ScriptableObject
{
    int Health;

    public int GetHealth()
    {
        return Health;
    }

    public void SetHealth(int value)
    {
        Health = value;

        // Make sure Health can't be below 0
        if (Health < 0)
        {
            Health = 0;
        }

        // Make sure Health doesn't exceed a maximum value, e.g., 100
        if (Health > 100)
        {
            Health = 100;
        }
    }

    public void ResetHealth()
    {
        Health = 100;
    }
}
