using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    private bool yaActivada = false;


    private void OnTriggerEnter(Collider other)
    {
        if (yaActivada || !other.CompareTag("Player")) return;

        WaveManager waveManager = GetComponent<WaveManager>();

        if (waveManager != null)
        {
            waveManager.IniciarCombate();
        }
        else { return; }

        yaActivada = true;
    }



}
