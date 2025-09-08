using _scripts.Player;
using _scripts.Systems;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class Item : MonoBehaviour, IPickable
{
    [SerializeField]
    protected SO_Item item;
    [SerializeField]
    protected SO_GameManager gameManager;
    private float intensityEmissive = 10f;
    [SerializeField]
    private float speedRotation;
    private bool hasPicked=false;

    [SerializeField]
    protected bool isUnlimit;

    private void Start()
    {
        OnInit();
    }

    private void Update()
    {
        transform.Rotate(Vector3.up* 90f * Time.deltaTime * speedRotation);
    }

    private void OnInit()
    {
        GetComponentInChildren<MeshFilter>().mesh = item.PrefabItem.GetComponent<MeshFilter>() ? item.PrefabItem.GetComponent<MeshFilter>().sharedMesh:item.PrefabItem.GetComponentInChildren<MeshFilter>().sharedMesh;
        //Explosives or weapons...
        if (item.TypeItem == TypeItem.Weapon || item.TypeItem == TypeItem.Explosive)
        {
            GetComponentInChildren<MeshFilter>().gameObject.transform.localScale = Vector3.one*7.5f;
        }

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
        if (!isUnlimit)
        {
            Destroy(gameObject);
            hasPicked = true;
        }
    }


    protected void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Main player) && !hasPicked)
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
