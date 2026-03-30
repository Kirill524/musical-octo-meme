//1.Паралельний пошук мінімуму і максимуму — є масив з 1 000 000 чисел,
//розділи на 8 частин, кожне завдання пулу знаходить мін і макс своєї частини,
// записує у свій індекс масиву результатів, після — знайди глобальний мін і макс.

using System;

int[] data = new int[1_000_000];
Random rnd = new Random();
for (int i = 0; i < data.Length; i++) data[i] = rnd.Next(-10000, 10000);

(int min, int max)[] results = new (int, int)[8];
int chunkSize = data.Length / 8;

Task[] tasks = new Task[8];
for (int i = 0; i < 8; i++)
{
    int index = i;
    tasks[i] = Task.Run(() => {
        var part = data.Skip(index * chunkSize).Take(chunkSize);
        results[index] = (part.Min(), part.Max());
        Console.WriteLine($"Частина {index}: мін={results[index].min}, макс={results[index].max}");
    });
}

Task.WaitAll(tasks);
Console.WriteLine($"\nГлобальний MIN: {results.Min(r => r.min)}");
Console.WriteLine($"Глобальний MAX: {results.Max(r => r.max)}");

//2. Підрахунок суми рядків файлів — є 6 текстових файлів з числами (по одному на рядок),
//кожне завдання пулу читає свій файл, рахує суму і записує у свій індекс масиву,
//після — виведи суму кожного файлу та загальну суму.

//using System;

for (int i = 0; i < 6; i++) File.WriteAllLines($"file_{i}.txt", new[] { "10", "25", "30" });

long[] sums = new long[6];
Task[] tasks = new Task[6];

for (int i = 0; i < 6; i++)
{
    int id = i;
    tasks[i] = Task.Run(() => {
        sums[id] = File.ReadAllLines($"file_{id}.txt").Select(long.Parse).Sum();
        Console.WriteLine($"Сума файлу {id}: {sums[id]}");
    });
}

Task.WaitAll(tasks);
Console.WriteLine($"\nЗагальна сума: {sums.Sum()}");

//3. Паралельна генерація звітів — є масив з 10 об'єктів "Студент" (ім'я, список оцінок),
//кожнен потом з пулу обраховує середню оцінку, мінімум, максимум для свого студента і зберігає 
//готовий звіт у свій файл report_N.txt.

//using System;

var students = Enumerable.Range(1, 10).Select(i => new {
    Name = $"Студент_{i}",
    Grades = Enumerable.Range(0, 5).Select(_ => new Random().Next(1, 13)).ToArray()
}).ToList();

Parallel.ForEach(students, (s, state, index) => {
    string report = $"Ім'я: {s.Name}\nСер. бал: {s.Grades.Average()}\nМін: {s.Grades.Min()}\nМакс: {s.Grades.Max()}";
    File.WriteAllText($"report_{index}.txt", report);
    Console.WriteLine($"Звіт для {s.Name} готовий.");
});

//4. Перевірка простих чисел з результатом у файл — розбий числа від 1 до 10 000 на 5 блоків,
//кожне поток з пулу знаходить прості числа свого блоку, зберігає їх у файл primes_N.txt,
// після завершення всіх — злий файли в один all_primes.txt.

//using System;

bool IsPrime(int n)
{
    if (n < 2) return false;
    for (int i = 2; i * i <= n; i++) if (n % i == 0) return false;
    return true;
}

Task[] tasks = new Task[5];
for (int i = 0; i < 5; i++)
{
    int block = i;
    tasks[i] = Task.Run(() => {
        int start = block * 2000 + 1;
        var primes = Enumerable.Range(start, 2000).Where(IsPrime);
        File.WriteAllText($"primes_{block}.txt", string.Join(" ", primes));
    });
}

Task.WaitAll(tasks);
using (var sw = new StreamWriter("all_primes.txt"))
{
    for (int i = 0; i < 5; i++) sw.Write(File.ReadAllText($"primes_{i}.txt") + " ");
}
Console.WriteLine("Всі числа об'єднано в all_primes.txt");

