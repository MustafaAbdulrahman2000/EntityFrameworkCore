namespace Lecture_01.Models;

public class Wallet
{
    public int Id { get; set; }
    public string Holder { get; set; } = string.Empty;
    public decimal Balance { get; set; }

    public Wallet(int id, string holder, decimal balance)
    {
        Id = id;
        Holder = holder;
        Balance = balance;
    }
    public Wallet(string holder, decimal balance)
    {
        Holder = holder;
        Balance = balance;
    }

    public override string ToString() =>  $"[{Id}] {Holder} ({Balance})";
}