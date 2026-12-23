

namespace EyeScenceApp.Domain.Entities
{
    public class DigitalContentProductionCompany
    {
        public Guid DigitalContentId { get; set; }
        public DigitalContent DigitalContent { get; set; }

        public Guid ProductionCompanyId { get; set; }
        public ProductionCompany ProductionCompany { get; set; }
    }
    
}