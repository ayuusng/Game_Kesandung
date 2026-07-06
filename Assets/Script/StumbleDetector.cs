using UnityEngine;

public class StumbleDetector : MonoBehaviour
{
    private ObstacleDetector obstacleDetector;

    private void Start()
    {
        obstacleDetector = GetComponentInParent<ObstacleDetector>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            obstacleDetector.Stumble();
        }
    }
}