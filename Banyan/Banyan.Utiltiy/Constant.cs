namespace Banyan.Utiltiy;

public static class Constant
{
    #region 'Authentication'

    public static readonly string AUTHENTICATION_LOGOUT_SUCCESS = BaseConstant.AUTHENTICATION_LOGOUT_SUCCESS;
    public static readonly string AUTHENTICATION_AUTHENTICATE_UNAVAILABLE_ERROR = BaseConstant.AUTHENTICATION_AUTHENTICATE_UNAVAILABLE_ERROR;
    public static readonly string AUTHENTICATION_AUTHENTICATE_DBERROR = BaseConstant.AUTHENTICATION_AUTHENTICATE_DBERROR;
    public static readonly string AUTHENTICATION_AUTHENTICATE_INVALID_CREDENTIALS_ERROR = BaseConstant.AUTHENTICATION_AUTHENTICATE_INVALID_CREDENTIALS_ERROR;
    public static readonly string AUTHENTICATION_AUTHENTICATE_SUCCESS = BaseConstant.AUTHENTICATION_AUTHENTICATE_SUCCESS;
    public static readonly string AUTHENTICATION_USER_ID_REQUIRED_ERROR = BaseConstant.AUTHENTICATION_USER_ID_REQUIRED_ERROR;
    public static readonly string AUTHENTICATION_USER_ID_LENGTH_ERROR = BaseConstant.AUTHENTICATION_USER_ID_LENGTH_ERROR;
    public static readonly string AUTHENTICATION_PASSWORD_REQUIRED_ERROR = BaseConstant.AUTHENTICATION_PASSWORD_REQUIRED_ERROR;
    public static readonly string AUTHENTICATION_PASSWORD_LENGTH_ERROR = BaseConstant.AUTHENTICATION_PASSWORD_LENGTH_ERROR;

    #endregion

    #region 'User'
    #endregion

    #region 'Member'
    #endregion

    #region 'Address'

    public static readonly string ADDRESS_INDEX_DBERROR = BaseConstant.ADDRESS_INDEX_DBERROR;
    public static readonly string ADDRESS_ADD_FAILURE_ERROR = BaseConstant.ADDRESS_ADD_FAILURE_ERROR;
    public static readonly string ADDRESS_ADD_SUCCESS = BaseConstant.ADDRESS_ADD_SUCCESS;
    public static readonly string ADDRESS_ADD_DBERROR = BaseConstant.ADDRESS_ADD_DBERROR;
    public static readonly string ADDRESS_NOT_FOUND_ERROR = BaseConstant.ADDRESS_NOT_FOUND_ERROR;
    public static readonly string ADDRESS_EDIT_LOAD_DBERROR = BaseConstant.ADDRESS_EDIT_LOAD_DBERROR;
    public static readonly string ADDRESS_EDIT_SUCCESS = BaseConstant.ADDRESS_EDIT_SUCCESS;
    public static readonly string ADDRESS_EDIT_FAILURE_ERROR = BaseConstant.ADDRESS_EDIT_FAILURE_ERROR;
    public static readonly string ADDRESS_EDIT_DBERROR = BaseConstant.ADDRESS_EDIT_DBERROR;
    public static readonly string ADDRESS_DELETE_SUCCESS = BaseConstant.ADDRESS_DELETE_SUCCESS;
    public static readonly string ADDRESS_DELETE_FAILURE_ERROR = BaseConstant.ADDRESS_DELETE_FAILURE_ERROR;
    public static readonly string ADDRESS_DELETE_DBERROR = BaseConstant.ADDRESS_DELETE_DBERROR;
    public static readonly string ADDRESS_LINE1_REQUIRED_ERROR = BaseConstant.ADDRESS_LINE1_REQUIRED_ERROR;
    public static readonly string ADDRESS_FIELDS_LENGTH_ERROR = BaseConstant.ADDRESS_FIELDS_LENGTH_ERROR;
    public static readonly string ADDRESS_EMAIL_INVALID_ERROR = BaseConstant.ADDRESS_EMAIL_INVALID_ERROR;
    public static readonly string ADDRESS_INDEX_EMPTY_INFO = BaseConstant.ADDRESS_INDEX_EMPTY_INFO;
    public static readonly string ADDRESS_INDEX_EMPTY_HELP_INFO = BaseConstant.ADDRESS_INDEX_EMPTY_HELP_INFO;
    public static readonly string ADDRESS_DELETE_CONFIRMATION = BaseConstant.ADDRESS_DELETE_CONFIRMATION;
    public static readonly string ADDRESS_LOOKUP_LOAD_FAILED_ERROR = BaseConstant.ADDRESS_LOOKUP_LOAD_FAILED_ERROR;
    public static readonly string ADDRESS_LOOKUP_LOADING_INFO = BaseConstant.ADDRESS_LOOKUP_LOADING_INFO;
    public static readonly string ADDRESS_LOOKUP_NO_RECORDS_INFO = BaseConstant.ADDRESS_LOOKUP_NO_RECORDS_INFO;
    public static readonly string ADDRESS_LOOKUP_RETRY_INFO = BaseConstant.ADDRESS_LOOKUP_RETRY_INFO;

