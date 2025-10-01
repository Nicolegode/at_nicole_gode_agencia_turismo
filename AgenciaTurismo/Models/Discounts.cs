namespace AgenciaTurismo.Models
{
    public delegate decimal CalculateDelegate(decimal preco);

    public static class DiscountCalculator
    {
        public static decimal ApplyTenPercent(decimal preco)
        {
            return preco * 0.90m;
        }
    }
}