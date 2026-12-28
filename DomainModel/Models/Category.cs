namespace DomainModel.Models;

public class Category
{
    public int CategoryID { get; set; }
    public string CategoryName { get; set; }
    public string Slug { get; set; }
    public string JsonLD { get; set; }
    public string MetaKeyword { get; set; }
    public string MetDescription { get; set; }
    public int? ParentID { get; set; }
    public List<Category> Children { get; set; } = [];
    public Category Parent { get; set; }



}