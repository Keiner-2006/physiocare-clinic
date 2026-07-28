# 🗃️ Data Context — Estructura de Base de Datos (FisioTrack)

**Versión:** Octubre 2025  
**Gestor:** SQL Server (T-SQL)  
**Descripción:**  
Modelo relacional completo para el sistema de gestión de clínica de fisioterapia **FisioTrack**, incluyendo catálogos, seguridad (RBAC), entidades principales, historial clínico y gestión de recursos.

---

## 📚 1. Tablas Maestras (Catálogos de Normalización)

### 🧾 TIPOS_DOCUMENTOS_PERSONA
Define los tipos de documento de identificación personal.
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(50) | Ej: Cédula, Pasaporte, TI |

### 📄 TIPOS_DOCUMENTOS_CLINICOS
Catálogo de documentos médicos o administrativos que pueden subirse al sistema.
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(100) | Ej: Radiografía, Orden Médica |
| descripcion | NVARCHAR(255) | Descripción opcional |

### 🚻 GENERO
| Campo | Tipo | Descripción |
|--------|------|--------------|
| genero_id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(50) | Ej: Masculino, Femenino, Otro |

### 💍 ESTADOS_CIVIL
| Campo | Tipo | Descripción |
|--------|------|--------------|
| estado_civil_id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(50) | Estado civil del paciente |

### 🩸 TIPOS_SANGRE
| Campo | Tipo | Descripción |
|--------|------|--------------|
| tipo_sangre_id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(10) | Ej: A+, O-, AB+ |

### 🩺 ESPECIALIDADES
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(100) | Nombre de la especialidad |
| descripcion | NVARCHAR(255) | Detalles adicionales |

### ⏱️ ESTADOS_CITA
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(50) | Ej: Agendada, Cancelada, Completada |

### 💆 TERAPIAS
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(100) | Tipo de terapia |
| descripcion | NVARCHAR(255) | Descripción general |
| duracion_estandar | TIME | Duración estimada por sesión |
| materiales_fijos | NVARCHAR(255) | Materiales estándar asociados |

---

## 🔐 2. Seguridad y Control de Acceso (RBAC)

### 🧑‍💻 ROLES
| Campo | Tipo | Descripción |
|--------|------|--------------|
| rol_id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(50) | Ej: Administrador, Terapeuta, Paciente |

### 🔑 USUARIOS
| Campo | Tipo | Descripción |
|--------|------|--------------|
| usuario_id | BIGINT (PK) | Identificador |
| email | NVARCHAR(100) | Correo único |
| password_hash | NVARCHAR(255) | Hash de contraseña |
| rol_id | BIGINT (FK → ROLES) | Rol asignado |
| created_at | DATETIMEOFFSET | Fecha de creación |

---

## 🧍‍♂️ 3. Entidades Principales (Negocio)

### 👩‍⚕️ PACIENTES
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| documento | NVARCHAR(50) | Documento del paciente |
| tipo_documento_id | BIGINT (FK → TIPOS_DOCUMENTOS_PERSONA) | Tipo de documento |
| nombres / apellidos | NVARCHAR(100) | Datos personales |
| fecha_nacimiento | DATE | Fecha de nacimiento |
| telefono | NVARCHAR(20) | Contacto |
| direccion | NVARCHAR(255) | Domicilio |
| contacto_emergencia | NVARCHAR(255) | Persona de emergencia |
| es_deportista | BIT | Indicador de deportista |
| usuario_id | BIGINT (FK → USUARIOS) | Enlace a login |
| genero_id | BIGINT (FK → GENERO) | Género |
| estado_civil_id | BIGINT (FK → ESTADOS_CIVIL) | Estado civil |
| created_at / ultima_modificacion | DATETIMEOFFSET | Control de auditoría |

### 👨‍⚕️ TERAPEUTAS
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| documento | NVARCHAR(50) | Documento del terapeuta |
| tipo_documento_id | BIGINT (FK → TIPOS_DOCUMENTOS_PERSONA) | Tipo de documento |
| nombres / apellidos | NVARCHAR(100) | Nombre completo |
| licencia | NVARCHAR(50) | Número de licencia profesional |
| telefono / email | NVARCHAR(100) | Contacto |
| usuario_id | BIGINT (FK → USUARIOS) | Usuario asociado |

### 📚 TERAPEUTAS_ESPECIALIDADES (M:N)
Relación entre terapeutas y especialidades.
| Campo | Tipo | Relación |
|--------|------|-----------|
| terapeuta_id | BIGINT (FK → TERAPEUTAS) | Terapeuta |
| especialidad_id | BIGINT (FK → ESPECIALIDADES) | Especialidad |

### 🕒 HORARIOS_DISPONIBILIDAD
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| terapeuta_id | BIGINT (FK → TERAPEUTAS) | Profesional |
| dia_semana | INT | 1=Lunes, 7=Domingo |
| hora_inicio / hora_fin | TIME | Rango de atención |

