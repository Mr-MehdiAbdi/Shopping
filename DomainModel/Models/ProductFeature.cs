namespace DomainModel.Models;

public class ProductFeature
{
    public int ProductFeatureID { get; set; }
    public int ProductID { get; set; }
    public string FeatureName { get; set; }
    public string FeatureValue { get; set; }
    public Product Product { get; set; }

}