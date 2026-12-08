using System.Text;

namespace AppraisalPortal.Api
{
    /// <summary>Single byte-to-lowercase-hex helper shared by the ETag and password hash code.</summary>
    internal static class Hex
    {
        public static string ToHex(byte[] bytes)
        {
            var builder = new StringBuilder(bytes.Length * 2);
            foreach (var value in bytes)
            {
                builder.Append(value.ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
