using Test.Domain.Entities;

namespace Test.Domain.Entities
{
    public class Invoice
    {
        public int Id { get; init; }
        public float Amount { get; private set; } = 0;
        public float Discount { get; private set; }
        public float Tax { get; private set; }
        public string BilledTo { get; set; }
        public Invoice(int id)
        {
            this.Id = id;
            this.Amount = 0;
            this.Discount = 0;
            this.Tax = 0;
            this.BilledTo = "";
        }
        public void ApplyDiscount(float discount)
        {
            if (discount < 0 || discount > Amount)
            {
                throw new ArgumentException("Invalid discount amount.");
            }
            Discount = discount;
            Amount -= discount;
        }

        public void ApplyTax(float tax) {
            if (tax < 0) {
                throw new ArgumentException("Invalid tax amount.");
            }
            Tax = tax;
            Amount += tax;
        }

        public void SetBillingTo(string id)
        {
            BilledTo = id;
        }


    }
}
