Console.Write("Сколько студентов в группе? ");
int studentsCount = int.Parse(Console.ReadLine());
int[] grades = new int[studentsCount];

for (int i = 0; i < grades.Length; i++)
{
    Console.Write($"Оценка студента {i + 1}: ");
    grades[i] = int.Parse(Console.ReadLine());
}

int sum = 0;

foreach (int grade in grades)
{
    Console.WriteLine(grade);
    sum += grade;
}

Console.WriteLine($"Средний балл группы: {(double)sum / studentsCount}");


int[] points = { 4, 7, 2, 9, 5 };

for (int i = 0; i < points.Length; i++)
{
    if (points[i] < 10)
    {
        points[i] = points[i] + 1;
    }
}

foreach (int point in points)
{
    Console.WriteLine(point);
}



int[] aaa = { 4, 5, 3, 5, 4, 2 };

for (int i = 0; i < aaa.Length - 1; i++)
{
    for (int j = 0; j < aaa.Length - 1 - i; j++)
    {
        if (aaa[j] < aaa[j + 1])
        {
            int temp = aaa[j];
            aaa[j] = aaa[j + 1];
            aaa[j + 1] = temp;
        }
    }
}

foreach (int score in aaa)
{
    Console.WriteLine(score);
}


int[] GenerateScheduleSlots(int lessonsCount)
{
    int[] slots = new int[lessonsCount];
    for (int i = 0; i < lessonsCount; i++)
    {
        slots[i] = i + 1;
    }
    return slots;
}

int[] GenerateEvenSlots(int lessonsCount)
{
    int[] slots = new int[lessonsCount];
    for (int i = 0; i < lessonsCount; i++)
    {
        slots[i] = 2 * (i + 1);
    }
    return slots;
}

int[] slots = GenerateScheduleSlots(6);
foreach (int slot in slots)
{
    Console.WriteLine(slot);
}

Console.WriteLine("---");

int[] evenSlots = GenerateEvenSlots(6);
foreach (int slot in evenSlots)
{
    Console.WriteLine(slot);
}



int[] values = { 4, 5, 3, 5, 4, 2 };

Array.Sort(values);

foreach (int value in values)
{
    Console.WriteLine(value);
}


Console.Write("Введите число N: ");
int n = int.Parse(Console.ReadLine()!);

int[] squares = new int[n];

for (int i = 0; i < n; i++)
{
    squares[i] = (i + 1) * (i + 1);
}

foreach (int square in squares)
{
    Console.WriteLine(square);
}


int[] numbers = { 5, -3, 8, -1, 0, -7 };

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] < 0)
    {
        numbers[i] = 0;
    }
}

foreach (int number in numbers)
{
    Console.WriteLine(number);
}


Console.Write("Введите свою фамилию: ");
string surname = Console.ReadLine()!.Trim();

if (string.IsNullOrEmpty(surname))
{
    Console.WriteLine("Фамилия не введена. Завершение работы.");
    return;
}

Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);

var assigned = Enumerable.Range(1, 10)
    .OrderBy(_ => rnd.Next())
    .Take(2)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");



int[] GenerateFibonacci(int n)
{
    int[] fib = new int[n];
    fib[0] = 1;
    fib[1] = 1;

    for (int i = 2; i < n; i++)
    {
        fib[i] = fib[i - 1] + fib[i - 2];
    }

    return fib;
}

int[] fibonacci = GenerateFibonacci(8);

foreach (int number in fibonacci)
{
    Console.WriteLine(number);
}



int[] bbb = { 1, 2, 3, 4, 5, 6, 7 };

for (int i = 0; i < bbb.Length / 2; i++)
{
    int temp = bbb[i];
    bbb[i] = bbb[bbb.Length - 1 - i];
    bbb[bbb.Length - 1 - i] = temp;
}

foreach (int number in bbb)
{
    Console.WriteLine(number);
}



string[] names = { "Анна", "Борис", "Вера", "Глеб", "Дина" };
int[] scores = { 78, 92, 85, 67, 92 };

for (int i = 0; i < scores.Length - 1; i++)
{
    for (int j = 0; j < scores.Length - 1 - i; j++)
    {
        if (scores[j] < scores[j + 1])
        {
            int tempScore = scores[j];
            scores[j] = scores[j + 1];
            scores[j + 1] = tempScore;

            string tempName = names[j];
            names[j] = names[j + 1];
            names[j + 1] = tempName;
        }
    }
}

for (int i = 0; i < names.Length; i++)
{
    Console.WriteLine($"{i + 1}. {names[i]} — {scores[i]}");
}