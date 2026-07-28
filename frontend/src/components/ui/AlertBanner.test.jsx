import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import AlertBanner from './AlertBanner';

const alertasEjemplo = [
  { id: 1, texto: 'Nueva cita agendada' },
  { id: 2, texto: 'Sesión completada' },
];

describe('AlertBanner', () => {
  it('no renderiza nada si alerts está vacío', () => {
    const { container } = render(<AlertBanner alerts={[]} />);
    expect(container.firstChild).toBeNull();
  });

  it('no renderiza nada si alerts no se pasa (default vacío)', () => {
    const { container } = render(<AlertBanner />);
    expect(container.firstChild).toBeNull();
  });

  it('renderiza todas las alertas', () => {
    render(<AlertBanner alerts={alertasEjemplo} />);
    expect(screen.getByText('Nueva cita agendada')).toBeInTheDocument();
    expect(screen.getByText('Sesión completada')).toBeInTheDocument();
  });

  it('muestra el texto de cada alerta', () => {
    const alerta = [{ id: 99, texto: 'Mensaje importante' }];
    render(<AlertBanner alerts={alerta} />);
    expect(screen.getByText('Mensaje importante')).toBeInTheDocument();
  });

  it('llama a onDismiss con el id de la alerta al hacer clic en X', async () => {
    const onDismiss = vi.fn();
    render(<AlertBanner alerts={alertasEjemplo} onDismiss={onDismiss} />);

    const botones = screen.getAllByRole('button');
    await userEvent.click(botones[0]);

    expect(onDismiss).toHaveBeenCalledWith(1);
  });

  it('llama a onDismiss con el id correcto para cada botón', async () => {
    const onDismiss = vi.fn();
    render(<AlertBanner alerts={alertasEjemplo} onDismiss={onDismiss} />);

    const botones = screen.getAllByRole('button');
    await userEvent.click(botones[1]);

    expect(onDismiss).toHaveBeenCalledWith(2);
  });

  it('no lanza error si onDismiss no se proporciona', async () => {
    render(<AlertBanner alerts={alertasEjemplo} />);
    const botones = screen.getAllByRole('button');
    await expect(userEvent.click(botones[0])).resolves.not.toThrow();
  });

  it('renderiza el número correcto de botones (uno por alerta)', () => {
    render(<AlertBanner alerts={alertasEjemplo} />);
    expect(screen.getAllByRole('button')).toHaveLength(alertasEjemplo.length);
  });
});
