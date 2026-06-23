using System.Collections.Generic;

namespace magazyn.Model;

public class Box
{
    public string BoxCode { get; set; } = string.Empty;
    public float Height { get; set; }
    public float Width { get; set; }
    public float Length { get; set; }
    public float Weight { get; set; }

    public List<BoxItem> Items { get; set; } = new List<BoxItem>();
}
public class BoxItem
{
    public Product Product { get; set; } = null!;
    public int Quantity  { get; set; }
}