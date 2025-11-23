Console.WriteLine("Введитие символы: ");
string s = Console.ReadLine();
char[] array = s.ToCharArray();
Array.Sort(array);
Console.WriteLine(new string(array));