namespace ECommerce.API.Helper
{
    /// <summary>
    /// يجمع إعدادات إنشاء والتحقق من JWT (JSON Web Token)
    /// مثل المفتاح السري والجهة المصدرة والجهة المستهدفة ومدة الصلاحية.
    /// </summary>
    public class JWT
    {
        public string Key { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int DurationInDays { get; set; }
    }
}