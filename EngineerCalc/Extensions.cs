using Microsoft.Extensions.Primitives;

namespace EngineerCalc;

public static class Extensions
{
    extension (StringValues str)
    {
        public byte[] GetBytes()
        {
            return System.Text.Encoding.UTF8.GetBytes(str.ToString());
        }
    }
}
