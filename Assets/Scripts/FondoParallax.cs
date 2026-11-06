using UnityEngine;

public class FondoParallax : MonoBehaviour
{
    public Transform player;
    public float parallaxFactor = 0.1f;
    public Camera targetCamera;
    public int tilesInLoop = 2;

    private static readonly int OffsetProperty = Shader.PropertyToID("_Offset");
    private Material myMaterial;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer loopSpriteRenderer;
    private Vector4 offset;
    private float previousPlayerX;
    private float previousCameraX;

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("Asigna el Transform del jugador en FondoParallax.", this);
            enabled = false;
            return;
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("FondoParallax requiere un SpriteRenderer en el mismo objeto.", this);
            enabled = false;
            return;
        }

        targetCamera = targetCamera != null ? targetCamera : Camera.main;
        if (targetCamera == null)
        {
            Debug.LogError("Asigna la cámara que sigue al jugador en FondoParallax.", this);
        }
        else
        {
            previousCameraX = targetCamera.transform.position.x;
        }

        myMaterial = spriteRenderer.material;
        offset = myMaterial.GetVector(OffsetProperty);
        previousPlayerX = player.position.x;
    }

    void LateUpdate()
    {
        if (targetCamera == null)
            return;

        // Obtener el desplazamiento de la cámara
        float cameraDeltaX =
            targetCamera.transform.position.x - previousCameraX;

        previousCameraX = targetCamera.transform.position.x;

        // Calcular el ancho del sprite en unidades del mundo
        float spriteWidth = spriteRenderer.bounds.size.x;

        if (spriteWidth > 0f)
        {
            // Normalizar el desplazamiento UV
            offset.x += (cameraDeltaX * parallaxFactor) / spriteWidth;

            myMaterial.SetVector(OffsetProperty, offset);
        }

        // Reposicionar los sprites
        if (!Mathf.Approximately(cameraDeltaX, 0f))
        {
            RepositionOffscreenTiles(cameraDeltaX);
        }
    }

    private void RepositionOffscreenTiles(float cameraDeltaX)
    {
        float cameraHalfWidth =
            targetCamera.orthographicSize * targetCamera.aspect;

        float cameraLeft =
            targetCamera.transform.position.x - cameraHalfWidth;

        float cameraRight =
            targetCamera.transform.position.x + cameraHalfWidth;

        int tileCount = Mathf.Max(2, tilesInLoop);

        RepositionTile(
            spriteRenderer,
            cameraDeltaX,
            cameraLeft,
            cameraRight,
            tileCount
        );

        if (loopSpriteRenderer != null)
        {
            RepositionTile(
                loopSpriteRenderer,
                cameraDeltaX,
                cameraLeft,
                cameraRight,
                tileCount
            );
        }
    }

    private static void RepositionTile(
        SpriteRenderer tile,
        float cameraDeltaX,
        float cameraLeft,
        float cameraRight,
        int tileCount)
    {
        float loopDistance = tile.bounds.size.x * tileCount;
        if (loopDistance <= 0f)
        {
            return;
        }

        Vector3 position = tile.transform.position;
        if (cameraDeltaX > 0f)
        {
            if (tile.bounds.max.x < cameraLeft)
            {
                float distanceToCamera = cameraLeft - tile.bounds.max.x;
                float loops = Mathf.Floor(distanceToCamera / loopDistance) + 1f;
                position.x += loopDistance * loops;
                tile.transform.position = position;
            }
        }
        else if (tile.bounds.min.x > cameraRight)
        {
            float distanceToCamera = tile.bounds.min.x - cameraRight;
            float loops = Mathf.Floor(distanceToCamera / loopDistance) + 1f;
            position.x -= loopDistance * loops;
            tile.transform.position = position;
        }
    }
}
