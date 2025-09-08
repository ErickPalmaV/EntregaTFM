using System.Collections;
using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    private bool yaActivada = false;
    [SerializeField] private GameObject[] puertas;
    [SerializeField] private Light[] luces;

    [Header("Colores de luces")]
    [SerializeField] private Color colorNormal = Color.green;
    [SerializeField] private Color colorCombate = Color.red;


    private void OnTriggerEnter(Collider other)
    {
        if (yaActivada || !other.CompareTag("Player")) return;

        WaveManager waveManager = GetComponent<WaveManager>();

        StartCoroutine(CerrarPuertasConDelay(0.2f));

        foreach (var luz in luces)
        {
            luz.color = colorCombate;
        }

        if (waveManager != null)
        {
            waveManager.OnCombatFinished.AddListener(AbrirPuertas);
            waveManager.IniciarCombate();
        }
        else { return; }

        yaActivada = true;
    }

    private IEnumerator CerrarPuertasConDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        foreach (var puerta in puertas)
        {
            puerta.SetActive(true);
        }
    }

    public void AbrirPuertas()
    {
        foreach (var puerta in puertas)
        {
            puerta.SetActive(false);
        }
        foreach (var luz in luces)
        {
            luz.color = colorNormal;
        }
        Debug.Log("Sala despejada.");
    }



}
