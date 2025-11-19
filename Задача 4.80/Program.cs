
Console.Write("Введите a: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите b: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите c: ");
double c = Convert.ToDouble(Console.ReadLine());

double t;
t = a + b;
double c2;
c2 = a + c;
double c22;
c22 = b + c;
double i;
i = Math.Pow(a, 2);
double z;
z = Math.Pow(b, 2);
double p;
p = Math.Pow(c, 2);
double o;
o = i + z;
double u;
u = i + p;
double y;
y = z + p;
/*double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);*/

if ((t > c & c2 > b & c22 > a) & (o == p || u == z || y == i))
{
    Console.WriteLine($"Треугольник прямоугольный.");
}
else
{
    Console.WriteLine($"!НЕПРАВИЛЬНО!");
}