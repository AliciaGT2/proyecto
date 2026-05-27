
using System.ComponentModel.DataAnnotations;
using EIN.Entidades;


namespace Ein.DTOS
{
    public class GeneracionSetDTO
    {
        [Required, StringLength(20)] public string Nombre { get; set; } = string.Empty;
    }    
    public class GeneracionGetDTO
        {
        public GeneracionGetDTO(GeneracionEntity entity)
        {
            Id = entity.Id;
            Nombre = entity.Nombre;
        }
            public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        }

}

