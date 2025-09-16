using UnityEngine;

public class camera_controler : MonoBehaviour
{
    [Header("Follow")]
    public float offsetX = 3f;     // quanto a câmera fica à frente do player
    public float offsetY = 0f;
    public float followSpeed = 5f; // 4–8 dá um resultado suave

    [Header("Limites do cenário (em coordenadas de mundo)")]
    public float limitedLeft = 0f;
    public float limitedRight = 100f;
    public float limitedDown = 0f;
    public float limitedUp = 2f;

    private Transform player;

    void Start()
    {
        var p = FindAnyObjectByType<player_comtroller>();
        if (p != null) player = p.transform;
        else Debug.LogWarning("camera_controler: player_comtroller não encontrado.");
    }

    // Seguir sempre no LateUpdate para evitar tremidas
    void LateUpdate()
    {
        if (player == null) return;

        // Posição desejada com offset
        float alvoX = player.position.x + offsetX;
        float alvoY = player.position.y + offsetY;

        // Limita para cobrir todo o mapa (ajuste estes valores conforme o fim do cenário)
        alvoX = Mathf.Clamp(alvoX, limitedLeft, limitedRight);
        alvoY = Mathf.Clamp(alvoY, limitedDown, limitedUp);

        Vector3 destino = new Vector3(alvoX, alvoY, transform.position.z);

        // Suavização independente de FPS
        transform.position = Vector3.Lerp(transform.position, destino, Time.deltaTime * followSpeed);
    }
}
