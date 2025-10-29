class BankAccountTum
{
    private static long generationAccountNumber = 1;

    private long accountNumber;
    private decimal balance;
    private BankAccount bankAccountType;

    public BankAccountTum(BankAccount type, decimal bal = 0)
    {
        accountNumber = AccountNumberGeneration();
        balance = bal;
        bankAccountType = type;
    }
    private static long AccountNumberGeneration()
    {
        return generationAccountNumber++;
    }
    public long AccountNumber
    {
        get
        {
            return accountNumber;
        }
    }
    public decimal Balance
    {
        get
        {
            return balance;
        }
    }
    public BankAccount BankAccountTypes
    {
        get
        {
            return bankAccountType;
        }
    }
    public bool Deposit(decimal summa) 
    {
        if (summa <= 0)
        {
            Console.WriteLine("Ошибка.Введите сумму больше 0");
            return false;
        }
        else
        {
            balance += summa;
            Console.WriteLine($"Зачислено {summa}.Ваш баланс: {balance}");
            return true;
        }
    }
    public bool Withdrawal(decimal summa) 
    {
        if (summa <= 0)
        {
            Console.WriteLine("Ошибка.Введите сумму больше 0");
            return false;
        }
        else if (summa > balance)
        {
            Console.WriteLine("Недостаточно средств на счёте.");
            return false;
        }
        else
        {
            balance -= summa;
            Console.WriteLine($"Снятие {summa}.Ваш баланс: {balance}");
            return true;
        }
    }
    public bool Translation(BankAccountTum fromAccount, decimal transferAmount)
    {
        if (fromAccount == null)
        {
            Console.WriteLine("Ошибка. Укажите счет");
            return false;
        }

        if (transferAmount <= 0)
        {
            Console.WriteLine("Сумма перевода должна быть больше 0.");
            return false;
        }
        if (fromAccount.Withdrawal(transferAmount))
        {
            Deposit(transferAmount);
            return true;
        }
        return false;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Номер счёта: {accountNumber}");
        Console.WriteLine($"Тип счёта: {bankAccountType}");
        Console.WriteLine($"Баланс: {balance:C}");
    }
}


