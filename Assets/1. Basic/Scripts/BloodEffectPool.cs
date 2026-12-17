using System.Collections.Generic;
using UnityEngine;

public class BloodEffectPool : MonoBehaviour
{
    public enum BloodEffectType
    {
        small = 0,
        large = 1
    }

    private List<BloodEffectController> bloodEffects = new();
    [SerializeField] private BloodEffectController bloodEffectPrefab;
    [SerializeField] private int maxBloodEffectsCount = 100;

    const int burstCountHigh = 8;
    const int burstCountLow = 2;


    private void Awake()
    {
        if (bloodEffectPrefab == null)
        {
            Debug.LogError("bloodEffectPrefab is NULL");
            return;
        }

        for (int i = 0; i < maxBloodEffectsCount; i++)
        {
            var bloodEffectController = Instantiate(bloodEffectPrefab, transform);
            bloodEffectController.gameObject.SetActive(false);
            bloodEffects.Add(bloodEffectController);
        }
    }

    public void Show(Color color, Vector3 position, Vector3 direction, BloodEffectType type)
    {
        int burstCount;

        if (type == BloodEffectType.small)
        {
            burstCount = burstCountLow;
        }
        else
        {
            burstCount = burstCountHigh;
        }

        int count = 0;
        foreach (var effect in bloodEffects)
        {
            if (effect.gameObject.activeSelf) continue;

            effect.gameObject.SetActive(true);
            effect.Show(color, position, direction);
            count++;

            if (count >= burstCount) return;
        }
    }
}
