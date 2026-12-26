public class RegisterModel
{
    [Required(ErrorMessage = Constants.RequireMsg)]
    [StringLength(50, MinimumLength = 2, ErrorMessage = Constants.LengthMsg)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = Constants.RequireMsg)]
    [StringLength(50, MinimumLength = 2, ErrorMessage = Constants.LengthMsg)]
    [RegularExpression("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$", ErrorMessage = Constants.EmailAddressMsg)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "پسورد")] // For Compare
    [Required(ErrorMessage = Constants.RequireMsg)]
    [StringLength(20, MinimumLength = 8, ErrorMessage = Constants.LengthMsg)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,20}$", ErrorMessage = Constants.PasswordMsg)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "تکرار پسورد")] // For Compare
    [Required(ErrorMessage = Constants.RequireMsg)]
    [StringLength(20, MinimumLength = 8, ErrorMessage = Constants.LengthMsg)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,20}$", ErrorMessage = Constants.PasswordMsg)]
    [Compare("Password", ErrorMessage = Constants.CompareMsg)]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginModel
{
    [Required(ErrorMessage = Constants.RequireMsg)]
    [StringLength(50, MinimumLength = 2, ErrorMessage = Constants.LengthMsg)]
    [RegularExpression("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$", ErrorMessage = Constants.EmailAddressMsg)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = Constants.RequireMsg)]
    [StringLength(20, MinimumLength = 8, ErrorMessage = Constants.LengthMsg)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,20}$", ErrorMessage = Constants.PasswordMsg)]
    public string Password { get; set; } = string.Empty;
}