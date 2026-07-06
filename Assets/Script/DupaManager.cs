using UnityEngine;

public class DupaManager : MonoBehaviour
{
    void Start()
    {
        DupaSpawner[] spawners = FindObjectsOfType<DupaSpawner>();

        GroundManager groundManager = FindObjectOfType<GroundManager>();

        foreach (Transform ground in groundManager.grounds)
        {
            DupaSpawner[] groundSpawners = ground.GetComponentsInChildren<DupaSpawner>(true);

            if (groundSpawners.Length > 0)
            {
                int randomIndex = Random.Range(0, groundSpawners.Length);
                groundSpawners[randomIndex].SpawnDupa();
            }
        }
    }
}