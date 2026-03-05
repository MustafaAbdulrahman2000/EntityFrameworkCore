using Lecture_01.Data;
using Lecture_01.Extensions;
using Lecture_01.Models;

var context = new AppDbContext();


// Get wallets


var wallets = context.GetWallets();

wallets.Print();


// Get wallets using adapter


var walletsUsingAdapter = context.GetWalletsUsingAdapter();

walletsUsingAdapter.Print();


// Create wallet


var wallet = new Wallet("Mustafa", 5_000);

context.CreateWallet(wallet);

var newWallets = context.GetWallets();

newWallets.Print();


// Create wallet using scalar


var newWallet2 = new Wallet("Baraa", 7_000);

var success = context.CreateWalletUsingScalar(newWallet2);

Console.WriteLine($"{newWallet2.Holder} is {(!success ? "n't " : "")} added successfully");


// Create new wallet using stored procedure


var newWallet3 = new Wallet("Osama", 10_000);

var success2 = context.CreateWalletUsingStoredProcedure(newWallet3);

Console.WriteLine($"{newWallet3.Holder} is {(!success2 ? "n't " : "")} added successfully");

var newWallets2 = context.GetWallets();

newWallets2.Print();


//  Update wallet with id = 5


var updatedNewWallet2 = new Wallet(5, "Mona", 9_000);

var success3 = context.UpdateWallet(updatedNewWallet2);

Console.WriteLine($"{updatedNewWallet2.Holder} is {(!success3 ? "n't " : "")} updated successfully");


// Delete wallet with id = 3


var deletedWalletId = 3;

var success4 = context.DeleteWallet(deletedWalletId);

Console.WriteLine($"Wallet {deletedWalletId} is {(!success4 ? "n't " : "")} deleted successfully");


Console.ReadKey();