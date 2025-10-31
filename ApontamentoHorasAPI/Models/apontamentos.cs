using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApontamentoHorasAPI.Models
{
    [Table("apontamentos")]
    public class Apontamento
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("numeroTarefa")]
        [StringLength(50)]
        public string NumeroTarefa { get; set; }

        [Column("qtdHoras", TypeName = "decimal(6,2)")]
        public decimal QtdHoras { get; set; }

        [Column("data", TypeName = "Datetime")]
        public DateTime Data { get; set; }
    }
}
