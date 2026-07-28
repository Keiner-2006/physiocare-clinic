import { describe, it, expect } from 'vitest';
import { render, screen } from '@testing-library/react';
import Badge from './Badge';

describe('Badge', () => {
  it('renderiza el texto que se le pasa como children', () => {
    render(<Badge>Activo</Badge>);
    expect(screen.getByText('Activo')).toBeInTheDocument();
  });

  it('usa la variante "default" si no se especifica variant', () => {
    render(<Badge>Test</Badge>);
    const badge = screen.getByText('Test');
    expect(badge.className).toContain('bg-gray-100');
    expect(badge.className).toContain('text-gray-700');
  });

  it('aplica clases de la variante "success"', () => {
    render(<Badge variant="success">Completado</Badge>);
    const badge = screen.getByText('Completado');
    expect(badge.className).toContain('bg-emerald-100');
    expect(badge.className).toContain('text-emerald-700');
  });

  it('aplica clases de la variante "warning"', () => {
    render(<Badge variant="warning">Pendiente</Badge>);
    const badge = screen.getByText('Pendiente');
    expect(badge.className).toContain('bg-amber-100');
    expect(badge.className).toContain('text-amber-700');
  });

  it('aplica clases de la variante "danger"', () => {
    render(<Badge variant="danger">Error</Badge>);
    const badge = screen.getByText('Error');
    expect(badge.className).toContain('bg-red-100');
    expect(badge.className).toContain('text-red-700');
  });

  it('aplica clases de la variante "info"', () => {
    render(<Badge variant="info">Info</Badge>);
    const badge = screen.getByText('Info');
    expect(badge.className).toContain('bg-blue-100');
    expect(badge.className).toContain('text-blue-700');
  });

  it('usa variante "default" para un variant desconocido', () => {
    render(<Badge variant="inexistente">Texto</Badge>);
    const badge = screen.getByText('Texto');
    expect(badge.className).toContain('bg-gray-100');
  });

  it('renderiza como elemento span', () => {
    render(<Badge>Test</Badge>);
    expect(screen.getByText('Test').tagName).toBe('SPAN');
  });

  it('renderiza children de tipo elemento JSX', () => {
    render(<Badge><strong>Importante</strong></Badge>);
    expect(screen.getByText('Importante')).toBeInTheDocument();
  });
});
