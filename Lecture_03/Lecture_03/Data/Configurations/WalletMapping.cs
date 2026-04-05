using Lecture_02.Models;
using NHibernate;
using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;

namespace Lecture_03.Data.Configurations;

public class WalletMapping: ClassMapping<Wallet>
{
    public WalletMapping()
    {
        Id(x => x.Id, c =>
        {
            c.Generator(Generators.Identity);
            c.Type(NHibernateUtil.Int32);
            c.Column("Id");
            c.UnsavedValue(0);
        });

        Property(p => p.Holder, c =>
        {
            c.Length(50);
            c.Type(NHibernateUtil.String);
            c.NotNullable(true);
        });

        Property(p => p.Balance, c =>
        {
            c.Type(NHibernateUtil.Decimal);
            c.NotNullable(true);
        });

        Table("Wallets");
    }
}
