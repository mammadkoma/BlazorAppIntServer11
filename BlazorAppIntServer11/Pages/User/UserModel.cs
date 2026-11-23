public class RegisterModel
{
    [Required(ErrorMessage = Constants.RequireMsg)]
    [MaxLength(50, ErrorMessage = Constants.MaxLengthMsg)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = Constants.RequireMsg)]
    [MaxLength(50, ErrorMessage = Constants.MaxLengthMsg)]
    [RegularExpression("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$", ErrorMessage = Constants.EmailAddressMsg)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "پسورد")]
    [Required(ErrorMessage = Constants.RequireMsg)]
    [MinLength(8, ErrorMessage = Constants.MinLengthMsg)]
    [MaxLength(20, ErrorMessage = Constants.MaxLengthMsg)]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,}$", ErrorMessage = Constants.PasswordMsg)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "تکرار پسورد")]
    [Required(ErrorMessage = Constants.RequireMsg)]
    [MinLength(8, ErrorMessage = Constants.MinLengthMsg)]
    [MaxLength(20, ErrorMessage = Constants.MaxLengthMsg)]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,}$", ErrorMessage = Constants.PasswordMsg)]
    [Compare("Password", ErrorMessage = Constants.CompareMsg)]
    public string ConfirmPassword { get; set; } = string.Empty;
}