using System.ComponentModel.DataAnnotations;

namespace InvoiceApp.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        [Required]
        public string InvoiceNumber { get; set; } = $"INV-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(100, 999)}";

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public DateTime IssueDate { get; set; } = DateTime.Today;

        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(30);

        public List<InvoiceItem> Items { get; set; } = new();

        public decimal TotalAmount => Items.Sum(i => i.Quantity * i.UnitPrice);
    }

    public class InvoiceItem
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        public int Quantity { get; set; } = 1;
        
        public decimal UnitPrice { get; set; }
        
        public decimal LineTotal => Quantity * UnitPrice;
    }
}