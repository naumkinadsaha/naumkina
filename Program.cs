Console.WriteLine("Введите четырехзначное число");
int number=Convert.ToInt32(Console.ReadLine());
if (number < 1000 || number > 9999) ;
{
    Console.WriteLine("Число должно быть четырехзначным");
}
int dins1 = number /1000;
int dins2 = number /100%10;
int dins3 = number/10%10;
int dins4 = number%10;
int sum=dins1+ dins2 + dins3 + dins4;
Console.WriteLine(sum);