using Banyan.Entities.Models.lnSchema;
using Banyan.Entities.Models.prodSchema;
using Banyan.Entities.Models.savSchema;
using Banyan.Repository.Models;
using Banyan.Utiltiy;

namespace Banyan.Service;

public interface IApplicationService
{
    Task<IReadOnlyList<LoanProducts>> GetLoanProductsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LoanPurposes>> GetLoanPurposesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SavingsProducts>> GetSavingsProductsAsync(CancellationToken cancellationToken = default);
    Task<int> CreateLoanApplicationAsync(
        byte[] token,
        string secretKey,
        int clientId,
        int authenticatedUserId,
        Applications application,
        CancellationToken cancellationToken = default);
    Task<int> CreateSavingsApplicationAsync(
        byte[] token,
        string secretKey,
        int clientId,
        SavingsApplication application,
        CancellationToken cancellationToken = default);
}

public sealed class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _applicationRepository;

    public ApplicationService(IApplicationRepository applicationRepository)
    {
        _applicationRepository = applicationRepository;
    }

    public Task<IReadOnlyList<LoanProducts>> GetLoanProductsAsync(CancellationToken cancellationToken = default)
        => _applicationRepository.GetLoanProductsAsync(cancellationToken);

    public Task<IReadOnlyList<LoanPurposes>> GetLoanPurposesAsync(CancellationToken cancellationToken = default)
        => _applicationRepository.GetLoanPurposesAsync(cancellationToken);

    public Task<IReadOnlyList<SavingsProducts>> GetSavingsProductsAsync(CancellationToken cancellationToken = default)
        => _applicationRepository.GetSavingsProductsAsync(cancellationToken);

    public Task<int> CreateLoanApplicationAsync(
        byte[] token,
        string secretKey,
        int clientId,
        int authenticatedUserId,
        Applications application,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(application);
        if (clientId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clientId), Constant.COMMON_CLIENT_ID_INVALID_ERROR);
        }
        if (application.LoanProductID <= 0)
        {
            throw new ArgumentException(Constant.LOAN_PRODUCT_REQUIRED_ERROR, nameof(application));
        }
        if (application.PurposeID == 0)
        {
            throw new ArgumentException(Constant.LOAN_PURPOSE_REQUIRED_ERROR, nameof(application));
        }
        if (application.ApplicationDate == default)
        {
            throw new ArgumentException(Constant.APPLICATION_DATE_REQUIRED_ERROR, nameof(application));
        }
        if (application.TotalMonthlyIncomeShown < 0
            || application.TotalMonthlyExpenditureShown < 0
            || application.RequestedAmount <= 0
            || application.InstallmentAmount < 0
            || application.NoOfInstallment == 0
            || application.FirstInstallmentYM == default)
        {
            throw new ArgumentException(Constant.LOAN_DETAILS_INVALID_ERROR, nameof(application));
        }

        application.ID = 0;
        application.ClientID = clientId;
        application.StatusChangedBy = checked((short)authenticatedUserId);
        application.StatusNote = null;
        application.StatusDate = application.StatusDate == default
            ? DateOnly.FromDateTime(DateTime.Today)
            : application.StatusDate;
        application.SanctionedAmount = null;
        application.UserID = 0;
        application.SetDate = DateTime.UtcNow;

        return _applicationRepository.CreateLoanApplicationAsync(
            token,
            secretKey,
            clientId,
            authenticatedUserId,
            application,
            cancellationToken);
    }

    public Task<int> CreateSavingsApplicationAsync(
        byte[] token,
        string secretKey,
        int clientId,
        SavingsApplication application,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(application);
        if (clientId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clientId), Constant.COMMON_CLIENT_ID_INVALID_ERROR);
        }
        if (application.SavingsProductID <= 0)
        {
            throw new ArgumentException(Constant.SAVING_PRODUCT_REQUIRED_ERROR, nameof(application));
        }
        if (application.ApplicationDate == default)
        {
            throw new ArgumentException(Constant.APPLICATION_DATE_REQUIRED_ERROR, nameof(application));
        }
        if (application.Amount is null or <= 0)
        {
            throw new ArgumentException(Constant.SAVING_AMOUNT_INVALID_ERROR, nameof(application));
        }

        application.ID = 0;
        application.ClientID = clientId;
        application.IsAccountCreated = false;
        application.UserID = 0;
        application.SetDate = DateTime.UtcNow;

        return _applicationRepository.CreateSavingsApplicationAsync(
            token,
            secretKey,
            clientId,
            application,
            cancellationToken);
    }
}
