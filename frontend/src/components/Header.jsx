import { Bell, Plus, Search, User } from "lucide-react";
import { NavLink } from "react-router-dom";
import { useAuth } from "@/hooks/useAuth";
import { ROLES } from "@/lib/roles";

export default function Header() {
    const { user } = useAuth();

    return (
        <header 
            className="sticky top-0 z-30 backdrop-blur-md shadow-sm"
            style={{ 
                background: 'rgba(255, 255, 255, 0.9)',
                borderBottom: '1px solid #e2e8f0'
            }}
        >
            <div className="flex h-16 items-center justify-between px-6">
                {/* Search */}
                <div className="relative flex-1 max-w-md">
                    <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2" style={{ color: '#94a3b8' }} />
                    <input
                        type="text"
                        placeholder="Buscar pacientes, citas..."
                        className="w-full rounded-xl border py-2.5 pl-10 pr-4 text-sm transition-all"
                        style={{ 
                            background: '#f8fafc',
                            borderColor: '#e2e8f0',
                            color: '#334155'
                        }}
                    />
                </div>

                {/* Actions */}
                <div className="flex items-center gap-3">
                    {(user?.rolId === ROLES.ADMIN || user?.rolId === ROLES.FISIO) && (
                        <NavLink
                            to="/citas"
                            className="flex items-center gap-2 rounded-xl px-4 py-2.5 text-sm font-semibold transition-all hover:scale-105"
                            style={{ 
                                background: 'linear-gradient(135deg, #0d9488 0%, #14b8a6 100%)',
                                color: 'white',
                                boxShadow: '0 4px 12px rgba(13, 148, 136, 0.3)'
                            }}
                        >
                            <Plus className="h-4 w-4" />
                            <span className="hidden sm:inline">Nueva cita</span>
                        </NavLink>
                    )}

                    <button 
                        className="flex h-10 w-10 items-center justify-center rounded-xl border transition-all hover:scale-110"
                        style={{ 
                            background: 'white',
                            borderColor: '#e2e8f0',
                            color: '#64748b'
                        }}
                    >
                        <Bell className="h-4 w-4" />
                    </button>

                    <div 
                        className="h-10 w-10 overflow-hidden rounded-xl border-2 cursor-pointer transition-all hover:scale-105"
                        style={{ 
                            borderColor: '#0d9488',
                            boxShadow: '0 2px 8px rgba(13, 148, 136, 0.2)'
                        }}
                    >
                        <img
                            src={`https://ui-avatars.com/api/?name=${user?.nombre || 'User'}&background=0d9488&color=fff&size=40`}
                            alt="perfil"
                            className="h-full w-full object-cover"
                        />
                    </div>
                </div>
            </div>
        </header>
    );
}
