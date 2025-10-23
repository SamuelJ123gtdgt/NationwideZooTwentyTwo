namespace Zoom_Class_Library
{
    public class Animal //Data set. Characteristics with the class Animal
    {
        // Properties
        private string name = "Duck";
        private string colour = "Yellow";
        private int age = 2;
        private int limbCount = 4; //(private field) Backing field for the LimbCount property.
        public static int Count { get; set; } = 0;
        // Static means it belongs to the class itself, not to any specific instance of the class (shared variable).

        public Animal(string name="Duck", string colour="Yellow", int age=2, int limbCount=4) //Constructor method has same name as class it is inside. No return type.
        { //I need to link these parameters into the properties above.
            this.name = name; //The "this" keyword refers to the current instance of the class.
            this.colour = colour;
            this.age = age;
            this.limbCount = limbCount;
            Count++; // Increment the static count variable each time an Animal instance is created.

        }
        // Property always has capital letter. Association does not. 
        public int Age//Auto-implemented property for Age.
        {
            set
            {
                if (value < 0)
                {
                    value = 0; // Ensure age is not negative
                }
                this.age = value;
            }
        }
    
        private List<string> validColours = new List<string>()
        {
            "Brown",
            "Black",
            "White",
            "Grey",
            "Yellow",
            "Pink",
            "Green",
            "Blue",
            "Red",
            "Orange",
            "Black and White"
        };

        public string Colour
        {
            get { return Colour; }
            set
            {
                if (!validColours.Contains(value))
                {
                    value = "Brown";
                }
                colour = value;
            }
        }
        public string Name //Auto-implemented property for Name
        {
            set
            {
                while (value.Length <= 1) // the string isn't long enough (will continue until corrected)
                {
                    value += "*"; // Append an asterisk to make it longer 
                }
                this.name = value; 
            }

            get
            {
                return this.name;
            }
        }

        public int LimbCount //This is known as a "full fat" property with getter and setter methods. 
        {
            set 
            {
               if (value < 0) //Setter method to set the limb count property.
                {
                    value = 0; // Ensure limb count is not negative
                }
                
                this.limbCount = value;
            }

            get
            {
                return this.limbCount; //Getter method to get the limb count property.

            }
        }

        // Actions/Functionality of the Animal class
        public string Speak()
        {
            return "Quack";
        }
        public string Eat(string food)
        {
            return $"{name} is eating {food}.";
        }
        public string Move(string direction)
        {
            return $"{name} is moving {direction}.";
        }

        public override string ToString()
        {
            return $"Animal(Name: {name}, Colour: {colour}, Age: {age}, LimbCount: {limbCount})";
        }

        //Nothing in here is THE animal. It is the rules.
    }
}
