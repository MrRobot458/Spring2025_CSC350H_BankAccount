using System;
using System.Collections.Generic;

public class BankAccount
{
    // Fields
    private static int nextAccountId = 1000;
    private int accountId;
    private string customerName;
    private decimal balance;
    private List<string> transactions;

    // Properties to access instance variables
    public int AccountId
    {
        get { return accountId; }
    }

    public string CustomerName
    {
        get { return customerName; }
    }

    public decimal Balance
    {
        get { return balance; }
    }

    public List<string> Transactions
    {
        get { return new List<string>(transactions); } // Return copy for safety
    }

    // Constructor
    public BankAccount(string customerName, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException("Customer name cannot be empty.");
        }

        if (initialBalance < 0)
        {
            throw new ArgumentException("Initial balance cannot be negative.");
        }

        this.accountId = nextAccountId++;
        this.customerName = customerName;
        this.balance = initialBalance;
        this.transactions = new List<string>();

        // Record the initial deposit as a transaction
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        transactions.Add($"[{timestamp}] Account opened with initial deposit: ${initialBalance:F2}");
    }

    // Deposit method
    public bool Deposit(decimal amount)
    {
        // Validate deposit amount
        if (amount <= 0)
        {
            Console.WriteLine($"Deposit failed: Amount must be positive. Attempted: ${amount:F2}");
            return false;
        }

        // Process deposit
        balance += amount;
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        transactions.Add($"[{timestamp}] Deposit: +${amount:F2} | New Balance: ${balance:F2}");
        
        Console.WriteLine($"Deposit successful: ${amount:F2}");
        Console.WriteLine($"New Balance: ${balance:F2}");
        return true;
    }

    // Withdraw method
    public bool Withdraw(decimal amount)
    {
        // Validate withdrawal amount
        if (amount <= 0)
        {
            Console.WriteLine($"Withdrawal failed: Amount must be positive. Attempted: ${amount:F2}");
            return false;
        }

        // Check for sufficient funds
        if (amount > balance)
        {
            Console.WriteLine($"Withdrawal failed: Insufficient funds.");
            Console.WriteLine($"Requested: ${amount:F2} | Available: ${balance:F2}");
            return false;
        }

        // Process withdrawal
        balance -= amount;
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        transactions.Add($"[{timestamp}] Withdrawal: -${amount:F2} | New Balance: ${balance:F2}");
        
        Console.WriteLine($"Withdrawal successful: ${amount:F2}");
        Console.WriteLine($"New Balance: ${balance:F2}");
        return true;
    }

    // Displays account information
    public void DisplayAccountInfo()
    {
        Console.WriteLine("\n╔════════════════════════════════════════╗");
        Console.WriteLine("║          ACCOUNT INFORMATION           ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        Console.WriteLine($"Account ID:      {accountId}");
        Console.WriteLine($"Customer Name:   {customerName}");
        Console.WriteLine($"Current Balance: ${balance:F2}");
        Console.WriteLine($"Total Transactions: {transactions.Count}");
    }

    // Displays transaction history
    public void DisplayTransactionHistory()
    {
        Console.WriteLine("\n╔════════════════════════════════════════╗");
        Console.WriteLine("║        TRANSACTION HISTORY             ║");
        Console.WriteLine("╚════════════════════════════════════════╝");
        
        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions yet.");
            return;
        }

        foreach (string transaction in transactions)
        {
            Console.WriteLine(transaction);
        }
    }

    // Override ToString for easy display and debug
    public override string ToString()
    {
        return $"Account #{accountId} - {customerName}: ${balance:F2}";
    }
}
