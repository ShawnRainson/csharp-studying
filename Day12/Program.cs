//Задание 1. Приветствие с параметром
void SayHello(string name)
{
    Console.WriteLine($"Привет {name}!");
}

SayHello("Джейсон");
SayHello("Юки");
SayHello("Эндрю");

//Задание 2. Сложение двух чисел
int AddNumbers(int a, int b)
{
    return a + b;
}

int result = AddNumbers(12, 47);
Console.WriteLine(result);

//Задание 3. Проверка чётности
bool IsEven(int number)
{
    return number % 2 == 0;
}

Console.WriteLine(IsEven(4));
Console.WriteLine(IsEven(7));
Console.WriteLine(IsEven(10));

//Задание 4. Максимальное число
int GetMax(int a, int b)
{
    if(a > b)
    {
        return a;
    } else
    {
        return b;
    };
}

Console.WriteLine(GetMax(3, 6));
Console.WriteLine(GetMax(12, 0));
Console.WriteLine(GetMax(16, 65));


//Задание 5. Калькулятор
int Subtract(int a, int b)
{
    return a - b;
}

int Multiply(int a, int b)
{
    return a * b;
}

double Divide(int a, int b)
{
    double result = (double)a / b;
    return result;
}

Console.WriteLine(AddNumbers(11, 2));
Console.WriteLine(Subtract(11, 2));
Console.WriteLine(Multiply(11, 2));
Console.WriteLine(Divide(11, 2));

int a = 11;
int b = 0;

if (b == 0)
{
    Console.WriteLine("Нельзя делить на ноль!");
} else
{
    Console.WriteLine(Divide(a, b));
}

//Задание 6. Проверка возраста
bool IsAdult(int age)
{
    return age >= 18;
}

if(IsAdult(22))
{
    Console.WriteLine("Доступ разрешён!");
} else
{
    Console.WriteLine("Доступ запрещён!");
}

//Задание 7. Мини-проект «Калькулятор оценок»
double CalculateAverage(int a, int b, int c)
{
    return (a + b + c) / 3;
}

bool IsPassed(double average)
{
    return average >= 60;
}

void ShowResult(double average)
{
    Console.WriteLine($"Средний балл: {average}");
}

double average = CalculateAverage(74, 92, 70);

ShowResult(average);

if (IsPassed(average))
{
    Console.WriteLine("Проходной балл");
}else
{
    Console.WriteLine("Непроходной балл");
}