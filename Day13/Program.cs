//Задание 1. Переменная внутри метода
void ShowNumber()
{
    int number = 100;
    Console.WriteLine(number);
}

ShowNumber();

//Задание 2. Два метода
void ShowFirst()
{
    string message = "Первый метод";
    Console.WriteLine(message);
}

void ShowSecond()
{
    string message = "Второй метод";
    Console.WriteLine(message);
}

ShowFirst();
ShowSecond();

//Задание 3. Область видимости if
int age = 20;

if(true)
{
    string status = "Совершеннолетний";
    Console.WriteLine(age);
    Console.WriteLine(status);
}

Console.WriteLine(age); //age внешняя переменная и доступна во всей программе, а status локальная, доступная лишь в блоке if

//Задание 4. Параметры
void ChangeValue(int number)
{
    number = 500;
}

int value = 100;
ChangeValue(value);//Выведет 100, так как number веутри метода объявлена как новая переменная и не влияет на переданный параметр
Console.WriteLine(value);

//Задание 5. Счётчик вызовов
void Count()
{
    int counter = 0;
    counter++;
    Console.WriteLine(counter);
}

Count();
Count();
Count();
Count();
Count(); //Выводит одинаковые значения, потому-что при каждом вызове создаётся новая перемнная

//Задание 6. Мини-проект «Профиль пользователя»
void ShowProfile(string name, int age)
{
    string status = "";

    if(age >= 18)
    {
        status = "Совершеннолетний";
    } else
    {
        status = "Несовершеннолетний";
    }
    Console.WriteLine($"Имя: {name}\nВозраст: {age}\nСтатус: {status}");
}

ShowProfile("Шон", 16);
ShowProfile("Сакура", 26);
ShowProfile("Мия", 29);