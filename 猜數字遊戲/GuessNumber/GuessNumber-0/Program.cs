namespace GuessNumber_0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("猜數字遊戲 (4位不重複)\n說明：A = 數字與位置都對，B = 數字對但位置錯\n請輸入 4 位不重複數字 (例如：1234)\n請輸入你的猜測：");
            {
                Random rand = new Random();

                // 產生不重複的4位亂數
                int[] secret = Enumerable.Range(0, 10)
                                         .OrderBy(x => rand.Next())
                                         .Take(4)
                                         .ToArray();

                             

                int count = 0; // 猜的次數

                while (true)
                {
                    
                    string input = Console.ReadLine().Trim();

                    // 檢查輸入是否正確
                    if (input.Length != 4 || !input.All(char.IsDigit) || input.Distinct().Count() != 4)
                    {
                        Console.WriteLine("⚠️ 請輸入 4 位不重複的數字！");
                        continue;
                    }

                    count++;

                    // 計算 A 和 B
                    int A = 0, B = 0;
                    for (int i = 0; i < 4; i++)
                    {
                        if (input[i] == secret[i].ToString()[0])
                            A++;
                        else if (secret.Select(n => n.ToString()[0]).Contains(input[i]))
                            B++;
                    }

                    Console.WriteLine($"{A}A{B}B");

                    // 結束條件
                    if (A == 4)
                    {
                        Console.WriteLine($"\n🎉 恭喜你猜對了！答案是 {string.Join("", secret)}");
                        Console.WriteLine($"總共猜了 {count} 次。");
                        break;
                    }
                }

                Console.WriteLine("\n遊戲結束，按任意鍵離開...");
                Console.ReadKey();
            }
        }
    }
        }
    

