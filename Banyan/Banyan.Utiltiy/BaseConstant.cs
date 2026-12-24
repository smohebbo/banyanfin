namespace Banyan.Utiltiy;

public static class BaseConstant
{
    #region 'Authentication'

    public const string AUTHENTICATION_LOGOUT_SUCCESS = "You have been logged out successfully.";
    public const string AUTHENTICATION_AUTHENTICATE_UNAVAILABLE_ERROR = "Sign-in is temporarily unavailable. Please try again later.";
    public const string AUTHENTICATION_AUTHENTICATE_DBERROR = "Sign-in is temporarily unavailable. Please try again later.";
    public const string AUTHENTICATION_AUTHENTICATE_INVALID_CREDENTIALS_ERROR = "Invalid user ID or password.";
    public const string AUTHENTICATION_AUTHENTICATE_SUCCESS = "Sign-in successful.";
    public const string AUTHENTICATION_USER_ID_REQUIRED_ERROR = "User ID is required.";
    public const string AUTHENTICATION_USER_ID_LENGTH_ERROR = "User ID cannot exceed 100 characters.";
    public const string AUTHENTICATION_PASSWORD_REQUIRED_ERROR = "Password is required.";
    public const string AUTHENTICATION_PASSWORD_LENGTH_ERROR = "Password cannot exceed 50 characters.";

    #endregion

    #region 'User'
    #endregion

    #region 'Member'
    #endregion

    #region 'Address'

    public const string ADDRESS_INDEX_DBERROR = "The address list is temporarily unavailable. Please try again later.";
    public const string ADDRESS_ADD_FAILURE_ERROR = "The address could not be created.";
    public const string ADDRESS_ADD_SUCCESS = "Address created successfully.";
    public const string ADDRESS_ADD_DBERROR = "The address could not be created. Please try again later.";
    public const string ADDRESS_NOT_FOUND_ERROR = "The requested address could not be found.";
    public const string ADDRESS_EDIT_LOAD_DBERROR = "The address could not be loaded. Please try again later.";
    public const string ADDRESS_EDIT_SUCCESS = "Address updated successfully.";
    public const string ADDRESS_EDIT_FAILURE_ERROR = "The address could not be updated.";
    public const string ADDRESS_EDIT_DBERROR = "The address could not be updated. Please try again later.";
    public const string ADDRESS_DELETE_SUCCESS = "Address deleted successfully.";
    public const string ADDRESS_DELETE_FAILURE_ERROR = "The address could not be deleted.";
    public const string ADDRESS_DELETE_DBERROR = "The address could not be deleted because it is in use or unavailable.";
    public const string ADDRESS_LINE1_REQUIRED_ERROR = "Address line 1 is required.";
    public const string ADDRESS_FIELDS_LENGTH_ERROR = "One or more address fields exceed the database length limit.";
    public const string ADDRESS_EMAIL_INVALID_ERROR = "Enter a valid email address.";
    public const string ADDRESS_INDEX_EMPTY_INFO = "No addresses found";
    public const string ADDRESS_INDEX_EMPTY_HELP_INFO = "Try a different search term or add a new address.";
    public const string ADDRESS_DELETE_CONFIRMATION = "Delete this address?";
    public const string ADDRESS_LOOKUP_LOAD_FAILED_ERROR = "Loading failed. Choose Retry to try again.";
    public const string ADDRESS_LOOKUP_LOADING_INFO = "Loading...";
    public const string ADDRESS_LOOKUP_NO_RECORDS_INFO = "No records found.";
    public const string ADDRESS_LOOKUP_RETRY_INFO = "Retry loading";

    #endregion

    #region 'Client'

