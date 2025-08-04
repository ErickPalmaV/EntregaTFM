using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public SO_WaveData[] oleadas;
    public Transform[] puntosDeSpawn;

    private int oleadaActual = 0;
    private bool combateActivo = false;

    public void IniciarCombate() 
    {
        if (combateActivo) return;
        combateActivo=true;
        IniciarOleada(oleadaActual);
    }

    public void IniciarOleada(int index)
    {
        if (index >= oleadas.Length)
        {
            FinDelCombate();
            return;
        }
        
        SO_WaveData oleada = oleadas[index];
        StartCoroutine(SpawnOleada(oleada));

    }

    private System.Collections.IEnumerator SpawnOleada(SO_WaveData oleada)
    {
        yield return new WaitForSeconds(oleada.tiempoAntesDeComenzar);

        foreach (var enemigo in oleada.enemigos)
        {
            for (int i = 0; i < enemigo.cantidad; i++)
            {
                Transform punto = puntosDeSpawn[Random.Range(0, puntosDeSpawn.Length)];
                Instantiate(enemigo.enemyPrefab, punto.position, Quaternion.identity);
            }
        }
        StartCoroutine(EsperarFinOleada());
    }

    private System.Collections.IEnumerator EsperarFinOleada()
    {
        yield return new WaitForSeconds(1f);

        while (GameObject.FindGameObjectsWithTag("Enemy").Length > 0)
        {
            yield return null;
        }

        oleadaActual++;
        IniciarOleada(oleadaActual);
    }

    private void FinDelCombate()
    {
        combateActivo = false;
        // Espacio para futuro codigo de puertas o drops
    }

}
