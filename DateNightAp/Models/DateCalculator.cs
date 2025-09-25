namespace DateNightAp.Models;

public class DateCalculator
{
    public string CoffeeCost { get; set; }
    public string DinnerCost { get; set; }
    public string MovieCost { get; set; }

    public string GetTotalCost()
    {
        double dblCoffee, dblDinner, dblMovie;
        if (!Double.TryParse(CoffeeCost, out dblCoffee))
        {
            if (!string.IsNullOrEmpty(CoffeeCost))
            {
                throw new Exception(message: "Invalid Coffee Cost");
            }
        }
        if (!Double.TryParse(DinnerCost, out dblDinner))
        {
            if (!string.IsNullOrEmpty(DinnerCost))
            {
                throw new Exception(message: "Invalid Dinner Cost");
            }
        }
        if (!Double.TryParse(MovieCost, out dblMovie))
        {
            if (!string.IsNullOrEmpty(MovieCost))
            {
                throw new Exception(message: "Invalid Movie Cost");
            }
        }

        return (dblCoffee + dblMovie + dblDinner).ToString("C");
    }
}