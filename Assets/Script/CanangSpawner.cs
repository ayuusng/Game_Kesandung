using UnityEngine;

public class CanangSpawner : MonoBehaviour
{
    public GameObject[] patterns;

    void Start()
    {
        int randomIndex = Random.Range(0, patterns.Length);

        Debug.Log(gameObject.name + " memilih : " + patterns[randomIndex].name);

        Instantiate(
            patterns[randomIndex],
            transform.position,
            Quaternion.identity
        );
    }
}