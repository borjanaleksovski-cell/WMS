using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WMSData.Entities
{
    public class Invoice
    {
        public int InvoiceId { get; set; }
        public int TransactorId { get; set; }
        public Transactor Transactor { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string Type { get; set; } // Receive or Shipment
        public ICollection<InvoiceTrans> InvoiceTransactions { get; set; }
    }
}
