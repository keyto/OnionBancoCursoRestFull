//https://www.youtube.com/watch?v=Wxs8ect3FC0

using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Configuration
{
    internal class ClienteConfig : IEntityTypeConfiguration<Cliente>
    {
        // configure the Cliente entity del entity framework
        // esto se usa en el DbContext para aplicar la configuración
        // y crear la tabla Clientes con las propiedades y restricciones adecuadas
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Nombre)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Apellidos)
                  .IsRequired()
                  .HasMaxLength(100);

            builder.Property(c => c.FechaNacimiento)
                  .IsRequired();

            builder.Property(c => c.Telefono)
                  .IsRequired()
                  .HasMaxLength(9);

            builder.Property(c => c.Email)                   
                  .HasMaxLength(100);

            builder.Property(c => c.Direccion)
                  .IsRequired()
                  .HasMaxLength(120);

            builder.Property(c => c.Edad);

            builder.Property(c => c.CreatedBy)                  
                  .HasMaxLength(30);

            builder.Property(c => c.LastModified)
                .HasMaxLength(30);


        }
    }
}
