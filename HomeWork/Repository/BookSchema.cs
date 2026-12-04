using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace HomeWork.Repository;

internal static class BookSchema
{
    public static async Task<bool> TableExistsAsync(DbContext context, string tableName)
    {
        if (!await context.Database.CanConnectAsync())
            return false;

        return await context.Database.SqlQuery<int>($"""
            SELECT 1 AS Value
            FROM information_schema.TABLES
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = {tableName}
            """).AnyAsync();
    }

    public static async Task EnsureCreatedAsync(DbContext context, string tableName)
    {
        await context.Database.EnsureCreatedAsync();

        // Если в БД уже есть другие таблицы, отдельно создаём таблицу этого контекста.
        if (!await TableExistsAsync(context, tableName))
            await context.GetService<IRelationalDatabaseCreator>().CreateTablesAsync();
    }
}
