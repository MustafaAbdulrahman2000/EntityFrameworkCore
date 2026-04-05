using Lecture_02.Extensions;
using Lecture_02.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Cfg;
using NHibernate.Cfg.MappingSchema;
using NHibernate.Dialect;
using NHibernate.Driver;
using NHibernate.Mapping.ByCode;
using System.Data;

namespace Lecture_02.Data;

public class AppDbContext
{
    private readonly string _connectionString;
    
    public AppDbContext()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        _connectionString = configuration.GetSection("constr").Value!;
    }

    public ISession CreateSession()
    {
        var mapper = new ModelMapper();

        // List all of type mappings from assembly

        mapper.AddMappings(typeof(Wallet).Assembly.ExportedTypes);

        // Compile class mappings

        HbmMapping domainMapping = mapper.CompileMappingForAllExplicitlyAddedEntities();

        // Application properties and mapping documents

        var hbCongfiguration = new Configuration();

        // Settings from application to nhibernate

        hbCongfiguration.DataBaseIntegration(c =>
        {
            // Strategy to interact with provider

            c.Driver<MicrosoftDataSqlClientDriver>();

            // Dialect nhibernate uses to build sql queries

            c.Dialect<MsSql2012Dialect>();

            // Connection string

            c.ConnectionString = _connectionString;

            // Log sql queries in console

            // c.LogSqlInConsole = true;

            // Log formatted sql queries in console

            // c.LogFormattedSql = true;
        });

        // Add mapping document to nhibernate configuration

        hbCongfiguration.AddMapping(domainMapping);

        // Instantiate a new session factory

        var sessionFactory = hbCongfiguration.BuildSessionFactory();

        var session = sessionFactory.OpenSession();

        return session; 
    }

    public IEnumerable<Wallet> GetWallets()
    {
        using (var session = CreateSession())
        {
            using (var transaction = session.BeginTransaction())
            {
                var wallets = session.Query<Wallet>().ToList();

                transaction.Commit();

                return wallets;
            }
        }
    }

    public Wallet GetWalletById(int id)
    {
        using (var session = CreateSession())
        {
            using (var transaction = session.BeginTransaction())
            {
                var wallet = session.Get<Wallet>(id);

                transaction.Commit();

                return wallet;
            }
        }
    }

    public void CreateWallet(Wallet wallet)
    {
        using (var session = CreateSession())
        {
            using (var transaction = session.BeginTransaction())
            {
                session.Save(wallet);

                transaction.Commit();
            }
        }
    }

    public void UpdateWallet(Wallet wallet)
    {
        using (var session = CreateSession())
        {
            using (var transaction = session.BeginTransaction())
            {
                var walletToUpdate = session.Get<Wallet>(wallet.Id);

                walletToUpdate.Holder = wallet.Holder;

                walletToUpdate.Balance = wallet.Balance;

                session.Update(walletToUpdate);

                transaction.Commit();
            }
        }
    }

    public void DeleteWallet(int id)
    {
        using (var session = CreateSession())
        {
            using (var transaction = session.BeginTransaction())
            {
                var wallet = session.Get<Wallet>(id);
             
                session.Delete(wallet);

                transaction.Commit();
            }
        }
    }

}
