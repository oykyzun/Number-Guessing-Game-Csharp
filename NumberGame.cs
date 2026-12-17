
// input for a number generator

int number = 6;


// ask for the number

Console.WriteLine("What is the number?");

// answer on the input area

string no = Console.ReadLine();
int x = Int32.Parse(no);

// yes, it is correct. or no, the number is: bla bla 

if (x == number)
{
    Console.WriteLine("yes, it is correct.");
}

else 
{
    Console.WriteLine("no, the correct answer is " + number + ".");
}