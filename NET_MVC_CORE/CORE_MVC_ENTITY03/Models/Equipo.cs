using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CORE_MVC_ENTITY03.Models
{
    public class Equipo
    {
        [Key]
        public int id { get; set; }
        [Required]
        [Display(Name="clave del equipo: ")]
        public string clave { get; set; }
        [Display(Name = "Nombre: ")]
        public string nombre { get; set; }

        //Relacion con categoria
        [Display(Name = "Categoría: ")]
        public int categoriaId { get; set; }
        [ForeignKey("categoriaId")]
        [ValidateNever]
        public Categoria categoria { get; set; }

        //Relacion con departamento
        [Display(Name = "Departamento: ")]
        public int depatamentoId { get; set; }
        [ForeignKey("depatamentoId")]
        [ValidateNever]
        public Departamento departamento { get; set; }

        [Display(Name = "Fecha de registro: ")]
        public DateTime fecha_registro { get; set; }

        [Display(Name = "Descripción: ")]
        public string descripcion { get; set; }

    }
}
