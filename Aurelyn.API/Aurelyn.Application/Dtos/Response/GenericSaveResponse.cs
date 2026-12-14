namespace Aurelyn.Application.Dtos.Response
{
    public class GenericSaveResponse
    {
        public int? ReturnValue { get; set; }
        public int? NewId { get; set; }
        public int UserId { get; set; }
        public int TenantId { get; set; }
    }
}