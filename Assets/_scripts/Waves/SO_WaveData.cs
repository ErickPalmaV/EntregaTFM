using UnityEngine;

[CreateAssetMenu(fileName = "NuevaOleada", menuName = "Datos/Oleada")]
public class SO_WaveData : ScriptableObject
{
    [System.Serializable]
    public class EnemigoEnOleada
    {
        public GameObject enemyPrefab;
        public int cantidad = 1;
    }

    public EnemigoEnOleada[] enemigos;
    public float tiempoAntesDeComenzar = 0f;

}


