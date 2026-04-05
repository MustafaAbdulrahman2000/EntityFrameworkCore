using Lecture_02.Data;
using Lecture_02.Extensions;
using Lecture_02.Models;


// Instantiate database context

var context = new AppDbContext();


// Get all wallets from database

var wallets = context.GetWallets();

wallets.Print();


// Get specific wallet based on its id

var walletWithId3 = context.GetWalletById(2);

walletWithId3.Print();


// Create wallet and insert into database

var walletToAdd = new Wallet("Nasser", 0);

context.CreateWallet(walletToAdd);


// Update existing wallet in the database

var walletWithId10 = context.GetWalletById(10);

walletWithId10.Balance = 13_000;

context.UpdateWallet(walletWithId10);


// Delete an existing wallet based on its id

context.DeleteWallet(10);


Console.ReadKey();

