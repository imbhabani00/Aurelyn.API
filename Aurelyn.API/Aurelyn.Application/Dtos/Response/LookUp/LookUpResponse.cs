namespace Aurelyn.Application.Dtos.Response.LookUp
{
    public class LookUpResponse
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public int? StateId { get; set; }
        public int? DistrictId { get; set; }
    }
    public class LookUpResponseList
    {
        public List<LookUpResponse> LookUps { get; set; }
        public int? ReturnValue { get; set; }
    }
}