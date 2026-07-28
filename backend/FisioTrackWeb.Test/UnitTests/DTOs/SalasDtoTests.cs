using FisioTrackWeb.Test.Fixtures;
using Xunit;
using System.Linq;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class SalasDtoTests
    {
        [Fact]
        public void SalaDto_WithValidData_CreatesSuccessfully()
        {
            dynamic dto = SalasFixture.CreateSalaDto();
            Assert.NotNull(dto);
            Assert.Equal(1, dto.Id);
            Assert.Equal("Sala 1", dto.Nombre);
            Assert.Equal(2, dto.Capacidad);
            Assert.True(dto.Disponible);
        }

        [Fact]
        public void CreateSalaDto_WithValidData_CreatesSuccessfully()
        {
            dynamic dto = SalasFixture.CreateCreateSalaDto();
            Assert.NotNull(dto);
            Assert.Equal("Sala 1", dto.Nombre);
            Assert.Equal(2, dto.Capacidad);
        }

        [Fact]
        public void MultipleSalas_CreatedSuccessfully()
        {
            var dtos = SalasFixture.CreateMultipleSalaDto();
            Assert.NotNull(dtos);
            Assert.Equal(2, dtos.Count());
        }

        [Fact]
        public void Sala_Capacidad_MustBePositive()
        {
            dynamic dto = SalasFixture.CreateSalaDto();
            Assert.True(dto.Capacidad > 0);
        }
    }
}
