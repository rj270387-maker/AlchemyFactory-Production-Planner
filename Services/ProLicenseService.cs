namespace AlchemyFactoryPlanner.Services
{
    public class ProLicenseService
    {
        public bool IsSupporterPro { get; set; } = true;

        public string EditionLabel => IsSupporterPro
            ? "SUPPORTER PRO EDITION"
            : "FREE DEMO EDITION";
    }
}
