import { useState } from "react";
import { User, Mail, Phone, MapPin, Heart, Users, AlertCircle, Edit2, Save, X, Shield } from "lucide-react";
import { useAuth } from "@/hooks/useAuth";
import { usePaciente } from "@/hooks/usePaciente";
import LoadingSpinner from "@/components/ui/LoadingSpinner";
import AlergiasAlert from "@/components/paciente/AlergiasAlert";
import MedicamentosCard from "@/components/paciente/MedicamentosCard";
import { EPS_LIST } from "@/services/catalogosService";

/**
 * Página de información personal del paciente
 * Muestra datos personales, médicos, alergias, medicamentos y contacto de emergencia
 */
export default function MiInformacionPage() {
  const { user } = useAuth();
  const { paciente, loadingPerfil, errorPerfil } = usePaciente();
  const [isEditing, setIsEditing] = useState(false);

  // Función auxiliar para formatear valores que pueden ser objetos o strings
  const formatValue = (value) => {
    if (!value) return "No establecido";
    if (typeof value === "object") {
      // Si es un objeto con propiedad nombre, usarla
      if (value.nombre) return value.nombre;
      // Si es un objeto con propiedad nombreEPS (para EPS)
      if (value.nombreEPS) return value.nombreEPS;
      // Si es cualquier otro objeto, convertir a string
      return JSON.stringify(value);
    }
    return value;
  };

  if (loadingPerfil) {
    return <LoadingSpinner />;
  }

  if (errorPerfil || !paciente) {
    return (
      <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans">
        <div className="max-w-4xl mx-auto bg-red-50 border border-red-200 rounded-xl p-6 text-center">
          <AlertCircle className="w-12 h-12 text-red-600 mx-auto mb-3" />
          <h2 className="text-lg font-bold text-red-900 mb-2">Error al cargar información</h2>
          <p className="text-red-700">{errorPerfil}</p>
        </div>
      </div>
    );
  }

  const calcularEdad = (fecha) => {
    if (!fecha) return "No especificada";
    const hoy = new Date();
    const nacimiento = new Date(fecha);
    let edad = hoy.getFullYear() - nacimiento.getFullYear();
    const mesDif = hoy.getMonth() - nacimiento.getMonth();
    if (mesDif < 0 || (mesDif === 0 && hoy.getDate() < nacimiento.getDate())) {
      edad--;
    }
    return edad;
  };

  return (
    <div className="min-h-screen bg-slate-50/50 p-6 lg:p-8 font-sans animate-fade-in">
      <div className="max-w-4xl mx-auto space-y-6">
        {/* --- HEADER --- */}
        <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4 bg-white p-6 rounded-2xl shadow-sm border border-slate-100">
          <div className="flex items-center gap-4">
            <div className="p-4 bg-indigo-600 rounded-xl shadow-lg shadow-indigo-500/20 text-white">
              <User className="w-8 h-8" />
            </div>
            <div>
              <h1 className="text-2xl font-bold text-slate-800 tracking-tight">Mi Información</h1>
              <p className="text-slate-500 text-sm mt-1">Gestiona tu perfil personal y médico</p>
            </div>
          </div>

          <button
            onClick={() => setIsEditing(!isEditing)}
            className={`inline-flex items-center justify-center gap-2 px-4 py-2.5 rounded-xl font-medium transition-all ${isEditing
              ? "bg-red-600 hover:bg-red-700 text-white"
              : "bg-indigo-600 hover:bg-indigo-700 text-white"
              }`}
          >
            {isEditing ? (
              <>
                <X className="w-4 h-4" />
                Cancelar
              </>
            ) : (
              <>
                <Edit2 className="w-4 h-4" />
                Editar
              </>
            )}
          </button>
        </div>

        {/* --- INFORMACIÓN PERSONAL --- */}
        <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
          <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
            <User className="w-5 h-5 text-indigo-600" />
            Información Personal
          </h2>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {/* Nombre */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2">
                Nombre Completo
              </label>
              <p className="text-slate-800 font-medium">
                {paciente.primerNombre} {paciente.segundoNombre || ""} {paciente.primerApellido}{" "}
                {paciente.segundoApellido || ""}
              </p>
            </div>

            {/* Tipo Documento */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2">
                Documento de Identidad
              </label>
              <p className="text-slate-800 font-medium">
                {formatValue(paciente.tipoDocumento)} {paciente.numeroDocumento}
              </p>
            </div>

            {/* Email */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2 flex items-center gap-1">
                <Mail className="w-4 h-4" />
                Email
              </label>
              <p className="text-slate-800 font-medium">{paciente.correoElectronico}</p>
            </div>

            {/* Teléfono */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2 flex items-center gap-1">
                <Phone className="w-4 h-4" />
                Teléfono
              </label>
              <p className="text-slate-800 font-medium">{paciente.telefono}</p>
            </div>

            {/* Dirección */}
            {paciente.direccion && (
              <div className="md:col-span-2">
                <label className="block text-sm font-semibold text-slate-700 mb-2 flex items-center gap-1">
                  <MapPin className="w-4 h-4" />
                  Dirección
                </label>
                <p className="text-slate-800 font-medium">{paciente.direccion}</p>
              </div>
            )}
          </div>
        </section>

        {/* --- INFORMACIÓN MÉDICA --- */}
        <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
          <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
            <Heart className="w-5 h-5 text-red-600" />
            Información Médica
          </h2>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {/* Fecha de Nacimiento */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2">
                Fecha de Nacimiento
              </label>
              <div className="text-slate-800 font-medium">
                {paciente.fechaNacimiento
                  ? new Date(paciente.fechaNacimiento).toLocaleDateString("es-ES", {
                    year: "numeric",
                    month: "long",
                    day: "numeric",
                  })
                  : "No especificada"}
                <p className="text-slate-600 text-sm mt-1">
                  Edad: {calcularEdad(paciente.fechaNacimiento)} años
                </p>
              </div>
            </div>

            {/* Género */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2">Género</label>
              <p className="text-slate-800 font-medium">
                {formatValue(paciente.genero) === "M"
                  ? "Masculino"
                  : formatValue(paciente.genero) === "F"
                    ? "Femenino"
                    : formatValue(paciente.genero) || "No especificado"}
              </p>
            </div>

            {/* Tipo de Sangre */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2">
                Tipo de Sangre
              </label>
              <div className="inline-flex items-center gap-2 px-3 py-2 bg-red-50 border border-red-200 rounded-lg">
                <span className="text-red-600 font-bold text-lg">
                  {paciente.tipoDeSangre || "No especificado"}
                </span>
              </div>
            </div>

            {/* Estado Civil */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2">
                Estado Civil
              </label>
              <p className="text-slate-800 font-medium">{formatValue(paciente.estadoCivil) || "No especificado"}</p>
            </div>
          </div>
        </section>

        {/* --- INFORMACIÓN DE SEGURO --- */}
        <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
          <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
            <Heart className="w-5 h-5 text-green-600" />
            Información de Seguro
          </h2>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {/* ¿Tiene Seguro? */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2">
                ¿Tiene seguro médico?
              </label>
              <div className="inline-flex items-center gap-2 px-3 py-2 bg-green-50 border border-green-200 rounded-lg">
                {paciente.tieneSeguro ? (
                  <span className="text-green-700 font-medium">✓ Sí</span>
                ) : (
                  <span className="text-slate-500 font-medium">No establecido</span>
                )}
              </div>
            </div>

            {/* EPS */}
            <div>
              <label className="block text-sm font-semibold text-slate-700 mb-2">
                EPS / Aseguradora
              </label>
              <p className="text-slate-800 font-medium">
                {paciente.eps?.nombre || paciente.eps || "No establecido"}
              </p>
            </div>

            {/* Nombre del Seguro */}
            {paciente.nombreSeguro && (
              <div className="md:col-span-2">
                <label className="block text-sm font-semibold text-slate-700 mb-2">
                  Nombre del Plan de Seguro
                </label>
                <p className="text-slate-800 font-medium">
                  {formatValue(paciente.nombreSeguro)}
                </p>
              </div>
            )}
          </div>
        </section>

        {/* --- ALERGIAS --- */}
        {paciente.alergias && paciente.alergias.length > 0 && (
          <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
            <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
              <AlertCircle className="w-5 h-5 text-red-600" />
              Alergias
            </h2>
            <AlergiasAlert alergias={paciente.alergias} />
          </section>
        )}

        {/* --- MEDICAMENTOS --- */}
        {paciente.medicamentos && paciente.medicamentos.length > 0 && (
          <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
            <MedicamentosCard medicamentos={paciente.medicamentos} />
          </section>
        )}

        {/* --- CONTACTO DE EMERGENCIA --- */}
        <section className="bg-white rounded-2xl shadow-sm border border-slate-100 p-6">
          <h2 className="text-xl font-bold text-slate-800 mb-6 flex items-center gap-2">
            <Users className="w-5 h-5 text-orange-600" />
            Contacto de Emergencia
          </h2>

          {paciente.contactoEmergencia ? (
            <div className="bg-orange-50 border border-orange-200 rounded-lg p-4">
              <p className="text-slate-800 font-medium">{formatValue(paciente.contactoEmergencia)}</p>
              <p className="text-slate-600 text-sm mt-2">
                Esta persona será contactada en caso de emergencia médica
              </p>
            </div>
          ) : (
            <div className="text-center py-6 bg-slate-50 rounded-lg border-2 border-dashed border-slate-300">
              <AlertCircle className="w-8 h-8 text-slate-400 mx-auto mb-2" />
              <p className="text-slate-500 font-medium">Sin contacto de emergencia registrado</p>
              <button className="mt-3 px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white font-medium rounded-lg transition-colors">
                Agregar Contacto
              </button>
            </div>
          )}
        </section>

        {/* --- ZONA DE PELIGRO --- */}
        <section className="bg-white rounded-2xl shadow-sm border border-red-200 p-6 bg-red-50">
          <h2 className="text-xl font-bold text-red-900 mb-4">Zona de Peligro</h2>
          <div className="space-y-3">
            <button className="w-full px-4 py-3 border-2 border-red-300 text-red-600 hover:bg-red-100 font-medium rounded-lg transition-colors">
              Cambiar Contraseña
            </button>
            <button className="w-full px-4 py-3 bg-red-600 hover:bg-red-700 text-white font-medium rounded-lg transition-colors">
              Eliminar Cuenta
            </button>
          </div>
        </section>
      </div>
    </div>
  );
}
