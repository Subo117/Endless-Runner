using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float collisionCooldown = 1f;
    [SerializeField] int speedDecrement = -2;

    float cooldownTImer = 0f;
    string hitString = "Hit";
    ChunkGenerator chunkGenerator;

    void Start()
    {
        chunkGenerator = FindFirstObjectByType<ChunkGenerator>();
    }
    private void Update()
    {
        cooldownTImer += Time.deltaTime;
    }
    void OnCollisionEnter(Collision collision)
    {
        if (cooldownTImer < collisionCooldown) return;
        chunkGenerator.ChangeMoveSpeed(speedDecrement);
        animator.SetTrigger(hitString);
        cooldownTImer = 0;

    }
}