//5. Паралельний підрахунок слів у текстових файлах — є 8 файлів з довільним текстом,
//кожен потік пулу читає свій файл, рахує кількість слів, унікальних слів і найдовше слово,
//зберігає результат у свій індекс масиву, після — виводь зведену таблицю через \t.

//using System;

string[] results = new string[8];
for (int i = 0; i < 8; i++) File.WriteAllText($"text_{i}.txt", "Це приклад тексту для перевірки програми програмування");

Parallel.For(0, 8, i => {
    string content = File.ReadAllText($"text_{i}.txt");
    var words = content.Split(new[] { ' ', '.', ',' }, StringSplitOptions.RemoveEmptyEntries);
    string longest = words.OrderByDescending(w => w.Length).First();
    int unique = words.Distinct().Count();
    results[i] = $"{i}\t{words.Length}\t{unique}\t{longest}";
});

Console.WriteLine("ID\tWords\tUnique\tLongest");
foreach (var res in results) Console.WriteLine(res);

//6. Симуляція банківських транзакцій — є масив з 12 транзакцій (відправник, отримувач, сума),
//кожне поток з  пулу обробляє свою транзакцію (імітація затримки через Sleep),
//записує результат (успішно/відхилено через random) у свій індекс масиву,
//після — виводь звіт скільки успішних і загальна сума.

//using System;

string[] results = new string[12];
decimal totalSuccessAmount = 0;
object lockObj = new object();

Parallel.For(0, 12, i => {
    decimal amount = new Random().Next(100, 5000);
    Thread.Sleep(new Random().Next(200, 1000)); // Затримка
    bool isSuccess = new Random().Next(0, 10) > 2; // 70% успіху

    if (isSuccess)
    {
        results[i] = $"Транзакція {i}: Успішно ({amount} грн)";
        lock (lockObj) totalSuccessAmount += amount;
    }
    else
    {
        results[i] = $"Транзакція {i}: Відхилено";
    }
});

foreach (var r in results) Console.WriteLine(r);
Console.WriteLine($"\nУспішних транзакцій на суму: {totalSuccessAmount} грн");

//7. Паралельне RLE-стиснення рядків — є масив з 8 рядків, кожне потім пулу стискає свій рядок
// алгоритмом RLE ("aaabbc" → "3a2bc"), зберігає результат у новий масив і у файл,
// після — виводь таблицю з оригіналом, стиснутим рядком і коефіцієнтом стиснення(у відсотках).

//using System;

string[] inputs = { "aaaaabbb", "ccdeee", "ffff", "abc", "ggggghh", "iiiiii", "jjk", "lllll" };
string[] results = new string[8];

Parallel.For(0, 8, i => {
    string src = inputs[i];
    StringBuilder sb = new StringBuilder();
    for (int j = 0; j < src.Length; j++)
    {
        int count = 1;
        while (j + 1 < src.Length && src[j] == src[j + 1]) { count++; j++; }
        if (count > 1) sb.Append(count);
        sb.Append(src[j]);
    }
    results[i] = sb.ToString();
});

Console.WriteLine("Original\tCompressed\tRatio");
for (int i = 0; i < 8; i++)
{
    double ratio = (double)results[i].Length / inputs[i].Length * 100;
    Console.WriteLine($"{inputs[i]}\t{results[i]}\t{ratio:F1}%");
}

//10. Паралельне шифрування файлів методом Цезаря — є 6 текстових файлів, кожен поток пулу читає свій файл,
// шифрує текст зсувом на N символів (різний для кожного файлу),
//зберігає зашифрований текст у encrypted_N.txt і одразу дешифрує назад,
//зберігаючи у decrypted_N.txt, після — порівняй оригінал з дешифрованим.

//using System;

string Caesar(string text, int shift) => new string(text.Select(c => (char)(c + shift)).ToArray());

Parallel.For(0, 6, i => {
    string original = "Secret Data " + i;
    int shift = i + 2;

    string encrypted = Caesar(original, shift);
    File.WriteAllText($"encrypted_{i}.txt", encrypted);

    string decrypted = Caesar(encrypted, -shift);
    File.WriteAllText($"decrypted_{i}.txt", decrypted);

    Console.WriteLine($"Файл {i}: {(original == decrypted ? "OK" : "Error")}");
});