### 📅 CITAS
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| paciente_id | BIGINT (FK → PACIENTES) | Paciente |
| terapeuta_id | BIGINT (FK → TERAPEUTAS) | Terapeuta asignado |
| fecha_hora_inicio / fin | DATETIMEOFFSET | Horario de la cita |
| estado_id | BIGINT (FK → ESTADOS_CITA) | Estado actual |
| nota | NVARCHAR(500) | Observaciones |

---

## 🧠 4. Historial Clínico y Tratamientos

### 🩸 HISTORIAL_ESTATICO
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| paciente_id | BIGINT (FK → PACIENTES) | Paciente |
| tipo_sangre_id | BIGINT (FK → TIPOS_SANGRE) | Tipo de sangre |
| alergias | NVARCHAR(MAX) | Alergias conocidas |
| historia_base | NVARCHAR(MAX) | Enfermedades o cirugías previas |
| diagnostico_actual | NVARCHAR(MAX) | Estado actual del paciente |

### 🧾 PLANES_TRATAMIENTO
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| paciente_id | BIGINT (FK → PACIENTES) | Paciente |
| terapia_id | BIGINT (FK → TERAPIAS) | Tipo de terapia |
| sesiones_programadas | INT | Número de sesiones planificadas |
| duracion_programada | TIME | Duración estimada |
| protocolo | NVARCHAR(MAX) | Descripción del tratamiento |
| fecha_inicio / fin | DATE | Fechas del plan |

### 🗒️ SESIONES
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| cita_id | BIGINT (FK → CITAS) | Cita asociada |
| plan_tratamiento_id | BIGINT (FK → PLANES_TRATAMIENTO) | Plan al que pertenece |
| notas_subjetivas / objetivas | NVARCHAR(MAX) | Evaluaciones del terapeuta |
| intervencion_aplicada | NVARCHAR(MAX) | Terapias realizadas |
| evolucion_progresiva | NVARCHAR(MAX) | Seguimiento del progreso |
| terapeuta_id | BIGINT (FK → TERAPEUTAS) | Profesional responsable |
| created_at | DATETIMEOFFSET | Fecha de registro |

---

## ⚙️ 5. Inventario y Proveedores

### 🧰 RECURSOS_TERAPIA
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| nombre | NVARCHAR(100) | Nombre del material o equipo |
| descripcion | NVARCHAR(255) | Detalle |
| unidad_medida | NVARCHAR(50) | Ej: Unidad, Caja, Litro |
| stock_almacenamiento | NVARCHAR(50) | Ubicación física |

### 🏢 PROVEEDORES
| Campo | Tipo | Descripción |
|--------|------|--------------|
| proveedor_id | BIGINT (PK) | Identificador |
| nombre_empresa | NVARCHAR(150) | Nombre del proveedor |
| contacto_persona | NVARCHAR(100) | Representante |
| telefono / email | NVARCHAR(100) | Contacto |
| direccion | NVARCHAR(255) | Dirección |

### 🔗 RECURSO_PROVEEDOR (M:N)
| Campo | Tipo | Descripción |
|--------|------|--------------|
| recurso_id | BIGINT (FK → RECURSOS_TERAPIA) | Material |
| proveedor_id | BIGINT (FK → PROVEEDORES) | Proveedor |
| costo_unitario_actual | DECIMAL(10,2) | Último costo |
| fecha_ultima_compra | DATETIMEOFFSET | Última compra |

### 📦 SESIONES_RECURSOS
| Campo | Tipo | Descripción |
|--------|------|--------------|
| id | BIGINT (PK) | Identificador |
| sesion_id | BIGINT (FK → SESIONES) | Sesión asociada |
| recurso_id | BIGINT (FK → RECURSOS_TERAPIA) | Recurso usado |
| cantidad_consumida | DECIMAL(10,2) | Cantidad |
| costo_unitario | DECIMAL(10,2) | Costo histórico |
| es_generado_al | DATETIMEOFFSET | Fecha de consumo |

---

## 🧩 Relaciones Principales (Resumen)

| Relación | Tipo |
|-----------|-------|
| PACIENTES ↔ HISTORIAL_ESTATICO | 1:1 |
| PACIENTES ↔ PLANES_TRATAMIENTO | 1:N |
| PLANES_TRATAMIENTO ↔ SESIONES | 1:N |
| TERAPEUTAS ↔ TERAPEUTAS_ESPECIALIDADES ↔ ESPECIALIDADES | M:N |
| TERAPEUTAS ↔ HORARIOS_DISPONIBILIDAD | 1:N |
| TERAPEUTAS ↔ CITAS ↔ PACIENTES | N:M |
| CITAS ↔ SESIONES | 1:1 |
| SESIONES ↔ SESIONES_RECURSOS ↔ RECURSOS_TERAPIA | N:M |
| RECURSOS_TERAPIA ↔ RECURSO_PROVEEDOR ↔ PROVEEDORES | N:M |

---

## ✅ Notas Finales

- Todas las claves primarias son `BIGINT IDENTITY(1,1)`.  
- Se utiliza `DATETIMEOFFSET` para mantener trazabilidad con zona horaria.  
- Todas las FK están normalizadas y documentadas.  
- Este esquema está listo para ser mapeado a **Modelos C#** con EF Core o ADO.NET.

---

© 2025 — **FisioTrack / Clínica de Fisioterapia**
