using UnityEngine;

public class GroundManager : MonoBehaviour
{
    public Transform player;
    public Transform[] grounds;

    public float tileLength = 166.9f;

    void Update()
    {
        Transform firstGround = grounds[0];

        if (player.position.z > firstGround.position.z + tileLength)
        {
            MoveFirstGroundToBack();
        }
    }

    void MoveFirstGroundToBack()
    {
        Transform first = grounds[0];
        Transform last = grounds[grounds.Length - 1];

        first.position = new Vector3(
            first.position.x,
            first.position.y,
            last.position.z + tileLength
        );

        //-------------------------------------------------
        // RESET CANANG
        //-------------------------------------------------
        CanangCollect[] canangs = first.GetComponentsInChildren<CanangCollect>(true);

        foreach (CanangCollect canang in canangs)
        {
            canang.ResetCanang();
        }

        //-------------------------------------------------
        // RESPAWN OBSTACLE
        //-------------------------------------------------
        ObstacleSpawner[] obstacleSpawners = first.GetComponentsInChildren<ObstacleSpawner>(true);

        foreach (ObstacleSpawner spawner in obstacleSpawners)
        {
            spawner.SpawnObstacle();
        }

        //-------------------------------------------------
        // DUPA (HANYA SATU YANG MUNCUL)
        //-------------------------------------------------
        DupaSpawner[] dupaSpawners = first.GetComponentsInChildren<DupaSpawner>(true);

        foreach (DupaSpawner spawner in dupaSpawners)
        {
            spawner.RemoveDupa();
        }

        if (dupaSpawners.Length > 0)
        {
            int randomIndex = Random.Range(0, dupaSpawners.Length);
            dupaSpawners[randomIndex].SpawnDupa();
        }

        //-------------------------------------------------
        // Geser urutan Ground
        //-------------------------------------------------
        for (int i = 0; i < grounds.Length - 1; i++)
        {
            grounds[i] = grounds[i + 1];
        }

        grounds[grounds.Length - 1] = first;
    }
}