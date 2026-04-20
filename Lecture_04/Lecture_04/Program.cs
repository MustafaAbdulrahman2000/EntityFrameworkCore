using Lecture_04.Data;
using Lecture_04.Extensions;
using Lecture_04.Models;
using Lecture_04.Repositories;

using (var context = new AppDbContext())
{
    var repository = new WalletRepository(context);

    // 1] Get all wallets

    var wallets = repository.GetWallets().ToList();

    wallets.PrintItems();

    // 2] Get wallet by id

    var wallet = repository.GetWalletById(5);

    wallet.Print();

    // 3] Create wallet

    var newWallet = new Wallet("Halima", 20_000);

    var isCreated = repository.CreateWallet(newWallet);

    Console.WriteLine($"{newWallet.Holder} Wallet is{(isCreated ? "" : "n't")} created successfully");

    // 4] Update wallet

    var updatedWallet = new Wallet("Halima", 21_000);

    var isUpdated = repository.UpdateWallet(updatedWallet);

    Console.WriteLine($"{updatedWallet.Holder} Wallet is{(isUpdated ? "" : "n't")} updated successfully");

    // 5] Delete wallet

    var isDeleted = repository.DeleteWallet(11);

    Console.WriteLine($"Wallet 11 is{(isDeleted ? "" : "n't")} deleted successfully");

    // 6] Query wallets

    Func<Wallet, bool> predicate = wallet => wallet.Balance >= 10_000 && wallet.Balance <= 20_000;

    var queriedWallets = repository.Query(predicate);

    queriedWallets.PrintItems();

    Console.ReadKey();
}