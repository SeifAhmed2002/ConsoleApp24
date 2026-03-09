using System.Diagnostics;

#region Part 01 : Theoretical Questions
Q1

Difference between Static Binding and Dynamic Binding

Static Binding

Happens at compile time.

The method to call is decided before the program runs.

Example: method overloading.

Dynamic Binding

Happens at runtime.

The method to call is decided while the program is running.

Example: method overriding.

Q2

Difference between Method Overloading and Method Overriding

Method Overloading

Same method name.

Different parameters.

Happens in the same class.

Example:

SetPrice(decimal price)
SetPrice(decimal basePrice, decimal multiplier)


Method Overriding

Child class provides its own version of a parent method.

Used with inheritance.

Happens at runtime.

Q3

Keywords used for Method Overriding

virtual

Used in the parent class.

Means the method can be overridden.

override

Used in the child class.

Means the method replaces the parent implementation.

base

Used to call the parent method inside the child class

#endregion
    using System;

namespace CinemaSystem
{
    class Program
    {
        static void Main(string[] args)
        {

            #region Main

            Console.WriteLine("========== Cinema Opened ==========");

            Cinema cinema = new Cinema("Cairo Cinema");
            cinema.OpenCinema();

            StandardTicket t1 = new StandardTicket("Inception", 120, "A-5");
            VIPTicket t2 = new VIPTicket("Avengers", 200, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 180, false);

            Console.WriteLine("\n========== SetPrice Test ==========");

            t1.SetPrice(150);
            t1.SetPrice(100, 1.5m);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            Console.WriteLine("\n========== All Tickets ==========");
            cinema.PrintAllTickets();

            Console.WriteLine("\n========== Process Single Ticket ==========");
            TicketProcessor.ProcessTicket(t2);

            cinema.CloseCinema();

            #endregion

        }
    }


    #region Ticket Base Class

    class Ticket
    {
        static int counter = 0;

        public int TicketId { get; }

        public string MovieName { get; set; }

        protected decimal Price;

        public decimal PriceAfterTax
        {
            get { return Price * 1.14m; }
        }

        public Ticket(string movie, decimal price)
        {
            counter++;
            TicketId = counter;
            MovieName = movie;
            Price = price;
        }

        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax}");
        }

        public void SetPrice(decimal price)
        {
            Price = price;
            Console.WriteLine($"Setting price directly: {price}");
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
            Console.WriteLine($"Setting price with multiplier: {basePrice} x {multiplier} = {Price}");
        }
    }

    #endregion


    #region StandardTicket

    class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string movie, decimal price, string seat)
            : base(movie, price)
        {
            SeatNumber = seat;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"  Seat: {SeatNumber}");
        }
    }

    #endregion


    #region VIPTicket

    class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }

        public decimal ServiceFee { get; set; } = 50;

        public VIPTicket(string movie, decimal price, bool lounge)
            : base(movie, price)
        {
            LoungeAccess = lounge;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            string lounge = LoungeAccess ? "Yes" : "No";
            Console.WriteLine($"  Lounge: {lounge} | Service Fee: {ServiceFee} EGP");
        }
    }

    #endregion


    #region IMAXTicket

    class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movie, decimal price, bool is3D)
            : base(movie, price)
        {
            Is3D = is3D;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            string type = Is3D ? "Yes" : "No";
            Console.WriteLine($"  IMAX 3D: {type}");
        }
    }

    #endregion


    #region Projector

    sealed class Projector
    {
        public void Start()
        {
            Console.WriteLine("Projector started.");
        }

        public void Stop()
        {
            Console.WriteLine("Projector stopped.");
        }
    }

    #endregion


    #region Cinema

    class Cinema
    {
        public string CinemaName { get; set; }

        Projector projector;

        Ticket[] tickets = new Ticket[20];

        public Cinema(string name)
        {
            CinemaName = name;
            projector = new Projector();
        }

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    break;
                }
            }
        }

        public void PrintAllTickets()
        {
            foreach (var t in tickets)
            {
                if (t != null)
                    t.PrintTicket();
            }
        }

        public void OpenCinema()
        {
            projector.Start();
        }

        public void CloseCinema()
        {
            Console.WriteLine("\n========== Cinema Closed ==========");
            projector.Stop();
        }
    }

    #endregion


    #region TicketProcessor

    static class TicketProcessor
    {
        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }
    }

    #endregion

}

