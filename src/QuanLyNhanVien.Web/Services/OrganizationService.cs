using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using QuanLyNhanVien.Web.Data;
using QuanLyNhanVien.Web.Data.Entities;
using QuanLyNhanVien.Web.ViewModels;

namespace QuanLyNhanVien.Web.Services;

public enum OrganizationResult
{
    Saved,
    Missing,
    DuplicateCode,
    InvalidManager,
    InUse,
    ConcurrentChange
}

public sealed class OrganizationService(PersonnelDbContext database)
{
    public const string DepartmentCatalog = "phong-ban";
    private const int PageSize = 10;

    public static bool IsDepartment(string catalog) =>
        DepartmentCatalog.Equals(catalog, StringComparison.OrdinalIgnoreCase);

    public async Task<OrganizationList> ListAsync(string catalog, string? search, bool? active,
        int page, CancellationToken cancellation)
    {
        search = search?.Trim() ?? "";
        var query = Rows(catalog);
        if (search.Length > 0)
        {
            query = query.Where(x => x.Code.Contains(search) || x.Name.Contains(search));
        }
        if (active.HasValue)
        {
            query = query.Where(x => x.IsActive == active.Value);
        }

        var total = await query.CountAsync(cancellation);
        var pages = total == 0 ? 1 : (total - 1) / PageSize + 1;
        page = Math.Clamp(page, 1, pages);
        var items = await query.OrderBy(x => x.Code).ThenBy(x => x.Id)
            .Skip((page - 1) * PageSize).Take(PageSize).ToListAsync(cancellation);
        return new(catalog, search, active, page, pages, total, items);
    }

    public Task<OrganizationRow?> FindAsync(string catalog, long id, CancellationToken cancellation) =>
        Rows(catalog).SingleOrDefaultAsync(x => x.Id == id, cancellation);

    public async Task<OrganizationForm?> GetFormAsync(string catalog, long id, CancellationToken cancellation)
    {
        if (IsDepartment(catalog))
        {
            var department = await database.Departments.AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == id, cancellation);
            return department is null ? null : new OrganizationForm
            {
                Code = department.Code,
                Name = department.Name,
                IsActive = department.IsActive,
                ManagerEmployeeId = department.ManagerEmployeeId
            };
        }

        var position = await database.Positions.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, cancellation);
        return position is null ? null : new OrganizationForm
        {
            Code = position.Code,
            Name = position.Name,
            IsActive = position.IsActive,
            DefaultAllowance = position.DefaultAllowance.ToString("0.00", CultureInfo.InvariantCulture)
        };
    }

    public async Task<IReadOnlyList<ManagerOption>> ManagersAsync(long departmentId, CancellationToken cancellation) =>
        await database.Employees.AsNoTracking().Where(x => x.DepartmentId == departmentId)
            .OrderBy(x => x.FullName).ThenBy(x => x.Id)
            .Select(x => new ManagerOption(x.Id, x.FullName + " (" + x.Code + ")")).ToListAsync(cancellation);

    public async Task<OrganizationResult> SaveAsync(string catalog, long? id, OrganizationForm input,
        decimal allowance, CancellationToken cancellation)
    {
        try
        {
            return IsDepartment(catalog)
                ? await SaveDepartmentAsync(id, input, cancellation)
                : await SavePositionAsync(id, input, allowance, cancellation);
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlException { Number: 1062 })
        {
            return OrganizationResult.DuplicateCode;
        }
        catch (DbUpdateException exception) when (exception.InnerException is MySqlException { Number: 1452 })
        {
            return OrganizationResult.InvalidManager;
        }
        catch (DbUpdateConcurrencyException)
        {
            return OrganizationResult.ConcurrentChange;
        }
        catch (Exception exception) when (
            (exception as MySqlException ?? exception.InnerException as MySqlException)?.Number is 1205 or 1213)
        {
            return OrganizationResult.ConcurrentChange;
        }
    }

    public async Task<OrganizationResult> DeleteAsync(string catalog, long id, CancellationToken cancellation)
    {
        try
        {
            var deleted = IsDepartment(catalog)
                ? await database.Departments.Where(x => x.Id == id).ExecuteDeleteAsync(cancellation)
                : await database.Positions.Where(x => x.Id == id).ExecuteDeleteAsync(cancellation);
            return deleted == 1 ? OrganizationResult.Saved : OrganizationResult.Missing;
        }
        catch (MySqlException exception) when (exception.Number == 1451)
        {
            return OrganizationResult.InUse;
        }
    }

    private IQueryable<OrganizationRow> Rows(string catalog) => IsDepartment(catalog)
        ? database.Departments.AsNoTracking().Select(x => new OrganizationRow
        {
            Id = x.Id, Code = x.Code, Name = x.Name, IsActive = x.IsActive,
            Manager = database.Employees.Where(employee => employee.Id == x.ManagerEmployeeId)
                .Select(employee => employee.FullName).FirstOrDefault()
        })
        : database.Positions.AsNoTracking().Select(x => new OrganizationRow
        {
            Id = x.Id, Code = x.Code, Name = x.Name, IsActive = x.IsActive,
            DefaultAllowance = x.DefaultAllowance
        });

    private async Task<OrganizationResult> SaveDepartmentAsync(long? id, OrganizationForm input,
        CancellationToken cancellation)
    {
        // Protect the membership read until the manager assignment commits.
        await using var transaction = await database.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellation);
        var department = id.HasValue
            ? await database.Departments.SingleOrDefaultAsync(x => x.Id == id.Value, cancellation)
            : new Department { Code = "", Name = "" };
        if (department is null)
        {
            return OrganizationResult.Missing;
        }

        if (input.ManagerEmployeeId is long manager &&
            (!id.HasValue || !await database.Employees.AnyAsync(
                x => x.Id == manager && x.DepartmentId == department.Id, cancellation)))
        {
            return OrganizationResult.InvalidManager;
        }

        department.Code = input.Code.Trim();
        department.Name = input.Name.Trim();
        department.IsActive = input.IsActive;
        department.ManagerEmployeeId = input.ManagerEmployeeId;
        if (!id.HasValue)
        {
            database.Departments.Add(department);
        }

        await database.SaveChangesAsync(cancellation);
        await transaction.CommitAsync(cancellation);
        return OrganizationResult.Saved;
    }

    private async Task<OrganizationResult> SavePositionAsync(long? id, OrganizationForm input,
        decimal allowance, CancellationToken cancellation)
    {
        var position = id.HasValue
            ? await database.Positions.SingleOrDefaultAsync(x => x.Id == id.Value, cancellation)
            : new Position { Code = "", Name = "" };
        if (position is null)
        {
            return OrganizationResult.Missing;
        }

        position.Code = input.Code.Trim();
        position.Name = input.Name.Trim();
        position.IsActive = input.IsActive;
        position.DefaultAllowance = allowance;
        if (!id.HasValue)
        {
            database.Positions.Add(position);
        }

        await database.SaveChangesAsync(cancellation);
        return OrganizationResult.Saved;
    }
}
