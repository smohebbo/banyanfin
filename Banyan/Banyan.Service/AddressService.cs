using System.ComponentModel.DataAnnotations;
using Banyan.Entities.Models.adSchema;
using Banyan.Repository.Models;
using Banyan.Utiltiy;

namespace Banyan.Service;

public interface IAddressService
{
    Task<IReadOnlyList<AddressBook>> GetAllAddressAsync(string? searchTerm, CancellationToken cancellationToken = default);
    Task<AddressBook?> GetAddressAsync(int addressId, CancellationToken cancellationToken = default);
    Task<int> AddNewAddressAsync(AddressBook address, CancellationToken cancellationToken = default);
    Task<AddressBook?> UpdateAddressAsync(AddressBook address, CancellationToken cancellationToken = default);
    Task<bool> DeleteAddressAsync(int addressId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<District>> GetDistrictsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Upazila>> GetUpazilasAsync(int? districtId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Union>> GetUnionsAsync(int? upazilaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Village>> GetVillagesAsync(int? unionId, CancellationToken cancellationToken = default);
}

public sealed class AddressService : IAddressService
{
    private readonly IAddressBookRepository _addressRepository;

    public AddressService(IAddressBookRepository addressRepository)
    {
        _addressRepository = addressRepository;
    }

    public Task<IReadOnlyList<AddressBook>> GetAllAddressAsync(string? searchTerm, CancellationToken cancellationToken = default)
        => _addressRepository.GetAllAsync(searchTerm, cancellationToken);

    public Task<AddressBook?> GetAddressAsync(int addressId, CancellationToken cancellationToken = default)
    {
        if (addressId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(addressId), Constant.COMMON_ADDRESS_ID_INVALID_ERROR);
        }
        return _addressRepository.GetByIdAsync(addressId, cancellationToken);
    }

    public async Task<int> AddNewAddressAsync(AddressBook address, CancellationToken cancellationToken = default)
    {
        ValidateAddress(address);
        return await _addressRepository.AddAsync(address, cancellationToken);
    }

    public async Task<AddressBook?> UpdateAddressAsync(AddressBook address, CancellationToken cancellationToken = default)
    {
        if (address is null)
        {
            throw new ArgumentNullException(nameof(address));
        }
        if (address.ID <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(address), Constant.COMMON_ADDRESS_ID_INVALID_ERROR);
        }
        ValidateAddress(address, requireExistingLine: false);
        return await _addressRepository.UpdateAsync(address, cancellationToken);
    }

    public async Task<bool> DeleteAddressAsync(int addressId, CancellationToken cancellationToken = default)
    {
        if (addressId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(addressId), Constant.COMMON_ADDRESS_ID_INVALID_ERROR);
        }
        return await _addressRepository.DeleteAsync(addressId, cancellationToken);
    }

    public Task<IReadOnlyList<District>> GetDistrictsAsync(CancellationToken cancellationToken = default)
        => _addressRepository.GetDistrictsAsync(cancellationToken);

    public Task<IReadOnlyList<Upazila>> GetUpazilasAsync(int? districtId, CancellationToken cancellationToken = default)
        => _addressRepository.GetUpazilasAsync(districtId, cancellationToken);

    public Task<IReadOnlyList<Union>> GetUnionsAsync(int? upazilaId, CancellationToken cancellationToken = default)
        => _addressRepository.GetUnionsAsync(upazilaId, cancellationToken);

    public Task<IReadOnlyList<Village>> GetVillagesAsync(int? unionId, CancellationToken cancellationToken = default)
        => _addressRepository.GetVillagesAsync(unionId, cancellationToken);

    private static void ValidateAddress(AddressBook address, bool requireExistingLine = true)
    {
        ArgumentNullException.ThrowIfNull(address);

        if (requireExistingLine && string.IsNullOrWhiteSpace(address.AddressLine1))
        {
            throw new ValidationException(Constant.ADDRESS_LINE1_REQUIRED_ERROR);
        }

        if (address.AddressLine1?.Length > 100 || address.AddressLine2?.Length > 100 ||
            address.AddressLine1Bangla?.Length > 100 || address.PostOffice?.Length > 50 ||
            address.TelephoneNo?.Length > 15 || address.MobileNo?.Length > 15 ||
            address.Email?.Length > 30)
        {
            throw new ValidationException(Constant.ADDRESS_FIELDS_LENGTH_ERROR);
        }

        if (!string.IsNullOrWhiteSpace(address.Email) &&
            !address.Email.Contains('@', StringComparison.Ordinal))
        {
            throw new ValidationException(Constant.ADDRESS_EMAIL_INVALID_ERROR);
        }
    }
}
