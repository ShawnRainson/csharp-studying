//Задание 1. Приветствие
void SayHello()
{
    Console.WriteLine("Привет!");
    Console.WriteLine("Я изучаю C#");
    Console.WriteLine("Сегодня я изучаю методы");
}

SayHello();

//Задание 2. Повторный вызов
void PrintLine()
{
    Console.WriteLine("-------------");
}

PrintLine();
PrintLine();
PrintLine();

//Задание 3. Информация о себе
void ShowName()
{
    Console.WriteLine("Shawn");
}

void ShowAge()
{
    Console.WriteLine(22);
}

void ShowHobby()
{
    Console.WriteLine("Computer games");
}

ShowName();
ShowAge();
ShowHobby();

//Задание 4. Простое меню
void ShowMenu()
{
    Console.WriteLine("===== МЕНЮ =====");
    Console.WriteLine($"1. Начать игру\n2. Настройки\n3. Выход");
    Console.WriteLine("================");
}

ShowMenu();
ShowMenu();

//Задание 5. Методы вызывают методы
void ShowWelcome()
{
    Console.WriteLine("Дщбро пожаловать в игру!");
}

void StartProgram()
{
    ShowWelcome();
    ShowMenu();
}

StartProgram();

//Задание 6. Мини-проект «Моя первая программа с методами»
void ShowGreeting()
{
    Console.WriteLine("Здравствуйте!");
}

void ShowFinish()
{
    Console.WriteLine("Конец программы");
}

void ShowInfo()
{
    Console.WriteLine("Это тестовая программа");
}

void MiniProject()
{
    ShowGreeting();
    PrintLine();
    ShowInfo();
    PrintLine();
    ShowFinish();
}

MiniProject();