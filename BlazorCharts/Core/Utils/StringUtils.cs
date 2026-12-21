namespace BlazorGraphs.Core
{
    internal static class StringUtils
    {
        public static string TruncateEnd(string str, int fontsize, double truncate_lenght)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(fontsize, 0);
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(truncate_lenght, 0);

            if (string.IsNullOrEmpty(str))
                return str;

            double cumulative_lenght = 0;

            for (int c = 0; c < str.Length - 1; c++)
            {
                char character = str[c];
                float char_length = StringUtils.CharWeight(character) * fontsize;

                if (cumulative_lenght + 2 * char_length > truncate_lenght)
                {
                    return str.Substring(0, c) + '…';
                }
                
                cumulative_lenght += char_length;
            }
            return str;
        }

        public static string TruncateStart(string str, int fontsize, double truncate_lenght)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(fontsize, 0);
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(truncate_lenght, 0);

            if (string.IsNullOrEmpty(str))
                return str;

            double cumulative_lenght = 0;

            for (int c = str.Length - 1; c > 1; c--)
            {
                char character = str[c];
                float char_length = StringUtils.CharWeight(character) * fontsize;

                if (cumulative_lenght + 2 * char_length > truncate_lenght)
                {
                    return '…' + str.Substring(c, str.Length - c);
                }

                cumulative_lenght += char_length;
            }
            return str;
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
                case '-':
                    return 0.35f;

                case 'f':
                case 't':
                case 'r':
                case '1':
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
                    return 0.7f;
            }
        }
    }
}
