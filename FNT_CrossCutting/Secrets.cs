
namespace FNT_CrossCutting
{
    public static class Secrets
    {
        public static SecretsEntity secretos = null;

        public static void Init(Action<SecretsEntity>? Configuration)
        {
            secretos = new SecretsEntity();
            Configuration?.Invoke(secretos);
        }
    }

    public class SecretsEntity
    {
        public string? BannerDatabaseConecctionString { get; set; }
        public string? UcciDatabaseConecctionString { get; set; }
        public string? ADPassword { get; set; }
        public string? ADPath { get; set; }
        public string? ADServer { get; set; }
        public string? ADUser { get; set; }
        public string? GmailAdminEmail { get; set; }
    }
}
