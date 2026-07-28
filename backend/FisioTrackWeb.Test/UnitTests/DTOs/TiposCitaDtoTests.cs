using FisioTrackWeb.Application.DTOs.TiposCita;
using FisioTrackWeb.Test.Fixtures;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.DTOs
{
    public class TiposCitaDtoTests
    {
        [Fact]
        public void CreateTipoCitaDto_WithValidData_CreatesSuccessfully()
        {
            var dto = TiposCitaFixture.CreateCreateTipoCitaDto();
            Assert.NotNull(dto);
            Assert.Equal("Evaluación Inicial", dto.Nombre);
            Assert.Equal("Primera sesión de evaluación del paciente", dto.Descripcion);
            Assert.Equal(60, dto.DuracionMinutos);
            Assert.Equal("#FF5733", dto.ColorHex);
            Assert.True(dto.RequiereDiagnostico);
            Assert.True(dto.EsActivo);
        }

        [Fact]
        public void CreateTipoCitaDto_DefaultEsActivo_IsTrue()
        {
            var dto = new CreateTipoCitaDto { Nombre = "Test" };
            Assert.True(dto.EsActivo);
        }

        [Fact]
        public void CreateTipoCitaDto_Descripcion_CanBeNull()
        {
            var dto = new CreateTipoCitaDto { Nombre = "Test" };
            Assert.Null(dto.Descripcion);
        }
    }
}
