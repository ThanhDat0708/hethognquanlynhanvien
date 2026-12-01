using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using QuanLyNhanVien.Web.Data;
using QuanLyNhanVien.Web.Data.Entities;
using QuanLyNhanVien.Web.ViewModels;

namespace QuanLyNhanVien.Web.Services;

public sealed class AccountService(PersonnelDbContext database, IPasswordHasher<Account> hasher)
{
    public async Task<Account?> AuthenticateAsync(LoginForm input, CancellationToken cancellation)
    {
        var username = input.Username.Trim();
        var account = await database.Accounts.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Username == username, cancellation);
        return account is { IsActive: true } && AccountRoles.HomePath(account.Role) is not null &&
            Verify(account, input.Password) ? account : null;
    }

    public async Task<Account?> RegisterApplicantAsync(RegistrationForm input, CancellationToken cancellation)
    {
        var account = CreateAccount(input.Username, input.Email, input.Password, AccountRoles.Applicant);
        await using var transaction = await database.Database.BeginTransactionAsync(cancellation);
        try
        {
            database.Accounts.Add(account);
            await database.SaveChangesAsync(cancellation);
            database.Applicants.Add(new Applicant { AccountId = account.Id, FullName = input.FullName.Trim() });
            await database.SaveChangesAsync(cancellation);
            await transaction.CommitAsync(cancellation);
            return account;
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlException { Number: 1062 })
        {
            return null;
        }
    }

    public async Task<Account?> ChangePasswordAsync(long id, ChangePasswordForm input, CancellationToken cancellation)
    {
        var account = await database.Accounts.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.IsActive, cancellation);
        if (account is null || !Verify(account, input.CurrentPassword))
        {
            return null;
        }

        var oldHash = account.PasswordHash;
        var newHash = hasher.HashPassword(account, input.NewPassword);
        var updated = await database.Accounts
            .Where(x => x.Id == id && x.IsActive && x.Role == account.Role &&
                EF.Functions.Collate(x.PasswordHash, "utf8mb4_bin") == oldHash)
            .ExecuteUpdateAsync(set => set.SetProperty(x => x.PasswordHash, newHash), cancellation);

        account.PasswordHash = newHash;
        return updated == 1 ? account : null;
    }

    public async Task<bool> InitializeAdminAsync(string username, string email, string password)
    {
        await database.Database.OpenConnectionAsync();
        try
        {
            await using var command = database.Database.GetDbConnection().CreateCommand();
            command.CommandText = "SELECT GET_LOCK(CONCAT('qnv_admin_', MD5(DATABASE())), 5)";
            var lockResult = await command.ExecuteScalarAsync();
            if (lockResult is null or DBNull || Convert.ToInt32(lockResult) != 1)
            {
                return false;
            }

            try
            {
                if (await database.Accounts.AnyAsync(x => x.Role == AccountRoles.Admin))
                {
                    return false;
                }

                database.Accounts.Add(CreateAccount(username, email, password, AccountRoles.Admin));
                await database.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException exception) when (exception.InnerException is MySqlException { Number: 1062 })
            {
                return false;
            }
            finally
            {
                command.CommandText = "SELECT RELEASE_LOCK(CONCAT('qnv_admin_', MD5(DATABASE())))";
                await command.ExecuteScalarAsync();
            }
        }
        finally
        {
            await database.Database.CloseConnectionAsync();
        }
    }

    private Account CreateAccount(string username, string email, string password, string role)
    {
        var account = new Account
        {
            Username = username.Trim().ToLowerInvariant(),
            Email = email.Trim().ToLowerInvariant(),
            Role = role,
            PasswordHash = "",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        account.PasswordHash = hasher.HashPassword(account, password);
        return account;
    }

    private bool Verify(Account account, string password)
    {
        try
        {
            return hasher.VerifyHashedPassword(account, account.PasswordHash, password) != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
