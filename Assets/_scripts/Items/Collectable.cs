using UnityEngine;

public class Collectable : Item
{

    public override bool CanPick()
    {
        return true;
    }

    public override void Pick()
    {
        base.Pick();
        gameManager.CollectableCollected(item);

    }

}
