using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Concurrent;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Infrastructure.Services;

/// <summary>
/// Thread-safe and concurrency-safe O(1) document number generator backed by DocumentSequence.
/// </summary>
public class DocumentNumberGenerator : IDocumentNumberGenerator
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> InMemoryLocks = new();
    private readonly ApplicationDbContext _context;
    private readonly IDateTimeProvider _dateTime;

    public DocumentNumberGenerator(ApplicationDbContext context, IDateTimeProvider dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async Task<string> NextAsync(
        int branchId,
        int plantId,
        string prefix,
        string? periodKey = null,
        int padding = 4,
        CancellationToken cancellationToken = default)
    {
        string normalizedPrefix = (prefix ?? "DOC").Trim().TrimEnd('-').ToUpperInvariant();
        string resolvedPeriod = string.IsNullOrWhiteSpace(periodKey)
            ? _dateTime.UtcNow.ToString("yyyyMM")
            : periodKey.Trim();

        if (_context.Database.IsRelational())
        {
            var currentTx = _context.Database.CurrentTransaction;
            if (currentTx != null)
            {
                return await ExecuteMergeAsync(
                    _context.Database.GetDbConnection(),
                    currentTx.GetDbTransaction(),
                    branchId,
                    plantId,
                    normalizedPrefix,
                    resolvedPeriod,
                    padding,
                    cancellationToken);
            }

            var strategy = _context.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                var conn = _context.Database.GetDbConnection();
                bool shouldClose = conn.State != ConnectionState.Open;
                if (shouldClose)
                    await conn.OpenAsync(cancellationToken);

                await using var ownedTx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
                try
                {
                    var docNo = await ExecuteMergeAsync(
                        conn,
                        ownedTx.GetDbTransaction(),
                        branchId,
                        plantId,
                        normalizedPrefix,
                        resolvedPeriod,
                        padding,
                        cancellationToken);
                    await ownedTx.CommitAsync(cancellationToken);
                    return docNo;
                }
                catch
                {
                    await ownedTx.RollbackAsync(cancellationToken);
                    throw;
                }
                finally
                {
                    if (shouldClose)
                        await conn.CloseAsync();
                }
            });
        }

        // InMemory / non-relational provider (unit tests): serialize per sequence key
        string lockKey = $"{branchId}:{plantId}:{normalizedPrefix}:{resolvedPeriod}";
        var gate = InMemoryLocks.GetOrAdd(lockKey, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(cancellationToken);
        try
        {
            var seq = await _context.DocumentSequence.FirstOrDefaultAsync(
                s => s.BranchId == branchId && s.PlantId == plantId && s.Prefix == normalizedPrefix && s.PeriodKey == resolvedPeriod,
                cancellationToken);

            if (seq == null)
            {
                seq = new DocumentSequence
                {
                    BranchId = branchId,
                    PlantId = plantId,
                    Prefix = normalizedPrefix,
                    PeriodKey = resolvedPeriod,
                    LastNumber = 1
                };
                _context.DocumentSequence.Add(seq);
            }
            else
            {
                seq.LastNumber += 1;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return $"{normalizedPrefix}-{resolvedPeriod}-{seq.LastNumber.ToString($"D{Math.Max(1, padding)}")}";
        }
        finally
        {
            gate.Release();
        }
    }

    private static async Task<string> ExecuteMergeAsync(
        System.Data.Common.DbConnection conn,
        System.Data.Common.DbTransaction transaction,
        int branchId,
        int plantId,
        string normalizedPrefix,
        string resolvedPeriod,
        int padding,
        CancellationToken cancellationToken)
    {
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = @"
MERGE dbo.DocumentSequence WITH (HOLDLOCK, UPDLOCK) AS target
USING (SELECT @BranchId AS BranchId, @PlantId AS PlantId, @Prefix AS Prefix, @PeriodKey AS PeriodKey) AS src
   ON target.BranchId = src.BranchId AND target.PlantId = src.PlantId AND target.Prefix = src.Prefix AND target.PeriodKey = src.PeriodKey
WHEN MATCHED THEN
    UPDATE SET LastNumber = target.LastNumber + 1
WHEN NOT MATCHED THEN
    INSERT (BranchId, PlantId, Prefix, PeriodKey, LastNumber)
    VALUES (src.BranchId, src.PlantId, src.Prefix, src.PeriodKey, 1)
OUTPUT inserted.LastNumber;";
        cmd.Parameters.Add(new SqlParameter("@BranchId", branchId));
        cmd.Parameters.Add(new SqlParameter("@PlantId", plantId));
        cmd.Parameters.Add(new SqlParameter("@Prefix", normalizedPrefix));
        cmd.Parameters.Add(new SqlParameter("@PeriodKey", resolvedPeriod));

        var scalar = await cmd.ExecuteScalarAsync(cancellationToken);
        int next = Convert.ToInt32(scalar);
        return $"{normalizedPrefix}-{resolvedPeriod}-{next.ToString($"D{Math.Max(1, padding)}")}";
    }
}