    #endregion

    #region 'Client'

    public static readonly string CLIENT_INDEX_DBERROR = BaseConstant.CLIENT_INDEX_DBERROR;
    public static readonly string CLIENT_ADD_FORM_DBERROR = BaseConstant.CLIENT_ADD_FORM_DBERROR;
    public static readonly string CLIENT_TYPE_REQUIRED_ERROR = BaseConstant.CLIENT_TYPE_REQUIRED_ERROR;
    public static readonly string CLIENT_ADD_FAILURE_ERROR = BaseConstant.CLIENT_ADD_FAILURE_ERROR;
    public static readonly string CLIENT_ADD_SUCCESS = BaseConstant.CLIENT_ADD_SUCCESS;
    public static readonly string CLIENT_ADD_DBERROR = BaseConstant.CLIENT_ADD_DBERROR;
    public static readonly string CLIENT_NOT_FOUND_ERROR = BaseConstant.CLIENT_NOT_FOUND_ERROR;
    public static readonly string CLIENT_ALREADY_VERIFIED_WARNING = BaseConstant.CLIENT_ALREADY_VERIFIED_WARNING;
    public static readonly string CLIENT_VERIFY_FAILURE_ERROR = BaseConstant.CLIENT_VERIFY_FAILURE_ERROR;
    public static readonly string CLIENT_VERIFY_SUCCESS = BaseConstant.CLIENT_VERIFY_SUCCESS;
    public static readonly string CLIENT_VERIFY_DBERROR = BaseConstant.CLIENT_VERIFY_DBERROR;
    public static readonly string CLIENT_EDIT_LOAD_DBERROR = BaseConstant.CLIENT_EDIT_LOAD_DBERROR;
    public static readonly string CLIENT_EDIT_FAILURE_ERROR = BaseConstant.CLIENT_EDIT_FAILURE_ERROR;
    public static readonly string CLIENT_EDIT_SUCCESS = BaseConstant.CLIENT_EDIT_SUCCESS;
    public static readonly string CLIENT_EDIT_DBERROR = BaseConstant.CLIENT_EDIT_DBERROR;
    public static readonly string CLIENT_NAME_REQUIRED_ERROR = BaseConstant.CLIENT_NAME_REQUIRED_ERROR;
    public static readonly string CLIENT_INDEX_EMPTY_INFO = BaseConstant.CLIENT_INDEX_EMPTY_INFO;
    public static readonly string CLIENT_INDEX_EMPTY_HELP_INFO = BaseConstant.CLIENT_INDEX_EMPTY_HELP_INFO;

    #endregion

