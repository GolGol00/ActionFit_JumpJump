using UnityEngine;

public class Extensions_Random
{
    #region Random

    public static class ExtendedRandom
    {
        public static bool TrueFalse()
        {
            return Random.Range(0, 2) == 0;
        }
    }

    #endregion
}