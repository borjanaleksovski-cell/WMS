using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WMSData.Entities
{
    public class Transactor
    {
        public int TransactorId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } // Supplier, Customer, Bank
    }
}
