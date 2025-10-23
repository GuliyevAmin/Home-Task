using System.Globalization;





#region Substring
//class Program
//{
//    static void Main()
//    {
//        string text = "Ekber Aliyev";
//        Substring(text, 2);
//        Substring1(text, 2, 5);
//    }
//    static void Substring(string text, int startIndex)
//    {
//        string result = "";
//        for (int i = startIndex; i < text.Length; i++)
//        {
//            result += text[i];
//        }
//        Console.WriteLine(result);

//    }
//    static void Substring1(string text, int startIndex, int lenght)
//    {
//        string result = "";
//        for (int i = startIndex; i < startIndex + lenght; i++)
//        {
//            result += text[i];
//        }
//        Console.WriteLine(result);
//    }


//}
#endregion


#region Contains 
static void Main()
{
    string sentence = "Bu bir custom contains methodudur";
    Console.WriteLine(ContainsString(sentence, "bu"));
    Console.WriteLine(ContainsChar(sentence, 'p'));
}
static bool ContainsString(string sentence, string word)
{
    sentence = ToLowerText(sentence);
    word = ToLowerText(word);
    bool contains = false;
    for (int i = 0; i <= sentence.Length - word.Length; i++)
    {
        string sub = "";
        for (int j = 0; j < word.Length; j++)
        {
            sub += sentence[i + j];
        }
        if (sub == word)
        {
            contains = true;
            break;
        }
    }
    return contains;
}
static bool ContainsChar(string sentence, char element)
{
    bool contains = false;
    for(int i = 0; i < sentence.Length; i++)
    {
        if (sentence[i] == element)
        {
            contains = true;
            break;
        }
    }
    return contains;
}
static string ToLowerText(string element)
{
    string result = "";
    foreach (char c in element)
    {
        if (c >= 'A' && c <= 'Z')
        {
            result += (char)(c + 32);
        }
        else
        {
            result += c;
        }
    }
    return result;

}
Main();
#endregion