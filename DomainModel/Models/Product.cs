namespace DomainModel.Models;

public class Product
{
    public int ProductID { get; set; }
    public string ProductName { get; set; }
    public string Slug { get; set; }
    public string JsonLD { get; set; }
    public string MetaKeyword { get; set; }
    public string MetDescription { get; set; }
    public int BaseUnitPrice { get; set; }
    public string Description { get; set; }
    public string TechnicalDescription { get; set; }
    public int VoteCount { get; set; }
    public int VoteSum { get; set; }
    public float VoteAverage { get; set; }
    public Category Category { get; set; }
    public ICollection<ProductFeature> ProductFeatures { get; set; } = [];
    public ICollection<ProductImage> ProductImages { get; set; } = [];


}