namespace shcool
{
    internal class Program
    {
        static void Main(string[] args)
        {
            School gyerekek = FileManager.Readfile("students.csv");
            foreach (Student item in gyerekek.diakok)
            {
                Console.WriteLine(item);
            }
        }
    }
}
