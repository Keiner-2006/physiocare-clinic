import { useState, useRef, useEffect } from "react";
import { Search, ChevronDown, X } from "lucide-react";

const EPS_LIST = [
    { id: 1, nombre: "Sura" },
    { id: 2, nombre: "Sanitas" },
    { id: 3, nombre: "Salud Total" },
    { id: 4, nombre: "Nueva EPS" },
    { id: 5, nombre: "Compensar" },
    { id: 6, nombre: "Famisanar" },
    { id: 7, nombre: "Coomeva" },
    { id: 8, nombre: "Medimás" },
    { id: 9, nombre: "Aliansalud" },
    { id: 10, nombre: "Cajacopi" },
    { id: 11, nombre: "Asmet Salud" },
    { id: 12, nombre: "Mutual Ser" },
    { id: 13, nombre: "Savia Salud" },
    { id: 14, nombre: "Capital Salud" },
    { id: 15, nombre: "Capresoca" },
    { id: 16, nombre: "Comfenalco Valle" },
    { id: 17, nombre: "Ecoopsos" },
    { id: 18, nombre: "Emssanar" },
    { id: 19, nombre: "EPS Familiar de Colombia" },
    { id: 20, nombre: "Mallamas" },
    { id: 21, nombre: "Pijaos Salud" },
    { id: 22, nombre: "Salud Mia" },
    { id: 23, nombre: "SOS" },
    { id: 24, nombre: "Salud Bolívar" },
    { id: 25, nombre: "Anas Wayuu" },
    { id: 26, nombre: "Dusakawi" },
    { id: 99, nombre: "Otra" },
    { id: 100, nombre: "No Tiene" },
];

/**
 * EpsSelect — Select con búsqueda integrada para las EPS colombianas.
 *
 * Props:
 *   value       {number|string}  ID de la EPS seleccionada
 *   onChange    {function}       Callback con el nuevo ID (número) o nombre "",
 *                                compatible con el API:
 *                                onChange({ target: { name, value } })
 *   name        {string}         Nombre del campo (para handleChange genérico)
 *   disabled    {boolean}
 *   className   {string}         Clases extra para el contenedor
 */
export default function EpsSelect({ value, onChange, name = "eps", disabled = false, className = "" }) {
    const [open, setOpen] = useState(false);
    const [search, setSearch] = useState("");
    const containerRef = useRef(null);
    const searchRef = useRef(null);

    const selected = EPS_LIST.find((e) => e.id === Number(value) || e.nombre === value);

    const filtradas = EPS_LIST.filter((e) =>
        e.nombre.toLowerCase().includes(search.toLowerCase())
    );

    // Cerrar al hacer click fuera
    useEffect(() => {
        const handleClickOutside = (e) => {
            if (containerRef.current && !containerRef.current.contains(e.target)) {
                setOpen(false);
                setSearch("");
            }
        };
        document.addEventListener("mousedown", handleClickOutside);
        return () => document.removeEventListener("mousedown", handleClickOutside);
    }, []);

    // Enfocar el search al abrir
    useEffect(() => {
        if (open && searchRef.current) {
            searchRef.current.focus();
        }
    }, [open]);

    const handleSelect = (eps) => {
        // Emite el evento en el mismo formato que un <select> nativo
        onChange({ target: { name, value: eps.id } });
        setOpen(false);
        setSearch("");
    };

    const handleClear = (e) => {
        e.stopPropagation();
        onChange({ target: { name, value: "" } });
        setSearch("");
    };

    return (
        <div ref={containerRef} className={`relative ${className}`}>
            {/* Trigger */}
            <button
                type="button"
                disabled={disabled}
                onClick={() => !disabled && setOpen((o) => !o)}
                className={`w-full flex items-center justify-between px-4 py-2.5 rounded-lg border text-sm transition-all
                    ${disabled ? "bg-slate-50 text-slate-400 cursor-not-allowed border-slate-200" : "bg-white border-slate-300 hover:border-indigo-400 focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20 cursor-pointer"}
                    ${open ? "border-indigo-500 ring-2 ring-indigo-500/20" : ""}
                `}
            >
                <span className={selected ? "text-slate-800" : "text-slate-400"}>
                    {selected ? selected.nombre : "Selecciona la EPS..."}
                </span>
                <div className="flex items-center gap-1">
                    {selected && !disabled && (
                        <span
                            role="button"
                            tabIndex={0}
                            onMouseDown={handleClear}
                            className="p-0.5 rounded hover:bg-slate-100 text-slate-400 hover:text-slate-600"
                        >
                            <X className="w-3.5 h-3.5" />
                        </span>
                    )}
                    <ChevronDown className={`w-4 h-4 text-slate-400 transition-transform duration-200 ${open ? "rotate-180" : ""}`} />
                </div>
            </button>

            {/* Dropdown */}
            {open && (
                <div className="absolute z-50 mt-1 w-full bg-white border border-slate-200 rounded-xl shadow-xl overflow-hidden">
                    {/* Buscador */}
                    <div className="p-2 border-b border-slate-100">
                        <div className="relative">
                            <Search className="absolute left-2.5 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
                            <input
                                ref={searchRef}
                                type="text"
                                value={search}
                                onChange={(e) => setSearch(e.target.value)}
                                placeholder="Buscar EPS..."
                                className="w-full pl-8 pr-3 py-1.5 text-sm border border-slate-200 rounded-lg outline-none focus:border-indigo-500 focus:ring-2 focus:ring-indigo-500/20"
                            />
                        </div>
                    </div>

                    {/* Lista */}
                    <ul className="max-h-52 overflow-y-auto py-1">
                        {filtradas.length === 0 ? (
                            <li className="px-4 py-3 text-sm text-slate-400 text-center">
                                No se encontraron resultados
                            </li>
                        ) : (
                            filtradas.map((eps) => (
                                <li key={eps.id}>
                                    <button
                                        type="button"
                                        onClick={() => handleSelect(eps)}
                                        className={`w-full text-left px-4 py-2 text-sm transition-colors hover:bg-indigo-50 hover:text-indigo-700
                                            ${selected?.id === eps.id ? "bg-indigo-50 text-indigo-700 font-medium" : "text-slate-700"}
                                        `}
                                    >
                                        {eps.nombre}
                                    </button>
                                </li>
                            ))
                        )}
                    </ul>
                </div>
            )}
        </div>
    );
}

export { EPS_LIST };
