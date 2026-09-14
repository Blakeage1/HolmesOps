using System.Collections;
using UnityEngine;

public class ElevatorEnemyGate : MonoBehaviour
{
    public GameObject enemyGroup;
    public RocketElevatorController elevator;
    public int floorNumber = 1;

    private Enemy[] enemies;
    private Zombie[] zombies;

    private IEnumerator Start()
    {
        if (enemyGroup == null || elevator == null)
        {
            Debug.LogError("Assign Enemy Group and Elevator.", this);
            yield break;
        }

        // Include zombies that start inactive.
        enemies = enemyGroup.GetComponentsInChildren<Enemy>(true);
        zombies = enemyGroup.GetComponentsInChildren<Zombie>(true);

        if (enemies.Length == 0 && zombies.Length == 0)
        {
            Debug.LogError("No enemies found in Enemy Group.", this);
            yield break;
        }

        while (!AllDefeated())
            yield return new WaitForSeconds(0.25f);

        if (elevator.UnlockFromFloor(floorNumber))
            Debug.Log("Platform cleared — elevator unlocked.", this);
        else
            Debug.LogWarning("Elevator could not unlock. Check Floor Number.", this);
    }

    private bool AllDefeated()
    {
        foreach (Enemy enemy in enemies)
        {
            if (enemy != null && !enemy.IsDead())
                return false;
        }

        foreach (Zombie zombie in zombies)
        {
            if (zombie != null && !zombie.IsDead())
                return false;
        }

        return true;
    }
}