    public const string CLIENT_INDEX_DBERROR = "The client list is temporarily unavailable. Please try again later.";
    public const string CLIENT_ADD_FORM_DBERROR = "Client form data is temporarily unavailable. Please try again later.";
    public const string CLIENT_TYPE_REQUIRED_ERROR = "Select Individual or Institution client type.";
    public const string CLIENT_ADD_FAILURE_ERROR = "The client could not be created.";
    public const string CLIENT_ADD_SUCCESS = "Client created successfully.";
    public const string CLIENT_ADD_DBERROR = "The client could not be created. Please try again later.";
    public const string CLIENT_NOT_FOUND_ERROR = "The requested client could not be found.";
    public const string CLIENT_ALREADY_VERIFIED_WARNING = "The client is already verified.";
    public const string CLIENT_VERIFY_FAILURE_ERROR = "The client could not be verified.";
    public const string CLIENT_VERIFY_SUCCESS = "Client verified successfully.";
    public const string CLIENT_VERIFY_DBERROR = "The client could not be verified. Please try again later.";
    public const string CLIENT_EDIT_LOAD_DBERROR = "The client could not be loaded. Please try again later.";
    public const string CLIENT_EDIT_FAILURE_ERROR = "The client could not be updated.";
    public const string CLIENT_EDIT_SUCCESS = "Client updated successfully.";
    public const string CLIENT_EDIT_DBERROR = "The client could not be updated. Please try again later.";
    public const string CLIENT_NAME_REQUIRED_ERROR = "The client name is required.";
    public const string CLIENT_INDEX_EMPTY_INFO = "No clients found";
    public const string CLIENT_INDEX_EMPTY_HELP_INFO = "Try a different search term or clear the filter.";

    #endregion

    #region 'Loan'

    public const string LOAN_PRODUCT_REQUIRED_ERROR = "Select a loan product.";
    public const string LOAN_PURPOSE_REQUIRED_ERROR = "Select an application purpose.";
    public const string LOAN_DETAILS_INVALID_ERROR = "Enter valid loan application amounts and installment details.";

    #endregion

    #region 'Saving'

    public const string SAVING_PRODUCT_REQUIRED_ERROR = "Select a savings product.";
    public const string SAVING_AMOUNT_INVALID_ERROR = "Enter a valid application amount.";

    #endregion

    #region 'Application'

    public const string APPLICATION_CLIENT_NOT_FOUND_ERROR = "The selected client could not be found.";
    public const string APPLICATION_DATE_REQUIRED_ERROR = "Enter the application date.";
    public const string APPLICATION_LOAN_FORM_DBERROR = "The loan application form is temporarily unavailable.";
    public const string APPLICATION_LOAN_ADD_FAILURE_ERROR = "The loan application could not be created.";
    public const string APPLICATION_LOAN_ADD_SUCCESS = "Loan application #{0} created successfully.";
    public const string APPLICATION_LOAN_ADD_DBERROR = "The loan application could not be created. Please try again later.";
    public const string APPLICATION_SAVING_FORM_DBERROR = "The savings application form is temporarily unavailable.";
    public const string APPLICATION_SAVING_ADD_FAILURE_ERROR = "The savings application could not be created.";
    public const string APPLICATION_SAVING_ADD_SUCCESS = "Savings application #{0} created successfully.";
    public const string APPLICATION_SAVING_ADD_DBERROR = "The savings application could not be created. Please try again later.";

    #endregion

    #region 'Transaction'
    #endregion

    #region 'Content'
    #endregion

    #region 'Common'

    public const string COMMON_ERROR_TITLE = "Error.";
    public const string COMMON_ERROR_OCCURRED = "An error occurred while processing your request.";
    public const string COMMON_CLIENT_ID_INVALID_ERROR = "A valid client ID is required.";
    public const string COMMON_CLIENT_UPDATE_ID_INVALID_ERROR = "A valid client ID is required for update.";
    public const string COMMON_ADDRESS_ID_INVALID_ERROR = "A valid address ID is required.";
    public const string COMMON_SESSION_TOKEN_LENGTH_ERROR = "The session token must contain between 1 and 256 bytes.";
    public const string COMMON_SECRET_KEY_LENGTH_ERROR = "The secret key exceeds the stored procedure limit.";
    public const string COMMON_CONFIGURED_SECRET_KEY_LENGTH_ERROR = "The configured secret key exceeds the stored procedure limit.";

    #endregion
}
