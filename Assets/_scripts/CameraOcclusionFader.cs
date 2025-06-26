using UnityEngine;
using System.Collections.Generic;
using System.Linq; // <-- ¡MUY IMPORTANTE! Necesitamos esto para ordenar los resultados.

public class CameraOcclusionFader : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Arrastra aquí el objeto del Jugador.")]
    [SerializeField] private Transform playerTarget;

    [Header("Configuración de Detección")]
    [Tooltip("La capa de los objetos que se volverán transparentes.")]
    [SerializeField] private LayerMask occlusionLayer;

    [Tooltip("El radio de la esfera de detección. Aumenta esto si los objetos no se transparentan cuando deberían.")]
    [SerializeField] private float sphereCastRadius = 0.5f;

    [Tooltip("Desplazamiento vertical del objetivo para apuntar al torso del jugador, no a sus pies.")]
    [SerializeField] private Vector3 targetOffset = new Vector3(0, 1f, 0);

    [Header("Configuración de Fundido")]
    [Tooltip("El nivel de transparencia. 0 es invisible, 1 es opaco.")]
    [Range(0.0f, 1.0f)]
    [SerializeField] private float fadeAlpha = 0.3f;

    [Tooltip("La velocidad con la que los objetos se desvanecen y aparecen.")]
    [SerializeField] private float fadeSpeed = 8f;

    // Diccionario para guardar los objetos que están siendo desvanecidos.
    private Dictionary<Renderer, Material[]> fadedObjects = new Dictionary<Renderer, Material[]>();

    private Camera mainCamera;
    private Vector3 cameraPosition;
    private Vector3 targetPosition;

    void Start()
    {
        mainCamera = this.GetComponent<Camera>();
        if (playerTarget == null)
        {
            Debug.LogError("El objetivo del jugador (PlayerTarget) no ha sido asignado en el Inspector.", this);
            this.enabled = false;
        }
    }

    void LateUpdate()
    {
        
        List<Renderer> previouslyFadedObjects = new List<Renderer>(fadedObjects.Keys);
        List<Renderer> currentFrameOccluders = new List<Renderer>();

        cameraPosition = mainCamera.transform.position;
        targetPosition = playerTarget.position + targetOffset;
        Vector3 direction = targetPosition - cameraPosition;
        float distance = direction.magnitude;

        RaycastHit[] hits = Physics.SphereCastAll(cameraPosition, sphereCastRadius, direction.normalized, distance, occlusionLayer | (1 << playerTarget.gameObject.layer));

        // *** LA MAGIA ESTÁ AQUÍ ***
        // 1. Ordenamos los impactos por distancia, del más cercano al más lejano.
        IOrderedEnumerable<RaycastHit> sortedHits = hits.OrderBy(h => h.distance);

        // 2. Recorremos los impactos ordenados.
        foreach (RaycastHit hit in sortedHits)
        {
            // 3. Si el impacto es el jugador (o un hijo del jugador, como un arma), nos detenemos.
            //    Ya no nos importa nada que esté más lejos que él.
            if (hit.transform.IsChildOf(playerTarget))
            {
                break;
            }

            // Si no es el jugador, es un oclusor. Lo procesamos.
            Renderer hitRenderer = hit.collider.GetComponent<Renderer>();
            if (hitRenderer != null && ((1 << hitRenderer.gameObject.layer) & occlusionLayer) != 0)
            {
                currentFrameOccluders.Add(hitRenderer);
            }
        }

        // Hacer transparentes los oclusores de este frame
        foreach (Renderer occluder in currentFrameOccluders)
        {
            if (!fadedObjects.ContainsKey(occluder))
            {
                fadedObjects.Add(occluder, occluder.materials);
                Material[] newMaterials = new Material[occluder.materials.Length];
                for (int i = 0; i < newMaterials.Length; i++)
                {
                    newMaterials[i] = new Material(occluder.materials[i]);
                }
                occluder.materials = newMaterials;
            }
            FadeMaterials(occluder, true);
        }

        // Restaurar los que ya no ocluyen
        foreach (Renderer rendererToUnfade in previouslyFadedObjects)
        {
            if (!currentFrameOccluders.Contains(rendererToUnfade))
            {
                FadeMaterials(rendererToUnfade, false);

                if (rendererToUnfade.materials.Length > 0 && Mathf.Approximately(rendererToUnfade.materials[0].color.a, 1.0f))
                {
                    rendererToUnfade.materials = fadedObjects[rendererToUnfade];
                    fadedObjects.Remove(rendererToUnfade);
                }
            }
        }
    }

    private void FadeMaterials(Renderer renderer, bool fadeOut)
    {
        float targetAlpha = fadeOut ? fadeAlpha : 1.0f;
        foreach (Material mat in renderer.materials)
        {
            Color currentColor = mat.color;
            float newAlpha = Mathf.Lerp(currentColor.a, targetAlpha, Time.deltaTime * fadeSpeed);
            mat.color = new Color(currentColor.r, currentColor.g, currentColor.b, newAlpha);
        }
    }
    
    // El Gizmo sigue siendo útil para ver el radio de tu SphereCast.
    private void OnDrawGizmos()
    {
        if (Application.isPlaying && mainCamera != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 direction = targetPosition - cameraPosition;
            Gizmos.DrawWireSphere(cameraPosition + direction.normalized * 0.1f, sphereCastRadius);
            Gizmos.DrawWireSphere(targetPosition, sphereCastRadius);
        }
    }
}