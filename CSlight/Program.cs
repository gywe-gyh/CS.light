using System.Collections.Concurrent;
string tIM = "Перевод минут в другие единицы времени";
string KM = "перевод километров в меньшие единицы измерения";
string S = "площадь квадрата/прямоугольника";
string triangleS = "площадь треугольника";
string TheoremaP = "гипотенуза по теореме пифагора";
string exponentiation = "Возведение в степень";
// выбор действа:
Console.Write($"Выберите, что хотите сделать: 1 - {tIM},2 - {KM},3 - {S},4 - {triangleS},5 - {TheoremaP},6 - {exponentiation}");
int choice = Convert.ToInt32(Console.ReadLine());
if (choice == 1)
{
    Console.Write("Введите время в минутах: ");
    int timeInMinutes = Convert.ToInt32(Console.ReadLine());
    int hours;
    int minutes;
    int seconds;
    hours = timeInMinutes / 60;
    minutes = timeInMinutes % 60;
    seconds = timeInMinutes * 60;
    Console.WriteLine($"Часов: {hours}");
    Console.WriteLine($"Минут: {minutes}");
    Console.WriteLine($"Секунд: {seconds}");
}
else if (choice == 2)
{
    Console.Write("Введите расстояние в километрах:");
    int distanceInKilometrs = Convert.ToInt32(Console.ReadLine());
    int meters = distanceInKilometrs * 1000;
    int santimetrs = distanceInKilometrs * 100000;
    Console.WriteLine($"Метров: {meters}");
    Console.WriteLine($"Сантиметров: {santimetrs}");
}
 else if (choice == 3)
{
    Console.Write("Введите сторону а: ");
    float a = Convert.ToSingle(Console.ReadLine());
    Console.Write("Введите сторону b: ");
    float b = Convert.ToSingle(Console.ReadLine());
    float result = a * b;
    Console.WriteLine($"S = {result}");
}
else if (choice == 4)
{
    Console.Write("Введите сторону а: ");
    float a = Convert.ToSingle(Console.ReadLine());
    Console.Write("Введите сторону b: ");
    float b = Convert.ToSingle(Console.ReadLine());
    Console.Write("Введите высоту: ");
    float h = Convert.ToSingle(Console.ReadLine());
    float result = (a * b) / h;
    Console.WriteLine($"S = {result}");

}
else if (choice == 5)
{

    Console.Write("Введите сторону а: ");
    float a = Convert.ToSingle(Console.ReadLine());
    Console.Write("Введите сторону b: ");
    float b = Convert.ToSingle(Console.ReadLine());
    float degree2 = (b*b) + (a*a);
    float findTheSquareRoot = Convert.ToSingle(Math.Sqrt(degree2));
    Console.WriteLine($"C^2 = {findTheSquareRoot}");
}
else if (choice == 6)
{
    Console.Write("Введите основание: ");
    int baseNumber = Convert.ToInt32(Console.ReadLine());
    Console.Write("Введите степень: ");
    int degree = Convert.ToInt32(Console.ReadLine());
    int result = Convert.ToInt32(Math.Pow(baseNumber,degree));
    Console.WriteLine(result);
    Console.ReadKey();
}



