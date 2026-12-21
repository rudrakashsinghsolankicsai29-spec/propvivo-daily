// Character p1 = new Warrior();
// Character p2 = new Mage();
// p1.attack();
// p2.attack();
// class Character{
//     public virtual void attack()
//     {
//         Console.WriteLine("Character attack");
//     }
// }
// class Warrior:Character {
//     public override void attack()
//     {
//         Console.WriteLine("A Warrior attacks with sword");
//     }
// }
// class Mage:Character {
//     public override void attack()
//     {
//         Console.WriteLine("A mage can use magic attack");
//     }
// }

// Dragon d = new Dragon();
// Mage m = new Mage();

// d.Fly();
// m.Heal();

// interface IFlyable {void Fly();}
// interface IHealble {void Heal();}

// class Dragon : IFlyable
// {
//     public void Fly()
//     {
//         Console.WriteLine("Dragon is flying");
//     }
// }
// class Mage : IHealble
// {
//     public void Heal()
//     {
//         Console.WriteLine("Mage is healing");
//     }
// }

// int []marks  = new int [4]{60, 70, 80, 90};

// // marks[0] = 60;
// // marks[1] = 70;
// // marks[2] = 80;
// // marks[3] = 90;

// Console.WriteLine($"First student marks : {marks[0]}");
// Console.WriteLine($"Total students : {marks.Length}");

// int [] prices = {450, 120, 900, 890};
// // prices.Sort();
// Array.Sort(prices);
// foreach (int price in prices)
// {
//     Console.Write($"The highest price is: {price[0]"});
// }

// var cities = new List<string> {"Jaipur", "Delhi", " Mumbai"};
// Console.WriteLine($"total cities: {cities.Count}");

// cities.Add("Surat");
// cities.Remove("Delhi"); 

// foreach (string city in cities)
// {
//     Console.WriteLine($"- {city}");
// }

var studentScore = new Dictionary<string, int>
{
    {"aarav", 88},
    {"priya", 94}
};

foreach (var entry in studentScore)
{
    Console.WriteLine($"{entry.Key}: {entry.Value}");
}

