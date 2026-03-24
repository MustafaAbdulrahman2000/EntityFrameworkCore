using Lecture_02.Data;
using Lecture_02.Extensions;
using Lecture_02.Models;

var context = new AppDbContext();


// Get wallets by dynamic method


var wallets = context.GetWallets();

wallets.Print();


// Get wallets by typed method


var walletsUsingAdapter = context.GetTypedWallets();

walletsUsingAdapter.Print();


// Create wallet


var wallet = new Wallet("Tammam", 19_000);

context.CreateWallet(wallet);

var newWallets = context.GetWallets();

newWallets.Print();


// Create wallet using scalar


var newWallet2 = new Wallet("Somayya", 17_000);

var success = context.CreateWalletWithReturningId(newWallet2);

Console.WriteLine($"{newWallet2.Holder} is {(!success ? "n't " : "")} added successfully");


//  Update wallet with id = 5


var updatedNewWallet2 = new Wallet(5, "Noha", 12_000);

var success3 = context.UpdateWallet(updatedNewWallet2);

Console.WriteLine($"{updatedNewWallet2.Holder} is {(!success3 ? "n't " : "")} updated successfully");


// Delete wallet with id = 3


var deletedWalletId = 8;

var success4 = context.DeleteWallet(deletedWalletId);

Console.WriteLine($"Wallet {deletedWalletId} is {(!success4 ? "n't " : "")} deleted successfully");


// Multiple queries


var resultValues = context.ApplyMultipleQueries();

foreach (var item in resultValues)
    Console.Write($"{item} ");


Console.ReadKey();