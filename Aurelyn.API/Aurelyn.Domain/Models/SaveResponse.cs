namespace Aurelyn.Domain.Models
{
    public class SaveResponse
    {
        public int? ReturnValue { get; set; }
        public int? NewId { get; set; }
        public int UserId { get; set; }
        public int TenantId { get; set; }
    }
}
