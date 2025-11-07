namespace C_homework7
{
    class Device
    {
        public string Name { get; set; }
        public string Characteristics { get; set; }

        public Device(string name, string characteristics)
        {
            Name = name;
            Characteristics = characteristics;
        }

        public virtual void Sound()
        {
            Console.WriteLine("The device makes a sound.");
        }

        public virtual void Show()
        {
            Console.WriteLine($"Device name: {Name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"Description: {Characteristics}");
        }
    }

    class Kettle : Device
    {
        public Kettle(string name, string characteristics) : base(name, characteristics) { }

        public override void Sound()
        {
            Console.WriteLine("The kettle whistles: 'Shhhhh...'");
        }
    }

    class Microwave : Device
    {
        public Microwave(string name, string characteristics) : base(name, characteristics) { }

        public override void Sound()
        {
            Console.WriteLine("The microwave beeps: 'Beep-beep!'");
        }
    }

    class Car : Device
    {
        public Car(string name, string characteristics) : base(name, characteristics) { }

        public override void Sound()
        {
            Console.WriteLine("The car honks: 'Beep!'");
        }
    }

    class Steamship : Device
    {
        public Steamship(string name, string characteristics) : base(name, characteristics) { }

        public override void Sound()
        {
            Console.WriteLine("The steamship blows its horn: 'Hoooooonk!'");
        }
    }

    class Program
    {
        static void Main()
        {
            Device[] devices =
            {
                new Kettle("Philips Kettle", "1.7L volume, 2200W power"),
                new Microwave("Samsung MW500", "23L capacity, grill, timer"),
                new Car("Tesla Model 3", "Electric car, 283 HP"),
                new Steamship("Titanic II", "Passenger steamship, 46,000 tons")
            };

            foreach (var device in devices)
            {
                device.Show();
                device.Desc();
                device.Sound();
                Console.WriteLine(new string('-', 40));
            }

            Console.ReadKey();
        }
    }
}
