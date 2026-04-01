using System;
using System.IO;
using System.Linq;
using System.Threading;

class Program
{
    static string text = "";
    static readonly object fileLock = new object(); 

    static void Main()
    {
        Console.WriteLine("Введіть текст:");
        text = Console.ReadLine();

        Thread t1 = new Thread(CountWords);
        Thread t2 = new Thread(CountNumbers);
        Thread t3 = new Thread(CountPunctuation);
        Thread t4 = new Thread(MostFrequentWord);
        Thread t5 = new Thread(AverageWordLength);
        t1.Start();
        t2.Start();
        t3.Start();
        t4.Start();
        t5.Start();
        t1.Join();
        t2.Join();
        t3.Join();
        t4.Join();
        t5.Join();

        Console.WriteLine("Статистика у файлі statistics.txt");
        Console.ReadLine();
    }

    static void WriteResult(string result)
    {
        Console.WriteLine(result);
        lock (fileLock) 
        {
            File.AppendAllText("statistics.txt", result + "\n");
        }
    }
    static void CountWords()
    {
        var words = text.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        int count = 0;
        for (int i = 0; i < words.Length; i++)
        {
            count++;
        }
        WriteResult("Кількість слів: " + count);
    }

    static void CountNumbers()
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int count = 0;
        for (int i = 0; i < words.Length; i++)
        {
            double temp;
            if (double.TryParse(words[i], out temp))
            {
                count++;
            }
        }
        WriteResult("Кількість чисел: " + count);
    }

    static void CountPunctuation()
    {
        int count = 0;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '.' || c == ',' || c == '!' || c == '?' || c == ';' || c == ':')
            {
                count++;
            }
        }
        WriteResult("Кількість розділових знаків: " + count);
    }

    static void MostFrequentWord()
    {
        var words = text.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
        {
            WriteResult("Найчастіше слово: -");
            return;
        }

        string frequent = words[0];
        int maxCount = 0;

        for (int i = 0; i < words.Length; i++)
        {
            int count = 0;
            for (int j = 0; j < words.Length; j++)
            {
                if (words[i] == words[j])
                    count++;
            }
            if (count > maxCount)
            {
                maxCount = count;
                frequent = words[i];
            }
        }

        WriteResult("Найчастіше слово: " + frequent);
    }

    static void AverageWordLength()
    {
        var words = text.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

        if (words.Length == 0)
        {
            WriteResult("Середня довжина слова: 0");
            return;
        }

        int sum = 0;
        for (int i = 0; i < words.Length; i++)
        {
            sum += words[i].Length;
        }

        double avg = (double)sum / words.Length;

        WriteResult("Середня довжина слова: " + avg.ToString("0.00"));
    }
}