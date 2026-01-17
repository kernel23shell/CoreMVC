using System.ComponentModel.DataAnnotations;

namespace CORE_MVC_ENTITY03.Models
{
    public class Categoria
    {
        [Key]
        public int id { get; set; }
        [Display(Name="Nombre de la categoria: ")]
        [Required]
        public string nombre { get; set; }
        [Display(Name = "Descripción: ")]
        public string descripcion { get; set; }
        [Display(Name = "Fecha de creación: ")]
        public DateTime fecha_creacion { get; set; }
    }
}
