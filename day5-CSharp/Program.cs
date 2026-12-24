class Character
{
	public string Name;
	public int Health = 100;
}

Character hero1 = new Character();
hero1.Name = "Arjun";

Character hero2 = new Character();
hero2.Name = "Maya";

Console.WriteLine($"{hero1.Name} - HP : {hero1.Health});
Console.WriteLine($"{hero2.Name} - HP : {hero2.Health});
