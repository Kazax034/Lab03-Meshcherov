
Console.WriteLine();
Console.WriteLine("Проверка числа");

Console.Write("Введите целое число: ");
int number = int.Parse(Console.ReadLine());

bool isEven = number % 2 == 0;

Console.WriteLine($"Число чётное: {isEven}");


Console.WriteLine();
Console.WriteLine("Задание 2. Инкремент");

int x = 5;
Console.WriteLine($"x++: {x++}");
Console.WriteLine($"После x++: {x}");

int y = 5;
Console.WriteLine($"++y: {++y}");
Console.WriteLine($"После ++y: {y}");

int z = 5;
int result = z++ + ++z;
Console.WriteLine($"z++ + ++z: {result}");
Console.WriteLine($"Итоговое z: {z}");


Console.WriteLine();
Console.WriteLine("Калькулятор скидки");

Console.Write("Введите сумму покупки: ");
double purchaseAmount = double.Parse(Console.ReadLine());

Console.Write("Есть карта клиента? (1 - да, 0 - нет): ");
int cardInput = int.Parse(Console.ReadLine());
bool hasCard = cardInput == 1;

Console.Write("Количество товаров: ");
int productCount = int.Parse(Console.ReadLine());

bool enoughAmount = purchaseAmount >= 3000;
bool enoughProducts = productCount >= 3;

bool eligibleForDiscount =
    (enoughAmount && enoughProducts) || hasCard;

Console.WriteLine($"Сумма от 3000: {enoughAmount}");
Console.WriteLine($"Товаров не меньше 3: {enoughProducts}");
Console.WriteLine($"Есть карта: {hasCard}");
Console.WriteLine($"Положена скидка: {eligibleForDiscount}");



