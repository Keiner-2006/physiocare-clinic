import { NavLink } from "react-router-dom";
import { Home, User, Calendar, History, Pill, Activity, File, LogOut, HeartPulse, HelpCircle } from "lucide-react";
import { useAuth } from "@/hooks/useAuth";

/**
 * Sidebar personalizado para pacientes
 * Diseño mejorado con la paleta de colores de la landing page (PhysioCare)
 */
export default function PacienteSidebar() {
  const { user, logout } = useAuth();

  const NAV_ITEMS = [
    { to: "/app/paciente/dashboard", icon: Home, label: "Mi Dashboard", badge: null },
    { to: "/app/paciente/informacion", icon: User, label: "Mi Información", badge: null },
    { to: "/app/paciente/citas", icon: Calendar, label: "Mis Citas", badge: null },
    { to: "/app/paciente/historial", icon: History, label: "Mi Historial", badge: null },
    { to: "/app/paciente/tratamientos", icon: Pill, label: "Mis Tratamientos", badge: null },
    { to: "/app/paciente/sesiones", icon: Activity, label: "Mis Sesiones", badge: null },
    { to: "/app/paciente/documentos", icon: File, label: "Mis Documentos", badge: null },
  ];

  return (
    <aside 
      className="fixed left-0 top-0 z-40 h-screen w-64 flex flex-col"
      style={{
        background: 'linear-gradient(180deg, #0f172a 0%, #1e293b 100%)',
        borderRight: '1px solid rgba(148, 163, 184, 0.1)'
      }}
    >
      {/* Logo - Coincide con landing */}
      <div className="flex items-center gap-3 p-5" style={{ borderBottom: '1px solid rgba(148, 163, 184, 0.1)' }}>
        <div 
          className="flex h-10 w-10 items-center justify-center rounded-xl"
          style={{
            background: 'linear-gradient(135deg, #0d9488 0%, #14b8a6 100%)',
            boxShadow: '0 4px 12px rgba(13, 148, 136, 0.3)'
          }}
        >
          <HeartPulse className="h-6 w-6 text-white" />
        </div>
        <div>
          <h2 className="text-lg font-bold text-white leading-tight">PhysioCare</h2>
          <p className="text-xs" style={{ color: '#94a3b8' }}>Paciente</p>
        </div>
      </div>

      {/* Navigation */}
      <nav className="flex-1 overflow-y-auto p-3 space-y-1">
        {NAV_ITEMS.map((item) => (
          <NavLink
            key={item.to}
            to={item.to}
            className={({ isActive }) =>
              isActive
                ? "flex items-center justify-between rounded-xl px-4 py-3 text-sm font-semibold transition-all duration-200"
                : "flex items-center justify-between rounded-xl px-4 py-3 text-sm font-medium transition-all duration-200"
            }
            style={({ isActive }) => ({
              background: isActive ? 'linear-gradient(135deg, rgba(13, 148, 136, 0.2) 0%, rgba(20, 184, 166, 0.1) 100%)' : 'transparent',
              color: isActive ? '#14b8a6' : '#94a3b8',
              borderLeft: isActive ? '3px solid #0d9488' : '3px solid transparent',
              boxShadow: isActive ? '0 4px 12px rgba(13, 148, 136, 0.15)' : 'none',
            })}
          >
            <div className="flex items-center gap-3">
              <item.icon 
                className="h-5 w-5 shrink-0" 
                style={{ color: 'inherit' }}
              />
              <span>{item.label}</span>
            </div>
            {item.badge && (
              <span 
                className="ml-2 inline-flex items-center justify-center h-5 w-5 rounded-full text-xs font-bold text-white"
                style={{ background: '#ef4444' }}
              >
                {item.badge}
              </span>
            )}
          </NavLink>
        ))}
      </nav>

      {/* Footer */}
      <div className="p-3 space-y-2" style={{ borderTop: '1px solid rgba(148, 163, 184, 0.1)' }}>
        {/* Soporte */}
        <a
          href="#"
          className="flex items-center gap-3 rounded-xl px-4 py-3 text-sm font-medium transition-all duration-200 hover:scale-[1.02]"
          style={{ 
            color: '#94a3b8',
            background: 'rgba(148, 163, 184, 0.05)'
          }}
        >
          <HelpCircle className="h-5 w-5 shrink-0" />
          <span>Ayuda y Soporte</span>
        </a>

        {/* Logout */}
        <button
          onClick={logout}
          className="flex w-full items-center gap-3 rounded-xl px-4 py-3 text-sm font-medium transition-all duration-200 hover:scale-[1.02]"
          style={{ 
            color: '#f87171',
            background: 'rgba(248, 113, 113, 0.1)'
          }}
        >
          <LogOut className="h-5 w-5 shrink-0" />
          <span>Cerrar sesión</span>
        </button>
      </div>
    </aside>
  );
}
