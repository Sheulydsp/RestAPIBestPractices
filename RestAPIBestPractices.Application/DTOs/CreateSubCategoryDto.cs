namespace RestAPIBestPractices.Application.DTOs
{
    public class CreateSubCategoryDto
    {
        public string Name { get; set; }
        // Required so we know which main Category this belongs to
        public int ParentCategoryId { get; set; }
    }
}