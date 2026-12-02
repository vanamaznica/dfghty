using System;

class ForeignPassport
{
    public string Number;
    public string FullName;
    public DateTime IssueDate;

    public ForeignPassport(string number, string fullName, DateTime issueDate)
    {
        if (number.Length != 9)
            throw new Exception("Wrong passport number");

        if (fullName == "")
            throw new Exception("Name cannot be empty");

        if (issueDate > DateTime.Now)
            throw new Exception("Wrong issue date");

        Number = number;
        FullName = fullName;
        IssueDate = issueDate;
    }

    public void Show()
    {
        Console.WriteLine("Number: " + Number);
        Console.WriteLine("Full name: " + FullName);
        Console.WriteLine("Issue date: " + IssueDate.ToShortDateString());
    }
}

class BankAccount
{
    public decimal Balance;

    public BankAccount(decimal balance)
    {
        if (balance < 0)
            throw new Exception("Wrong balance");

        Balance = balance;
    }

    public void Deposit(decimal money)
    {
        if (money <= 0)
            throw new Exception("Wrong amount");

        Balance += money;
    }

    public void Withdraw(decimal money)
    {
        if (money <= 0)
            throw new Exception("Wrong amount");

        if (money > Balance)
            throw new Exception("Not enough money");

        Balance -= money;
    }
}

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1. Number system calculator");
            Console.WriteLine("2. Word to digit");
            Console.WriteLine("3. Foreign passport");
            Console.WriteLine("4. Logical expression");
            Console.WriteLine("5. Bank account");
            Console.WriteLine("0. Exit");

            Console.Write("Choose task: ");
            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        NumberCalculator();
                        break;

                    case "2":
                        WordToDigit();
                        break;

                    case "3":
                        PassportTask();
                        break;

                    case "4":
                        LogicalExpression();
                        break;

                    case "5":
                        BankTask();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Wrong choice");
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
    }

    static void NumberCalculator()
    {
        Console.WriteLine("1. Decimal to binary");
        Console.WriteLine("2. Binary to decimal");
        Console.WriteLine("3. Decimal to hexadecimal");
        Console.WriteLine("4. Hexadecimal to decimal");

        Console.Write("Choose direction: ");
        string choice = Console.ReadLine();

        Console.Write("Enter number: ");
        string number = Console.ReadLine();

        int result;

        if (choice == "1")
        {
            if (!int.TryParse(number, out result))
                throw new Exception("Wrong number");

            Console.WriteLine(Convert.ToString(result, 2));
        }
        else if (choice == "2")
        {
            try
            {
                result = Convert.ToInt32(number, 2);
                Console.WriteLine(result);
            }
            catch
            {
                throw new Exception("Wrong binary number or int overflow");
            }
        }
        else if (choice == "3")
        {
            if (!int.TryParse(number, out result))
                throw new Exception("Wrong number");

            Console.WriteLine(Convert.ToString(result, 16).ToUpper());
        }
        else if (choice == "4")
        {
            try
            {
                result = Convert.ToInt32(number, 16);
                Console.WriteLine(result);
            }
            catch
            {
                throw new Exception("Wrong hexadecimal number or int overflow");
            }
        }
        else
        {
            throw new Exception("Wrong direction");
        }
    }

    static void WordToDigit()
    {
        Console.Write("Enter a number in words: ");
        string word = Console.ReadLine().ToLower();

        string[] words = { "zero", "one", "two", "three", "four",
                           "five", "six", "seven", "eight", "nine" };

        int number = Array.IndexOf(words, word);

        if (number == -1)
            throw new Exception("Unknown word");

        Console.WriteLine(number);
    }

    static void PassportTask()
    {
        Console.Write("Enter passport number (9 characters): ");
        string number = Console.ReadLine();

        Console.Write("Enter full name: ");
        string name = Console.ReadLine();

        Console.Write("Enter issue date (dd.MM.yyyy): ");
        DateTime date;

        if (!DateTime.TryParse(Console.ReadLine(), out date))
            throw new Exception("Wrong date");

        ForeignPassport passport = new ForeignPassport(number, name, date);
        passport.Show();
    }

    static void LogicalExpression()
    {
        Console.Write("Enter expression: ");
        string expression = Console.ReadLine().Replace(" ", "");

        string[] operators = { "<=", ">=", "==", "!=", "<", ">" };

        foreach (string op in operators)
        {
            int index = expression.IndexOf(op);

            if (index > 0)
            {
                string left = expression.Substring(0, index);
                string right = expression.Substring(index + op.Length);

                int a, b;

                if (!int.TryParse(left, out a) || !int.TryParse(right, out b))
                    throw new Exception("Wrong numbers");

                bool result = false;

                switch (op)
                {
                    case "<": result = a < b; break;
                    case ">": result = a > b; break;
                    case "<=": result = a <= b; break;
                    case ">=": result = a >= b; break;
                    case "==": result = a == b; break;
                    case "!=": result = a != b; break;
                }

                Console.WriteLine(result);
                return;
            }
        }

        throw new Exception("Wrong expression");
    }

    static void BankTask()
    {
        Console.Write("Enter starting balance: ");
        decimal balance;

        if (!decimal.TryParse(Console.ReadLine(), out balance))
            throw new Exception("Wrong balance");

        BankAccount account = new BankAccount(balance);

        while (true)
        {
            Console.WriteLine("\n1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Show balance");
            Console.WriteLine("0. Back");

            Console.Write("Choose operation: ");
            string choice = Console.ReadLine();

            if (choice == "0")
                break;

            if (choice == "3")
            {
                Console.WriteLine("Balance: " + account.Balance);
                continue;
            }

            Console.Write("Enter amount: ");
            decimal money;

            if (!decimal.TryParse(Console.ReadLine(), out money))
                throw new Exception("Wrong amount");

            if (choice == "1")
                account.Deposit(money);
            else if (choice == "2")
                account.Withdraw(money);
            else
                throw new Exception("Wrong operation");

            Console.WriteLine("Balance: " + account.Balance);
        }
    }
}
