using SQLite;
using JilovanDacianLab7.Models;
namespace JilovanDacianLab7.Data;

public class ShoppingListDatabase
{
    SQLiteAsyncConnection? database;
    
    async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (database is not null)
            return database;

        var connection = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await connection.CreateTableAsync<ShopList>();
        database = connection;
        return connection;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.Table<ShopList>()
        .Where(s => s.ID == id)
        .FirstOrDefaultAsync();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var db = await GetConnectionAsync();

        return await db.Table<ShopList>()
            .Where(s => s.Description.Contains(text))
            .OrderByDescending(s => s.Date)
            .ToListAsync();
    }

    public async Task<int> SaveShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return slist.ID != 0
        ? await db.UpdateAsync(slist)
        : await db.InsertAsync(slist);
    }

    public async Task<int> DeleteShopListAsync(ShopList slist)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(slist);
    }

}