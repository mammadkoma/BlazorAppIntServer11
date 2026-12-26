namespace BlazorAppIntServer11.Common;

public class Constants
{
    // Validation Error Message
    public const string RequireMsg = "الزامی است";
    public const string MinLengthMsg = "باید دارای طول بیشتر از {1} باشد";
    public const string MaxLengthMsg = "باید دارای طول کمتر از {1} باشد";
    public const string LengthMsg = "باید حداقل {2} و حداکثر {1} کاراکتر باشد";
    public const string RangeMsg = "باید عدد بین {1} و {2} باشد";
    public const string RegularExpressionMsg = "معتبر نیست";
    public const string PasswordMsg = "باید شامل حرف کوچک و بزرگ انگلیسی و عدد و کاراکتر خاص باشد";
    public const string CompareMsg = "{1} و {0} با هم مطابقت ندارند";
    public const string EmailAddressMsg = "ایمیل معتبر نیست";

    // Role
    public const string UserRole = "u";
    public const string AdminRole = "a";
    public const string SuperAdminRole = "sa";

    // Claims
    public const string UserIdClaim = "u";
    public const string FullNameClaim = "f";
    public const string EmailClaim = "e";
    public const string RoleClaim = "r";

    public const string ActiveStyle = "color:#32eb32;padding-right:15px;padding-left:12px";
    public const string ButtonPadding = "padding-right:15px;padding-left:12px";
}