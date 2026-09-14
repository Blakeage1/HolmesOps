using System.Collections;
using UnityEngine;

public class Level3HordeMonitor : MonoBehaviour
{
    [SerializeField] private GameObject enemyGroup;
    [SerializeField] private OneWayLiftController liftToUnlock;
    [SerializeField] private float checkInterval = 0.25f;

    private Enemy[] enemies;
    private Zombie[] zombies;

    private IEnumerator Start()
    {
        if (enemyGroup == null || liftToUnlock == null)
        {
            Debug.LogError("Level3HordeMonitor is missing a reference.");
            yield break;
        }

        // Include inactive enemies because the reveal sequence may activate them.
        enemies = enemyGroup.GetComponentsInChildren<Enemy>(true);
        zombies = enemyGroup.GetComponentsInChildren<Zombie>(true);

        if (enemies.Length == 0 && zombies.Length == 0)
        {
            Debug.LogError("No Enemy or Zombie components found in the Level 3 horde.");
            yield break;
        }

        while (!AllEnemiesDefeated())
            yield return new WaitForSeconds(checkInterval);

        Debug.Log("Level 3 horde defeated.");
        liftToUnlock.Unlock();
    }

    private bool AllEnemiesDefeated()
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