using System.Collections.Generic;
using UnityEngine;

public class CrystalFactory : MonoBehaviour
{
    [SerializeField] private CrystalPrefabData[] crystalPrefabs;
    [SerializeField] private Transform crystalContainer;

    private Dictionary<CrystalType, CrystalBase> prefabDictionary = new Dictionary<CrystalType, CrystalBase>();

    private void Awake()
    {
        foreach (var data in crystalPrefabs)
        {
            if (data.prefab != null)
            {
                prefabDictionary[data.type] = data.prefab;
            }
        }
    }

    public ICrystal CreateCrystal(CrystalType type, int x, int y)
    {
        if (!prefabDictionary.ContainsKey(type))
        {
            return null;
        }

        var prefab = prefabDictionary[type];
        var crystalInstance = Instantiate(prefab, crystalContainer);

        if (crystalInstance == null)
        {
            return null;
        }

        crystalInstance.Initialize(x, y);
        crystalInstance.name = $"{type}_Crystal_{x}_{y}";

        return crystalInstance;
    }

    public CrystalType GetRandomCrystalType()
    {
        if (prefabDictionary.Count == 0)
        {
            return CrystalType.Red;
        }

        int randomIndex = UnityEngine.Random.Range(0, prefabDictionary.Count);
        int currentIndex = 0;

        foreach (var kvp in prefabDictionary)
        {
            if (currentIndex == randomIndex)
                return kvp.Key;
            currentIndex++;
        }

        return CrystalType.Red;
    }

    public CrystalPrefabData[] GetCrystalPrefabs()
    {
        return crystalPrefabs;
    }
}