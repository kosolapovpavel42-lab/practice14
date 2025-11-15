using System;
namespace practice14
{
//ex1
    class Instrument
    {
        public virtual void Play() => Console.WriteLine("Играет музыка...");
    }
    class Guitar : Instrument
    {
        public override void Play() => Console.WriteLine("Брень-брень!"); 
    }
    class Drum : Instrument
    {
        public override void Play() => Console.WriteLine("Бум-бум!");
        
    }
//ex2
    class Message
    {
        public virtual void Send() => Console.WriteLine("Сообщение отправлено.");
    }
    class Email : Message
    {
        public override void Send() => Console.WriteLine("Email отправлен!");
    }
    class SMS : Message
    {
        public override void Send() => Console.WriteLine("SMS отправлено!");
    }
//ex3
    class Food
    {
        public virtual void Eat() => Console.WriteLine("Едим...");
    }
    class Pizza : Food
    {
        public override void Eat() => Console.WriteLine("Едим пиццу!");
    }
    class Burger : Food
    {
        public override void Eat() => Console.WriteLine("Едим бургер!");
    }
//ex4
    abstract class Shape
    {
        public abstract string Draw();
    }
    class Circle : Shape
    {
        public override string Draw()
        {
            return "Рисую круг";
        }
    }
    class Triangle : Shape
    {
        public override string Draw()
        {
            return "Рисую треугольник";
        }
    }
//ex5
    class Player
    {
        public virtual void Attack() => Console.WriteLine("Атакую!");
    }
    class Warrior : Player
    {
        public override void Attack() => Console.WriteLine("Рублю мечом!");

    }
    class Archer : Player
    {
        public override void Attack() => Console.WriteLine("Стреляю из лука!");
    }
    internal class Program
    {
        static void Main(string[] args)
        {
//ex1
            Instrument[] band = { new Guitar(), new Drum(), new Instrument() };
            foreach (var item in band)
            {
                item.Play();
            }
            Console.WriteLine();

//ex2
            Message[] messages = { new Email(), new SMS(), new Message() };
            foreach (var item in messages)
            {
                item.Send();
            }
            Console.WriteLine();

//ex3
            Food[] lunch = { new Pizza(), new Burger(), new Food() };
            foreach (var item in lunch)
            {
                item.Eat();
            }
            Console.WriteLine();

//ex4
            Shape[] shapes = { new Circle(), new Triangle() };
            foreach (var shape in shapes)
            {
                Console.WriteLine(shape.Draw());
            }
            Console.WriteLine();

//ex5
            Player[] team = { new Warrior(), new Archer(), new Player() };
            foreach (var player in team)
            {
                player.Attack();
            }
            Console.ReadKey();
        }
    }
}