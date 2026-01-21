namespace Salon.Core.Entities
{
    public class MasterService
    {
        public int MasterId { get; set; }
        public int ServiceId { get; set; }

        // Навигационные свойства
        public virtual Master Master { get; set; }
        public virtual Service Service { get; set; }
    }
}