using UnityEngine;

public class Collectable : Item
{

    public override bool CanPick()
    {
        return true;
    }

    public override void Pick()
    {
        Debug.Log("collectable picked");
        base.Pick();
        gameManager.CollectableCollected(item);

    }

}
