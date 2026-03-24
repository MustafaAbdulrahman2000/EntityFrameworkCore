using Dapper;
using Lecture_02.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Lecture_02.Data;

public class AppDbContext
{
    private readonly string _connectionString;

    private readonly IDbConnection _connection;

    private string _sqlScript ;
    
    public AppDbContext()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        _connectionString = configuration.GetSection("constr").Value!;

       _connection = new SqlConnection(_connectionString);
    }

    public IEnumerable<object> GetWallets()
    {
        _sqlScript = "SELECT * FROM [dbo].[Wallets]";

        return _connection.Query(_sqlScript);
    }

    public IEnumerable<Wallet> GetTypedWallets()
    {
        _sqlScript = "SELECT * FROM [dbo].[Wallets]";

        return _connection.Query<Wallet>(_sqlScript);
    }

    public IEnumerable<decimal> ApplyMultipleQueries()
    {
        _sqlScript = "SELECT MIN(Balance) FROM Wallets;" +
                     "SELECT MAX(Balance) FROM Wallets;";

        var multipleQueries = _connection.QueryMultiple(_sqlScript);

        var resultValues = new List<decimal>();

        resultValues.Add(multipleQueries.ReadSingle<decimal>());
        resultValues.Add(multipleQueries.ReadSingle<decimal>());

        return resultValues;

    }

    public bool CreateWallet(Wallet wallet)
    {
        _sqlScript = "INSERT INTO [dbo].[Wallets](Holder, Balance) VALUES (@holder, @balance)";

        var parameters = new
        {
            holder = wallet.Holder,
            balance = wallet.Balance
        };

        return _connection.Execute(_sqlScript, parameters) > 0;
    }

    public bool CreateWalletWithReturningId(Wallet wallet)
    {
        _sqlScript = "INSERT INTO [dbo].[Wallets](Holder, Balance) " +
                     "VALUES (@holder, @balance);" +
                     "SELECT CAST(scope_identity() AS INT)";

        var parameters = new
        {
            holder = wallet.Holder,
            balance = wallet.Balance
        };

        wallet.Id = _connection.Query<int>(_sqlScript, parameters).Single();

        return wallet.Id != 0;
    }

    public bool UpdateWallet(Wallet wallet)
    {
        _sqlScript = "UPDATE [dbo].[Wallets] SET Holder = @holder, Balance = @balance WHERE Id = @id";

        var parameters = new
        {
            id = wallet.Id,
            holder = wallet.Holder,
            balance = wallet.Balance
        };

        return _connection.Execute( _sqlScript, parameters) > 0;
    }

    public bool DeleteWallet(int id)
    {
        _sqlScript = "DELETE FROM [dbo].[Wallets] WHERE Id = @id";

        var parameters = new { id = id };

        return _connection.Execute(_sqlScript, parameters) > 0;
    }

}
