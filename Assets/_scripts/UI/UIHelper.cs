using _scripts.Player;
using TMPro;
using UnityEngine;

public class UIHelper : MonoBehaviour
{
    [SerializeField] private GameObject label;
    [SerializeField] private TMP_Text helper;
    [SerializeField] private string text;
    [SerializeField] private float interactionRadius;
    private SphereCollider sphereCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnInit();
    }

    private void OnInit()
    {
        label.gameObject.SetActive(false);
        sphereCollider = GetComponent<SphereCollider>();
        helper.text = text;
        sphereCollider.radius = interactionRadius;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Main player))
        {
            label.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Main player))
        {
            label.gameObject.SetActive(false);
        }
    }

}
