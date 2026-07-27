using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data;

public class WeatherForecastEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int TemperatureC { get; set; }

    [MaxLength(100)]
    public string? Summary { get; set; }

    // Calculated property (not mapped to DB)
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
