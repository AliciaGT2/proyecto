using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EIN.Entidades;
using Microsoft.EntityFrameworkCore;

namespace EINCentroComputo.DATA.DataContext
{
    [Table("BaseContext")]
    public class BaseContext:DbContext
    {
        public BaseContext(DbContextOptions<BaseContext> options):base(options)
        {

        }
            public DbSet<AlumnoEntity> Alumnos { get; set; }
            public DbSet<GrupoEntity> Grupos { get; set; }
            public DbSet<GeneracionEntity> Generaciones { get; set; }
    }
}
