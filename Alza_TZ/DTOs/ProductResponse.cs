namespace Alza_TZ.DTOs;

//DTO for returning all products or by id
public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImgUri { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Description { get; set; }
}