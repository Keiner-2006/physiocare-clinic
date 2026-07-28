import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import EstadoPagoBadge from './EstadoPagoBadge';

describe('EstadoPagoBadge', () => {
  // ─── Estados ────────────────────────────────────────────────────────────────

  it('muestra "Pagado" para estadoPago="Pagado"', () => {
    render(<EstadoPagoBadge estadoPago="Pagado" />);
    expect(screen.getByText('Pagado')).toBeInTheDocument();
  });

  it('muestra "Parcial" para estadoPago="Parcial"', () => {
    render(<EstadoPagoBadge estadoPago="Parcial" />);
    expect(screen.getByText('Parcial')).toBeInTheDocument();
  });

  it('muestra "Pendiente" para estadoPago="Pendiente"', () => {
    render(<EstadoPagoBadge estadoPago="Pendiente" />);
    expect(screen.getByText('Pendiente')).toBeInTheDocument();
  });

  it('usa "Pendiente" por defecto si no se pasa estadoPago', () => {
    render(<EstadoPagoBadge />);
    expect(screen.getByText('Pendiente')).toBeInTheDocument();
  });

  it('usa "Pendiente" para un estadoPago desconocido', () => {
    render(<EstadoPagoBadge estadoPago="Inexistente" />);
    expect(screen.getByText('Pendiente')).toBeInTheDocument();
  });

  // ─── Colores ─────────────────────────────────────────────────────────────────

  it('aplica colores verdes para "Pagado"', () => {
    const { container } = render(<EstadoPagoBadge estadoPago="Pagado" />);
    expect(container.firstChild.className).toContain('bg-emerald-100');
    expect(container.firstChild.className).toContain('text-emerald-700');
  });

  it('aplica colores ámbar para "Parcial"', () => {
    const { container } = render(<EstadoPagoBadge estadoPago="Parcial" />);
    expect(container.firstChild.className).toContain('bg-amber-100');
    expect(container.firstChild.className).toContain('text-amber-700');
  });

  it('aplica colores rojos para "Pendiente"', () => {
    const { container } = render(<EstadoPagoBadge estadoPago="Pendiente" />);
    expect(container.firstChild.className).toContain('bg-red-100');
    expect(container.firstChild.className).toContain('text-red-700');
  });

  // ─── Modo compact ─────────────────────────────────────────────────────────────

  it('en modo compact aplica texto más pequeño', () => {
    const { container } = render(<EstadoPagoBadge estadoPago="Pagado" compact />);
    expect(container.firstChild.className).toContain('text-xs');
  });

  it('en modo normal aplica texto más grande (text-sm)', () => {
    const { container } = render(<EstadoPagoBadge estadoPago="Pagado" compact={false} />);
    expect(container.firstChild.className).toContain('text-sm');
  });

  // ─── saldoPendiente ────────────────────────────────────────────────────────

  it('muestra el saldo pendiente en el title cuando saldoPendiente > 0', () => {
    const { container } = render(
      <EstadoPagoBadge estadoPago="Pendiente" saldoPendiente={150.5} />
    );
    expect(container.firstChild.getAttribute('title')).toContain('150.50');
  });

  it('muestra "Completamente pagado" en el title cuando saldoPendiente es 0', () => {
    const { container } = render(
      <EstadoPagoBadge estadoPago="Pagado" saldoPendiente={0} />
    );
    expect(container.firstChild.getAttribute('title')).toBe('Completamente pagado');
  });

  it('en modo compact no renderiza title (no aplica tooltip)', () => {
    const { container } = render(
      <EstadoPagoBadge estadoPago="Pendiente" saldoPendiente={50} compact />
    );
    expect(container.firstChild.getAttribute('title')).toBeNull();
  });
});
