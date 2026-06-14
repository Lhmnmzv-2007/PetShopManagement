using System;

namespace PetShopManagement
{
    public abstract class Pet
    {
        public string Nickname { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public int Energy { get; protected set; }
        public decimal Price { get; protected set; }
        public int MealQuantity { get; protected set; }
        protected int Level { get; set; }
        private int XP { get; set; }

        protected Pet(string nickname, int age, string gender, int energy, decimal price, int level)
        {
            Nickname = nickname;
            Age = age;
            Gender = gender;
            Energy = Clamp(energy, 0, 100);
            Price = price;
            MealQuantity = 0;
            Level = level;
            XP = 0;
        }

        public virtual void Eat(int amount = 10)
        {
            Energy = Clamp(Energy + amount * 2, 0, 100);
            MealQuantity += amount;
            Console.WriteLine($"{Nickname} yemek yedi (+{amount * 2} enerji). Cari enerji: {Energy}");
            XP += amount * 5;
            if (XP >= Level * 100)
            {
                XP = Level * 100 - XP;
                Level++;
                Age += 1;
                Price += amount * 5;
                Console.WriteLine($"{Nickname} boyudu! Yeni yas: {Age}, Yeni qiymet: {Price} AZN");
            }
        }

        public virtual void Sleep(int hours = 3)
        {
            Energy = Clamp(Energy + hours * 15, 0, 100);
            Console.WriteLine($"{Nickname} yatdi (+{hours * 15} enerji). Cari enerji: {Energy}");
        }

        public virtual void Play(int minutes = 10)
        {
            int energyLoss = minutes * 3;
            Energy = Clamp(Energy - energyLoss, 0, 100);
            Console.WriteLine($"{Nickname} oynadi (-{energyLoss} enerji). Cari enerji: {Energy}");

            if (Energy == 0)
            {
                Console.WriteLine($" {Nickname} enerjisi bitdi! Artiq yatmaga gedir...");
                Sleep(4);
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{GetType().Name} - {Nickname} | Yas: {Age} | Cins: {Gender} | " +
                            $"Enerji: {Energy}/100 | Qiymet: {Price} AZN | Yediyi yem: {MealQuantity}");
        }

        protected int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }

 
    public class Cat : Pet
    {
        public Cat(string nickname, int age, string gender, decimal price = 150m, int level = 1)
            : base(nickname, age, gender, 80, price, level) { }
    }


    public class Dog : Pet
    {
        public Dog(string nickname, int age, string gender, decimal price = 200m, int level = 1)
            : base(nickname, age, gender, 90, price, level) { }
    }


    public class Bird : Pet
    {
        public Bird(string nickname, int age, string gender, decimal price = 80m, int level = 1)
            : base(nickname, age, gender, 60, price, level) { }
    }


    public class Fish : Pet
    {
        public Fish(string nickname, int age, string gender, decimal price = 50m, int level = 1)
            : base(nickname, age, gender, 40, price, level) { }

        public override void Play(int minutes = 10)
        {
            Console.WriteLine($"{Nickname} sakit uzur...");
        }
    }


    public class PetShop
    {
        private Pet[] allPets = new Pet[100];
        private int petCount = 0;

        public void AddPet(Pet pet)
        {
            if (petCount < allPets.Length)
            {
                allPets[petCount] = pet;
                petCount++;
                Console.WriteLine($"{pet.Nickname} elave edildi!");
            }
            else
            {
                Console.WriteLine("PetShop doludur!");
            }
        }

        public bool RemoveByNickname(string nickname)
        {
            for (int i = 0; i < petCount; i++)
            {
                if (allPets[i].Nickname.ToLower() == nickname.ToLower())
                {
                    for (int j = i; j < petCount - 1; j++)
                    {
                        allPets[j] = allPets[j + 1];
                    }
                    allPets[petCount - 1] = null;
                    petCount--;
                    Console.WriteLine($" {nickname} silindi.");
                    return true;
                }
            }
            Console.WriteLine($" {nickname} tapilmadi.");
            return false;
        }

        public void ShowAllPets()
        {
            Console.WriteLine("\n==================== BUTUN HEYVANLAR ====================");

            for (int i = 0; i < petCount; i++)
            {
                allPets[i].ShowInfo();
            }
        }

