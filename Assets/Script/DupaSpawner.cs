using UnityEngine;

public class DupaSpawner : MonoBehaviour
{
    public GameObject dupaPrefab;

    private GameObject currentDupa;

    public void SpawnDupa()
    {
        if (currentDupa != null)
        {
            Destroy(currentDupa);
        }

        currentDupa = Instantiate(
            dupaPrefab,
            transform.position,
            transform.rotation,
            transform
        );

        currentDupa.transform.localPosition = Vector3.zero;
    }

    public void RemoveDupa()
    {
        if (currentDupa != null)
        {
            Destroy(currentDupa);
            currentDupa = null;
        }
    }
}