using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDMaui.Models
{
    public class Cliente
    {
        [Key]
        public int idCliente { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Apellido { get; set; }

        public string Telefono { get; set; }

        public string Email { get; set; }

        public bool estado { get; set; }
    }
}