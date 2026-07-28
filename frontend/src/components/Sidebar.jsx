import { NavLink } from "react-router-dom";
import {
    Home, Users, Calendar, BarChart2, ClipboardList,
    Clock, Upload, LogOut, Stethoscope, Activity, Package, AlertCircle, Settings, Shield, DollarSign,
    HeartPulse, ChevronRight
} from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { ROLES } from "@/lib/roles";

const NAV_ITEMS = [
    { to: "/app/dashboard", icon: Home, label: "Principal", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    { to: "/app/pacientes", icon: Users, label: "Pacientes", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    { to: "/app/fisioterapeutas", icon: Stethoscope, label: "Fisioterapeutas", roles: [ROLES.ADMIN] },
    { to: "/app/recepcionistas", icon: Shield, label: "Recepcionistas", roles: [ROLES.ADMIN] },
    { to: "/app/especialidades", icon: Activity, label: "Especialidades", roles: [ROLES.ADMIN] },
    // Lista de espera: recepcionista puede agregar pacientes
    { to: "/app/diagnostico/lista-espera", icon: AlertCircle, label: "Lista de Espera", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    { to: "/app/agenda", icon: Calendar, label: "Agenda", roles: [ROLES.ADMIN] },
    { to: "/app/mi-agenda", icon: Clock, label: "Mi Agenda", roles: [ROLES.FISIO] },
    { to: "/app/citas", icon: Calendar, label: "Citas", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    // Pagos: recepcionista registra pagos en mostrador
    { to: "/app/pagos", icon: DollarSign, label: "Pagos", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    // Planes: recepcionista puede consultar planes activos del paciente
    { to: "/app/planes", icon: ClipboardList, label: "Planes", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    // Sesiones: recepcionista puede consultar evolución
    { to: "/app/sesiones/registrar", icon: ClipboardList, label: "Evolución de Sesión", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    // Documentos: recepcionista puede subir órdenes médicas y documentos
    { to: "/app/upload", icon: Upload, label: "Documentos", roles: [ROLES.ADMIN, ROLES.FISIO, ROLES.RECEPCIONISTA] },
    { to: "/app/recursos", icon: Package, label: "Recursos", roles: [ROLES.ADMIN] },
    { to: "/app/administracion/tipos-terapias", icon: Settings, label: "Tipos de Terapia", roles: [ROLES.ADMIN] },
    { to: "/app/administracion/salas", icon: Package, label: "Gestión de Salas", roles: [ROLES.ADMIN] },
];

const ROLE_CONFIG = {
    [ROLES.ADMIN]: { label: "Administrador", color: "from-violet-500 to-indigo-500" },
    [ROLES.FISIO]: { label: "Fisioterapeuta", color: "from-teal-500 to-emerald-500" },
    [ROLES.RECEPCIONISTA]: { label: "Recepcionista", color: "from-sky-500 to-blue-500" },
    [ROLES.PACIENTE]: { label: "Paciente", color: "from-orange-400 to-rose-500" },
};

export default function Sidebar() {
    const { user, logout } = useAuth();

    const visibleItems = NAV_ITEMS.filter(item => item.roles.includes(user?.rolId));
    const roleConf = ROLE_CONFIG[user?.rolId] || { label: "Usuario", color: "from-slate-400 to-slate-500" };

    const userInitials = [user?.primer_Nombre, user?.primer_Apellido]
        .filter(Boolean)
        .map(n => n[0])
        .join("")
        .toUpperCase() || "U";

    return (
        <aside className="fixed left-0 top-0 z-40 h-screen w-64 flex flex-col"
            style={{ background: "linear-gradient(160deg, #0f172a 0%, #0d1f35 60%, #0c1a2e 100%)" }}>

            {/* ── Logo / Brand ── */}
            <div className="px-5 pt-6 pb-4">
                <div className="flex items-center gap-3">
                    <div className="relative flex h-10 w-10 items-center justify-center rounded-2xl bg-gradient-to-br from-teal-400 to-teal-600 shadow-lg shadow-teal-500/30 flex-shrink-0">
                        <HeartPulse className="h-5 w-5 text-white" />
                        <span className="absolute -top-0.5 -right-0.5 h-2.5 w-2.5 rounded-full bg-emerald-400 border-2 border-slate-900 animate-pulse" />
                    </div>
                    <div>
                        <h2 className="text-base font-extrabold text-white leading-tight tracking-tight">PhysioCare</h2>
                        <p className="text-[10px] font-medium text-teal-400 tracking-widest uppercase">Sistema Clínico</p>
                    </div>
                </div>
            </div>

            {/* ── User Chip ── */}
            <div className="mx-3 mb-4 rounded-2xl overflow-hidden">
                <div className="bg-white/5 border border-white/10 px-4 py-3 flex items-center gap-3">
                    <div className={`h-9 w-9 rounded-xl bg-gradient-to-br ${roleConf.color} flex items-center justify-center text-white text-xs font-bold shadow-md flex-shrink-0`}>
                        {userInitials}
                    </div>
                    <div className="min-w-0">
                        <p className="text-sm font-semibold text-white truncate">
                            {user?.primer_Nombre || "Usuario"}
                        </p>
                        <p className="text-xs text-slate-400 truncate">{roleConf.label}</p>
                    </div>
                </div>
            </div>

            {/* ── Divider ── */}
            <div className="mx-5 mb-3">
                <p className="text-[10px] font-bold uppercase tracking-widest text-slate-500">Navegación</p>
            </div>

            {/* ── Navigation ── */}
            <nav className="flex-1 overflow-y-auto px-3 space-y-0.5 pb-3 scrollbar-thin scrollbar-track-transparent scrollbar-thumb-white/10">
                {visibleItems.map((item) => (
                    <NavLink
                        key={item.to}
                        to={item.to}
                        className={({ isActive }) =>
                            isActive
                                ? "group flex items-center gap-3 rounded-xl px-3 py-2.5 text-sm font-semibold text-white bg-gradient-to-r from-teal-500/20 to-teal-400/10 border border-teal-400/30 shadow-sm relative"
                                : "group flex items-center gap-3 rounded-xl px-3 py-2.5 text-sm font-medium text-slate-400 hover:bg-white/5 hover:text-white transition-all duration-200 relative"
                        }
                    >
                        {({ isActive }) => (
                            <>
                                {isActive && (
                                    <span className="absolute left-0 top-1/2 -translate-y-1/2 w-1 h-6 rounded-r-full bg-teal-400" />
                                )}
                                <item.icon className={`h-4 w-4 shrink-0 transition-colors ${isActive ? "text-teal-400" : "text-slate-500 group-hover:text-slate-300"}`} />
                                <span className="flex-1 truncate">{item.label}</span>
                                {isActive && <ChevronRight className="h-3 w-3 text-teal-400/50 shrink-0" />}
                            </>
                        )}
                    </NavLink>
                ))}
            </nav>

            {/* ── Logout ── */}
            <div className="p-3 border-t border-white/5">
                <button
                    onClick={logout}
                    className="group flex w-full items-center gap-3 rounded-xl px-3 py-2.5 text-sm font-medium text-slate-400 hover:bg-red-500/10 hover:text-red-400 transition-all duration-200"
                >
                    <LogOut className="h-4 w-4 shrink-0 transition-colors" />
                    <span>Cerrar sesión</span>
                </button>
            </div>
        </aside>
    );
}
