using System;

namespace DesignPaterns
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Factory Design Pattern
            // LogisticsService logisticsService = new LogisticsService();
            // logisticsService.Send("Road");
            #endregion

            #region Builder Design Patter
            // ======================== Bad code =========================
            // Burger burger = new Burger("wheat", "veg", null, null, false);

            // ======================== Good code ========================
            // Burger plainBurger = new Burger.BurgerBuilder("wheat", "non-veg").Build();
            // Burger burgerWithCheese = new Burger.BurgerBuilder("wheat", "veg").WithCheese(true).Build();
            #endregion

            #region Abstract Factory Pattern
            // ======================== Bad Code ==========================
            // CheckoutService razorpayService = new CheckoutService("Razorpay");
            // razorpayService.Checkout(100);

            // ======================== Good Code ==========================
            CheckoutService indiaCheckout = new CheckoutService(new IndiaFactory(), "PayU");
            indiaCheckout.Checkout(200);

            CheckoutService usCheckout = new CheckoutService(new USFactory(), "Stripe");
            usCheckout.Checkout(450);
            #endregion
        }
    }

    #region Creational Design Patterns

    #region Factory Design Pattern
    public class LogisticsService
    {
        public void Send(string mode)
        {
            // if (mode == "Road")
            // {
            //     Logistics logistics = new Road();
            //     logistics.Send();
            // }
            // else if (mode == "Ship")
            // {
            //     Logistics logistics = new Ship();
            //     logistics.Send();
            // }

            Logistics? logistics = LogisticsFactory.GetLogistics(mode);
            logistics?.Send();
        }
    }

    public class LogisticsFactory
    {
        public static Logistics? GetLogistics(string mode)
        {
            if (mode == "Road")
                return new Road();
            else if (mode == "Ship")
                return new Ship();
            else
                return null;
        }
    }

    public interface Logistics
    {
        public void Send();
    }

    public class Road : Logistics
    {
        public void Send()
        {
            System.Console.WriteLine("Sent via road.");
        }
    }

    public class Ship : Logistics
    {
        public void Send()
        {
            System.Console.WriteLine("Sent via ship.");
        }
    }
    #endregion

    #region Builder Design Pattern
    public class Burger
    {
        // Manadatory fields
        private string? BunType;
        private string? Patty;

        // Optional fields
        private string? Sides;
        private List<string>? Toppings;
        private bool HasCheese;

        // ============================================ Bad code =========================================
        // public Burger(string bunType, string patty, string? sides, List<string>? toppings, bool cheese)
        // {
        //     this.BunType = bunType;
        //     this.Patty = patty;
        //     this.Sides = sides;
        //     this.Toppings = toppings;
        //     this.HasCheese = cheese;
        // }

        public Burger(BurgerBuilder burgerBuilder)
        {
            this.BunType = burgerBuilder.BunType;
            this.Patty = burgerBuilder.Patty;
            this.Sides = burgerBuilder.Sides;
            this.Toppings = burgerBuilder.Toppings;
            this.HasCheese = burgerBuilder.HasCheese;
        }

        public class BurgerBuilder
        {
            // Manadatory fields
            public string? BunType;
            public string? Patty;

            // Optional fields
            public string? Sides;
            public List<string>? Toppings;
            public bool HasCheese;

            public BurgerBuilder(string? bunType, string? patty)
            {
                this.BunType = bunType;
                this.Patty = patty;
            }

            public BurgerBuilder WithCheese(bool hasCheese)
            {
                this.HasCheese = hasCheese;
                return this;
            }

            public BurgerBuilder WithToppings(List<string>? toppings)
            {
                this.Toppings = toppings;
                return this;
            }

            public BurgerBuilder WithSides(string? sides)
            {
                this.Sides = sides;
                return this;
            }

            public Burger Build()
            {
                return new Burger(this);
            }
        }
    }
    #endregion

    #region Abstract Factory Pattern
    public interface PaymentGateway
    {
        public void ProcessPayment(decimal amount) { }
    }

    public class Razorpay : PaymentGateway
    {
        public void Processpayment(decimal amount)
        {
            System.Console.WriteLine("Payment done via Razorpay.");
        }
    }

    public class PayU : PaymentGateway
    {
        public void ProcessPayment(decimal amount)
        {
            System.Console.WriteLine("Payment done via Payu.");
        }
    }

    public class Stripe : PaymentGateway
    {
        public void ProcessPayment(decimal amount)
        {
            System.Console.WriteLine("Payment done via Stripe.");
        }
    }

    public interface Invoice
    {
        public void GenerateInvoice() { }
    }

    public class IndiaInvoice : Invoice
    {
        public void GenerateInvoice()
        {
            System.Console.WriteLine("Generated invoice for India.");
        }
    }

    public class USInvoice : Invoice
    {
        public void GenerateInvoice()
        {
            System.Console.WriteLine("Generated invoice for US.");
        }
    }

    public interface RegionFactory
    {
        PaymentGateway? CreatePaymentGateway(string gateway);
        Invoice? CreateInvoice();
    }

    public class IndiaFactory : RegionFactory
    {
        public PaymentGateway? CreatePaymentGateway(string gateway)
        {
            if (gateway == "Razorpay")
                return new Razorpay();
            else if (gateway == "PayU")
                return new PayU();
            else
                return null;
        }

        public Invoice? CreateInvoice()
        {
            return new IndiaInvoice();
        }
    }

    public class USFactory : RegionFactory
    {
        public PaymentGateway? CreatePaymentGateway(string gateway)
        {
            if (gateway == "Stripe")
                return new Stripe();
            return null;
        }

        public Invoice? CreateInvoice()
        {
            return new USInvoice();
        }
    }

    public class CheckoutService
    {
        #region Bad Code
        // private string? _gateway;

        // public CheckoutService(string gateway)
        // {
        //     this._gateway = gateway;
        // }

        // public void Checkout(decimal amount)
        // {
        //     PaymentGateway paymentGateway;
        //     if (this._gateway == "Razorpay")
        //     {
        //         paymentGateway = new Razorpay();
        //         paymentGateway.Processpayment(amount);
        //     }
        //     else if (this._gateway == "Payu")
        //     {
        //         paymentGateway = new PayU();
        //         paymentGateway.Processpayment(amount);
        //     }
        //     Invoice invoice = new IndiaInvoice();
        //     invoice.GenerateInvoice();
        // }
        #endregion

        private PaymentGateway? _paymentGateway;
        private Invoice? _invoice;
        private string? _gatewayType;
        public CheckoutService(RegionFactory regionFactory, string gatewayType)
        {
            this._gatewayType = gatewayType;
            this._paymentGateway = regionFactory.CreatePaymentGateway(gatewayType);
            this._invoice = regionFactory.CreateInvoice();
        }

        public void Checkout(decimal amount)
        {
            this._paymentGateway?.ProcessPayment(amount);
            this._invoice?.GenerateInvoice();
        }
    }
    #endregion

    #endregion
}
