using Moq;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Entities;

namespace FisioTrackWeb.Test.Mocks
{
    /// <summary>
    /// Clase auxiliar para crear mocks comunes de repositorios
    /// Reutilizable en múltiples tests
    /// </summary>
    public static class MockRepositories
    {
        /// <summary>
        /// Crea un mock de IPacienteRepository con comportamiento por defecto
        /// </summary>
        public static Mock<IPacienteRepository> CreateMockPacienteRepository()
        {
            var mock = new Mock<IPacienteRepository>();
            
            // Configurar comportamiento por defecto
            mock.Setup(r => r.GetAllWithDetailsAsync())
                .ReturnsAsync(new List<Paciente>());
            
            mock.Setup(r => r.GetByIdWithDetailsAsync(It.IsAny<int>()))
                .ReturnsAsync((Paciente)null);
            
            return mock;
        }

        /// <summary>
        /// Crea un mock de IPacienteRepository con datos predefinidos
        /// </summary>
        public static Mock<IPacienteRepository> CreateMockPacienteRepositoryWithData(
            List<Paciente> pacientes)
        {
            var mock = CreateMockPacienteRepository();
            
            mock.Setup(r => r.GetAllWithDetailsAsync())
                .ReturnsAsync(pacientes);
            
            foreach (var paciente in pacientes)
            {
                mock.Setup(r => r.GetByIdWithDetailsAsync(paciente.Id))
                    .ReturnsAsync(paciente);
            }
            
            return mock;
        }

        /// <summary>
        /// Crea un mock de ICitaRepository con comportamiento por defecto
        /// </summary>
        public static Mock<ICitaRepository> CreateMockCitaRepository()
        {
            var mock = new Mock<ICitaRepository>();
            
            mock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Cita>());
            
            mock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Cita)null);
            
            return mock;
        }

        /// <summary>
        /// Crea un mock de IFisioterapeutaRepository con comportamiento por defecto
        /// </summary>
        public static Mock<IFisioterapeutaRepository> CreateMockFisioterapeutaRepository()
        {
            var mock = new Mock<IFisioterapeutaRepository>();
            
            mock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Fisioterapeuta>());
            
            mock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Fisioterapeuta)null);
            
            return mock;
        }

        /// <summary>
        /// Crea un mock de IEspecialidadRepository con comportamiento por defecto
        /// </summary>
        public static Mock<IEspecialidadRepository> CreateMockEspecialidadRepository()
        {
            var mock = new Mock<IEspecialidadRepository>();
            
            mock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Especialidad>());
            
            mock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Especialidad)null);
            
            return mock;
        }
    }
}
