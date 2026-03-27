using deneme_api.Dtos;

namespace deneme_api.ViewModels;

public class BilgisayarIndexViewModel
{
    public List<BilgisayarDto> Items { get; set; } = new();
    public BilgisayarCreateDto Create { get; set; } = new();
}
