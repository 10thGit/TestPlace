using System.Collections.Generic;
using UnityEngine;


public class ProjectilePool : MonoBehaviour
{
    private List<ProjectileController> m_missiles = new();


    public void Build(WeaponDefinition pDef, int pMax)
    {
        for (int i = 0; i < pMax; i++)
        {
            if (pDef.missilePrefab == null)
            {
                Debug.LogError("missilePrefab is null");
                return;
            }

            var m = Instantiate(pDef.missilePrefab, transform);
            m.Build(pDef);
            m.gameObject.SetActive(false);
            m_missiles.Add(m);
        }
    }

    public void Fire(Vector3 pStartPos, Vector3 pDirection, int pGeneration = 0)
    {
        foreach (var m in m_missiles)
        {
            if (m.flying)
                continue;

            m.gameObject.SetActive(true);
            m.Fire(pStartPos, pDirection, pGeneration);
            break;
        }
    }
}
