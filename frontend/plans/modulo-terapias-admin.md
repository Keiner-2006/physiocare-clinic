# Plan de Implementación: Módulo de Gestión de Terapias

## 📋 Resumen del Módulo

Este módulo permitirá al **Administrador** gestionar el catálogo de terapias disponibles en la clínica.

---

## 1. Backend - Endpoints Existentes

### 1.1 TiposTerapia (Solo Admin)
| Método | Endpoint | Autorización |
|--------|----------|--------------|
| GET | `/api/TiposTerapia` | Público |
| POST | `/api/TiposTerapia` | Admin (Rol 1) |
| PUT | `/api/TiposTerapia/{id}` | Admin (Rol 1) |

**DTOs:**
```csharp
// Create/Update
public class CreateTipoTerapiaDto {
    public string NombreTerapia { get; set; }
    public string Descripcion { get; set; }
    public TimeSpan Duracion_Estandar { get; set; }
    public string Materiales_Fijos { get; set; }
}

// Response
public class TipoTerapiaDto {
    public int Id { get; set; }
    public string NombreTerapia { get; set; }
    public string Descripcion { get; set; }
    public TimeSpan Duracion_Estandar { get; set; }
    public string Materiales_Fijos { get; set; }
}
```

### 1.2 Especialidades (Fisioterapeuta)
| Método | Endpoint | Autorización |
|--------|----------|--------------|
| GET | `/api/Especialidades` | Público |
| POST | `/api/Especialidades` | Fisio (Rol 2) |

---

## 2. Frontend - Implementación

### 2.1 Servicio (terapiasService.js)
```javascript
export const terapiasService = {
    getAll: () => apiJson("/api/TiposTerapia"),
    create: (data) => apiJson("/api/TiposTerapia", { method: "POST", body: data }),
    update: (id, data) => apiJson(`/api/TiposTerapia/${id}`, { method: "PUT", body: data }),
};
```

### 2.2 Página TerapiasPage.jsx
- Lista de terapias con búsqueda
- Modal para crear/editar
- Diseño indigo/purple (igual que RecursosPage)
- Solo accesible para Admin

---

## 3. Sidebar
Nueva opción: `/app/terapias` (solo Admin)

---

## 4. Estado: ✅ Listo para implementar

El backend ya está configurado. Solo falta el frontend.
