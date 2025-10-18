namespace NoCodePlatform.Web.Domain.Common
{
    /// <summary>
    /// Tüm entity'lerin temel sınıfı
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsActive { get; set; }

        protected BaseEntity()
        {
            CreatedDate = DateTime.UtcNow;
            IsActive = true;
        }
    }
}

