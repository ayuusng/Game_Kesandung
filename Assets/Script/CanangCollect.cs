using UnityEngine;

public class CanangCollect : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            collected = true;

            // Canang = 1 poin
            ScoreManager.Instance.AddPoint();

            gameObject.SetActive(false);
        }
    }

    public void ResetCanang()
    {
        collected = false;
        gameObject.SetActive(true);
    }
}