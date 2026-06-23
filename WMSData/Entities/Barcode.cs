using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WMSData.Entities;

namespace WMSData.Entities
{
    public class Barcode
    {
        public int BarcodeId { get; set; }
        public string Code { get; set; }
        public int ItemId { get; set; }
        public Item Item { get; set; }
    }
}
