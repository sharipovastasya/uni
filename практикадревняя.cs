using System.Runtime.InteropServices;

Console.WriteLine("Введите количество студентов(1...50):");
int Colvosdtud= int.Parse(Console.ReadLine());
int[] ball=new int[Colvosdtud];

for (int i = 0; i < Colvosdtud; i++)
{
    Console.WriteLine($"Балл студента {i+1} (0...100):");
    ball[i]=int.Parse(Console.ReadLine());
}

int summball=0;
for (int i = 0; i < Colvosdtud; i++)
{
    summball += ball[i];
}
double sred = Math.Round(((double)summball/ Colvosdtud),1);

int bestresult = 0;
int beststud = 0;
for (int i = 0; i < Colvosdtud; i++)
{
    if (ball[i] > bestresult)
    {
        bestresult = ball[i];
        beststud = i+1;
    }
}

int neud=0;
int udov=0;
int hor=0;
int otl=0;

for (int i = 0; i < Colvosdtud; i++) //я хотела сделать это через свитч, но не знаю как прописать все case
{
    int chisloo = ball[i];
    if (chisloo>=0 && chisloo<=39)
    {
        neud++;
    }
    else if (chisloo>=40 && chisloo<=59)
    {
        udov++;
    }
    else if (chisloo>=60 && chisloo<=79)
    {
        hor++;
    }
    else if (chisloo>=80 && chisloo<=100)
    {
        otl++;
    }
}

int highersred=0;
for (int i = 0; i < Colvosdtud; i++)
{
    if  (ball[i] > sred)
    {
        highersred++;
    }
}

static string Stars(int chisl)
{
    string star = "";
    for (int i = 0; i < chisl; i++)
    {
        star += "*";
    }
    return star + " " + chisl;
}

Console.WriteLine($"Средний балл: {sred}");
Console.WriteLine($"Лучший результат: {bestresult} (студент № {beststud})");
Console.WriteLine($"Выше среднего: {highersred} из {Colvosdtud}");
Console.WriteLine(' ');
Console.WriteLine("Распределение оценок:");
Console.WriteLine($"неуд. (0-39)  | {Stars(neud)}");
Console.WriteLine($"удовл. (40-59)| {Stars(udov)}");
Console.WriteLine($"хор. (60-79)  |{Stars(hor)}");
Console.WriteLine($"отл. (80-100) |{Stars(otl)}");