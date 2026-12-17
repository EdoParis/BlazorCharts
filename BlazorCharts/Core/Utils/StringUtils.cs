using System.Text;

namespace BlazorGraphs.Core
{
    internal static class StringUtils
    {
        public static string Truncate(string str, int fontsize, double truncate_lenght)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(fontsize, 0);
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(truncate_lenght, 0);

            if (string.IsNullOrEmpty(str))
                return str;

            double cumulative_lenght = 0;
            StringBuilder sb = new StringBuilder();

            for (int c = 0; c < str.Length; c++)
            {
                char character = str[c];
                float char_length = StringUtils.CharWeight(character) * fontsize;

                if (c < str.Length - 1 && cumulative_lenght + 2 * char_length > truncate_lenght)
                {
                    sb.Append('…');
                    break;
                }
                else
                {
                    sb.Append(character);
                    cumulative_lenght += char_length;
                }
            }
            return sb.ToString();
        }

        public static float TextLength(string str, int fontsize)
        {
            if (string.IsNullOrEmpty(str))
                return default;

            float length = 0f;

            foreach (char c in str)
            {
                length += StringUtils.CharWeight(c) * fontsize;
            }
            return length;
        }

        public static float CharWeight(char c)
        {
            switch (c)
            {
                case 'i':
                case 'l':
                case '!':
                case '.':
                case ',':
                    return 0.30f;

                case ' ':
                    return 0.35f;

                case 'f':
                case 't':
                case 'r':
                    return 0.45f;

                case 'm':
                case 'w':
                    return 1.30f;

                case 'M':
                case 'W':
                    return 1.50f;

                case >= 'A' and <= 'Z':
                    return 0.90f;

                default:
                    return 0.75f;
            }
        }
    }
}
