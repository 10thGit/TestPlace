using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;


public interface IFirePattern
{
    public IEnumerator Fire(ProjectilePool pWeapon, Transform pStartPos, Vector3 pDirection, int pBurstcount = 1);
}

public class FirePattern_Normal : IFirePattern
{
    public IEnumerator Fire(ProjectilePool pWeapon, Transform pStartPos, Vector3 pDirection, int pBurstcount = 1)
    {
        pWeapon.Fire(pStartPos.position, pDirection);
        yield break;
    }
}

public class FirePattern_Spread : IFirePattern
{
    public IEnumerator Fire(ProjectilePool pWeapon, Transform pStartPos, Vector3 pDirection, int pBurstCount = 1)
    {
        for (int i = 0; i < pBurstCount; i++)
        {
            float angle = 0f;

            if (pBurstCount % 2 != 0)
            {
                angle = (i - (pBurstCount - 1) / 2f) * 10f;
            }
            else
            {
                int half = pBurstCount / 2;
                angle = (i < half) ? (i - half) * 10f : (i - half + 1) * 10f;
            }

            Vector3 spread = Quaternion.Euler(0, 0, angle) * pDirection;
            pWeapon.Fire(pStartPos.position, spread);
        }

        yield break;
    }
}

public class FirePattern_Burst : IFirePattern
{
    public IEnumerator Fire(ProjectilePool pWeapon, Transform pStartPos, Vector3 pDirection, int pBurstcount = 1)
    {
        for (int i = 0; i < pBurstcount; i++)
        {
            pWeapon.Fire(pStartPos.position, pDirection);
            yield return new WaitForSeconds(0.1f);
        }
    }
}

public class FirePattern_Omnidirectional : IFirePattern
{
    public IEnumerator Fire(ProjectilePool pWeapon, Transform pStartPos, Vector3 pDirection, int pBurstcount = 1)
    {
        for(int i = 0; i < 12; i++)
        {
            float angle = i * 30;
            pWeapon.Fire(pStartPos.position, Quaternion.Euler(0, 0, angle) * pDirection);
        }

        yield break;
    }
}