using Mono.Cecil.Cil;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Datos de oleadas")]
    public SO_WaveData[] oleadas;
    public Transform[] puntosDeSpawn;

    [Header("Eventos")]
    public UnityEngine.Events.UnityEvent OnCombatFinished;

    private int oleadaActual = 0;
    [SerializeField]
    private bool combateActivo = false;
    private float tiempoMaximo = 120f;
    private float tiempoTranscurrido;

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
        tiempoTranscurrido = 0f;

        yield return new WaitForSeconds(1f);

        while (GameObject.FindGameObjectsWithTag("Enemy").Length > 0)// && combateActivo)
        {
            yield return null;
            tiempoTranscurrido += Time.deltaTime;

            if (GameObject.FindGameObjectsWithTag("Enemy").Length == 1)
            {
                if (tiempoTranscurrido > tiempoMaximo)
                {
                    Debug.LogWarning("Tiempo maximo alcanzado, finalizando combate. Ultimo enemigo bugueado.");
                    Destroy(GameObject.FindGameObjectsWithTag("Enemy")[0]);
                    FinDelCombate(); 
                    yield break;
                }
            }
        }

        oleadaActual++;
        IniciarOleada(oleadaActual);
    }

    private void FinDelCombate()
    {
        combateActivo = false;
        Debug.Log("Fin del combate en sala: " + gameObject.name);
        SoundManager.Instance.PlayHeal();
        OnCombatFinished?.Invoke();
        // Espacio para futuro codigo de puertas o drops
    }


}
