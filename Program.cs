
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

Console.BackgroundColor = ConsoleColor.DarkBlue;

System.Console.WriteLine("-----------------------------------------");

//---------------Task1------------------
//What is the difference between a List<T> and an Array?
// hardsh objectan ki da darnsh digar objectora megira (element) colectioni elementohan farqiyatsh bosha List behtaray ay arrayda baroi ki funksiyahoi ziyod dora List metonm razmersha kam yo ziyod knem, va digar methodo dora ki kori mora oson mekna array nadora ixe methodo razmersha alish kada namesha 



//---------------Task2------------------
//What is inheritance?
//inheritance yak chasti (pravilai) kodanavisi OOP hay yane mersodihi, maqsadsh meros dodanay, fields qati methodo merso metem da yagon classi diga bad u classa child megem ay classa ki inherit meknem parent megansh



//---------------Task3------------------
//What is Polymorphism and Virtual Methods?
//Polymorphism tarzi kodnavisi ki ma virtual and override methods kor mekna yak method virtual mesozem da chand class inherit meknemsh neki vazifahoi gunoguna ijro mekna amu yak method ba vositai override




//---------------Task4------------------
//What is Abstract classes and Abstract methods?
// Iham namudi classay ki mesozem faqat baroi inherit kadanay nametonm ay i object soxta, metodoi Abstract yane vaqte mesozem methoda ba abstract da classe ki inherit meknem abizatelniyay ki amu methodam boyad navisem




//---------------Task5------------------


// Student s1 = new Student("Ali", "Dushanbe", "IT", 2025, 5830);
// Student s2 = new Student("Muhammad", "Kulob", "Doctor", 2020, 1500);

// Stuff st1 = new Stuff("Kor", "Khujand", "Hijo", 1000);
// Stuff st2 = new Stuff("Bor", "Garm", "Yakjo", 850);


// public class Person
// {
//       public string? Name { get; set; }
//       public string? Address { get; set; }

//       public Person(string name, string address)
//       {
//             Name = name;
//             Address = address;
//       }

//       public string GetName()
//       {
//             return Name != null ? Name : "";
//       }

//       public string GetAddress()
//       {
//             return Address != null ? Address : "";
//       }

//       public void SetAddress(string newAddress)
//       {
//             Address = newAddress;
//       }
// }


// public class Student : Person
// {
//       public string? Program { get; set; }
//       public int Year { get; set; }
//       public double Fee { get; set; }

//       public Student(string name, string address, string program, int year, double fee) : base(name, address)
//       {
//             Program = program;
//             Year = year;
//             Fee = fee;
//       }

//       public string GetProgram()
//       {
//             return $"{Name} is studying in {Program}";
//       }
//       public void SetProgram(string program)
//       {
//             Program = program;
//       }

//       public int GetYear()
//       {
//             return Year;
//       }
//       public void SetYear(int year)
//       {
//             Year = year;
//       }

//       public double GetFee()
//       {
//             return Fee;
//       }
//       public void SetFee(double fee)
//       {
//             Fee = fee;
//       }

//       public override string ToString()
//       {
//             return $"Student: {Name}. Address: {Address}, studies in {Program}. Year: {Year}. Fee: {Fee}";
//       }
// }


// public class Stuff : Person
// {
//       public string? School { get; set; }
//       public double Pay { get; set; }

//       public Stuff(string name, string address, string school, double pay) : base(name, address)
//       {
//             School = school;
//             Pay = pay;
//       }

//       public string GetSchool()
//       {
//             return $"Stuff {Name} studies in {School}";
//       }
//       public void SetSchool(string school)
//       {
//             School = school;
//       }

//       public double GetPay()
//       {
//             return Pay;
//       }
//       public void SetPay(double pay)
//       {
//             Pay = pay;
//       }

//       public override string ToString()
//       {
//             return $"Stuff: {Name}. Address: {Address}, studies in {School}. Pay: {Pay}";
//       }
// }







//---------------Task6------------------


Cat cat1 = new Cat("Angelina");
Dog dog1 = new Dog("Max");
System.Console.WriteLine(cat1.Name + " " + dog1.Name);
cat1.Greets();
dog1.Greets();
string anotherDog = "Sozi";
dog1.Greets(anotherDog);

BigDog bg1 = new BigDog("Kad");
bg1.Greets();
bg1.Greets(anotherDog);
bg1.GreetsToDog();

public abstract class Animal
{
      public string? Name { get; set; }

      public Animal(string name)
      {
            Name = name;
      }

      public abstract void Greets();
}

public class Cat : Animal
{
      public Cat(string name) : base(name) { }

      public override void Greets()
      {
            System.Console.WriteLine("Meow");
      }
}

public class Dog : Animal
{
      public Dog(string name) : base(name) { }

      public override void Greets()
      {
            System.Console.WriteLine("Woof");
      }

      public virtual void Greets(string anotherDog)
      {
            System.Console.WriteLine("Woooof");
      }
}

public class BigDog : Dog
{
      public BigDog(string name) : base(name) { }

      public override void Greets()
      {
            System.Console.WriteLine("Woow");
      }
      public override void Greets(string anotherDog)
      {
            System.Console.WriteLine("Wooooow");
      }

      public void GreetsToDog()
      {
            System.Console.WriteLine("Wooooooooooow");
      }
}






//---------------Task7------------------

// List<int> list = new List<int>() { 1, 0, 5, -4, 5, 10, -80, 24, 0, -4, 100, 24, 45, 6, -1 };


// int mx = int.MinValue;
// for (int i = 0; i < list.Count; ++i)
// {
//       mx = Math.Max(mx, list[i]);
// }
// System.Console.WriteLine(mx);



// for (int i = 0; i < list.Count; ++i)
// {
//       for (int j = i + 1; j < list.Count; ++j)
//       {
//             if (list[i] == list[j])
//             {
//                   list.RemoveAt(j);
//             }
//       }
// }
// foreach (var item in list)
// {
//       System.Console.Write(item + " ");
// }
// System.Console.WriteLine();


// for (int i = 0; i < list.Count; ++i)
// {
//       for (int j = 0; j < list.Count - 1; ++j)
//       {
//             if (list[j] > list[j + 1])
//             {
//                   int a = list[j];
//                   list[j] = list[j + 1];
//                   list[j + 1] = a;
//             }
//       }
// }
// foreach (var item in list)
// {
//       System.Console.Write(item + " ");
// }
// System.Console.WriteLine();


// for (int i = 0; i < list.Count; ++i)
// {
//       if (list[i] < 0)
//             list[i] = 0;
// }
// foreach (var item in list)
// {
//       System.Console.Write(item + " ");
// }