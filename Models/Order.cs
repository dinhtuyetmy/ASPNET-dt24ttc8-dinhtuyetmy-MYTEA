
namespace MyTea.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Chờ xác nhận";

        public string PaymentMethod { get; set; } = "Tiền mặt";
    }
}
