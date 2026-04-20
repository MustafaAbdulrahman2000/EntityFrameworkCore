using Lecture_04.Data;
using Lecture_04.Models;

namespace Lecture_04.Repositories;

public class WalletRepository
{
    private readonly AppDbContext _context;

    public WalletRepository(AppDbContext context)
        => _context = context;

    public IQueryable<Wallet> GetWallets()
        => _context.Wallets;

    public Wallet GetWalletById(int id)
        => _context.Wallets.Find(id);

    public bool CreateWallet(Wallet wallet)
    {
        _context.Wallets.Add(wallet);
        
        return _context.SaveChanges() > 0;
    }

    public bool UpdateWallet(Wallet newWallet)
    {
        var existingWallet = _context.Wallets.First(x => x.Holder == newWallet.Holder);

        if (existingWallet is null)
            return false;

        existingWallet.Holder = newWallet.Holder;

        existingWallet.Balance = newWallet.Balance;

        return _context.SaveChanges() > 0;
    }

    public bool DeleteWallet(int id)
    {
        var wallet = _context.Wallets.Find(id);

        if (wallet is null) 
            return false;

        _context.Wallets.Remove(wallet);

        return _context.SaveChanges() > 0;
    }

    public IQueryable<Wallet> Query(Func<Wallet, bool> predicate)
        => _context.Wallets.Where(predicate).AsQueryable();
}
