using System.Collections;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("씬 참조")]
    [SerializeField] private Inventory_Manager _inventory;
    [SerializeField] private Player_Survival _survival;
    [SerializeField] private Collider _ground;
    [SerializeField] private BoxCollider _workbenchCollider;

    [Header("아이템 프리팹")]
    [SerializeField] private Field_Item _coinPrefab;
    [SerializeField] private Field_Item _diamondPrefab;
    [SerializeField] private Field_Item _bootsPrefab;
    [SerializeField] private Field_Item _heartPrefab;

    [Header("생성 위치")]
    [SerializeField, Min(0f)] private float _edgeMargin = 0.3f;
    [SerializeField, Min(0.01f)] private float _itemRadius = 0.25f;
    [SerializeField, Min(1f)] private float _spawnRange = 4f;
    [SerializeField, Min(0f)] private float _spawnHeight = 0.5f;

    private IEnumerator Start()
    {
        
        for (int i = 0; i < 3; i++)
            Try_Spawn(_coinPrefab);

        for (int i = 0; i < 4; i++)
            Try_Spawn(_diamondPrefab);

        Try_Spawn(_heartPrefab);  

        while (_survival.Is_Running)
        {
            yield return new WaitForSeconds(Random.Range(3f, 5f));

            if (_survival.Is_Running)
                Try_Spawn(Pick_Random_Prefab());
        }
    }

    private Field_Item Pick_Random_Prefab()
    {
        int roll = Random.Range(0, 100);

        if (roll < 45) return _coinPrefab;
        if (roll < 90) return _diamondPrefab;
        if (roll < 95) return _bootsPrefab;
        return _heartPrefab;
    }

    private void Try_Spawn(Field_Item prefab)
    {
        Bounds bounds = _ground.bounds;
        Bounds bench = _workbenchCollider.bounds;

        float minX = Mathf.Max(bounds.min.x + _edgeMargin, bench.center.x - _spawnRange);
        float maxX = Mathf.Min(bounds.max.x - _edgeMargin, bench.center.x + _spawnRange);
        float minZ = Mathf.Max(bounds.min.z + _edgeMargin, bench.center.z - _spawnRange);
        float maxZ = Mathf.Min(bounds.max.z - _edgeMargin, bench.center.z + _spawnRange);

        for (int attempt = 0; attempt < 20; attempt++)
        {
            float x = Random.Range(minX, maxX);
            float z = Random.Range(minZ, maxZ);


            bool overlapsWorkbench = x >= bench.min.x - _itemRadius && x <= bench.max.x + _itemRadius && z >= bench.min.z - _itemRadius && z <= bench.max.z + _itemRadius;

            if (overlapsWorkbench)
                continue;

            Vector3 origin = new Vector3(x, bounds.max.y + 1f, z);
            Ray ray = new Ray(origin, Vector3.down);

            if (!_ground.Raycast(ray, out RaycastHit hit, bounds.size.y + 2f))
                continue;

            Vector3 position = hit.point + Vector3.up * _spawnHeight;

            if (Physics.CheckSphere(position, _itemRadius, Physics.AllLayers, QueryTriggerInteraction.Collide))
                continue;

            Field_Item item = Instantiate(prefab, position, prefab.transform.rotation);
            item.Initialize(_inventory, _survival);
            return;
        }
    }
}