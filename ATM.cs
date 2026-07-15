using System.Transactions;

namespace project_Basic__C__part2
{
    internal class Program
    {
          static  int accountnumber = 0;
        static int pin = 0;
        static bool logged_in = false;
       static double amount = 0;
        static double balance = 0;
        static List<string > transaction =new List<string>();
       static int choice = 0;
        static void Main(string[] args)
        {
            do
            {
                if (!logged_in)
            {
                Console.WriteLine("1: craet new acount.");
                Console.WriteLine("2:Login");
                Console.WriteLine("3:Exit");
            }
            else
            {
                Console.WriteLine("1:check Balance");
                Console.WriteLine("2:Deposit");
                Console.WriteLine("3:Withdraw");
                Console.WriteLine("4:transaction history");
                Console.WriteLine("5:Exit");

            }
            Console.WriteLine("choose");
            choice = int.Parse(Console.ReadLine());
            
                if (!logged_in)
                {
                    switch (choice)
                    {
                        case 1:
                            CreateAccount();
                            break;
                        case 2:
                            login();
                            break;
                        case 3:
                            Exit();
                            break;
                    }
                }
                else
                {
                    switch (choice)
                    {
                        case 1:
                            Balance();
                            break;
                        case 2:
                            Deposit();
                            break;
                        case 3:
                            Withdraw();
                            break;
                        case 4:
                            transactions("show");
                            break;
                        case 5:
                            logged_in = false;
                            Exit();
                            break;
                    }
                }
            }
            while (choice != 3 || logged_in);
            
            
        }
        
        static void CreateAccount()
        {
            Console.WriteLine("to create account  enter your name");
            Random random = new Random();
            string name = Console.ReadLine();
             accountnumber = random.Next(99999, 1000000);
            Console.WriteLine("enter 4 digit pin");
             pin = int.Parse(Console.ReadLine());
            Console.WriteLine("Account Created");
            Console.WriteLine("your acvount Numbere:" + accountnumber);
        }
        static void login()
        {
            Console.WriteLine("enter account number");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("enter PIN:");
            int PIN = int.Parse(Console.ReadLine());
            if (num == accountnumber && PIN == pin)
            {
                logged_in = true;
                Console.WriteLine("login successful");
            }
            else
            {

                Console.WriteLine("wrong account or PIN");
            }
        }
        static int Exit()
        {
            return 0;
        }
        static void Balance()
        {
            Console.WriteLine("Balance =" + balance);
            transactions("Balance", 0);
        }

        static void Deposit()
        {
            Console.WriteLine("Amount: ");
            double amount = double.Parse(Console.ReadLine());
            balance += amount;
            Console.WriteLine("deposit successful");
            transactions("Deposit", amount);

        }
        static void Withdraw()
        {
            Console.WriteLine("Amount: ");
            double amount = double.Parse(Console.ReadLine());
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine("Withdraw successful");
                transactions("Withdraw", amount);

            }
            else
                Console.WriteLine(" insuccessful");
        }
       static void  transactions (string type, double amount = 0)
        {
            if (type == "show")
            {
                foreach (var item in transaction)
                {
                    Console.WriteLine(item);
                }
            }
            else
            {
                string record ="date"+ DateTime.Now + "|" + "\ntype: "+type + "\n amount: " + amount +"\n Balance:"+ balance;
                Console.WriteLine(record);
            }
        }
    }
}