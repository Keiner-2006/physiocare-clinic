using AutoMapper;
using FisioTrackWeb.Application.DTOs.Catalogos;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Catalogos
{
    public class GetCatalogosUseCase : IGetCatalogosUseCase
    {
        private readonly IGeneroRepository _generoRepo;
        private readonly IEstadoCivilRepository _estadoCivilRepo;
        private readonly ITipoDeSangreRepository _sangreRepo;
        private readonly ITipoDocumentoPersonaRepository _tipoDocRepo;
        private readonly IEstadoCitasRepository _estadoCitaRepo;
        private readonly IEstadoPlanTratamientoRepository _estadoPlanRepo;
        private readonly IMapper _mapper;

        public GetCatalogosUseCase(
            IGeneroRepository generoRepo,
            IEstadoCivilRepository estadoCivilRepo,
            ITipoDeSangreRepository sangreRepo,
            ITipoDocumentoPersonaRepository tipoDocRepo,
            IEstadoCitasRepository estadoCitaRepo,
            IEstadoPlanTratamientoRepository estadoPlanRepo,
            IMapper mapper)
        {
            _generoRepo = generoRepo;
            _estadoCivilRepo = estadoCivilRepo;
            _sangreRepo = sangreRepo;
            _tipoDocRepo = tipoDocRepo;
            _estadoCitaRepo = estadoCitaRepo;
            _estadoPlanRepo = estadoPlanRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CatalogoDto>> GetGenerosAsync()
        {
            var items = await _generoRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<CatalogoDto>>(items);
        }

        public async Task<IEnumerable<CatalogoDto>> GetEstadosCivilesAsync()
        {
            var items = await _estadoCivilRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<CatalogoDto>>(items);
        }

        public async Task<IEnumerable<CatalogoDto>> GetTiposSangreAsync()
        {
            var items = await _sangreRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<CatalogoDto>>(items);
        }

        public async Task<IEnumerable<CatalogoDto>> GetTiposDocumentoAsync()
        {
            var items = await _tipoDocRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<CatalogoDto>>(items);
        }

        public async Task<IEnumerable<CatalogoDto>> GetEstadosCitasAsync()
        {
            var items = await _estadoCitaRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<CatalogoDto>>(items);
        }

        public async Task<IEnumerable<CatalogoDto>> GetEstadosPlanAsync()
        {
            var items = await _estadoPlanRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<CatalogoDto>>(items);
        }
    }
}
