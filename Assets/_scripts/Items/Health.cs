using UnityEngine;

public class Health : Item
{
    public override bool CanPick()
    {
        return true;

    }


    public override void Pick()
    {
        base.Pick();
        gameManager.CoinCollected();
    }


}
