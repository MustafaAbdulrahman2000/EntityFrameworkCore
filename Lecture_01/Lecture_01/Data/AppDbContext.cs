using Lecture_01.Common;
using Lecture_01.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Lecture_01.Data;

public class AppDbContext
{
    private readonly string _connectionString;

    private readonly SqlConnection _connection;

    private string _sqlScript ;
    
    public AppDbContext()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        _connectionString = configuration.GetSection("constr").Value!;

       _connection = new SqlConnection(_connectionString);
    }

    public IEnumerable<Wallet> GetWallets()
    {
        _sqlScript = "SELECT * FROM [dbo].[Wallets]";

        var command = new SqlCommand(_sqlScript, _connection);

        command.CommandType = CommandType.Text;

        _connection.Open();

        var reader = command.ExecuteReader();

        var wallets = new List<Wallet>();

        while (reader.Read())
            wallets.Add(
                new(
                    reader.GetInt32("Id"), 
                    reader.GetString("Holder"), 
                    reader.GetDecimal("Balance"))); 

        _connection.Close();
    
        return wallets;
    }

    public IEnumerable<Wallet> GetWalletsUsingAdapter()
    {
        _sqlScript = "SELECT * FROM [dbo].[Wallets]";

        _connection.Open();

        var adapter = new SqlDataAdapter(_sqlScript, _connection);

        var dataTable = new DataTable();

        adapter.Fill(dataTable);

        _connection.Close();

        var wallets = new List<Wallet>();

        foreach (DataRow row in dataTable.Rows)
        {
            var id = Convert.ToInt32(row["Id"]);

            var holder = Convert.ToString(row["Holder"]);

            var balance = Convert.ToDecimal(row["Balance"]);

            wallets.Add(new(id, holder!, balance));
        }

        return wallets;
    }

    public bool CreateWallet(Wallet wallet)
    {
        _sqlScript = "INSERT INTO [dbo].[Wallets](Holder, Balance) VALUES (@holder, @balance)";

        var holderParameter = new SqlParameter
        {
            ParameterName = "@holder",
            SqlDbType = SqlDbType.VarChar,
            Value = wallet.Holder,
            Direction = ParameterDirection.Input,
        };

        var balanceParameter = new SqlParameter
        {
            ParameterName = "@balance",
            SqlDbType = SqlDbType.Decimal,
            Value = wallet.Balance,
            Direction = ParameterDirection.Input,
        };

        var command = new SqlCommand(_sqlScript, _connection);

        command.Parameters.Add(holderParameter);
        
        command.Parameters.Add(balanceParameter);

        command.CommandType = CommandType.Text;

        _connection.Open();

        var result = command.ExecuteNonQuery();

        _connection.Close();

        return (result > 0) ? true : false;
    }

    public bool CreateWalletUsingScalar(Wallet wallet)
    {
        _sqlScript = "INSERT INTO [dbo].[Wallets](Holder, Balance) " +
                     "VALUES (@holder, @balance);" +
                     "SELECT CAST(scope_identity() AS INT)";

        var holderParameter = new SqlParameter
        {
            ParameterName = "@holder",
            SqlDbType = SqlDbType.VarChar,
            Value = wallet.Holder,
            Direction = ParameterDirection.Input,
        };

        var balanceParameter = new SqlParameter
        {
            ParameterName = "@balance",
            SqlDbType = SqlDbType.Decimal,
            Value = wallet.Balance,
            Direction = ParameterDirection.Input,
        };

        var command = new SqlCommand (_sqlScript, _connection); 

        command.Parameters.Add(holderParameter);

        command.Parameters.Add(balanceParameter);
    
        command.CommandType= CommandType.Text;

        _connection.Open();

        wallet.Id = (int) command.ExecuteScalar();

        _connection.Close();

        return wallet.Id > 0 ? true : false;
    }

    public bool CreateWalletUsingStoredProcedure(Wallet wallet)
    {
        var holderParameter = new SqlParameter
        {
            ParameterName = "@holder",
            SqlDbType = SqlDbType.VarChar,
            Value = wallet.Holder,
            Direction = ParameterDirection.Input,
        };

        var balanceParameter = new SqlParameter
        {
            ParameterName = "@balance",
            SqlDbType = SqlDbType.Decimal,
            Value = wallet.Balance,
            Direction = ParameterDirection.Input,
        };

        var command = new SqlCommand(DigitalCurrencyConstants.AddWallets, _connection);

        command.Parameters.Add(holderParameter);

        command.Parameters.Add(balanceParameter);

        command.CommandType = CommandType.StoredProcedure;

        _connection.Open();

        var result = command.ExecuteNonQuery();

        _connection.Close();

        return (result > 0) ? true : false;
    }

    public bool UpdateWallet(Wallet wallet)
    {
        _sqlScript = "UPDATE [dbo].[Wallets] SET Holder = @holder, Balance = @balance WHERE Id = @id";

        var idParameter = new SqlParameter
        {
            ParameterName = "@id",
            SqlDbType = SqlDbType.Int,
            Value = wallet.Id,
            Direction = ParameterDirection.Input,
        };

        var holderParameter = new SqlParameter
        {
            ParameterName = "@holder",
            SqlDbType = SqlDbType.VarChar,
            Value = wallet.Holder,
            Direction = ParameterDirection.Input,
        };

        var balanceParameter = new SqlParameter
        {
            ParameterName = "@balance",
            SqlDbType = SqlDbType.Decimal,
            Value = wallet.Balance,
            Direction = ParameterDirection.Input,
        };

        var command = new SqlCommand(_sqlScript, _connection);

        command.Parameters.Add(idParameter);

        command.Parameters.Add(holderParameter);

        command.Parameters.Add(balanceParameter);

        command.CommandType = CommandType.Text;

        _connection.Open();

        var result = command.ExecuteNonQuery();

        _connection.Close();

        return (result > 0) ? true : false;
    }

    public bool DeleteWallet(int id)
    {
        _sqlScript = "DELETE FROM [dbo].[Wallets] WHERE Id = @id";

        var idParameter = new SqlParameter
        {
            ParameterName = "@id",
            SqlDbType = SqlDbType.Int,
            Value = id,
            Direction = ParameterDirection.Input,
        };

        var command = new SqlCommand(_sqlScript, _connection);

        command.Parameters.Add(idParameter);

        command.CommandType = CommandType.Text;

        _connection.Open();

        var result = command.ExecuteNonQuery();

        _connection.Close();

        return (result > 0) ? true : false;
    }
}
