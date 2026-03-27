using System.ComponentModel.DataAnnotations;

namespace deneme_api.Models;

public class Bilgisayar
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Bilgisayar adı zorunludur.")]
    [StringLength(200, ErrorMessage = "Bilgisayar adı en fazla 200 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [Range(1, 1024, ErrorMessage = "RAM 1 ile 1024 GB arasında olmalı.")]
    public int Ram { get; set; }

    [Required(ErrorMessage = "CPU zorunludur.")]
    [StringLength(200, ErrorMessage = "CPU en fazla 200 karakter olabilir.")]
    public string Cpu { get; set; } = string.Empty;

    [Required(ErrorMessage = "GPU zorunludur.")]
    [StringLength(200, ErrorMessage = "GPU en fazla 200 karakter olabilir.")]
    public string Gpu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Disk bilgisi zorunludur.")]
    [StringLength(200, ErrorMessage = "Disk bilgisi en fazla 200 karakter olabilir.")]
    public string Disk { get; set; } = string.Empty;

    [Range(0.01, 10000000, ErrorMessage = "Fiyat 0'dan büyük olmalı.")]
    public decimal Fiyat { get; set; }
}
