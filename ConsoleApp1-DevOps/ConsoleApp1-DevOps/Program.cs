//Start of the DevOps Journey
//Objective:
// -create a simple Console Programm and add pipeline Workflows on Github later to automatically build the program on push

using ConsoleApp1_DevOps;

int number1 = ReadNumber();
int number2 = ReadNumber();

Console.WriteLine("Sum = {0}", Calculator.AddNumbers(number1, number2));


int ReadNumber()
{
  bool check = false;
  int n = 0;

  while (!check)
  {
    Console.WriteLine("Type in a number:");
    check = int.TryParse(Console.ReadLine(), out n);
  }
  
  return n;
}
