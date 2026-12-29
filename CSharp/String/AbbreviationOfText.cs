using System.Text;
public class AbbreviationOfText
{
    public static void Abbreviation(string input)
    {
        string[] words = input.Split(' ');
        
        foreach (string item in words)
        {
            Console.Write(char.ToUpper(item[0]));
        }
        //Console.WriteLine(result.ToString().ToUpper());
    }
}
