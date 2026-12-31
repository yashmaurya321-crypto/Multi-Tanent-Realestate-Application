using backend.Data;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public static class DbLock
{
    public static Task LockAsync(this AppDbContext db, string key) =>
        db.Database.ExecuteSqlAsync($"select pg_advisory_xact_lock(hashtextextended({key}, 0))");
}
