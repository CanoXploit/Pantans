namespace MVCEmbassaments.Models;

public class DashboardViewModel
{
    public double TotalVolum { get; set; }

    public double PercentatgeMitja { get; set; }

    public List<Embassament> Estacions { get; set; } = new();
}