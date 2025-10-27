namespace Amount_0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一段英文句子：");
            string input = Console.ReadLine();

            
            input = input.ToLower();

            
            string[] words = input.Split(new char[] { ' ', ',', '.', '!', '?', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);

            
            Dictionary<string, int> wordCount = new Dictionary<string, int>();

            foreach (string word in words)
            {
                if (wordCount.ContainsKey(word))
                    wordCount[word]++;
                else
                    wordCount[word] = 1;
            }

            Console.WriteLine("\n--- 單字出現次數 ---");
            foreach (var item in wordCount)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");
            }

            Console.WriteLine("\n按任意鍵結束...");
            Console.ReadKey();
        }
    }
}
