import { CheckCircle2, Clock, XCircle, AlertCircle } from "lucide-react";

/**
 * Componente que muestra el estado de diagnóstico de un paciente
 * Basado en el nuevo sistema de diagnóstico:
 * - PRESUNTIVO: Diagnóstico inicial sin confirmar
 * - CONFIRMADO: Diagnóstico con evidencia y código CIE-10
 * - DESCARTADO: Diagnóstico descartado
 * 
 * @param {string} tipo - Tipo de diagnóstico: 'PRESUNTIVO', 'CONFIRMADO', 'DESCARTADO'
 * @param {string} estado - Estado: 'ACTIVO', 'INACTIVO' (opcional)
 * @param {string} tamaño - Tamaño del indicador: 'sm', 'md', 'lg'
 */
export default function IndicadorDiagnostico({
  tipo = 'PRESUNTIVO',
  estado = 'ACTIVO',
  tamaño = 'md'
}) {

  const sizes = {
    sm: {
      badge: 'px-2 py-0.5 text-xs',
      icon: 'w-3 h-3'
    },
    md: {
      badge: 'px-2.5 py-1 text-xs',
      icon: 'w-3.5 h-3.5'
    },
    lg: {
      badge: 'px-3 py-1.5 text-sm',
      icon: 'w-4 h-4'
    }
  };

  const sizeClasses = sizes[tamaño] || sizes.md;

  // Estilos según el tipo de diagnóstico
  const getTipoEstilos = () => {
    switch (tipo) {
      case 'PRESUNTIVO':
        return {
          className: 'bg-yellow-100 text-yellow-800 border-yellow-200',
          label: 'Presuntivo',
          icon: Clock
        };
      case 'CONFIRMADO':
        return {
          className: 'bg-emerald-100 text-emerald-800 border-emerald-200',
          label: 'Confirmado',
          icon: CheckCircle2
        };
      case 'DESCARTADO':
        return {
          className: 'bg-red-100 text-red-800 border-red-200',
          label: 'Descartado',
          icon: XCircle
        };
      default:
        return {
          className: 'bg-slate-100 text-slate-800 border-slate-200',
          label: 'Sin Diagnóstico',
          icon: AlertCircle
        };
    }
  };

  const estilos = getTipoEstilos();
  const IconComponent = estilos.icon;

  return (
    <div className={`inline-flex items-center gap-1.5 ${sizeClasses.badge} rounded-full font-medium border ${estilos.className}`}>
      <IconComponent className={sizeClasses.icon} />
      <span>{estilos.label}</span>
    </div>
  );
}

/**
 * Componente legacy para compatibilidad hacia atrás
 * @deprecated Usar IndicadorDiagnostico con la prop 'tipo' en su lugar
 */
export function IndicadorDiagnosticoLegacy({
  estaDiagnosticado = false,
  fechaDiagnostico = null,
  tamaño = 'md'
}) {
  // Convertir el formato viejo al nuevo
  const nuevoTipo = estaDiagnosticado ? 'CONFIRMADO' : 'PRESUNTIVO';

  return (
    <IndicadorDiagnostico
      tipo={nuevoTipo}
      tamaño={tamaño}
    />
  );
}
