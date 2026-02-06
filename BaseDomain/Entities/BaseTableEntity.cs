namespace BaseDomain.Entities
{
    public abstract class BaseTableEntity
    {
        public Guid id { get; set; }
        public DateTime? ngay_tao { get; set; }
        public string? nguoi_tao { get; set; }
        public DateTime? ngay_chinh_sua { get; set; }
        public string? nguoi_chinh_sua { get; set; }
    }
}
