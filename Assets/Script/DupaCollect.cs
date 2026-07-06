using UnityEngine;

public class DupaCollect : MonoBehaviour
{
    private bool collected = false;

    public float slowScale = 0.5f;
    public float duration = 2f;

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            collected = true;

            SlowMotionManager.Instance.ActivateSlowMotion(slowScale, duration);

            Destroy(gameObject);
        }
    }
}