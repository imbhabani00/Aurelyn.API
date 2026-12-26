namespace Aurelyn.Domain.Models.LookUp
{
    public class LookUp
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public int? StateId { get; set; }
        public int? DistrictId { get; set; }
    }
    public class LookUpList
    {
        public List<LookUp> LookUps { get; set; }
        public int? ReturnValue { get; set; }
    }
}