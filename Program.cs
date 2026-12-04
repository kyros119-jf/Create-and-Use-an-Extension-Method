using Create_and_Use_an_Extension_Method;

Console.WriteLine("Enter a number to check if it is even or odd: ");
int checkedNumber = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"The number {checkedNumber} is {(checkedNumber.IsEvenNumber() ? "even" : "odd")}.");