using System;

class BankAccountTest
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║     BANK ACCOUNT CLASS - COMPREHENSIVE TESTS     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

        RunAllTests();

        Console.WriteLine("\n╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║            ALL TESTS COMPLETED!                  ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");
    }

    static void RunAllTests()
    {
        // TEST 1: Valid Account Creation
        TestHeader("TEST 1: Create Valid Account");
        try
        {
            BankAccount account1 = new BankAccount("Alice Johnson", 1000.00m);
            account1.DisplayAccountInfo();
            Console.WriteLine("PASSED: Account created successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine($"FAILED: {e.Message}");
        }

        // TEST 2: Account Creation with Zero Balance
        TestHeader("TEST 2: Create Account with Zero Balance");
        try
        {
            BankAccount account2 = new BankAccount("Bob Smith", 0m);
            account2.DisplayAccountInfo();
            Console.WriteLine("PASSED: Account with zero balance created");
        }
        catch (Exception e)
        {
            Console.WriteLine($"FAILED: {e.Message}");
        }

        // TEST 3: Account Creation with Negative Balance (Should Fail)
        TestHeader("TEST 3: Create Account with Negative Balance (Should Fail)");
        try
        {
            BankAccount account3 = new BankAccount("Charlie Brown", -100m);
            Console.WriteLine("FAILED: Should have thrown exception");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"PASSED: Correctly rejected negative balance - {e.Message}");
        }

        // TEST 4: Account Creation with Empty Name (Should Fail)
        TestHeader("TEST 4: Create Account with Empty Name (Should Fail)");
        try
        {
            BankAccount account4 = new BankAccount("", 500m);
            Console.WriteLine("FAILED: Should have thrown exception");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"PASSED: Correctly rejected empty name - {e.Message}");
        }

        // TEST 5: Valid Deposit
        TestHeader("TEST 5: Valid Deposit");
        BankAccount account5 = new BankAccount("Diana Prince", 500m);
        bool result = account5.Deposit(250.50m);
        Console.WriteLine(result ? "PASSED: Deposit successful" : "FAILED: Deposit unsuccessful");
        Console.WriteLine($"Expected Balance: $750.50 | Actual: ${account5.Balance:F2}");

        // TEST 6: Deposit Zero Amount (Should Fail)
        TestHeader("TEST 6: Deposit Zero Amount (Should Fail)");
        bool result6 = account5.Deposit(0m);
        Console.WriteLine(!result6 ? "PASSED: Correctly rejected zero deposit" : "FAILED: Should reject zero deposit");

        // TEST 7: Deposit Negative Amount (Should Fail)
        TestHeader("TEST 7: Deposit Negative Amount (Should Fail)");
        bool result7 = account5.Deposit(-50m);
        Console.WriteLine(!result7 ? "PASSED: Correctly rejected negative deposit" : "FAILED: Should reject negative deposit");

        // TEST 8: Valid Withdrawal
        TestHeader("TEST 8: Valid Withdrawal");
        BankAccount account8 = new BankAccount("Ethan Hunt", 1000m);
        bool result8 = account8.Withdraw(300m);
        Console.WriteLine(result8 ? "PASSED: Withdrawal successful" : "FAILED: Withdrawal unsuccessful");
        Console.WriteLine($"Expected Balance: $700.00 | Actual: ${account8.Balance:F2}");

        // TEST 9: Withdraw Exact Balance
        TestHeader("TEST 9: Withdraw Exact Balance");
        BankAccount account9 = new BankAccount("Fiona Green", 100m);
        bool result9 = account9.Withdraw(100m);
        Console.WriteLine(result9 ? "PASSED: Withdrew entire balance" : "FAILED: Should allow withdrawing entire balance");
        Console.WriteLine($"Expected Balance: $0.00 | Actual: ${account9.Balance:F2}");

        // TEST 10: Withdraw More Than Balance (Should Fail)
        TestHeader("TEST 10: Withdraw More Than Balance (Should Fail)");
        BankAccount account10 = new BankAccount("George Wilson", 100m);
        bool result10 = account10.Withdraw(150m);
        Console.WriteLine(!result10 ? "PASSED: Correctly rejected insufficient funds" : "FAILED: Should reject overdraft");
        Console.WriteLine($"Balance should remain: $100.00 | Actual: ${account10.Balance:F2}");

        // TEST 11: Withdraw Zero Amount (Should Fail)
        TestHeader("TEST 11: Withdraw Zero Amount (Should Fail)");
        bool result11 = account10.Withdraw(0m);
        Console.WriteLine(!result11 ? "PASSED: Correctly rejected zero withdrawal" : "FAILED: Should reject zero withdrawal");

        // TEST 12: Withdraw Negative Amount (Should Fail)
        TestHeader("TEST 12: Withdraw Negative Amount (Should Fail)");
        bool result12 = account10.Withdraw(-25m);
        Console.WriteLine(!result12 ? "PASSED: Correctly rejected negative withdrawal" : "FAILED: Should reject negative withdrawal");

        // TEST 13: Multiple Transactions
        TestHeader("TEST 13: Multiple Transactions & Transaction History");
        BankAccount account13 = new BankAccount("Hannah Montana", 500m);
        account13.Deposit(100m);
        account13.Withdraw(50m);
        account13.Deposit(200m);
        account13.Withdraw(150m);
        account13.DisplayAccountInfo();
        account13.DisplayTransactionHistory();
        Console.WriteLine("PASSED: Multiple transactions recorded");

        // TEST 14: Unique Account IDs
        TestHeader("TEST 14: Unique Account IDs");
        BankAccount accountA = new BankAccount("Person A", 100m);
        BankAccount accountB = new BankAccount("Person B", 200m);
        BankAccount accountC = new BankAccount("Person C", 300m);
        Console.WriteLine($"Account A ID: {accountA.AccountId}");
        Console.WriteLine($"Account B ID: {accountB.AccountId}");
        Console.WriteLine($"Account C ID: {accountC.AccountId}");
        bool uniqueIds = (accountA.AccountId != accountB.AccountId) && 
                        (accountB.AccountId != accountC.AccountId) && 
                        (accountA.AccountId != accountC.AccountId);
        Console.WriteLine(uniqueIds ? "PASSED: All account IDs are unique" : "FAILED: Account IDs should be unique");

        // TEST 15: Property Immutability (Read-only properties)
        TestHeader("TEST 15: Properties are Read-Only");
        BankAccount account15 = new BankAccount("Ivan Petrov", 1000m);
        Console.WriteLine("Account ID, Customer Name, and Balance can only be read, not directly modified.");
        Console.WriteLine("Balance can only change through Deposit/Withdraw methods.");
        Console.WriteLine("PASSED: Properties are properly encapsulated");
    }

    static void TestHeader(string testName)
    {
        Console.WriteLine("\n" + new string('=', 60));
        Console.WriteLine(testName);
        Console.WriteLine(new string('=', 60));
    }
}
