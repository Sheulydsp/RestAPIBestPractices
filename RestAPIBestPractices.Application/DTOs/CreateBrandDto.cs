namespace RestAPIBestPractices.Application.DTOs
{
    public class CreateBrandDto
    {
        public string Name { get; set; }
        public string LogoUrl { get; set; }
        // Required so we know which SubCategory this brand is under
        public int ParentSubCategoryId { get; set; }
    }
}