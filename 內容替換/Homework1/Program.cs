namespace Homework1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入一個大於 90 的整數 max：");
            string input = Console.ReadLine();    
            int max;

            // 嘗試將輸入轉成整數，並檢查是否大於 90
            if (!int.TryParse(input, out max) || max <= 90)
            {
                Console.WriteLine("輸入錯誤！請輸入一個大於 90 的整數。");
                return; 
            }

            // 用 for 迴圈輸出 1 到 max
            for (int i = 1; i <= max; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                {
                    Console.WriteLine("Dann");
                }
                else if (i % 3 == 0)
                {
                    Console.WriteLine("Build");
                }
                else if (i % 5 == 0)
                {
                    Console.WriteLine("School");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }

            
        }
    }
}
