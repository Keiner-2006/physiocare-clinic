// Tests sin JSX — ver useAuth.test.jsx para tests con AuthProvider
import { describe, it, expect } from 'vitest';
import { renderHook } from '@testing-library/react';
import { useAuth } from './useAuth';

describe('useAuth — fuera de AuthProvider', () => {
  it('lanza un error descriptivo si se usa fuera de AuthProvider', () => {
    expect(() => {
      renderHook(() => useAuth());
    }).toThrow('useAuth debe usarse dentro de un AuthProvider');
  });
});
