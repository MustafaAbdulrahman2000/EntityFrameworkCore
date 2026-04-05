namespace Lecture_02.Models;

public class Wallet
{
    public virtual int Id { get; set; }
    public virtual string Holder { get; set; } = string.Empty;
    public virtual decimal Balance { get; set; }

    public Wallet(){}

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