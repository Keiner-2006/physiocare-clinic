import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import StatCard from './StatCard';

const IconTest = () => <svg data-testid="icono-test" />;

describe('StatCard', () => {
  it('renderiza el label', () => {
    render(<StatCard label="Pacientes" value={42} />);
    expect(screen.getByText('Pacientes')).toBeInTheDocument();
  });

  it('renderiza el valor numérico', () => {
    render(<StatCard label="Sesiones" value={128} />);
    expect(screen.getByText('128')).toBeInTheDocument();
  });

  it('renderiza el valor 0', () => {
    render(<StatCard label="Canceladas" value={0} />);
    expect(screen.getByText('0')).toBeInTheDocument();
  });

  it('renderiza el trend cuando se proporciona', () => {
    render(<StatCard label="Ingresos" value={500} trend="+12% este mes" />);
    expect(screen.getByText('+12% este mes')).toBeInTheDocument();
  });

  it('no renderiza el trend si no se pasa', () => {
    render(<StatCard label="Ingresos" value={500} />);
    expect(screen.queryByText(/este mes/)).toBeNull();
  });

  it('renderiza el ícono cuando se proporciona', () => {
    render(<StatCard label="Test" value={1} icon={IconTest} />);
    expect(screen.getByTestId('icono-test')).toBeInTheDocument();
  });

  it('no renderiza contenedor de ícono si no se pasa icon', () => {
    render(<StatCard label="Test" value={1} />);
    expect(screen.queryByTestId('icono-test')).toBeNull();
  });

  it('aplica color "indigo" por defecto', () => {
    const { container } = render(<StatCard label="Test" value={1} icon={IconTest} />);
    const iconContainer = container.querySelector('.bg-indigo-50');
    expect(iconContainer).not.toBeNull();
  });

  it('aplica el color "emerald" cuando se especifica', () => {
    const { container } = render(<StatCard label="Test" value={1} icon={IconTest} color="emerald" />);
    const iconContainer = container.querySelector('.bg-emerald-50');
    expect(iconContainer).not.toBeNull();
  });

  it('aplica el color "rose" cuando se especifica', () => {
    const { container } = render(<StatCard label="Test" value={1} icon={IconTest} color="rose" />);
    const iconContainer = container.querySelector('.bg-rose-50');
    expect(iconContainer).not.toBeNull();
  });
});
