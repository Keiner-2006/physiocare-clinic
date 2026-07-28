import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import EmptyState from './EmptyState';

const IconPersonalizado = () => <svg data-testid="icono-personalizado" />;

describe('EmptyState', () => {
  it('muestra el título por defecto "Sin resultados"', () => {
    render(<EmptyState />);
    expect(screen.getByText('Sin resultados')).toBeInTheDocument();
  });

  it('muestra la descripción por defecto', () => {
    render(<EmptyState />);
    expect(screen.getByText('No hay datos para mostrar.')).toBeInTheDocument();
  });

  it('muestra un título personalizado', () => {
    render(<EmptyState title="No hay pacientes" />);
    expect(screen.getByText('No hay pacientes')).toBeInTheDocument();
  });

  it('muestra una descripción personalizada', () => {
    render(<EmptyState description="Aún no se han registrado pacientes." />);
    expect(screen.getByText('Aún no se han registrado pacientes.')).toBeInTheDocument();
  });

  it('renderiza el ícono personalizado cuando se proporciona', () => {
    render(<EmptyState icon={IconPersonalizado} />);
    expect(screen.getByTestId('icono-personalizado')).toBeInTheDocument();
  });

  it('renderiza el ícono Inbox por defecto si no se pasa icon', () => {
    const { container } = render(<EmptyState />);
    // Lucide Inbox renderiza un SVG
    const svg = container.querySelector('svg');
    expect(svg).not.toBeNull();
  });

  it('el título se renderiza como h3', () => {
    render(<EmptyState title="Vacío" />);
    expect(screen.getByRole('heading', { level: 3, name: 'Vacío' })).toBeInTheDocument();
  });

  it('el contenedor principal tiene layout centrado', () => {
    const { container } = render(<EmptyState />);
    const wrapper = container.firstChild;
    expect(wrapper.className).toContain('flex');
    expect(wrapper.className).toContain('items-center');
    expect(wrapper.className).toContain('justify-center');
  });
});
