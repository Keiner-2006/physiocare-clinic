using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using System;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class TipoTerapiaDtoTests
    {
        [Fact]
        public void TipoTerapiaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new TipoTerapiaDto
            {
                Id = 1,
                NombreTerapia = "Terapia Física Core",
                Descripcion = "Terapia general",
                Duracion_Estandar = TimeSpan.FromMinutes(45),
                Materiales_Fijos = "Camilla, Bandas Elásticas",
                CostoBase = 80000m
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal("Terapia Física Core", dto.NombreTerapia);
            Assert.Equal("Terapia general", dto.Descripcion);
            Assert.Equal(TimeSpan.FromMinutes(45), dto.Duracion_Estandar);
            Assert.Equal("Camilla, Bandas Elásticas", dto.Materiales_Fijos);
            Assert.Equal(80000m, dto.CostoBase);
        }

        [Fact]
        public void CreateTipoTerapiaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new CreateTipoTerapiaDto
            {
                NombreTerapia = "Terapia Física Core",
                Descripcion = "Terapia general",
                Duracion_Estandar = TimeSpan.FromMinutes(45),
                Materiales_Fijos = "Camilla, Bandas Elásticas"
            };

            // Assert
            Assert.Equal("Terapia Física Core", dto.NombreTerapia);
            Assert.Equal("Terapia general", dto.Descripcion);
            Assert.Equal(TimeSpan.FromMinutes(45), dto.Duracion_Estandar);
            Assert.Equal("Camilla, Bandas Elásticas", dto.Materiales_Fijos);
        }

        [Fact]
        public void UpdateTipoTerapiaDto_WithValidData_CreatesSuccessfully()
        {
            // Arrange
            var dto = new UpdateTipoTerapiaDto
            {
                Id = 1,
                NombreTerapia = "Terapia Física Core Updated",
                Descripcion = "Terapia general updated",
                Duracion_Estandar = TimeSpan.FromMinutes(60),
                Materiales_Fijos = "Camilla"
            };

            // Assert
            Assert.Equal(1, dto.Id);
            Assert.Equal("Terapia Física Core Updated", dto.NombreTerapia);
            Assert.Equal("Terapia general updated", dto.Descripcion);
            Assert.Equal(TimeSpan.FromMinutes(60), dto.Duracion_Estandar);
            Assert.Equal("Camilla", dto.Materiales_Fijos);
        }
    }
}
