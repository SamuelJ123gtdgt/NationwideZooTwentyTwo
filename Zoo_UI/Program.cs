using System.Drawing;
using System.Xml.Linq;
using Zoom_Class_Library; // Importing the Zoom_Class_Library namespace to access the Animal class

int animalCount = 0; // Variable to keep track of the number of Animal instances created

Animal animal = new Animal();
animal.Name = "Daffy the Duck"; // This sets name, overriding default value "Duck". 
animal.Colour = "Yellow"; // This sets colour, overriding default value "Yellow".
animal.Age = 5; // This sets age, overriding default value 2.
animal.LimbCount = 4; // This sets limbCount, overriding default value 4.

Animal anotherAnimal = new Animal(); // New instance of Animal class
anotherAnimal.Name = "Mickey the Mouse"; 
anotherAnimal.Colour = "Black"; 
anotherAnimal.Age = 3; 
anotherAnimal.LimbCount = -1;

Animal thirdAnimal = new Animal();
thirdAnimal.Name = "Tommy Toucan";
thirdAnimal.Colour = "Red"; 
thirdAnimal.Age = 7;
thirdAnimal.LimbCount = 4; 

string message = animal.Eat("bread"); // Calls the Eat method on the animal instance
string message2 = anotherAnimal.Eat("cheese"); // Calls the Eat method on the anotherAnimal instance
string message3 = thirdAnimal.Eat("fruits"); // Calls the Eat method on the thirdAnimal instance

Console.WriteLine(message); // Outputs: Daffy the Duck is eating bread.
Console.WriteLine(message2); // Outputs: Mickey the Mouse is eating cheese.
Console.WriteLine(message3); // Outputs: Tommy the Toucan is eating fruits.
Console.WriteLine(" "); // Blank line for better readability

Console.WriteLine(animal.ToString()); // Outputs the string representation of the animal instance
Console.WriteLine(anotherAnimal.ToString()); // Outputs the string representation of the anotherAnimal instance
Console.WriteLine(thirdAnimal.ToString()); // Outputs the string representation of the thirdAnimal instance 
Console.WriteLine(" "); // Blank line for better readability

// Creating a collection of Animal instances 
List<Animal> zooAnimals = new List<Animal>()
{
    animal,
    anotherAnimal,
    //thirdAnimal,
    new Animal("Leo the Lion", "Orange", 4, 4),
    new Animal("Ellie the Elephant", "Grey", 10, 4),
    new Animal("Zara the Zebra", "Black and White", 5, 4)
};
// Creating a list of Animal instances

zooAnimals.Add(new Animal("Gerry the Giraffe", "Yellow and Brown", 6, 4)); 
// Adding a new Animal instance to the list

Animal Animal8 = new Animal("Manny the Monkey", "Brown", 3, 4);

//Another example of adding an animal. 
Animal Animal11 = new Animal()
{
    Name = "Polly the Parrot",
    Colour = "Green",
    Age = 2,
    LimbCount = 4
};

Penguin pingu = new Penguin()
{
    Name = "Pingu the Penguin",
    Colour = "Black and White",
    Age = 4,
    LimbCount = 4
};
zooAnimals.Add(pingu);
pingu.Name = "Pingu";
Console.WriteLine(pingu.Waddle("north", 7));
Console.WriteLine(" "); // Blank line for better readability
pingu.QuiffLength = 12.5; // Setting the QuiffLength property specific to Penguin class

foreach (var zooAnimal in zooAnimals)
{
    Console.WriteLine(zooAnimal.Eat("Mentos"));
    if (zooAnimal is Penguin penguinAnimal)
    {
        Console.WriteLine($"{penguinAnimal.Name} has a quiff length of {penguinAnimal.QuiffLength} cm.");
    }
    Console.WriteLine(zooAnimal.ToString());
    Console.WriteLine(" "); // Blank line for better readability
}

Console.WriteLine($"There are currently {Animal.Count} animals."); // Outputs the total number of Animal instances created