using AutoMapper;
using FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico;
using FisioTrackWeb.Domain.Ports;
using DomainListaEspera = FisioTrackWeb.Domain.Entities.ListaEsperaDiagnostico;

namespace FisioTrackWeb.Application.UseCases.ListaEsperaDiagnostico
{
    public class GetAllListaEsperaDiagnosticoUseCase : IGetAllListaEsperaDiagnosticoUseCase
    {
        private readonly IListaEsperaDiagnosticoRepository _listaEsperaRepository;
        private readonly IMapper _mapper;

        public GetAllListaEsperaDiagnosticoUseCase(IListaEsperaDiagnosticoRepository listaEsperaRepository, IMapper mapper)
        {
            _listaEsperaRepository = listaEsperaRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ListaEsperaDiagnosticoDto>> ExecuteAsync()
        {
            var lista = await _listaEsperaRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ListaEsperaDiagnosticoDto>>(lista);
        }
    }

    public class GetListaEsperaByIdUseCase : IGetListaEsperaByIdUseCase
    {
        private readonly IListaEsperaDiagnosticoRepository _listaEsperaRepository;
        private readonly IMapper _mapper;

        public GetListaEsperaByIdUseCase(IListaEsperaDiagnosticoRepository listaEsperaRepository, IMapper mapper)
        {
            _listaEsperaRepository = listaEsperaRepository;
            _mapper = mapper;
        }

        public async Task<ListaEsperaDiagnosticoDto?> ExecuteAsync(long id)
        {
            var lista = await _listaEsperaRepository.GetByIdAsync((int)id);
            return lista != null ? _mapper.Map<ListaEsperaDiagnosticoDto>(lista) : null;
        }
    }

    public class GetListaEsperaByEstadoUseCase : IGetListaEsperaByEstadoUseCase
    {
        private readonly IListaEsperaDiagnosticoRepository _listaEsperaRepository;
        private readonly IMapper _mapper;

        public GetListaEsperaByEstadoUseCase(IListaEsperaDiagnosticoRepository listaEsperaRepository, IMapper mapper)
        {
            _listaEsperaRepository = listaEsperaRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ListaEsperaDiagnosticoDto>> ExecuteAsync(string estado)
        {
            var lista = await _listaEsperaRepository.GetByEstadoAsync(estado);
            return _mapper.Map<IEnumerable<ListaEsperaDiagnosticoDto>>(lista);
        }
    }

    public class CreateListaEsperaDiagnosticoUseCase : ICreateListaEsperaDiagnosticoUseCase
    {
        private readonly IListaEsperaDiagnosticoRepository _listaEsperaRepository;
        private readonly IMapper _mapper;

        public CreateListaEsperaDiagnosticoUseCase(IListaEsperaDiagnosticoRepository listaEsperaRepository, IMapper mapper)
        {
            _listaEsperaRepository = listaEsperaRepository;
            _mapper = mapper;
        }

        public async Task<ListaEsperaDiagnosticoDto> ExecuteAsync(CreateListaEsperaDiagnosticoDto createDto)
        {
            var lista = _mapper.Map<DomainListaEspera>(createDto);
            lista.FechaRegistro = DateTime.UtcNow;
            lista.Estado = "Pendiente";
            
            var created = await _listaEsperaRepository.AddAsync(lista);
            return _mapper.Map<ListaEsperaDiagnosticoDto>(created);
        }
    }

    public class AsignarFisioterapeutaListaEsperaUseCase : IAsignarFisioterapeutaListaEsperaUseCase
    {
        private readonly IListaEsperaDiagnosticoRepository _listaEsperaRepository;
        private readonly IMapper _mapper;

        public AsignarFisioterapeutaListaEsperaUseCase(IListaEsperaDiagnosticoRepository listaEsperaRepository, IMapper mapper)
        {
            _listaEsperaRepository = listaEsperaRepository;
            _mapper = mapper;
        }

        public async Task<ListaEsperaDiagnosticoDto?> ExecuteAsync(long id, AsignarFisioterapeutaDto dto)
        {
            var lista = await _listaEsperaRepository.GetByIdAsync((int)id);
            if (lista == null) return null;

            lista.FisioterapeutaAsignadoId = dto.FisioterapeutaId;
            lista.FechaAsignacion = DateTime.UtcNow;
            lista.Estado = "Asignado";

            await _listaEsperaRepository.UpdateAsync(lista);
            return _mapper.Map<ListaEsperaDiagnosticoDto>(lista);
        }
    }

    public class DeleteListaEsperaDiagnosticoUseCase : IDeleteListaEsperaDiagnosticoUseCase
    {
        private readonly IListaEsperaDiagnosticoRepository _listaEsperaRepository;

        public DeleteListaEsperaDiagnosticoUseCase(IListaEsperaDiagnosticoRepository listaEsperaRepository)
        {
            _listaEsperaRepository = listaEsperaRepository;
        }

        public async Task<bool> ExecuteAsync(long id)
        {
            var lista = await _listaEsperaRepository.GetByIdAsync((int)id);
            if (lista == null) return false;

            lista.Estado = "Cancelado";
            await _listaEsperaRepository.UpdateAsync(lista);
            return true;
        }
    }
}
