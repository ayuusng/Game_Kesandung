using UnityEngine;

public class BodyDetector : MonoBehaviour
{
    private ObstacleDetector obstacleDetector;

    void Start()
    {
        obstacleDetector = GetComponentInParent<ObstacleDetector>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            obstacleDetector.GameOver();
        }
    }
}