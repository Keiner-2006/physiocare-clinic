import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import LoadingSpinner from './LoadingSpinner';

describe('LoadingSpinner', () => {
  it('muestra el mensaje por defecto "Cargando..."', () => {
    render(<LoadingSpinner />);
    expect(screen.getByText('Cargando...')).toBeInTheDocument();
  });

  it('muestra un mensaje personalizado', () => {
    render(<LoadingSpinner message="Obteniendo datos..." />);
    expect(screen.getByText('Obteniendo datos...')).toBeInTheDocument();
  });

  it('no muestra el mensaje por defecto cuando se pasa uno personalizado', () => {
    render(<LoadingSpinner message="Espere por favor" />);
    expect(screen.queryByText('Cargando...')).toBeNull();
  });

  it('renderiza el elemento de animación de spin', () => {
    const { container } = render(<LoadingSpinner />);
    const spinner = container.querySelector('.animate-spin');
    expect(spinner).not.toBeNull();
  });

  it('tiene estructura de flex column centrado', () => {
    const { container } = render(<LoadingSpinner />);
    const wrapper = container.firstChild;
    expect(wrapper.className).toContain('flex');
    expect(wrapper.className).toContain('flex-col');
    expect(wrapper.className).toContain('items-center');
  });
});
