using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Planner.Data;

namespace Planner.Auth;

internal sealed class LocalAccounts(
    IDbContextFactory<PlannerDbContext> contextFactory,
    IPasswordHasher<PlannerUser> passwordHasher)
{
    public const int MaxUserNameLength = 200;
    public const int MaxPasswordLength = 1024;

    public async Task<PlannerUser?> AuthenticateAsync(
        string userName, string password, CancellationToken cancellationToken)
    {
        userName = userName.Trim();
        if (userName.Length is 0 or > MaxUserNameLength || password.Length is 0 or > MaxPasswordLength)
        {
            return null;
        }

        await using var database = await contextFactory.CreateDbContextAsync(cancellationToken);
        var matches = await database.Users.AsNoTracking()
            .Where(user => user.UserName == userName && user.IsActive == 1)
            .OrderBy(user => user.Id)
            .Take(2)
            .ToListAsync(cancellationToken);

        if (matches.Count != 1 || string.IsNullOrEmpty(matches[0].PasswordHash))
        {
            return null;
        }

        var account = matches[0];
        try
        {
            var result = passwordHasher.VerifyHashedPassword(account, account.PasswordHash!, password);
            return result == PasswordVerificationResult.Failed ? null : account;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    public async Task<bool> CreateAsync(string userName, string password)
    {
        await using var database = await contextFactory.CreateDbContextAsync();
        await using var transaction = await database.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        if (await database.Users.AnyAsync(user => user.UserName == userName))
        {
            return false;
        }

        var account = new PlannerUser
        {
            UserName = userName,
            DisplayName = userName,
            IsActive = 1
        };
        account.PasswordHash = passwordHasher.HashPassword(account, password);
        database.Users.Add(account);

        await database.SaveChangesAsync();
        await transaction.CommitAsync();
        return true;
    }
}
