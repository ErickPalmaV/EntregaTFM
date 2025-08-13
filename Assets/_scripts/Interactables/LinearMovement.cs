using System.Collections;
using UnityEngine;

public class LinearMovement : MonoBehaviour
{
    [SerializeField] private Vector3 finalPosition;
    [SerializeField] private float speed;

    private void Awake()
    {
        finalPosition += transform.position;
    }

    private IEnumerator MoveEnu()
    {
        while (transform.position != finalPosition)
        {
            transform.position = Vector3.MoveTowards(transform.position, finalPosition, Time.deltaTime * speed);
            yield return null;
        }
    }

    public void Move()
    {
        StartCoroutine(MoveEnu());
    }

}
