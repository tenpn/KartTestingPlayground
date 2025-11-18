namespace Karting
{
    public static class MathUtils
    {
        public static bool IsApproximately(float a, float b, float epsilon)
        {
            if (a > b)
            {
                return a - b < epsilon;
            }
            else
            { 
                return b - a < epsilon;
            }
        }
    }
}