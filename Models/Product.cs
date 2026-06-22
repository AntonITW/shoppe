using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace argh1.Models
{
    [Table("products")]
    public class Product
    {
        [Column("id")]
        [Key]
        public int Id { get; set; }
        [Column("category")]
        public string Category { get; set; }
        [Column("name")]
        public string Name { get; set; }
        [Column("descr")]
        public string Description { get; set; }
        [Column("creator")]
        public string Creator { get; set; }
        [Column("supplier")]
        public string Supplier { get; set; }
        [Column("price")]
        public decimal Price { get; set; }
        [Column("unit")]
        public string Unit {  get; set; }
        [Column("available")]
        public int Available { get; set; }
        [Column("sale")]
        public decimal Sale {  get; set; }
        [Column("image_path")]
        public string ImagePath { get; set; }
    }
}
