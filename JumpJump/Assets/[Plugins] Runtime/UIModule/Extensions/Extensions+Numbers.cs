using UnityEngine;

public static partial class Extensions
{
    #region Int
    /// <summary>
    /// Set random sign
    /// </summary>
    public static int SetRandomSign(this int value)
    {
        return value * Random.value < 0.5f ? 1 : -1;
    }
    #endregion
        
    #region Float
    /// <summary>
    /// Set random sign
    /// </summary>
    public static float SetRandomSign(this float value)
    {
        return value * Random.value < 0.5f ? 1 : -1;
    }
    #endregion
        
    #region Double
    /// <summary>
    /// Set random sign
    /// </summary>
    public static double SetRandomSign(this double value)
    {
        return value * Random.value < 0.5f ? 1 : -1;
    }
    #endregion
}