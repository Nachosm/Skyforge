using System.Linq;
using System.Text;

namespace Skyforge.Game
{
    /// <summary>Szöveg tördelése szóközöknél, a megadott sorhosszal; a meglévő sortörések megmaradnak.</summary>
    public static class TextWrap
    {
        public static string Wrap(string text, int lineLength) =>
            string.Join("\n", text.Split('\n').Select(line => WrapLine(line, lineLength)));

        private static string WrapLine(string line, int lineLength)
        {
            var result = new StringBuilder();
            int length = 0;
            foreach (string word in line.Split(' '))
            {
                if (length > 0 && length + 1 + word.Length > lineLength)
                {
                    result.Append('\n');
                    length = 0;
                }
                else if (length > 0)
                {
                    result.Append(' ');
                    length++;
                }

                result.Append(word);
                length += word.Length;
            }

            return result.ToString();
        }
    }
}
