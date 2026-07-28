// Constantes de roles del sistema
// IMPORTANTE: Estos valores deben coincidir con el backend
// Admin=1, Profesional(Fisio)=2, Paciente=3
export const ROLES = {
    ADMIN: 1,
    PROFESIONAL: 2,
    FISIO: 2,
    PACIENTE: 3,
    RECEPCIONISTA: 4,
};

// Verifica si un rolId tiene acceso de administrador
export function isAdminRole(rolId) {
    return rolId === ROLES.ADMIN;
}

// Verifica si un rolId tiene acceso de profesional (fisioterapeuta)
// El admin también tiene acceso de profesional
export function isProfesionalRole(rolId) {
    return rolId === ROLES.ADMIN || rolId === ROLES.PROFESIONAL;
}

// Verifica si un rolId es paciente
export function isPacienteRole(rolId) {
    return rolId === ROLES.PACIENTE;
}

// Verifica si un rolId tiene acceso a una lista de roles permitidos
export function hasRole(rolId, allowedRoles = []) {
    return allowedRoles.includes(rolId);
}
// ============================================================
// FUNCIONES PARA PERMISOS DEL SISTEMA
// ============================================================

/**
 * Verifica si un rol puede agregar pacientes a la lista de espera de diagnóstico
 * Admin y Profesional pueden agregar
 */
export function puedoAgregarAListaEspera(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Verifica si un rol puede ver la lista de espera de diagnóstico
 * Admin y Profesional pueden verla
 */
export function puedoVerListaEspera(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Verifica si un rol puede tomar pacientes de la lista de espera (asignar fisio)
 * Solo Admin y Profesional pueden asignar
 */
export function puedoTomarPacienteListaEspera(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Verifica si un rol puede agendar citas de diagnóstico
 * Solo Admin y Profesional pueden hacer diagnósticos clínicos
 */
export function puedoAgendarDiagnostico(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Verifica si un rol puede consultar/crear sesiones
 * Admin y Profesional pueden gestionar sesiones
 */
export function puedoGestionarSesiones(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Verifica si un rol puede diagnosticar pacientes (acto clínico)
 * Solo Admin y Profesional pueden hacer diagnóstico clínico
 */
export function puedoDiagnosticar(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Verifica si un rol puede registrar pagos
 * Admin, Profesional pueden registrar pagos
 */
export function puedoRegistrarPagos(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Verifica si un rol puede consultar planes de tratamiento
 * Todos los roles profesionales pueden consultar
 */
export function puedoConsultarPlanes(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Verifica si un rol puede crear/editar planes de tratamiento (acto clínico)
 * Solo Admin y Profesional pueden crear planes
 */
export function puedoCrearPlanes(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Verifica si un rol puede crear/editar sesiones (evoluciones)
 * Solo Admin y Profesional pueden crear/editar sesiones
 */
export function puedoCrearSesiones(rolId) {
    return isAdminRole(rolId) || isProfesionalRole(rolId);
}

/**
 * Obtiene los permisos disponibles para un rol específico
 */
export function getPermisosParaRol(rolId) {
    return {
        rolId,
        isAdmin: isAdminRole(rolId),
        isProfesional: isProfesionalRole(rolId),
        isPaciente: isPacienteRole(rolId),
        puedoAgregarAListaEspera: puedoAgregarAListaEspera(rolId),
        puedoVerListaEspera: puedoVerListaEspera(rolId),
        puedoTomarPacienteListaEspera: puedoTomarPacienteListaEspera(rolId),
        puedoAgendarDiagnostico: puedoAgendarDiagnostico(rolId),
        puedoGestionarSesiones: puedoGestionarSesiones(rolId),
        puedoDiagnosticar: puedoDiagnosticar(rolId),
        puedoRegistrarPagos: puedoRegistrarPagos(rolId),
        puedoConsultarPlanes: puedoConsultarPlanes(rolId),
        puedoCrearPlanes: puedoCrearPlanes(rolId),
        puedoCrearSesiones: puedoCrearSesiones(rolId),
    };
}
