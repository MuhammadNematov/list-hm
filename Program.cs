// 1
List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

int sum = 0;

foreach (int number in numbers)
{
    sum += number;
}

Console.WriteLine(sum);


// 2
List<string> words = new List<string> { "hello", "world", "!" };

string concat = "";

foreach (string word in words)
{
    concat += word;
}

Console.WriteLine(concat);


// 3
List<DateTime> dates = new List<DateTime>
{
    new DateTime(2020, 10, 1),
    new DateTime(2022, 8, 15),
    new DateTime(2021, 4, 28)
};

dates.Sort();

Console.WriteLine("The sorted dates are:");

foreach (DateTime date in dates)
{
    Console.WriteLine(date.ToShortDateString());
}



// 4
List<double> numbers = new List<double> { 3.5, 2.7, 6.9, 1.2 };

double sum = 0;

foreach (double number in numbers)
{
    sum += number;
}

double average = sum / numbers.Count;

Console.WriteLine(average);



// 5
List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

List<int> evenNumbers = numbers.FindAll(x => x % 2 == 0);

foreach (int number in evenNumbers)
{
    Console.WriteLine(number);
}


// 6
List<bool> values = new List<bool> { true, true, true };

bool allTrue = values.All(x => x);

Console.WriteLine(allTrue);


// 7
List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

numbers.Remove(3);

foreach (int number in numbers)
{
    Console.WriteLine(number);
}

//8
List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

if (numbers.Contains(3))
{
    Console.WriteLine("Found");
}
else
{
    Console.WriteLine("Not Found");
}


// 9
List<string> names = new List<string>();

names.Add("Ali");
names.Add("Bob");
names.Add("John");

foreach (string name in names)
{
    Console.WriteLine(name);
}


// 10
Random random = new Random();

List<int> numbers = new List<int>();

for (int i = 0; i < 10; i++)
{
    numbers.Add(random.Next(1, 101));
}

foreach (int number in numbers)
{
    Console.WriteLine(number);
}