using UnityEngine;


public static class FirePatternFactory
{
    public static IFirePattern CreateFirePattern(FirePatternType pFirePatternType)
    {
        return pFirePatternType switch
        {
            FirePatternType.Spread => new FirePattern_Spread(),
            FirePatternType.Burst => new FirePattern_Burst(),
            FirePatternType.Normal => new FirePattern_Normal(),
            FirePatternType.Omnidirectional => new FirePattern_Omnidirectional(),
            _ => Log(pFirePatternType),
        };
    }

    static IFirePattern Log(FirePatternType pFirePatternType)
    {
        Debug.LogError("FirePatternFactory::Log" + pFirePatternType);
        return null;
    }
}