using System.ComponentModel.Design;
using System.Threading.Channels;

namespace ProductPricecalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Price calculator");
            Console.WriteLine("How many products do you wanna buy?");
            var totalProducts = int.Parse(Console.ReadLine());

            Console.WriteLine("How much do you wana pay for each product");
            var price = int.Parse(Console.ReadLine());

            Console.WriteLine("How much is the VAT in procent?");
            var vat = double.Parse(Console.ReadLine());

            double totalPrice = 0;

            if (vat <= 0)
            {
                totalPrice = CalculatePrice(totalProducts, price);
            }   
            else
            {
                totalPrice = CalculatePrice(totalProducts, price, vat);
            }
            Console.WriteLine($"Total price inc. VAT:{totalPrice} kr");

        }

        private static double CalculatePrice(
            int totalProducts,
            int price,
            double vat = 0.25)
        {
            var totalPrice = (totalProducts * price) * (1 + vat);
            return totalPrice;

        }
    }
}
