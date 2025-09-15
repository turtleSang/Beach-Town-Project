using UnityEngine;

public class AnimationController : MonoBehaviour
{
    private Animator animator;
    [SerializeField]
    private int idIdle = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        
        animator.SetInteger("Idle_Id", idIdle);
    }

    // Update is called once per frame
    void Update()
    {
        float normalTime = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
        Debug.Log(normalTime);


    }
}