        public void ShowStatistics()
        {
            int totalFood = 0;
            decimal totalPrice = 0;

            for (int i = 0; i < petCount; i++)
            {
                totalFood += allPets[i].MealQuantity;
                totalPrice += allPets[i].Price;
            }

            Console.WriteLine("\n==================== STATISTIKA ====================");
            Console.WriteLine($"Umumi yedirilen yem: {totalFood} vahid");
            Console.WriteLine($"Heyvanlarin umumi qiymeti: {totalPrice} AZN");
            Console.WriteLine($"Umumi heyvan sayi: {petCount}");
        }

        public Pet FindPet(string nickname)
        {
            for (int i = 0; i < petCount; i++)
            {
                if (allPets[i].Nickname.ToLower() == nickname.ToLower())
                    return allPets[i];
            }
            Console.WriteLine("Heyvan tapilmadi!");
            return null;
        }
    }

    class Program
    {
        static void Main()
        {
            PetShop shop = new PetShop();

            shop.AddPet(new Cat("Tom", 2, "Kisi", 250m, 1));
            shop.AddPet(new Cat("Luna", 1, "Disi", 180m, 1));
            shop.AddPet(new Dog("Rex", 3, "Kisi", 420m, 1));
            shop.AddPet(new Bird("Chico", 1, "Kisi", 95m, 1));
            shop.AddPet(new Fish("Nemo", 1, "Kisi", 60m, 1));

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("==================== PETSHOP IDAREETME SISTEMI ====================");
                Console.WriteLine("1. Butun heyvanlari goster");
                Console.WriteLine("2. Heyvana emeliyyat et (Eat/Sleep/Play)");
                Console.WriteLine("3. Yeni heyvan elave et");
                Console.WriteLine("4. Heyvani sil");
                Console.WriteLine("5. Statistika");
                Console.WriteLine("0. Cixis");
                Console.Write("Secim: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        shop.ShowAllPets();
                        break;

                    case "2":
                        shop.ShowAllPets();
                        ActionOnPet(shop);
                        break;

                    case "3":
                        AddNewPet(shop);
                        break;

                    case "4":
                        Console.Write("Silinecek heyvanin adi: ");
                        shop.RemoveByNickname(Console.ReadLine());
                        break;

                    case "5":
                        shop.ShowStatistics();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Uğurlar!");
                        break;

                    default:
                        Console.WriteLine("Yanlis secim!");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nDavam etmek ucun 1 bas");
                    string eded= Console.ReadLine(); 
                    if (eded !="1") running = false;
                }
            }
        }

        static void ActionOnPet(PetShop shop)
        {
            Console.Write("Heyvan adi: ");
            string name = Console.ReadLine();
            Pet pet = shop.FindPet(name);
            if (pet == null) return;
            bool running = true;

            while (running)
            { 
            Console.WriteLine("1. Yemek yedir  2. Yatizdir  3. Oynat");
            string act = Console.ReadLine();

            if (act == "1") pet.Eat(15);
            else if (act == "2") pet.Sleep(5);
            else if (act == "3") pet.Play(12);

            if (running)
                {
                    Console.WriteLine("\nDavam etmek ucun 1 bas");
                    string eded = Console.ReadLine();
                    if (eded != "1") running = false;
                }
            }
        }

        static void AddNewPet(PetShop shop)
        {
            Console.Write("Nov (cat/dog/bird/fish): ");
            string type = Console.ReadLine().ToLower();
            Console.Write("Ad: ");
            string name = Console.ReadLine();
            Console.Write("Yas: ");
            int age = int.Parse(Console.ReadLine() ?? "1");
            Console.Write("Cins (Kisi/Disi): ");
            string gender = Console.ReadLine();

            Pet pet = null;
            if (type == "cat") pet = new Cat(name, age, gender);
            else if (type == "dog") pet = new Dog(name, age, gender);
            else if (type == "bird") pet = new Bird(name, age, gender);
            else if (type == "fish") pet = new Fish(name, age, gender);

            if (pet != null)
                shop.AddPet(pet);
        }
    }
}