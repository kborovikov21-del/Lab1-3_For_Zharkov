using Lab2.Flyweight;

var forest = new Forest();
var rng = new Random(1);

string[] names    = ["Дуб", "Берёза", "Ель"];
string[] colors   = ["тёмно-зелёный", "светло-зелёный", "белый"];
string[] textures = ["кора", "гладкая", "шершавая"];

Console.WriteLine("=== Посадка деревьев ===");
for (int i = 0; i < 12; i++)
{
    forest.PlantTree(
        rng.Next(100),
        rng.Next(100),
        names[rng.Next(names.Length)],
        colors[rng.Next(colors.Length)],
        textures[rng.Next(textures.Length)]
    );
}

Console.WriteLine("\n=== Отрисовка ===");
forest.DrawAll();
