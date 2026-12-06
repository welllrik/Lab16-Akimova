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