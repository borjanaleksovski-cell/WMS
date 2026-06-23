using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WMSData.Entities;

namespace WMSData.Entities
{
    public class InvoiceTrans
    {
        public int InvoiceTransId { get; set; }
        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }

        public int BarcodeId { get; set; }
        public Barcode Barcode { get; set; }

        public int ItemId { get; set; }
        public Item Item { get; set; }

        public int Quantity { get; set; }
        public int StorePosId { get; set; }
        public StorePos StorePos { get; set; }
    }
}

