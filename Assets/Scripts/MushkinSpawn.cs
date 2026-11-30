using UnityEngine;

public class MushkinSpawn : MonoBehaviour
{

    public Animator animator;

    private MushkinAI enemyAI;

    private void Awake()
    {
        enemyAI = GetComponent<MushkinAI>();
    }

    private void Start()
    {
        if (enemyAI != null)
            enemyAI.enabled = false;

        animator.Play("Enemy_Spawn");
    }

    public void FinishSpawn()
    {
        if (enemyAI != null)
            enemyAI.enabled = true;
    }
}
