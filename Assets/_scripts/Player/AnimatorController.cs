using UnityEngine;

public class AnimatorController : MonoBehaviour
{
    [SerializeField]Animator animator;
    [SerializeField] Transform characterRotationTransform;
    // public void Movement(Vector2 direction)  
    // {
    //     if ( Mathf.Abs(direction.x) >= 0.5 &&  Mathf.Abs(direction.y) >= 0.5 )
    //     {
    //         if (direction.x > 0)
    //         {
    //             direction.x = 1;
    //         }
    //         else
    //         {
    //             direction.x = -1;
    //         }
    //
    //         if (direction.y > 0)
    //         {
    //             direction.y = 1;
    //         }
    //         else
    //         {
    //             direction.y = -1;
    //         }
    //     }
    //     animator.SetFloat("X", direction.x);
    //     animator.SetFloat("Z", direction.y);
    // }
    public void Movement(Vector2 direction)  
    {
        Quaternion Rotation = characterRotationTransform.rotation;
        Vector3 eulerAngles = Rotation.eulerAngles;
        float eulerAnglesY = (eulerAngles.y % 360 + 360) % 360;
        eulerAnglesY -= 45;
        Rotation.eulerAngles = new Vector3(Rotation.eulerAngles.x, eulerAnglesY, Rotation.eulerAngles.z);
        Vector3 relativeDirection = Quaternion.Inverse(Rotation) * new Vector3(direction.x, 0, direction.y);
        if (relativeDirection.magnitude > 1)
        {
            relativeDirection.Normalize();
        }
        Debug.Log(relativeDirection);
        // Envía los componentes X y Z del vector transformado al animator
        animator.SetFloat("X", relativeDirection.x);
        animator.SetFloat("Z", relativeDirection.z);
    }
    public void Dahs()
    {
        animator.SetTrigger("Dash");
    }
}
