/**
 * 🔍 Validaciones Centralizadas para FisioTrack
 * Reutilizable en pacientes, fisioterapeutas y otros módulos
 */

import { apiJson } from "@/services/api";

// ========== LIMITES DE VALIDACIÓN ==========
export const VALIDATION_LIMITS = {
  TELEFONO_MIN: 10,
  TELEFONO_MAX: 15,
  DOCUMENTO_MIN: 6,
  DOCUMENTO_MAX: 20,
  NOMBRE_MIN: 2,
  NOMBRE_MAX: 100,
  EMAIL_MIN: 5,
  EMAIL_MAX: 100,
};

// ========== MENSAJES DE ERROR ==========
export const ERROR_MESSAGES = {
  // Teléfono
  TELEFONO_REQUERIDO: 'El teléfono es requerido',
  TELEFONO_INVALIDO: 'El teléfono solo puede contener números, + y espacios',
  TELEFONO_CORTO: `El teléfono debe tener al menos ${VALIDATION_LIMITS.TELEFONO_MIN} dígitos`,
  TELEFONO_LARGO: `El teléfono no puede exceder ${VALIDATION_LIMITS.TELEFONO_MAX} dígitos`,
  
  // Documento/Cédula
  DOCUMENTO_REQUERIDO: 'El número de documento es requerido',
  DOCUMENTO_INVALIDO: 'El documento solo puede contener números',
  DOCUMENTO_CORTO: `El documento debe tener al menos ${VALIDATION_LIMITS.DOCUMENTO_MIN} dígitos`,
  DOCUMENTO_LARGO: `El documento no puede exceder ${VALIDATION_LIMITS.DOCUMENTO_MAX} dígitos`,
  DOCUMENTO_DUPLICADO: 'Este número de documento ya está registrado',
  
  // Email
  EMAIL_REQUERIDO: 'El email es requerido',
  EMAIL_INVALIDO: 'El formato del email no es válido',
  
  // Nombres
  NOMBRE_REQUERIDO: 'El nombre es requerido',
  NOMBRE_INVALIDO: 'El nombre no puede contener números o símbolos',
  NOMBRE_CORTO: `El nombre debe tener al menos ${VALIDATION_LIMITS.NOMBRE_MIN} caracteres`,
  NOMBRE_LARGO: `El nombre no puede exceder ${VALIDATION_LIMITS.NOMBRE_MAX} caracteres`,
  
  // Apellido
  APELLIDO_REQUERIDO: 'El apellido es requerido',
  APELLIDO_INVALIDO: 'El apellido no puede contener números o símbolos',
  
  // General
  CAMPO_REQUERIDO: 'Este campo es requerido',
};

// ========== VALIDACIONES ==========

/**
 * Valida que solo contenga números (sin letras ni símbolos especiales)
 */
export function isOnlyNumbers(value) {
  const regex = /^[0-9]+$/;
  return regex.test(value.trim());
}

/**
 * Valida formato de teléfono
 * Permite: números, +, espacios, guiones (ej: +57 300-000-0000)
 */
export function validatePhoneFormat(phone) {
  if (!phone || phone.trim() === '') {
    return ERROR_MESSAGES.TELEFONO_REQUERIDO;
  }

  // Permite: números, +, espacios, guiones, paréntesis
  const phoneRegex = /^[\d\s+\-()]+$/;
  if (!phoneRegex.test(phone)) {
    return ERROR_MESSAGES.TELEFONO_INVALIDO;
  }

  // Contar solo los dígitos para validar longitud
  const digitsOnly = phone.replace(/\D/g, '');
  
  if (digitsOnly.length < VALIDATION_LIMITS.TELEFONO_MIN) {
    return ERROR_MESSAGES.TELEFONO_CORTO;
  }

  if (digitsOnly.length > VALIDATION_LIMITS.TELEFONO_MAX) {
    return ERROR_MESSAGES.TELEFONO_LARGO;
  }

  return null; // Sin errores
}

/**
 * Valida formato de documento/cédula
 */
export function validateDocumentFormat(document) {
  if (!document || document.trim() === '') {
    return ERROR_MESSAGES.DOCUMENTO_REQUERIDO;
  }

  if (!isOnlyNumbers(document)) {
    return ERROR_MESSAGES.DOCUMENTO_INVALIDO;
  }

  if (document.length < VALIDATION_LIMITS.DOCUMENTO_MIN) {
    return ERROR_MESSAGES.DOCUMENTO_CORTO;
  }

  if (document.length > VALIDATION_LIMITS.DOCUMENTO_MAX) {
    return ERROR_MESSAGES.DOCUMENTO_LARGO;
  }

  return null; // Sin errores
}

