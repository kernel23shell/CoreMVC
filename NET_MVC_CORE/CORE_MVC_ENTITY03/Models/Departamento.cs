using System.ComponentModel.DataAnnotations;

namespace CORE_MVC_ENTITY03.Models
{
    public class Departamento
    {
        [Key]
        public int id { get; set; }
        [Required]
        [Display(Name ="Nombre del departamento: ")]
        public string nombre { get; set; }
        [Display(Name = "Descripción: ")]
        public string descripcion { get; set; }
        [Display(Name = "Fecha de creación: ")]
        public DateTime fecha_creacion { get; set; }

    }
}
