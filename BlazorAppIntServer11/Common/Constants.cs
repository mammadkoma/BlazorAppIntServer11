namespace BlazorAppIntServer11.Common;

public class Constants
{
    // Validation Error Message
    public const string RequireMsg = "الزامی است";
    public const string MinLengthMsg = "باید دارای طول بیشتر از {1} باشد";
    public const string MaxLengthMsg = "باید دارای طول کمتر از {1} باشد";
    public const string LengthMsg = "باید دارای طول {1} باشد";
    public const string RangeMsg = "باید عدد بین {1} و {2} باشد";
    public const string RegularExpressionMsg = "معتبر نیست";
    public const string PasswordMsg = "باید شامل حرف انگلیسی و عدد باشد";
    public const string CompareMsg = "{1} و {0} با هم مطابقت ندارند";
    public const string EmailAddressMsg = "ایمیل معتبر نیست";

    // Role
    public const string UserRole = "u";
    public const string AdminRole = "a";
    public const string SuperAdminRole = "sa";

    // Claims
    public const string UserTokenIdClaim = "i";
    public const string UserIdClaim = "ui";
    public const string RoleClaim = "r";

    public const string ActiveStyle = "color:#32eb32;padding-right:15px;padding-left:12px";
    public const string ButtonPadding = "padding-right:15px;padding-left:12px";
}