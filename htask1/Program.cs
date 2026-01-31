using htask1;

Account account = new Account();
account.PrintBalance();
account.Deposit(45.0);
account.Deposit(123.0);
account.PrintBalance();

Console.WriteLine("======= Heikki =======");
Account heikki = new Account("Heikki");
heikki.WithDraw(100.0);
heikki.PrintBalance();
heikki.ToString();

Console.WriteLine("======= Personal Account =======");
Account personalAccount = new Account(0, "Firdavs");
personalAccount.Deposit(100.0);
personalAccount.PrintBalance();
personalAccount.ToString();



