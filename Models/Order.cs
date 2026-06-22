using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace argh1.Models
{
    [Table("orders")]
    public class Order
    {
        [Column("id")]
        [Key]
        public int Id { get; set; }
        [Column("product_id")]
        public int ProductId { get; set; }
        [Column("article")]
        public string Article { get; set; }
        [Column("status")]
        public string Status { get; set; }
        [Column("address")]
        public string Address { get; set; }
        [Column("order_date")]
        public DateOnly OrderDate { get; set; }
        [Column("delivery_date")]
        public DateOnly DeliveryDate { get; set; }
    }
}
