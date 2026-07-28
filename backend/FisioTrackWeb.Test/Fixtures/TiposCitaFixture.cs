using FisioTrackWeb.Application.DTOs.TiposCita;
using System.Collections.Generic;

namespace FisioTrackWeb.Test.Fixtures
{
    public static class TiposCitaFixture
    {
        public static CreateTipoCitaDto CreateCreateTipoCitaDto()
        {
            return new CreateTipoCitaDto
            {
                Nombre = "Evaluación Inicial",
                Descripcion = "Primera sesión de evaluación del paciente",
                DuracionMinutos = 60,
                ColorHex = "#FF5733",
                RequiereDiagnostico = true,
                EsActivo = true
            };
        }
    }
}
