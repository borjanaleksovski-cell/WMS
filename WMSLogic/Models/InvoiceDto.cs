using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMSLogic.Models
{
    public class InvoiceDto
    {
        public int InvoiceID { get; set; }
        public int TransactorID { get; set; }
        public string TransactorName { get; set; } = string.Empty;
        public string InvoiceType { get; set; } = string.Empty; // RECEIVING / SHIPMENT
        public DateTime InvoiceDate { get; set; }
    }
}
