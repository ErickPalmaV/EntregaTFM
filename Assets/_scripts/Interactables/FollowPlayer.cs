using UnityEngine;

public class FollowPlayer : MonoBehaviour
{

    [SerializeField]
    private SO_GameManager gameManager;
    private Transform target; 

    private void Start()
    {
        if(gameManager.player!=null)
        target = gameManager.GetPlayerPosition();
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.forward = new Vector3(direction.x, 0, direction.z);
        }
    }
}
