using UnityEngine;


public enum TypeItem
{
    None,
    Coin,
    Collectable,
    Weapon,
    Health,
    Explosive

}


[CreateAssetMenu(fileName ="SO_Item", menuName = "Scriptable Objects/SO_Item")]
public class SO_Item : ScriptableObject
{


    [SerializeField]
    private string nameItem;
    
    [SerializeField]
    [TextArea(3,8)]
    private string descriptionItem;
    [SerializeField]
    private int valueItem;
    [SerializeField]
    private Sprite spriteItem;
    [SerializeField]
    private GameObject prefabItem;
    [SerializeField]
    private Color colorItem;

    [SerializeField]
    private TypeItem typeItem;

    public string NameItem { get => nameItem; set => nameItem = value; }
    public string DescriptionItem { get => descriptionItem; set => descriptionItem = value; }
    public int ValueItem { get => valueItem; set => valueItem = value; }
    public Sprite SpriteItem { get => spriteItem; set => spriteItem = value; }
    public GameObject PrefabItem { get => prefabItem; set => prefabItem = value; }
    public Color ColorItem { get => colorItem; set => colorItem = value; }
    public TypeItem TypeItem { get => typeItem; set => typeItem = value; }
}
