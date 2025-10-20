// 1. Antal gissningar
int gissningar = 0;

while (gissningar <=0 || gissningar > 5)
{
  Console.WriteLine("Hur många gissningar? [1-5]");
  string g = Console.ReadLine();
  bool success = int.TryParse(g, out gissningar);
  if (success == false)
  {
    Console.WriteLine("Inte en siffra!");
  }
  else if (gissningar <= 0)
  {
    Console.WriteLine("För lågt!");
  }
  else if (gissningar > 5)
  {
    Console.WriteLine("För högt!");
  }
}


// 2. Gissa
string ord = "teknik";
string gissning = "";

while (gissning != ord && gissningar > 0)
{
  Console.WriteLine("Skriv en gissning:");
  gissning = Console.ReadLine();
  if (gissning == ord)
  {
    Console.WriteLine("RÄTT!");
    // break;
  }
  else
  {
    Console.WriteLine("FEL!");
    gissningar--;
    // if (gissningar == 0)
    // {
    //   break;
    // }
  }
}

Console.ReadLine();