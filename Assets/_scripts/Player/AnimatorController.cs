using UnityEngine;

public class AnimatorController : MonoBehaviour
{
    [SerializeField]Animator animator;
    public void Movement(Vector2 direction)  
    {
        if ( Mathf.Abs(direction.x) >= 0.5 &&  Mathf.Abs(direction.y) >= 0.5 )
        {
            if (direction.x > 0)
            {
                direction.x = 1;
            }
            else
            {
                direction.x = -1;
            }

            if (direction.y > 0)
            {
                direction.y = 1;
            }
            else
            {
                direction.y = -1;
            }
        }
        animator.SetFloat("X", direction.x);
        animator.SetFloat("Z", direction.y);
    }

    public void Dahs()
    {
        animator.SetTrigger("Dash");
    }
}
