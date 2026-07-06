using UnityEngine;
using System.Collections;

public class ObstacleDetector : MonoBehaviour
{
    private Animator animator;
    private PlayerController playerController;

    private bool isStumbling = false;
    private bool isDead = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
    }

    // ================= STUMBLE =================

    public void Stumble()
    {
        if (isDead) return;
        if (isStumbling) return;

        StartCoroutine(StumbleRoutine());
    }

    IEnumerator StumbleRoutine()
    {
        isStumbling = true;

        animator.Play("Kesandung");

        float originalSpeed = playerController.forwardSpeed;

        playerController.forwardSpeed = originalSpeed * 0.4f;

        yield return new WaitForSeconds(0.8f);

        playerController.forwardSpeed = originalSpeed;

        animator.SetBool("IsRunning", true);

        isStumbling = false;
    }

    // ================= GAME OVER =================

    public void GameOver()
    {
        if (isDead) return;

        isDead = true;

        StopAllCoroutines();

        playerController.forwardSpeed = 0f;

        animator.Play("Lose");

        Debug.Log("GAME OVER");
    }
}