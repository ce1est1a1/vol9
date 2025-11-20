using tmkv.Interfaces;

namespace tmkv.Classes
{
    public class BCipher : ICipher
    {
        private string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

        public string Encode(string text)
        {
            string result = string.Empty;
            text = text.ToUpper(); // Приводим к верхнему регистру

            for (int i = 0; i < text.Length; i++)
            {
                char symbol = text[i];
                int index = alphabet.IndexOf(symbol);

                if (index >= 0)
                {
                    // Логика замены - симметричный индекс с конца
                    int reverseIndex = (alphabet.Length - 1) - index;
                    char newSymbol = alphabet[reverseIndex];
                    result = result + newSymbol;
                }
                else
                {
                    result = result + symbol;
                }
            }

            return result;
        }

        public string Decode(string text)
        {
            return Encode(text);
        }
    }
}
