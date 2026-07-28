import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import CitaPacienteCard from './CitaPacienteCard';

// ─── Datos de prueba ──────────────────────────────────────────────────────────

const futuro = new Date();
futuro.setFullYear(futuro.getFullYear() + 1);

const pasado = new Date();
pasado.setFullYear(pasado.getFullYear() - 1);

const citaFuturaPendiente = {
  id: 1,
  fecha: futuro.toISOString(),
  tipo: 'Diagnóstico',
  estado: 'Pendiente',
  especialidad: 'Fisioterapia Deportiva',
  fisioterapeuta: 'Dr. García',
  consultorio: 'Sala 3',
  duracion: 60,
};

const citaPasada = {
  id: 2,
  fecha: pasado.toISOString(),
  tipo: 'Sesión',
  estado: 'Completada',
  especialidad: 'Neurológica',
};

const citaFuturaConfirmada = {
  id: 3,
  fecha: futuro.toISOString(),
  tipo: 'Sesión',
  estado: 'Confirmada',
  especialidad: 'Deportiva',
};

// ─── Renderizado básico ───────────────────────────────────────────────────────

describe('CitaPacienteCard — renderizado básico', () => {
  it('muestra el tipo de cita', () => {
    render(<CitaPacienteCard cita={citaFuturaPendiente} />);
    expect(screen.getByText('Diagnóstico')).toBeInTheDocument();
  });

  it('muestra "Cita Médica" si no se especifica tipo', () => {
    const cita = { ...citaFuturaPendiente, tipo: undefined };
    render(<CitaPacienteCard cita={cita} />);
    expect(screen.getByText('Cita Médica')).toBeInTheDocument();
  });

  it('muestra la especialidad', () => {
    render(<CitaPacienteCard cita={citaFuturaPendiente} />);
    expect(screen.getByText('Fisioterapia Deportiva')).toBeInTheDocument();
  });

  it('muestra "Fisioterapia" si no se especifica especialidad', () => {
    const cita = { ...citaFuturaPendiente, especialidad: undefined };
    render(<CitaPacienteCard cita={cita} />);
    expect(screen.getByText('Fisioterapia')).toBeInTheDocument();
  });

  it('muestra la duración cuando se proporciona', () => {
    render(<CitaPacienteCard cita={citaFuturaPendiente} />);
    expect(screen.getByText(/60 minutos/)).toBeInTheDocument();
  });

  it('no muestra duración si no se especifica', () => {
    const cita = { ...citaFuturaPendiente, duracion: undefined };
    render(<CitaPacienteCard cita={cita} />);
    expect(screen.queryByText(/minutos/)).toBeNull();
  });

  it('muestra el consultorio cuando se proporciona', () => {
    render(<CitaPacienteCard cita={citaFuturaPendiente} />);
    expect(screen.getByText('Sala 3')).toBeInTheDocument();
  });
});

// ─── Fisioterapeuta ────────────────────────────────────────────────────────────

describe('CitaPacienteCard — fisioterapeuta', () => {
  it('muestra el fisioterapeuta cuando es string', () => {
    render(<CitaPacienteCard cita={citaFuturaPendiente} />);
    expect(screen.getByText('Dr. García')).toBeInTheDocument();
  });

  it('muestra el nombre del fisioterapeuta cuando es objeto', () => {
    const cita = { ...citaFuturaPendiente, fisioterapeuta: { nombre: 'Dra. Martínez' } };
    render(<CitaPacienteCard cita={cita} />);
    expect(screen.getByText('Dra. Martínez')).toBeInTheDocument();
  });

  it('no muestra sección de fisioterapeuta si no se proporciona', () => {
    const cita = { ...citaFuturaPendiente, fisioterapeuta: undefined };
    render(<CitaPacienteCard cita={cita} />);
    expect(screen.queryByText('Dr. García')).toBeNull();
  });
});

// ─── Estados del badge ────────────────────────────────────────────────────────

describe('CitaPacienteCard — estado del badge', () => {
  it('muestra "Pendiente" para cita futura con estado pendiente', () => {
    render(<CitaPacienteCard cita={citaFuturaPendiente} />);
    expect(screen.getByText('Pendiente')).toBeInTheDocument();
  });

  it('muestra "Completada" para cita pasada', () => {
    render(<CitaPacienteCard cita={citaPasada} />);
    expect(screen.getByText('Completada')).toBeInTheDocument();
  });

  it('muestra "Confirmada" para cita futura no-pendiente', () => {
    render(<CitaPacienteCard cita={citaFuturaConfirmada} />);
    expect(screen.getByText('Confirmada')).toBeInTheDocument();
  });
});

// ─── Botón cancelar ────────────────────────────────────────────────────────────

describe('CitaPacienteCard — botón cancelar', () => {
  it('muestra botón cancelar si showCancelButton=true y onCancel está definido', () => {
    render(
      <CitaPacienteCard
        cita={citaFuturaPendiente}
        showCancelButton
        onCancel={vi.fn()}
      />
    );
    expect(screen.getByText('Cancelar')).toBeInTheDocument();
  });

  it('llama a onCancel con el id de la cita al hacer clic', async () => {
    const onCancel = vi.fn();
    render(
      <CitaPacienteCard
        cita={citaFuturaPendiente}
        showCancelButton
        onCancel={onCancel}
      />
    );
    await userEvent.click(screen.getByText('Cancelar'));
    expect(onCancel).toHaveBeenCalledWith(citaFuturaPendiente.id);
  });

  it('llama a onCancelar si se usa ese prop alternativo', async () => {
    const onCancelar = vi.fn();
    render(
      <CitaPacienteCard
        cita={citaFuturaPendiente}
        showCancelButton
        onCancelar={onCancelar}
      />
    );
    await userEvent.click(screen.getByText('Cancelar'));
    expect(onCancelar).toHaveBeenCalledWith(citaFuturaPendiente.id);
  });

  it('muestra "Cancelando..." y deshabilita el botón cuando isCanceling=true', () => {
    render(
      <CitaPacienteCard
        cita={citaFuturaPendiente}
        showCancelButton
        onCancel={vi.fn()}
        isCanceling
      />
    );
    const btn = screen.getByText('Cancelando...');
    expect(btn).toBeDisabled();
  });

  it('no muestra botón cancelar en cita pasada sin showCancelButton', () => {
    render(<CitaPacienteCard cita={citaPasada} onCancel={vi.fn()} />);
    expect(screen.queryByText('Cancelar')).toBeNull();
  });
});

// ─── Modo compact ─────────────────────────────────────────────────────────────

describe('CitaPacienteCard — modo compact', () => {
  it('en isCompact muestra el tipo de cita', () => {
    render(<CitaPacienteCard cita={citaFuturaPendiente} isCompact />);
    expect(screen.getByText('Diagnóstico')).toBeInTheDocument();
  });

  it('en isCompact muestra el fisioterapeuta', () => {
    render(<CitaPacienteCard cita={citaFuturaPendiente} isCompact />);
    expect(screen.getByText('Dr. García')).toBeInTheDocument();
  });

  it('en isCompact muestra el badge de estado', () => {
    render(<CitaPacienteCard cita={citaFuturaPendiente} isCompact />);
    expect(screen.getByText('Pendiente')).toBeInTheDocument();
  });

  it('en isCompact cita pasada muestra "Completada"', () => {
    render(<CitaPacienteCard cita={citaPasada} isCompact />);
    expect(screen.getByText('Completada')).toBeInTheDocument();
  });
});
