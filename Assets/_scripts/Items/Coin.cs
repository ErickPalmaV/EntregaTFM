using UnityEngine;

public class Coin : Item
{

    public override bool CanPick()
    {
        return true;

    }


    public override void Pick()
    {
        base.Pick();
        gameManager.CoinCollected();
        SoundManager.Instance.PlayCoinSound();
    }



}
