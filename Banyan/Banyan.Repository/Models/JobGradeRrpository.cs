using AdAddressBook = Banyan.Entities.Models.adSchema.AddressBook;
using District = Banyan.Entities.Models.adSchema.District;
using Upazila = Banyan.Entities.Models.adSchema.Upazila;
using Union = Banyan.Entities.Models.adSchema.Union;
using Village = Banyan.Entities.Models.adSchema.Village;
using Banyan.Utiltiy;
using Microsoft.EntityFrameworkCore;

namespace Banyan.Repository.Models;

public interface IAddressBookRepository
{
    Task<IReadOnlyList<AdAddressBook>> GetAllAsync(string? searchTerm, CancellationToken cancellationToken = default);
    Task<AdAddressBook?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> AddAsync(AdAddressBook address, CancellationToken cancellationToken = default);
    Task<AdAddressBook?> UpdateAsync(AdAddressBook address, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<District>> GetDistrictsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Upazila>> GetUpazilasAsync(int? districtId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Union>> GetUnionsAsync(int? upazilaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Village>> GetVillagesAsync(int? unionId, CancellationToken cancellationToken = default);
}

public sealed class AddressBookRepository : IAddressBookRepository
{
    private readonly Banyan.Entities.Models.BanyanFinContext _context;

    public AddressBookRepository(Banyan.Entities.Models.BanyanFinContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AdAddressBook>> GetAllAsync(string? searchTerm, CancellationToken cancellationToken = default)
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

    public async Task<AdAddressBook?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.AddressBook
            .AsNoTracking()
            .FirstOrDefaultAsync(address => address.ID == id, cancellationToken);
    }

    public async Task<int> AddAsync(AdAddressBook address, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(address);
        _context.AddressBook.Add(address);
        await _context.SaveChangesAsync(cancellationToken);
        return address.ID;
    }

    public async Task<AdAddressBook?> UpdateAsync(AdAddressBook address, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (address.ID <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(address), Constant.COMMON_ADDRESS_ID_INVALID_ERROR);
        }

        var existing = await GetByIdAsync(address.ID, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        var submitted = MergeUpdateValues(existing, address);
        _context.AddressBook.Update(submitted);
        await _context.SaveChangesAsync(cancellationToken);
        return submitted;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), Constant.COMMON_ADDRESS_ID_INVALID_ERROR);
        }

        var address = await _context.AddressBook.FirstOrDefaultAsync(item => item.ID == id, cancellationToken);
        if (address is null)
        {
            return false;
        }

        _context.AddressBook.Remove(address);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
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

    private static AdAddressBook MergeUpdateValues(AdAddressBook existing, AdAddressBook submitted)
    {
        return new AdAddressBook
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
