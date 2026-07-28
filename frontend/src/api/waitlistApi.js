// Mock waitlist API wrapper with toggle for real API later
const USE_MOCK = true;

// In-memory mock data
let mockPatients = [
  { id: 1, nombre: 'Ana Martínez', estado: 'Diagnosticado' },
  { id: 2, nombre: 'Luis García', estado: 'Sin Diagnosticar' },
];

let mockWaitlist = [
  { id: 101, pacienteId: 1, prioridad: 1, notas: 'Dolor lumbar crónico', estado: 'Pendiente', fisioterapeutaId: null, diagnosticoNotas: null, fechaRegistro: '2026-02-01' },
  { id: 102, pacienteId: 2, prioridad: 2, notas: 'Lumbo ciática', estado: 'Pendiente', fisioterapeutaId: null, diagnosticoNotas: null, fechaRegistro: '2026-02-02' },
];

function findPatient(pacienteId){ return mockPatients.find(p => p.id === pacienteId); }

function ensurePatientExists(paciente) {
  const exists = mockPatients.find(p => p.id === paciente.id);
  if (!exists) {
    mockPatients.push({ id: paciente.id, nombre: paciente.nombre, estado: 'Sin Diagnosticar' });
    return mockPatients[mockPatients.length-1];
  }
  return exists;
}

export async function getAllWaitlist(){
  if (USE_MOCK){ return Promise.resolve(mockWaitlist.map(w => ({...w, paciente: findPatient(w.pacienteId) || null })) ); }
  const r = await fetch('/api/ListaEsperaDiagnostico'); return r.json();
}

export async function getWaitlistByEstado(estado){
  const all = await getAllWaitlist();
  return all.filter(w => w.estado === estado);
}

export async function getWaitlistById(id){
  const all = await getAllWaitlist();
  return all.find(w => w.id === id);
}

export async function createWaitlistEntry({pacienteId, prioridad, notas}){
  // ensure patient exists; if not, create a placeholder (in real app you'd call API to create pacientes)
  if (!findPatient(pacienteId)) {
    await ensurePatientExists({ id: pacienteId, nombre: `Paciente ${pacienteId}` });
  }
  const newEntry = { id: Math.floor(Math.random() * 100000), pacienteId, prioridad: prioridad ?? 1, notas, estado: 'Pendiente', fisioterapeutaId: null, diagnosticoNotas: null, fechaRegistro: new Date().toISOString().slice(0,10) };
  mockWaitlist = [newEntry, ...mockWaitlist];
  return newEntry;
}

export async function assignWaitlist(id, fisioterapeutaId){
  mockWaitlist = mockWaitlist.map(w => w.id === id ? {...w, estado: 'Asignado', fisioterapeutaId } : w);
  return getWaitlistById(id);
}

export async function cancelWaitlist(id){
  mockWaitlist = mockWaitlist.filter(w => w.id !== id);
  return { ok: true };
}

export async function diagnoseWaitlist(id, diagnosticoNotas){
  mockWaitlist = mockWaitlist.map(w => w.id === id ? {...w, diagnosticoNotas, estado: 'Diagnosticado'} : w);
  // Also update patient status to Diagnosticado if possible
  const w = mockWaitlist.find(x => x.id === id);
  if (w) {
    const p = mockPatients.find(p => p.id === w.pacienteId);
    if (p) p.estado = 'Diagnosticado';
  }
  return getWaitlistById(id);
}

export async function listCitasForFisioterapeuta(fisioterapeutaId){
  // Mock: return empty or sample values
  return [];
}

export async function createPacienteFromUI(paciente){
  // paciente expected: { id, nombre, tipoDocumentoId, numero_Documento, correoElectronico }
  const newP = { id: paciente.id ?? Math.floor(Math.random()*10000), nombre: paciente.nombre, estado: 'Sin Diagnosticar' };
  mockPatients = [newP, ...mockPatients];
  return newP;
}
