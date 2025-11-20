using tmkv.Interfaces;

namespace tmkv.Classes
{
    public class ACipher : ICipher
    {
        public string Encode(string text)
        {
            string result = string.Empty;

            for (int i = 0; i < text.Length; i++)
            {
                char currentSymbol = text[i];
                // Сдвигаем на 1 символ вперед
                char nextSymbol = (char)(currentSymbol + 1);
                result = result + nextSymbol;
            }

            return result;
        }

        public string Decode(string text)
        {
            string result = string.Empty;

            for (int i = 0; i < text.Length; i++)
            {
                char currentSymbol = text[i];
                char previousSymbol = (char)(currentSymbol - 1);
                result = result + previousSymbol;
            }

            return result;
        }
    }
}
