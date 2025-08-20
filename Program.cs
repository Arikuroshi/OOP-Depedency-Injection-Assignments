namespace OOP_Depedency_Injection_Assignments
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string menuChoice;
            Console.WriteLine("Hello, World!");
            Console.WriteLine("Welcome to the OOP DI Assignment: Please choose which of the Assignments you want to run");
            Console.WriteLine("1. ILogger");
            Console.WriteLine("2. IPaymentProcessor");
            Console.WriteLine("3. IEmailSender");
            Console.WriteLine("4. IProductRepository");
            Console.WriteLine("5. IGameEngine");
            menuChoice = Console.ReadLine()!;


            switch(menuChoice)
            {
                case "1":
                    Console.WriteLine("You chose ILogger");
                    // Example usage of ILogger
                    ILogger consoleLogger = new ConsoleLogger();
                    ILogger fileLogger = new FileLogger(
                        System.IO.Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                            "log.txt"
                        )
                    );
                    ILogger userServiceLogger = new UserService(consoleLogger);
                    userServiceLogger.Log("This is a log message from UserService using ConsoleLogger.");
                    userServiceLogger = new UserService(fileLogger);
                    userServiceLogger.Log("This is a log message from UserService using FileLogger.");
                    break;
                case "2":
                    Console.WriteLine("You chose IPaymentProcessor");
                    // Example usage of IPaymentProcessor
                    IPaymentProcessor stripeProcessor = new StripePaymentProcessor();
                    IPaymentProcessor payPalProcessor = new PayPalPaymentProcessor();
                    CheckoutService checkoutService = new CheckoutService(stripeProcessor);
                    checkoutService.CompleteCheckout(100.00m);
                    checkoutService = new CheckoutService(payPalProcessor);
                    checkoutService.CompleteCheckout(200.00m);
                    break;
                case "3":
                    Console.WriteLine("You chose IEmailSender");
                    // Example usage of IEmailSender
                    IEmailSender smtpSender = new SmtpEmailSender();
                    IEmailSender consoleSender = new ConsoleEmailSender();
                    NotificationService notificationService = new NotificationService(smtpSender);
                    notificationService.NotifyUser("Email has been sent via SMTP", "Test Subject", "This is a test email body.");
                    notificationService = new NotificationService(consoleSender);
                    notificationService.NotifyUser("Email has been sent via Console", "Test Subject", "This is a test email body.");
                    break;
                case "4":
                    Console.WriteLine("You chose IProductRepository");
                    // Example usage of IProductRepository
                    ProductService productService = new ProductService(new InMemoryProductRepository());
                    productService.AddProduct("Laptop");
                    productService.AddProduct("Smartphone");
                    var products = productService.GetAllProducts();
                    Console.WriteLine("Products in InMemory Repository:");
                    foreach (var product in products)
                    {
                        Console.WriteLine($"- {product.ToString()}");
                    }
                    productService = new ProductService(new SqlProductRepository());
                    productService.AddProduct("Tablet");
                    products = productService.GetAllProducts();
                    Console.WriteLine("Products in SQL Repository:");
                    foreach (var product in products)
                    {
                        Console.WriteLine($"- {product.ToString()}");
                    }
                    break;
                case "5":
                    Console.WriteLine("You chose IGameEngine");
                    int gameChoice = 0;
                    // Example usage of IGameEngine
                    Console.WriteLine("Please choose which game you want to play: \n 1. Number Guessing game. \n 2. Rock, Paper, Scissor game.");
                    while (!int.TryParse(Console.ReadLine(), out gameChoice) || gameChoice < 1 || gameChoice > 2)
                    {
                        Console.WriteLine("Invalid input. Please enter a valid choice (1 or 2).");
                    }
                    switch (gameChoice)
                    {
                        case 1:
                            IGameEngine numberGuessingGame = new GuessNumberGame();
                            numberGuessingGame.Play();
                            break;
                        case 2:
                            IGameEngine rockPaperScissorsGame = new RockPaperScissorsGame();
                            rockPaperScissorsGame.Play();
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please select a valid game.");
                            return;
                    }
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select a valid option.");
                    return;
            }
        }
    }
}
