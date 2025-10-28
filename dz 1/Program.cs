
//1

int[] A = new int[5];
double[,] B = new double[3, 4];
Random r = new Random();

Console.WriteLine("Введіть 5 чисел:");
for (int i = 0; i < 5; i++)
{
    Console.Write($"A[{i}] = ");
    A[i] = int.Parse(Console.ReadLine());
}

for (int i = 0; i < 3; i++)
    for (int j = 0; j < 4; j++)
        B[i, j] = Math.Round(r.NextDouble() * 10, 2);

Console.Write("\nМасив A: ");
for (int i = 0; i < 5; i++)
    Console.Write(A[i] + " ");

Console.WriteLine("\n\nМасив B:");
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 4; j++)
        Console.Write(B[i, j] + "\t");
    Console.WriteLine();
}

double max = A[0], min = A[0], sum = 0, prod = 1;
for (int i = 0; i < 5; i++)
{
    if (A[i] > max) max = A[i];
    if (A[i] < min) min = A[i];
    sum += A[i];
    prod *= A[i];
}

for (int i = 0; i < 3; i++)
    for (int j = 0; j < 4; j++)
    {
        if (B[i, j] > max) max = B[i, j];
        if (B[i, j] < min) min = B[i, j];
        sum += B[i, j];
        prod *= B[i, j];
    }

int sumEvenA = 0;
for (int i = 0; i < 5; i++)
    if (A[i] % 2 == 0) sumEvenA += A[i];

double sumOddColsB = 0;
for (int i = 0; i < 3; i++)
    for (int j = 1; j < 4; j += 2)
        sumOddColsB += B[i, j];

Console.WriteLine("\n--- Результати ---");
Console.WriteLine($"Максимум: {max}");
Console.WriteLine($"Мінімум: {min}");
Console.WriteLine($"Сума всіх: {sum}");
Console.WriteLine($"Добуток всіх: {prod}");
Console.WriteLine($"Сума парних у A: {sumEvenA}");
Console.WriteLine($"Сума непарних стовпців у B: {sumOddColsB:F2}");


//2


int[,] A = new int[5, 5];
Random r = new Random();

for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        A[i, j] = r.Next(-100, 101);
        Console.Write(A[i, j] + "\t");
    }
    Console.WriteLine();
}


int min = A[0, 0], max = A[0, 0];
int minIndex = 0, maxIndex = 0;
int index = 0;


for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        if (A[i, j] < min)
        {
            min = A[i, j];
            minIndex = index;
        }
        if (A[i, j] > max)
        {
            max = A[i, j];
            maxIndex = index;
        }
        index++;
    }
}

int start = Math.Min(minIndex, maxIndex);
int end = Math.Max(minIndex, maxIndex);

int sum = 0;
index = 0;
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        if (index > start && index < end)
            sum += A[i, j];
        index++;
    }
}

Console.WriteLine($"\nМінімальний елемент: {min}");
Console.WriteLine($"Максимальний елемент: {max}");
Console.WriteLine($"Сума між ними: {sum}");


