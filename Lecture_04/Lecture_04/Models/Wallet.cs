namespace Lecture_04.Models;

public class Wallet
{
    public virtual int Id { get; set; }
    public virtual string Holder { get; set; }
    public virtual decimal Balance { get; set; }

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
    public Wallet() { }

    public override string ToString() =>  $"[{Id}] {Holder} ({Balance})";
}