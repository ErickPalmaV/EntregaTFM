using _scripts.Player;
using _scripts.Systems;
using UnityEngine;

public class Item : MonoBehaviour, IPickable
{
    [SerializeField]
    protected SO_Item item;
    [SerializeField]
    protected SO_GameManager gameManager;

    private void Start()
    {
        OnInit();
    }

    private void OnInit()
    {
        GetComponentInChildren<MeshFilter>().mesh = item.PrefabItem.GetComponent<MeshFilter>().sharedMesh;
        GetComponentInChildren<Renderer>().material.color = item.ColorItem;
    }

    public virtual bool CanPick()
    {
        return false;
    }

    public virtual void Pick()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Main player))
        {
            if (CanPick())
            {
                Pick();
            }
        }
    }

}
