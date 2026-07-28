import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '@/hooks/useAuth';
import { ROLES } from '@/lib/roles';
import { Lock, Mail, ArrowRight, ShieldCheck, Zap, LifeBuoy, Activity, HeartPulse, Quote, CheckCircle2, Eye, EyeOff } from "lucide-react";

const ROLE_ROUTES = {
    [ROLES.ADMIN]: "/app/dashboard",
    [ROLES.FISIO]: "/app/dashboard",
    [ROLES.RECEPCIONISTA]: "/app/dashboard",
    [ROLES.PACIENTE]: "/app/paciente/dashboard",
};

const getDefaultRoute = (rolId) => ROLE_ROUTES[rolId] || "/dashboard";

const LoginPage = () => {
    const navigate = useNavigate();
    const { login } = useAuth();

    const [formData, setFormData] = useState({ contrasena: "", correo: "" });
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(false);
    const [showPassword, setShowPassword] = useState(false);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData({ ...formData, [name]: value });
        if (error) setError(null);
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError(null);
        setLoading(true);
        try {
            const credentials = { email: formData.correo, password: formData.contrasena };
            const userData = await login(credentials);
            navigate(getDefaultRoute(userData.rolId));
        } catch (err) {
            setError(err?.message || "Credenciales inválidas. Intenta de nuevo.");
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="min-h-screen w-full flex items-center justify-center font-sans p-4 relative overflow-hidden"
            style={{ background: "linear-gradient(135deg, #f0fdfa 0%, #ffffff 40%, #eef2ff 100%)" }}>

            {/* Ambient background blobs */}
            <div className="absolute top-0 left-0 w-[500px] h-[500px] rounded-full pointer-events-none"
                style={{ background: "radial-gradient(circle, rgba(13,148,136,0.10) 0%, transparent 70%)", transform: "translate(-30%, -30%)" }} />
            <div className="absolute bottom-0 right-0 w-[600px] h-[600px] rounded-full pointer-events-none"
                style={{ background: "radial-gradient(circle, rgba(99,102,241,0.10) 0%, transparent 70%)", transform: "translate(30%, 30%)" }} />

            <div className="relative z-10 w-full max-w-5xl rounded-3xl shadow-2xl overflow-hidden flex flex-col lg:flex-row"
                style={{ background: "rgba(255,255,255,0.85)", backdropFilter: "blur(24px)", WebkitBackdropFilter: "blur(24px)", border: "1px solid rgba(255,255,255,0.7)" }}>

                {/* ═══════════════ LEFT: FORM PANEL ═══════════════ */}
                <div className="w-full lg:w-[45%] p-8 lg:p-12 flex flex-col justify-center">

                    {/* Brand */}
                    <div className="flex items-center gap-3 mb-10">
                        <div className="relative flex h-12 w-12 items-center justify-center rounded-2xl shadow-lg"
                            style={{ background: "linear-gradient(135deg, #0d9488, #14b8a6)", boxShadow: "0 8px 24px rgba(13,148,136,0.35)" }}>
                            <HeartPulse className="w-6 h-6 text-white" />
                            <span className="absolute -top-1 -right-1 h-3 w-3 rounded-full bg-emerald-400 border-2 border-white animate-pulse" />
                        </div>
                        <div>
                            <h1 className="text-2xl font-extrabold tracking-tight" style={{ color: "#0f172a" }}>PhysioCare</h1>
                            <p className="text-xs font-semibold tracking-widest uppercase" style={{ color: "#0d9488" }}>Gestión Clínica</p>
                        </div>
                    </div>

                    {/* Heading */}
                    <div className="mb-8">
                        <h2 className="text-3xl font-extrabold tracking-tight mb-2" style={{ color: "#0f172a", letterSpacing: "-0.03em" }}>
                            Bienvenido de vuelta
                        </h2>
                        <p className="text-sm" style={{ color: "#64748b" }}>Accede a tu panel clínico de manera segura.</p>
                    </div>

                    <form onSubmit={handleSubmit} className="space-y-5">

                        {/* Email Field */}
                        <div className="space-y-1.5">
                            <label htmlFor="email" className="block text-sm font-semibold" style={{ color: "#334155" }}>
                                Correo / Usuario
                            </label>
                            <div className="relative group">
                                <Mail className="absolute left-4 top-1/2 -translate-y-1/2 w-4 h-4 transition-colors"
                                    style={{ color: "#94a3b8" }} />
                                <input
                                    type="text"
                                    id="email"
                                    name="correo"
                                    value={formData.correo}
                                    onChange={handleChange}
                                    placeholder="nombre@tuclinica.com"
                                    autoComplete="email"
                                    className="w-full pl-11 pr-4 py-3.5 rounded-xl text-sm outline-none transition-all"
                                    style={{
                                        border: "1.5px solid #e2e8f0",
                                        background: "#f8fafc",
                                        color: "#0f172a",
                                    }}
                                    onFocus={e => { e.target.style.borderColor = "#0d9488"; e.target.style.background = "#fff"; e.target.style.boxShadow = "0 0 0 4px rgba(13,148,136,0.10)"; }}
                                    onBlur={e => { e.target.style.borderColor = "#e2e8f0"; e.target.style.background = "#f8fafc"; e.target.style.boxShadow = "none"; }}
                                />
                            </div>
                        </div>

                        {/* Password Field */}
                        <div className="space-y-1.5">
                            <div className="flex items-center justify-between">
                                <label htmlFor="password" className="block text-sm font-semibold" style={{ color: "#334155" }}>
                                    Contraseña
                                </label>
                                <a href="#" className="text-xs font-medium hover:underline transition-colors" style={{ color: "#0d9488" }}>
                                    ¿Olvidaste tu contraseña?
                                </a>
                            </div>
                            <div className="relative group">
                                <Lock className="absolute left-4 top-1/2 -translate-y-1/2 w-4 h-4" style={{ color: "#94a3b8" }} />
                                <input
                                    type={showPassword ? "text" : "password"}
                                    id="password"
                                    name="contrasena"
                                    value={formData.contrasena}
                                    onChange={handleChange}
                                    placeholder="••••••••"
                                    autoComplete="current-password"
                                    className="w-full pl-11 pr-12 py-3.5 rounded-xl text-sm outline-none transition-all"
                                    style={{ border: "1.5px solid #e2e8f0", background: "#f8fafc", color: "#0f172a" }}
                                    onFocus={e => { e.target.style.borderColor = "#0d9488"; e.target.style.background = "#fff"; e.target.style.boxShadow = "0 0 0 4px rgba(13,148,136,0.10)"; }}
                                    onBlur={e => { e.target.style.borderColor = "#e2e8f0"; e.target.style.background = "#f8fafc"; e.target.style.boxShadow = "none"; }}
                                />
                                <button type="button" onClick={() => setShowPassword(v => !v)}
                                    className="absolute right-4 top-1/2 -translate-y-1/2 transition-colors"
                                    style={{ color: "#94a3b8" }}>
                                    {showPassword ? <EyeOff className="w-4 h-4" /> : <Eye className="w-4 h-4" />}
                                </button>
                            </div>
                        </div>

                        {/* Error */}
                        {error && (
                            <div className="flex items-start gap-2.5 p-3.5 rounded-xl text-sm"
                                style={{ background: "#fef2f2", border: "1px solid #fecaca", color: "#dc2626" }}>
                                <span className="mt-0.5 text-base">⚠️</span>
                                {error}
                            </div>
                        )}

                        {/* Submit */}
                        <button
                            type="submit"
                            disabled={loading}
                            className="w-full flex items-center justify-center gap-2.5 py-3.5 rounded-xl font-bold text-sm text-white transition-all disabled:opacity-60 disabled:cursor-not-allowed"
                            style={{
                                background: loading ? "#5eead4" : "linear-gradient(135deg, #0d9488, #0f766e)",
                                boxShadow: "0 8px 20px -4px rgba(13,148,136,0.45)",
                                letterSpacing: "0.01em",
                            }}
                            onMouseEnter={e => { if (!loading) { e.currentTarget.style.transform = "translateY(-2px)"; e.currentTarget.style.boxShadow = "0 12px 28px -4px rgba(13,148,136,0.55)"; } }}
                            onMouseLeave={e => { e.currentTarget.style.transform = "translateY(0)"; e.currentTarget.style.boxShadow = "0 8px 20px -4px rgba(13,148,136,0.45)"; }}
                        >
                            {loading ? (
                                <>
                                    <div className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                                    Verificando...
                                </>
                            ) : (
                                <>Iniciar Sesión <ArrowRight className="w-4 h-4" /></>
                            )}
                        </button>
                    </form>

                    {/* Footer */}
                    <div className="mt-8 pt-6 flex flex-col sm:flex-row items-center justify-between gap-3 text-xs font-medium"
                        style={{ borderTop: "1px solid #f1f5f9", color: "#94a3b8" }}>
                        <div className="flex items-center gap-1.5 px-3 py-1.5 rounded-full"
                            style={{ background: "#f0fdf4", color: "#16a34a" }}>
                            <ShieldCheck className="w-3.5 h-3.5" />
                            Sesión cifrada SSL
                        </div>
                        <div className="flex items-center gap-4">
                            <span className="flex items-center gap-1 cursor-pointer hover:text-slate-600 transition-colors"><Zap className="w-3 h-3" /> Acceso rápido</span>
                            <span className="flex items-center gap-1 cursor-pointer hover:text-slate-600 transition-colors"><LifeBuoy className="w-3 h-3" /> Soporte</span>
                        </div>
                    </div>
                </div>

                {/* ═══════════════ RIGHT: BRAND PANEL ═══════════════ */}
                <div className="hidden lg:flex w-[55%] relative flex-col justify-between p-12 overflow-hidden"
                    style={{ background: "linear-gradient(145deg, #0f172a 0%, #0d1f35 50%, #132035 100%)" }}>

                    {/* Ambient glow blobs */}
                    <div className="absolute top-0 right-0 w-80 h-80 rounded-full pointer-events-none"
                        style={{ background: "radial-gradient(circle, rgba(13,148,136,0.18) 0%, transparent 70%)", transform: "translate(20%, -30%)" }} />
                    <div className="absolute bottom-0 left-0 w-64 h-64 rounded-full pointer-events-none"
                        style={{ background: "radial-gradient(circle, rgba(99,102,241,0.15) 0%, transparent 70%)", transform: "translate(-20%, 30%)" }} />

                    {/* Grid decoration */}
                    <div className="absolute inset-0 opacity-[0.03]" style={{
                        backgroundImage: "linear-gradient(rgba(255,255,255,0.8) 1px, transparent 1px), linear-gradient(90deg, rgba(255,255,255,0.8) 1px, transparent 1px)",
                        backgroundSize: "40px 40px"
                    }} />

                    {/* Top section */}
                    <div className="relative z-10">
                        <div className="inline-flex items-center gap-2 px-3 py-1.5 rounded-full mb-6"
                            style={{ background: "rgba(13,148,136,0.15)", border: "1px solid rgba(13,148,136,0.3)" }}>
                            <Activity className="w-3.5 h-3.5" style={{ color: "#5eead4" }} />
                            <span className="text-xs font-semibold tracking-wider uppercase" style={{ color: "#5eead4" }}>
                                Plataforma Clínica Digital
                            </span>
                        </div>
                        <h2 className="text-4xl font-extrabold text-white mb-3 leading-tight" style={{ letterSpacing: "-0.03em" }}>
                            Rehabilitación<br />
                            <span style={{ background: "linear-gradient(135deg, #2dd4bf, #34d399)", WebkitBackgroundClip: "text", WebkitTextFillColor: "transparent", backgroundClip: "text" }}>
                                sin límites
                            </span>
                        </h2>
                        <p className="text-sm leading-relaxed" style={{ color: "#94a3b8" }}>
                            La plataforma integral que digitaliza, automatiza y optimiza cada aspecto de tu centro de rehabilitación.
                        </p>

                        {/* Feature pills */}
                        <div className="flex flex-wrap gap-2 mt-6">
                            {["Agenda Inteligente", "Historiales Clínicos", "Seguimiento Pacientes", "Pagos & Planes"].map(tag => (
                                <span key={tag} className="text-xs font-medium px-3 py-1.5 rounded-full"
                                    style={{ background: "rgba(255,255,255,0.07)", border: "1px solid rgba(255,255,255,0.1)", color: "#cbd5e1" }}>
                                    {tag}
                                </span>
                            ))}
                        </div>
                    </div>

                    {/* Testimonial cards */}
                    <div className="relative z-10 space-y-3 my-8">
                        <div className="p-5 rounded-2xl transition-transform duration-300 hover:scale-[1.02]"
                            style={{ background: "rgba(255,255,255,0.07)", backdropFilter: "blur(12px)", border: "1px solid rgba(255,255,255,0.1)" }}>
                            <Quote className="w-5 h-5 mb-2 opacity-40" style={{ color: "#2dd4bf" }} />
                            <p className="text-sm font-medium text-white leading-relaxed">
                                "El movimiento es medicina: cada paso te acerca a tu mejor versión."
                            </p>
                        </div>
                        <div className="p-5 rounded-2xl ml-8 transition-transform duration-300 hover:scale-[1.02]"
                            style={{ background: "rgba(255,255,255,0.04)", border: "1px solid rgba(255,255,255,0.07)" }}>
                            <p className="text-sm leading-relaxed" style={{ color: "rgba(255,255,255,0.6)" }}>
                                "La rehabilitación es un camino compartido entre terapeuta y paciente."
                            </p>
                        </div>
                    </div>

                    {/* Stats row */}
                    <div className="relative z-10 grid grid-cols-3 gap-4">
                        {[
                            { num: "1,200+", lbl: "Pacientes" },
                            { num: "95%", lbl: "Satisfacción" },
                            { num: "24/7", lbl: "Disponible" },
                        ].map(({ num, lbl }) => (
                            <div key={lbl} className="text-center p-4 rounded-2xl"
                                style={{ background: "rgba(255,255,255,0.05)", border: "1px solid rgba(255,255,255,0.08)" }}>
                                <p className="text-2xl font-extrabold" style={{ color: "#2dd4bf" }}>{num}</p>
                                <p className="text-xs font-medium mt-0.5" style={{ color: "#64748b" }}>{lbl}</p>
                            </div>
                        ))}
                    </div>

                    {/* Bottom badges */}
                    <div className="relative z-10 flex gap-6 mt-6">
                        <div className="flex items-center gap-2 text-sm font-medium" style={{ color: "#94a3b8" }}>
                            <CheckCircle2 className="w-4 h-4" style={{ color: "#34d399" }} />
                            Basado en evidencia
                        </div>
                        <div className="flex items-center gap-2 text-sm font-medium" style={{ color: "#94a3b8" }}>
                            <CheckCircle2 className="w-4 h-4" style={{ color: "#34d399" }} />
                            Resultados medibles
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
};

export default LoginPage;
