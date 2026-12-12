using Banyan.Data.Models;
using Banyan.Entities.Models.adSchema;
using Microsoft.EntityFrameworkCore;

namespace Banyan.Repository.Models;

public interface IAddressBookRepository
{
    Task<IReadOnlyList<AddressBook>> GetAllAsync(string? searchTerm, CancellationToken cancellationToken = default);
    Task<AddressBook?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> AddAsync(AddressBook address, CancellationToken cancellationToken = default);
    Task<AddressBook?> UpdateAsync(AddressBook address, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<District>> GetDistrictsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Upazila>> GetUpazilasAsync(int? districtId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Union>> GetUnionsAsync(int? upazilaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Village>> GetVillagesAsync(int? unionId, CancellationToken cancellationToken = default);
}

public sealed class AddressBookRepository : IAddressBookRepository
{
    private readonly BanyanFinContext _context;

    public AddressBookRepository(BanyanFinContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AddressBook>> GetAllAsync(string? searchTerm, CancellationToken cancellationToken = default)
    {
        var query = _context.AddressBook.AsNoTracking();
        var filter = searchTerm?.Trim();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            query = query.Where(address =>
                address.AddressLine1.Contains(filter) ||
                (address.AddressLine2 != null && address.AddressLine2.Contains(filter)) ||
                (address.AddressLine1Bangla != null && address.AddressLine1Bangla.Contains(filter)) ||
                (address.PostOffice != null && address.PostOffice.Contains(filter)) ||
                (address.MobileNo != null && address.MobileNo.Contains(filter)) ||
                (address.TelephoneNo != null && address.TelephoneNo.Contains(filter)) ||
                (address.Email != null && address.Email.Contains(filter)) ||
                address.ID.ToString().Contains(filter));
        }

        return await query.OrderBy(address => address.AddressLine1).ThenBy(address => address.ID).ToArrayAsync(cancellationToken);
    }

    public async Task<AddressBook?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var results = await _context.Procedures.AddressBook_GetAsync(id, cancellationToken: cancellationToken);
        var result = results.FirstOrDefault();
        return result is null ? null : new AddressBook
        {
            ID = result.ID,
            AddressLine1 = result.AddressLine1,
            AddressLine2 = result.AddressLine2,
            AddressLine1Bangla = result.AddressLine1Bangla,
            DistrictID = result.DistrictID,
            UpazilaID = result.UpazilaID,
            UnionID = result.UnionID,
            VillageID = result.VillageID,
            PostOffice = result.PostOffice,
            TelephoneNo = result.TelephoneNo,
            MobileNo = result.MobileNo,
            Email = result.Email
        };
    }

    public async Task<int> AddAsync(AddressBook address, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(address);
        var id = new Banyan.Entities.Models.OutputParameter<int?>();
        await _context.Procedures.AddressBook_CreateAsync(new[] { address }, id, cancellationToken: cancellationToken);
        return id.Value ?? 0;
    }

    public async Task<AddressBook?> UpdateAsync(AddressBook address, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (address.ID <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(address), "A valid address ID is required.");
        }

        var existing = await GetByIdAsync(address.ID, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        var submitted = MergeUpdateValues(existing, address);
        var results = await _context.Procedures.AddressBook_UpdateAsync(new[] { submitted }, cancellationToken: cancellationToken);
        var result = results.FirstOrDefault();

        return result is null ? submitted : new AddressBook
        {
            ID = result.ID,
            AddressLine1 = result.AddressLine1,
            AddressLine2 = result.AddressLine2,
            AddressLine1Bangla = result.AddressLine1Bangla,
            DistrictID = result.DistrictID,
            UpazilaID = result.UpazilaID,
            UnionID = result.UnionID,
            VillageID = result.VillageID,
            PostOffice = result.PostOffice,
            TelephoneNo = result.TelephoneNo,
            MobileNo = result.MobileNo,
            Email = result.Email
        };
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "A valid address ID is required.");
        }

        await _context.Procedures.AddressBook_DeleteAsync(id, cancellationToken: cancellationToken);
        return !await _context.AddressBook.AsNoTracking().AnyAsync(address => address.ID == id, cancellationToken);
    }

    public async Task<IReadOnlyList<District>> GetDistrictsAsync(CancellationToken cancellationToken = default)
        => await _context.District.AsNoTracking().OrderBy(item => item.DistrictName).ToArrayAsync(cancellationToken);

    public async Task<IReadOnlyList<Upazila>> GetUpazilasAsync(int? districtId, CancellationToken cancellationToken = default)
    {
        var query = _context.Upazila.AsNoTracking();
        if (districtId.HasValue)
        {
            query = query.Where(item => item.DistrictID == districtId.Value);
        }
        return await query.OrderBy(item => item.UpazilaName).ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Union>> GetUnionsAsync(int? upazilaId, CancellationToken cancellationToken = default)
    {
        var query = _context.Union.AsNoTracking();
        if (upazilaId.HasValue)
        {
            query = query.Where(item => item.UpazilaID == upazilaId.Value);
        }
        return await query.OrderBy(item => item.UnionName).ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Village>> GetVillagesAsync(int? unionId, CancellationToken cancellationToken = default)
    {
        var query = _context.Village.AsNoTracking();
        if (unionId.HasValue)
        {
            query = query.Where(item => item.UnionID == unionId.Value);
        }
        return await query.OrderBy(item => item.VillageName).ToArrayAsync(cancellationToken);
    }

    private static AddressBook MergeUpdateValues(AddressBook existing, AddressBook submitted)
    {
        return new AddressBook
        {
            ID = submitted.ID,
            AddressLine1 = string.IsNullOrWhiteSpace(submitted.AddressLine1) ? existing.AddressLine1 : submitted.AddressLine1,
            AddressLine2 = submitted.AddressLine2 ?? existing.AddressLine2,
            AddressLine1Bangla = submitted.AddressLine1Bangla ?? existing.AddressLine1Bangla,
            DistrictID = submitted.DistrictID ?? existing.DistrictID,
            UpazilaID = submitted.UpazilaID ?? existing.UpazilaID,
            UnionID = submitted.UnionID ?? existing.UnionID,
            VillageID = submitted.VillageID ?? existing.VillageID,
            PostOffice = submitted.PostOffice ?? existing.PostOffice,
            TelephoneNo = submitted.TelephoneNo ?? existing.TelephoneNo,
            MobileNo = submitted.MobileNo ?? existing.MobileNo,
            Email = submitted.Email ?? existing.Email
        };
    }
}
