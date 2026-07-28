import { Outlet } from "react-router-dom";
import PacienteSidebar from "@/components/paciente/PacienteSidebar";
import Header from "@/components/Header";

/**
 * Layout personalizado para pacientes
 * Diseño moderno con sidebar oscuro y contenido claro
 */
export default function PacienteAppLayout() {
  return (
    <div className="flex min-h-screen" style={{ background: '#f1f5f9' }}>
      <PacienteSidebar />
      <div className="ml-64 flex-1 flex flex-col min-h-screen">
        <Header />
        <main className="flex-1 p-6 lg:p-8">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
