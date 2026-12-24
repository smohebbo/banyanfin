using System;
using System.ComponentModel.DataAnnotations;
using Banyan.Utiltiy;

namespace Banyan.Entities.viewModel;

public class loginViewModel
{
    public loginViewModel()
    {
        UserId = string.Empty;
        Password = string.Empty;
    }
    [Required(
        ErrorMessageResourceType = typeof(ValidationMessages),
        ErrorMessageResourceName = nameof(ValidationMessages.UserIdRequired))]
    [StringLength(
        100,
        ErrorMessageResourceType = typeof(ValidationMessages),
        ErrorMessageResourceName = nameof(ValidationMessages.UserIdLength))]
    public string UserId { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(ValidationMessages),
        ErrorMessageResourceName = nameof(ValidationMessages.PasswordRequired))]
    [StringLength(
        50,
        ErrorMessageResourceType = typeof(ValidationMessages),
        ErrorMessageResourceName = nameof(ValidationMessages.PasswordLength))]
    [DataType(DataType.Password)]
    public string Password { get; set; }
    public string SecretKey { get; set; } = string.Empty;

    public static class ValidationMessages
    {
        public static string UserIdRequired => Constant.AUTHENTICATION_USER_ID_REQUIRED_ERROR;
        public static string UserIdLength => Constant.AUTHENTICATION_USER_ID_LENGTH_ERROR;
        public static string PasswordRequired => Constant.AUTHENTICATION_PASSWORD_REQUIRED_ERROR;
        public static string PasswordLength => Constant.AUTHENTICATION_PASSWORD_LENGTH_ERROR;
    }
}