/**
 * Valida si el documento ya existe (llamada a API)
 * @param {string} document - Número de documento
 * @param {string} endpoint - Endpoint para verificar ('/api/Pacientes' o '/api/Fisioterapeutas')
 * @param {string} currentDocId - ID actual (opcional, para edición)
 */
export async function validateDocumentDuplicate(document, endpoint = '/api/Pacientes', currentDocId = null) {
  try {
    // Obtener todos los registros del endpoint
    const records = await apiJson(endpoint);
    
    // Buscar si existe un documento igual (ignorar si es el mismo registro en edición)
    const isDuplicate = records.some(record => 
      record.numero_Documento === document && 
      (!currentDocId || record.id !== currentDocId)
    );

    if (isDuplicate) {
      return ERROR_MESSAGES.DOCUMENTO_DUPLICADO;
    }

    return null; // Sin errores
  } catch (error) {
    console.error('Error validando documento duplicado:', error);
    return null; // No bloquear si hay error en API
  }
}

/**
 * Valida formato de email
 */
export function validateEmailFormat(email) {
  if (!email || email.trim() === '') {
    return ERROR_MESSAGES.EMAIL_REQUERIDO;
  }

  // Regex simple para email
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  
  if (!emailRegex.test(email)) {
    return ERROR_MESSAGES.EMAIL_INVALIDO;
  }

  return null; // Sin errores
}

/**
 * Valida que sea un nombre válido (sin números)
 */
export function validateNameFormat(name, fieldName = 'nombre') {
  if (!name || name.trim() === '') {
    return fieldName === 'nombre' ? ERROR_MESSAGES.NOMBRE_REQUERIDO : ERROR_MESSAGES.APELLIDO_REQUERIDO;
  }

  // No permitir números
  if (/\d/.test(name)) {
    return fieldName === 'nombre' ? ERROR_MESSAGES.NOMBRE_INVALIDO : ERROR_MESSAGES.APELLIDO_INVALIDO;
  }

  // No permitir caracteres especiales (menos espacios, guiones, apóstrofes)
  if (!/^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s\-']+$/.test(name)) {
    return fieldName === 'nombre' ? ERROR_MESSAGES.NOMBRE_INVALIDO : ERROR_MESSAGES.APELLIDO_INVALIDO;
  }

  if (name.trim().length < VALIDATION_LIMITS.NOMBRE_MIN) {
    return fieldName === 'nombre' ? ERROR_MESSAGES.NOMBRE_CORTO : `El ${fieldName} debe tener al menos ${VALIDATION_LIMITS.NOMBRE_MIN} caracteres`;
  }

  if (name.length > VALIDATION_LIMITS.NOMBRE_MAX) {
    return fieldName === 'nombre' ? ERROR_MESSAGES.NOMBRE_LARGO : `El ${fieldName} no puede exceder ${VALIDATION_LIMITS.NOMBRE_MAX} caracteres`;
  }

  return null; // Sin errores
}

/**
 * Valida requeridos básicos
 */
export function validateRequired(value, fieldName = 'campo') {
  if (!value || value.toString().trim() === '') {
    return `${fieldName} es requerido`;
  }
  return null;
}

/**
 * Validación completa del formulario de paciente/fisioterapeuta
 * @param {object} formData - Datos del formulario
 * @param {object} options - Opciones { checkDuplicate: bool, endpoint: string }
 */
export async function validatePersonForm(formData, options = {}) {
  const errors = {};
  const { checkDuplicate = true, endpoint = '/api/Pacientes' } = options;

  // Validar documento
  const docFormatError = validateDocumentFormat(formData.numero_Documento);
  if (docFormatError) {
    errors.numero_Documento = docFormatError;
  } else if (checkDuplicate) {
    const docDuplicateError = await validateDocumentDuplicate(
      formData.numero_Documento, 
      endpoint, 
      formData.id
    );
    if (docDuplicateError) {
      errors.numero_Documento = docDuplicateError;
    }
  }

  // Validar nombres
  const primerNombreError = validateNameFormat(formData.primer_Nombre, 'primer nombre');
  if (primerNombreError) {
    errors.primer_Nombre = primerNombreError;
  }

  // Validar apellidos
  const primerApellidoError = validateNameFormat(formData.primer_Apellido, 'primer apellido');
  if (primerApellidoError) {
    errors.primer_Apellido = primerApellidoError;
  }

  // Validar teléfono
  const phoneError = validatePhoneFormat(formData.telefono);
  if (phoneError) {
    errors.telefono = phoneError;
  }

  // Validar email
  if (formData.correoElectronico) {
    const emailError = validateEmailFormat(formData.correoElectronico);
    if (emailError) {
      errors.correoElectronico = emailError;
    }
  }

  return errors;
}

/**
 * Obtener errores formateados para mostrar
 */
export function formatErrors(errorsObj) {
  return Object.entries(errorsObj)
    .map(([, message]) => message)
    .filter(msg => msg);
}
