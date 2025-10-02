/* Курс: Шаблоны проектирования приложений

Тема: Модуль 04 Принципы проектирования
Баллы: 
Цель работы:

Научиться применять паттерн проектирования "Фабричный метод" для создания объектов в зависимости от их типа, без необходимости привязываться к конкретным классам.

Описание задачи:
Необходимо разработать систему для создания различных типов транспортных средств (Автомобиль, Мотоцикл, Самолет) с использованием паттерна "Фабричный метод". Каждый тип транспортного средства должен обладать своими уникальными характеристиками и поведением.
Шаги выполнения:
1.	Создайте интерфейс или абстрактный класс Transport:
o	Определите методы:
	void Move() – для отображения движения транспортного средства.
	void FuelUp() – для заправки топливом.
2.	Создайте классы, реализующие интерфейс Transport:
o	Car: Реализует методы Move() и FuelUp() с поведением, характерным для автомобиля.
o	Motorcycle: Реализует методы Move() и FuelUp() с поведением, характерным для мотоцикла.
o	Plane: Реализует методы Move() и FuelUp() с поведением, характерным для самолета.
3.	Создайте абстрактный класс TransportFactory с методом CreateTransport():
o	Метод должен возвращать объект типа Transport.
4.	Создайте конкретные фабрики для каждого типа транспорта:
o	CarFactory: Создает объекты типа Car.
o	MotorcycleFactory: Создает объекты типа Motorcycle.
o	PlaneFactory: Создает объекты типа Plane.
5.	Протестируйте систему в основном классе:
o	Реализуйте динамическое создание транспортных средств с помощью фабрик на основе пользовательского ввода.


Задание:
1.	Реализуйте указанные классы в проекте.
2.	Добавьте еще один тип транспортного средства (например, Велосипед) и реализуйте для него соответствующий класс и фабрику.
3.	Модифицируйте программу так, чтобы она запрашивала у пользователя дополнительную информацию, такую как модель и скорость транспорта. */

using System;

public interface ITransport
{
    void Move();
    void FuelUp();
    string Model { get; set; }
    int Speed { get; set; }
}

public class Car : ITransport
{
    public string Model { get; set; }
    public int Speed { get; set; }
    public Car(string model, int speed)
    {
        Model = model; Speed = speed;
    }

    public void Move() => Console.WriteLine($"Car {Model} движется со скоростью {Speed} км/ч");
    public void FuelUp() => Console.WriteLine($"Car {Model} заправляется бензином");
}

public class Motorcycle : ITransport
{
    public string Model { get; set; }
    public int Speed { get; set; }
    public Motorcycle(string model, int speed)
    {
        Model = model; Speed = speed;
    }

    public void Move() => Console.WriteLine($"Motorcycle {Model} движется со скоростью {Speed} км/ч");
    public void FuelUp() => Console.WriteLine($"Motorcycle {Model} заправляется бензином");
}

public class Plane : ITransport
{
    public string Model { get; set; }
    public int Speed { get; set; }
    public Plane(string model, int speed)
    {
        Model = model; Speed = speed;
    }
    public void Move() => Console.WriteLine($"Plane {Model} летит со скоростью {Speed} км/ч");
    public void FuelUp() => Console.WriteLine($"Plane {Model} заправляется авиационным топливом");
}

public class Bicycle : ITransport
{
    public string Model { get; set; }
    public int Speed { get; set; }
    public Bicycle(string model, int speed)
    {
        Model = model; Speed = speed;
    }

    public void Move() => Console.WriteLine($"Bicycle {Model} едет со скоростью {Speed} км/ч");
    public void FuelUp() => Console.WriteLine($"Bicycle {Model} не требует топлива — только силы ног!");
}

public abstract class TransportFactory
{
    public abstract ITransport CreateTransport(string model, int speed);
}

public class CarFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) =>
        new Car(model, speed);
}

public class MotorcycleFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) =>
        new Motorcycle(model, speed);
}

public class PlaneFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) =>
        new Plane(model, speed);
}

public class BicycleFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) =>
        new Bicycle(model, speed);
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Выберите тип транспорта (car/motorcycle/plane/bicycle):");
        string type = Console.ReadLine()?.ToLower();

        Console.Write("Введите модель: ");
        string model = Console.ReadLine();

        Console.Write("Введите скорость (км/ч): ");
        int speed = int.Parse(Console.ReadLine() ?? "0");

        TransportFactory factory = type switch
        {
            "car" => new CarFactory(),
            "motorcycle" => new MotorcycleFactory(),
            "plane" => new PlaneFactory(),
            "bicycle" => new BicycleFactory(),
            _ => throw new ArgumentException("Неизвестный тип транспорта")
        };

        ITransport transport = factory.CreateTransport(model ?? "Unknown", speed);

        transport.Move();
        transport.FuelUp();
    }
}