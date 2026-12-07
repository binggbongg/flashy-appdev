using System.Buffers.Binary;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace FlashyWorkbench.Infrastructure.Persistence;

public static class WorkbenchWriteLock
{
    public static async Task<IDbContextTransaction>
        BeginAsync(
            AppDbContext db,
            Guid userId,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(db);

        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid user ID is required.",
                nameof(userId));
        }

        var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

        try
        {
            var lockKey = GetLockKey(userId);

            await db.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock({lockKey})",
                cancellationToken);

            return transaction;
        }
        catch
        {
            await transaction.DisposeAsync();

            throw;
        }
    }

    private static long GetLockKey(Guid userId)
    {
        var input =
            $"FlashyWorkbench:WorkbenchWrite:v1:{userId:N}";

        var bytes = Encoding.UTF8.GetBytes(input);

        var hash = SHA256.HashData(bytes);

        return BinaryPrimitives.ReadInt64BigEndian(hash);
    }
}