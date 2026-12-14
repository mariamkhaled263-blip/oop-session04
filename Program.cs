/*
 * ASSIGNMENT 04 - Smart Delivery Management System
 * =================================================================
 * PART 01 - THEORETICAL QUESTIONS
 * =================================================================
 *
 * Q1 a) What is Abstraction in OOP?
 *   Abstraction means showing only the essential features of an object and
 *   hiding the implementation details. The caller knows WHAT an object does,
 *   not HOW it does it. In C# it is achieved with abstract classes and
 *   interfaces. Example: DeliveryReport calls GetTrackingStatus() without
 *   knowing which kind of shipment it is working with.
 *
 * Q1 b) Why is abstraction one of the four pillars of OOP?
 *   (The others are Encapsulation, Inheritance and Polymorphism.)
 *   - It reduces complexity: we work with simple, high-level contracts.
 *   - It reduces coupling: code depends on the contract, not the concrete class.
 *   - It supports extension: a new shipment type can be added without
 *     changing the code that uses the contract.
 *   - It improves maintainability: internal logic can change safely.
 *
 * Q2 a) Difference between an Abstract Class and an Interface?
 *   Abstract class:
 *     - Can hold fields, constructors and state.
 *     - Can mix abstract members with implemented ones.
 *     - Members can use any access modifier.
 *     - A class can inherit only ONE.
 *     - Models an "is-a" relationship (ExpressShipment is a Shipment).
 *   Interface:
 *     - Has no instance fields or instance constructors.
 *     - Defines a contract. Members are public by default. (Since C# 8 it
 *       can also provide default implementations.)
 *     - A class or struct can implement MANY.
 *     - Models a "can-do" capability (can be tracked, can be insured).
 *
 * Q2 b) When choose an Interface instead of an Abstract Class?
 *   - When unrelated types need the same behaviour.
 *   - When a type needs several capabilities at once.
 *   - When there is no shared state or shared code to inherit.
 *   - When a struct needs the contract (structs cannot inherit classes).
 *
 * Q2 c) Multiple abstract classes? Multiple interfaces?
 *   - Multiple abstract classes: NO. C# allows only one base class.
 *   - Multiple interfaces: YES. Example:
 *     class StandardShipment : Shipment, ITrackable, IInsurable
 *
 * =================================================================
 * PART 02 - PRACTICAL
 * =================================================================
 */

using System;
using System.Globalization;

namespace SmartDelivery
{
    public class DeliveryAddress
    {
        public string Country { get; }
        public string City { get; }
        public string Street { get; }

        public DeliveryAddress(string country, string city, string street)
        {
            Country = Guard.Text(country, nameof(country));
            City = Guard.Text(city, nameof(city));
            Street = Guard.Text(street, nameof(street));
        }

        public override string ToString() => $"{Street}, {City}, {Country}";
    }

    // Shared validation rules
    internal static class Guard
    {
        public static string Text(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{name} cannot be empty.", name);
            return value;
        }

        public static decimal Positive(decimal value, string name)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(name, $"{name} must be greater than zero.");
            return value;
        }

