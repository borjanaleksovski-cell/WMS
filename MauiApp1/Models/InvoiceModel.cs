using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1.Models
{
    public class InvoiceModel
    {
        public int InvoiceId { get; set; }
        public string TransactorName { get; set; }
        public string Type { get; set; }
        public int Quantity { get; set; }
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public DateTime InvoiceDate { get; set; } = DateTime.Now;
    }
}
