string menuOption = "";

do
{
    Console.WriteLine("====КАЛЬКУЛЯТОР====");
    Console.WriteLine("1. Сложение\n2. Вычитание\n3. Умножение\n4. Деление\n5. Остаток от деления\n0. Выход");
    Console.Write("Выберите операцию (1-0): ");
    menuOption = Console.ReadLine()!;
    int firstNum = 0;
    int secondNum = 0;

    switch (menuOption)
    {
        case "1":
        case "2":
        case "3":
        case "4":
        case "5":
              Console.Write("Введите первое число: ");
              firstNum = int.Parse(Console.ReadLine()!);
              Console.Write("Введите второе число: ");
              secondNum = int.Parse(Console.ReadLine()!);

              switch (menuOption)
            {
                case "1":
                     Console.WriteLine($"Результат: {firstNum + secondNum}");
                     break;

                case "2":
                     Console.WriteLine($"Результат: {firstNum - secondNum}");
                     break;
        
                case "3":
                     Console.WriteLine($"Результат: {firstNum * secondNum}");
                     break;
        
                case "4":
                     if (secondNum == 0)
                     {
                        Console.WriteLine("Ошибка: Второе число не может быть нулём!");
                    } else
                    {
                        double result = (double)firstNum / secondNum;
                        Console.WriteLine($"Результат: {result}");
                    }
                    break;
        
                case "5":
                     if (secondNum == 0)
                     {
                        Console.WriteLine("Ошибка: Второе число не может быть нулём!");
                     } else
                     {
                        Console.WriteLine($"Результат: {firstNum % secondNum}");
                    }
                    break;
            }

            break;
        
        case "0":
             Console.WriteLine("Выход");
             break;
        
        default:
              Console.WriteLine("Неизвестная команда!");
              break;
    }

} while (menuOption != "0");

Console.WriteLine("Конец программы!");