        public static decimal NotNegative(decimal value, string name)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(name, $"{name} cannot be negative.");
            return value;
        }
    }

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public abstract class Shipment
    {
        protected const decimal RatePerKg = 10m;

        private string _description = "";
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination = null!;

        public string TrackingCode { get; }

        public string Description
        {
            get => _description;
            set => _description = Guard.Text(value, nameof(Description));
        }

        public decimal Weight
        {
            get => _weight;
            set => _weight = Guard.Positive(value, nameof(Weight));
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set => _deliveryFee = Guard.NotNegative(value, nameof(DeliveryFee));
        }

        public DeliveryAddress Destination
        {
            get => _destination;
            set => _destination = value ?? throw new ArgumentNullException(nameof(Destination));
        }

        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = Guard.Text(trackingCode, nameof(trackingCode));
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Abstract members: every child must implement them
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string code, string description, decimal weight,
                                decimal fee, DeliveryAddress destination)
            : base(code, description, weight, fee, destination) { }

        public override decimal EstimatedCost => DeliveryFee + Weight * RatePerKg;

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; }

        public ExpressShipment(string code, string description, decimal weight,
                               decimal fee, DeliveryAddress destination, decimal extraFee)
            : base(code, description, weight, fee, destination)
        {
            ExtraFee = Guard.NotNegative(extraFee, nameof(extraFee));
        }

        public override decimal EstimatedCost => DeliveryFee + Weight * RatePerKg + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

        public decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public decimal CustomsFee { get; }

        public InternationalShipment(string code, string description, decimal weight,
                                     decimal fee, DeliveryAddress destination, decimal customsFee)
            : base(code, description, weight, fee, destination)
        {
            CustomsFee = Guard.NotNegative(customsFee, nameof(customsFee));
        }

        public override decimal EstimatedCost => DeliveryFee + Weight * RatePerKg + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");
            Console.WriteLine($"Tracking Code        : {TrackingCode}");
            Console.WriteLine($"Destination Country  : {Destination.Country}");
            Console.WriteLine($"Estimated Cost       : {EstimatedCost:0.##} EGP");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

        public decimal CalculateInsurance() => EstimatedCost * 0.12m;
    }

    // Depends only on interfaces, never on concrete shipment classes
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"{shipment.CalculateInsurance():F2} EGP");
        }
    }

    public class DeliveryCenter
    {
        private readonly Shipment[] _shipments = new Shipment[100];

        public int Count { get; private set; }

        public Shipment this[int index] =>
            index >= 0 && index < Count
                ? _shipments[index]
                : throw new ArgumentOutOfRangeException(nameof(index));

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || Count == _shipments.Length)
                return false;

            // Tracking codes must be unique
            for (int i = 0; i < Count; i++)
                if (_shipments[i].TrackingCode == shipment.TrackingCode)
                    return false;

            _shipments[Count++] = shipment;
            return true;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < Count; i++)
            {
                _shipments[i].PrintShipment();
                if (i < Count - 1)
                    Console.WriteLine("\n------------------------------------------\n");
            }
        }

        public void PrintTrackingStatuses()
        {
            DeliveryReport report = new DeliveryReport();

            for (int i = 0; i < Count; i++)
            {
                if (_shipments[i] is ITrackable trackable)
                {
                    report.PrintShipment(trackable);
                    Console.WriteLine();
                }
            }
        }
    }

    public static class Program
    {
        private const string Line = "==========================================";

        public static void Main()
        {
            // Keeps the decimal point as "." on any system language
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // a, b, c: create the shipments
            var standard = new StandardShipment("SH001", "Laptop", 2.5m, 70m,
                new DeliveryAddress("Egypt", "Cairo", "Tahrir Street"));

            var express = new ExpressShipment("SH002", "Mobile Phone", 2m, 50m,
                new DeliveryAddress("Egypt", "Alexandria", "Corniche Road"), 30m);

            var international = new InternationalShipment("SH003", "Documents", 5m, 150m,
                new DeliveryAddress("Germany", "Berlin", "Main Street"), 60m);

            // d: add them to the DeliveryCenter
            var center = new DeliveryCenter();
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e: print all shipment details
            Console.WriteLine(Line);
            Console.WriteLine("Delivery Center");
            Console.WriteLine(Line + "\n");
            center.PrintAllShipments();

            // f: print every tracking status
            Console.WriteLine("\n" + Line + "\n");
            Console.WriteLine("Tracking Status\n");
            center.PrintTrackingStatuses();

            // g: print every insurance cost
            var report = new DeliveryReport();
            Console.WriteLine(Line + "\n");
            Console.WriteLine("Insurance\n");
            Console.Write("Standard Shipment Insurance : ");
            report.PrintInsurance(standard);
            Console.Write("\nExpress Shipment Insurance : ");
            report.PrintInsurance(express);
            Console.Write("\nInternational Shipment Insurance : ");
            report.PrintInsurance(international);

            Console.WriteLine("\n" + Line + "\n");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            // h: ITrackable[] array (extra output after the expected output)
            Console.WriteLine("\n" + Line + "\n");
            Console.WriteLine("ITrackable[] Array\n");
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable item in trackables)
                report.PrintShipment(item);

            // i: IInsurable[] array
            Console.WriteLine("\nIInsurable[] Array\n");
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable item in insurables)
                report.PrintInsurance(item);
        }
    }
}