    #region 'Loan'

    public static readonly string LOAN_PRODUCT_REQUIRED_ERROR = BaseConstant.LOAN_PRODUCT_REQUIRED_ERROR;
    public static readonly string LOAN_PURPOSE_REQUIRED_ERROR = BaseConstant.LOAN_PURPOSE_REQUIRED_ERROR;
    public static readonly string LOAN_DETAILS_INVALID_ERROR = BaseConstant.LOAN_DETAILS_INVALID_ERROR;

    #endregion

    #region 'Saving'

    public static readonly string SAVING_PRODUCT_REQUIRED_ERROR = BaseConstant.SAVING_PRODUCT_REQUIRED_ERROR;
    public static readonly string SAVING_AMOUNT_INVALID_ERROR = BaseConstant.SAVING_AMOUNT_INVALID_ERROR;

    #endregion

    #region 'Application'

    public static readonly string APPLICATION_CLIENT_NOT_FOUND_ERROR = BaseConstant.APPLICATION_CLIENT_NOT_FOUND_ERROR;
    public static readonly string APPLICATION_DATE_REQUIRED_ERROR = BaseConstant.APPLICATION_DATE_REQUIRED_ERROR;
    public static readonly string APPLICATION_LOAN_FORM_DBERROR = BaseConstant.APPLICATION_LOAN_FORM_DBERROR;
    public static readonly string APPLICATION_LOAN_ADD_FAILURE_ERROR = BaseConstant.APPLICATION_LOAN_ADD_FAILURE_ERROR;
    public static readonly string APPLICATION_LOAN_ADD_SUCCESS = BaseConstant.APPLICATION_LOAN_ADD_SUCCESS;
    public static readonly string APPLICATION_LOAN_ADD_DBERROR = BaseConstant.APPLICATION_LOAN_ADD_DBERROR;
    public static readonly string APPLICATION_SAVING_FORM_DBERROR = BaseConstant.APPLICATION_SAVING_FORM_DBERROR;
    public static readonly string APPLICATION_SAVING_ADD_FAILURE_ERROR = BaseConstant.APPLICATION_SAVING_ADD_FAILURE_ERROR;
    public static readonly string APPLICATION_SAVING_ADD_SUCCESS = BaseConstant.APPLICATION_SAVING_ADD_SUCCESS;
    public static readonly string APPLICATION_SAVING_ADD_DBERROR = BaseConstant.APPLICATION_SAVING_ADD_DBERROR;

    #endregion

    #region 'Transaction'
    #endregion

    #region 'Content'
    #endregion

    #region 'Common'

    public static readonly string COMMON_ERROR_TITLE = BaseConstant.COMMON_ERROR_TITLE;
    public static readonly string COMMON_ERROR_OCCURRED = BaseConstant.COMMON_ERROR_OCCURRED;
    public static readonly string COMMON_CLIENT_ID_INVALID_ERROR = BaseConstant.COMMON_CLIENT_ID_INVALID_ERROR;
    public static readonly string COMMON_CLIENT_UPDATE_ID_INVALID_ERROR = BaseConstant.COMMON_CLIENT_UPDATE_ID_INVALID_ERROR;
    public static readonly string COMMON_ADDRESS_ID_INVALID_ERROR = BaseConstant.COMMON_ADDRESS_ID_INVALID_ERROR;
    public static readonly string COMMON_SESSION_TOKEN_LENGTH_ERROR = BaseConstant.COMMON_SESSION_TOKEN_LENGTH_ERROR;
    public static readonly string COMMON_SECRET_KEY_LENGTH_ERROR = BaseConstant.COMMON_SECRET_KEY_LENGTH_ERROR;
    public static readonly string COMMON_CONFIGURED_SECRET_KEY_LENGTH_ERROR = BaseConstant.COMMON_CONFIGURED_SECRET_KEY_LENGTH_ERROR;

    #endregion
}
