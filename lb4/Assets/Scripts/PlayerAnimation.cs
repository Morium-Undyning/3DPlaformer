using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    private PlayerEntity player;
    private int MaxHP;

    private int IndexLayer;
    void Start()
    {
        player = GetComponent<PlayerEntity>();
        animator = GetComponent<Animator>();
        IndexLayer = animator.GetLayerIndex("LowHPLayer");
        MaxHP = player.PublicMaxHP;
    }
    void Layers()
    {
        if (player.PublicHP/MaxHP > 0.3f)
        {
            animator.SetLayerWeight(IndexLayer,0);
        }
        else
        {
            animator.SetLayerWeight(IndexLayer,1);
        }
    }
    void AnimationController()
    {

        animator.SetBool("IsJump",!player.publicisGrounded);

        float mov1 = Mathf.Abs(player.moving[0]);
        float mov2 = Mathf.Abs(player.moving[1]);
        if (mov1 > mov2)
        {
            animator.SetFloat("Speed", mov1);
        }
        else
        {
            animator.SetFloat("Speed", mov2);
        }
        Layers();
    }

    // Update is called once per frame
    void Update()
    {
        AnimationController();
    }
}
