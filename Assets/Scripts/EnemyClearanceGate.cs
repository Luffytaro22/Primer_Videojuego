using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemyClearanceGate : MonoBehaviour
{
    [SerializeField] private Enemy1[] requiredEnemies;
    [SerializeField] private UnityEngine.Tilemaps.Tilemap gateTilemap;
    [SerializeField] private Vector3Int[] gateCells;
    [SerializeField] private BoxCollider2D gateCollider;

    private readonly HashSet<Enemy1> livingEnemies = new HashSet<Enemy1>();
    private TilemapCollider2D tilemapCollider;
    private CompositeCollider2D compositeCollider;
    private bool isOpen;

    private void Start()
    {
        tilemapCollider = gateTilemap != null ? gateTilemap.GetComponent<TilemapCollider2D>() : null;
        compositeCollider = gateTilemap != null ? gateTilemap.GetComponent<CompositeCollider2D>() : null;

        if (requiredEnemies == null || requiredEnemies.Length == 0 ||
            gateTilemap == null || gateCells == null || gateCells.Length == 0 ||
            tilemapCollider == null || compositeCollider == null || gateCollider == null)
        {
            Debug.LogError("EnemyClearanceGate requiere enemigos, celdas y colliders del tilemap.", this);
            enabled = false;
            return;
        }

        foreach (Vector3Int cell in gateCells)
        {
            if (gateTilemap.GetTile(cell) == null)
            {
                Debug.LogError($"EnemyClearanceGate no encuentra una celda cerrada en {cell}.", this);
                enabled = false;
                return;
            }
        }

        foreach (Enemy1 enemy in requiredEnemies)
        {
            if (enemy == null)
            {
                Debug.LogError("EnemyClearanceGate tiene una referencia de enemigo vacía.", this);
                enabled = false;
                return;
            }

            if (!enemy.IsDefeated && livingEnemies.Add(enemy))
            {
                enemy.Defeated += OnEnemyDefeated;
            }
        }

        if (livingEnemies.Count == 0)
        {
            OpenGate();
        }
    }

    private void OnDestroy()
    {
        foreach (Enemy1 enemy in livingEnemies)
        {
            if (enemy != null)
            {
                enemy.Defeated -= OnEnemyDefeated;
            }
        }
    }

    private void OnEnemyDefeated(Enemy1 enemy)
    {
        if (!livingEnemies.Remove(enemy))
        {
            return;
        }

        enemy.Defeated -= OnEnemyDefeated;
        if (livingEnemies.Count == 0)
        {
            OpenGate();
        }
    }

    private void OpenGate()
    {
        if (isOpen)
        {
            return;
        }

        isOpen = true;
        gateTilemap.SetTiles(gateCells, new TileBase[gateCells.Length]);
        gateCollider.enabled = false;
        tilemapCollider.ProcessTilemapChanges();
        Physics2D.SyncTransforms();
        compositeCollider.GenerateGeometry();
    }
}
