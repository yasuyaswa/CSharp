public class SortStringArrayInAO
{
    public static void SortStringArray(string input)
    {
        char[] a = input.ToCharArray();
        int l = a.Length;

        for (int i = 0; i < l - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < l - i - 1; j++)
            {
                if (a[j] > a[j + 1])
                {
                    char temp = a[j];
                    a[j] = a[j + 1];
                    a[j + 1] = temp;

                    swapped = true;
                }
            }
            if(!swapped){   //Improve time complexity Best O(n) for Best - abcdef and <than O(n^2) for average case
                break;
                }
        }

        foreach (var item in a)
        {
            Console.Write(item + " ");
        }
    }
}
