using _scripts.Player;
using _scripts.Systems;
using UnityEngine;
using UnityEngine.Rendering;

public class Item : MonoBehaviour, IPickable
{
    [SerializeField]
    protected SO_Item item;
    [SerializeField]
    protected SO_GameManager gameManager;
    private float intensityEmissive = 10f;

    private void Start()
    {
        OnInit();
    }

    private void OnInit()
    {
        //GetComponentInChildren<MeshFilter>().mesh = item.PrefabItem.GetComponent<MeshFilter>() ? item.PrefabItem.GetComponent<MeshFilter>().sharedMesh:item.PrefabItem.GetComponentInChildren<MeshFilter>().sharedMesh;
        if(item.PrefabItem.GetComponent<MeshFilter>())GetComponentInChildren<MeshFilter>().mesh = item.PrefabItem.GetComponent<MeshFilter>().sharedMesh;
        Renderer rend = GetComponentInChildren<Renderer>();
        rend.material.SetColor("_Emissive_Color", item.ColorItem*intensityEmissive);
        rend.material.SetColor("_BaseColor", item.ColorItem);
        rend.material.EnableKeyword("_EMISSION");
    }

    public virtual bool CanPick()
    {
        return false;
    }

    public virtual void Pick()
    {
        Destroy(gameObject);
    }

    protected void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Main player))
        {
            Debug.Log("collectable triggered");
            Debug.Log(other.gameObject.GetInstanceID());
            Debug.Log(other.gameObject.GetInstanceID());
            if (CanPick())
            {
                Pick();
            }
        }
    }
}
