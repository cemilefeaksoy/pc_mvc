namespace deneme_api.Dtos;

public class BilgisayarDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int Ram { get; set; }
    public string Cpu { get; set; } = string.Empty;
    public string Gpu { get; set; } = string.Empty;
    public string Disk { get; set; } = string.Empty;
    public decimal Fiyat { get; set; }
}
