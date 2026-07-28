import React, { useState } from 'react';
import './landing.css';
import '../styles/theme.css';
import LoginWidget from './LoginWidget.jsx';
import { Heart, Users, Calendar, ClipboardList, Activity, Shield, Clock, FileText } from 'lucide-react';
import { SideNav } from './SideNav.jsx';
import './SideNavLayout.css';

// Healthcare-focused landing page
export function Landing() {
  const [loginInfo, setLoginInfo] = useState(null);

  const onLogin = (info) => {
    setLoginInfo(info);
  };

  const onLogout = () => setLoginInfo(null);
  const services = [
    {
      icon: <Users size={24} />,
      title: 'Gestión de Pacientes',
      description: 'Registro completo de información clínica, historial médico y datos de contacto.'
    },
    {
      icon: <Calendar size={24} />,
      title: 'Agenda Inteligente',
      description: 'Programación de citas con disponibilidad en tiempo real y recordatorios.'
    },
    {
      icon: <ClipboardList size={24} />,
      title: 'Planes de Tratamiento',
      description: 'Creación y seguimiento de planes terapéuticos personalizados.'
    },
    {
      icon: <Activity size={24} />,
      title: 'Seguimiento de Sesiones',
      description: 'Registro detallado de cada sesión con evolución del paciente.'
    },
    {
      icon: <FileText size={24} />,
      title: 'Documentación Clínica',
      description: 'Gestión de documentos, fórmulas y órdenes médicas digitales.'
    },
    {
      icon: <Shield size={24} />,
      title: 'Seguridad y Privacidad',
      description: 'Datos protegidos con estándares de seguridad médica.'
    }
  ];

  const stats = [
    { number: '1,200+', label: 'Pacientes Atendidos' },
    { number: '8,500+', label: 'Citas Programadas' },
    { number: '95%', label: 'Satisfacción' },
    { number: '24/7', label: 'Disponibilidad' }
  ];

  return (
    <div className="ft-landing-root">
      {/* Header */}
      <header className="ft-landing-header" aria-label="Header">
        <div className="brand">
          <Heart size={28} className="brand-icon-svg" />
          PhysioCare
        </div>
        {!loginInfo ? (
          <nav className="header-nav">
            <a href="#servicios">Servicios</a>
            <a href="#beneficios">Beneficios</a>
            <span className="login-widget-wrapper">
              <LoginWidget onLogin={onLogin} />
            </span>
          </nav>
        ) : (
          <nav className="header-nav">
            <button className="logout-btn" onClick={onLogout}>Cerrar Sesión</button>
          </nav>
        )}
      </header>

      {loginInfo ? (
        <div className="ft-landing-layout" style={{ display: 'flex', minHeight: 'calc(100vh - 73px)' }}>
          <SideNav role={loginInfo.role} onLogout={onLogout} />
          <main className="ft-landing-main" style={{ padding: '2rem 24px', width: '100%' }}>
            <div className="dashboard-welcome">
              <h1>Bienvenido a tu panel</h1>
              <p>Selecciona una opción en el menú lateral para gestionar tu clínica.</p>
            </div>
          </main>
        </div>
      ) : (
        <main className="ft-public-landing">
          {/* Hero Section */}
          <section className="hero-section">
            <div className="hero-content">
              <span className="hero-badge">La nueva era de la gestión clínica</span>
              <h1>
                Eleva el nivel de tu clínica de <span>Fisioterapia</span>
              </h1>
              <p>
                PhysioCare es la plataforma integral que digitaliza, automatiza y optimiza cada aspecto de tu centro de rehabilitación. Más tiempo para tus pacientes, menos tiempo en papeleo.
              </p>
              <div className="hero-actions">
                <button className="cta-primary" onClick={() => document.querySelector('.login-widget-wrapper button, .login-icon')?.click()}>
                  Comenzar Ahora
                  <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
                    <path d="M5 12h14M12 5l7 7-7 7" />
                  </svg>
                </button>
                <a href="#servicios" className="cta-secondary">Descubrir Funciones</a>
              </div>
            </div>
            <div className="hero-visual">
              <div className="glass-card mockup-card">
                <div className="mockup-header">
                  <div className="mockup-dots"><span></span><span></span><span></span></div>
                </div>
                <div className="mockup-body">
                  <div className="mockup-line w-3/4"></div>
                  <div className="mockup-line w-full"></div>
                  <div className="mockup-line w-5/6"></div>
                  <div className="mockup-chart"></div>
                  <div className="mockup-stats">
                    <div className="m-stat pulse"></div>
                    <div className="m-stat pulse delay-1"></div>
                    <div className="m-stat pulse delay-2"></div>
                  </div>
                </div>
              </div>

              <div className="floating-card c-1">
                <Calendar size={20} className="text-primary" />
                <span>Cita Confirmada</span>
              </div>
              <div className="floating-card c-2">
                <Activity size={20} className="text-secondary" />
                <span>Evolución +15%</span>
              </div>
            </div>
          </section>

          {/* Stats Bar */}
          <section className="stats-section">
            <div className="stats-container">
              {stats.map((stat, index) => (
                <div key={index} className="stat-card">
                  <h3 className="stat-number">{stat.number}</h3>
                  <p className="stat-label">{stat.label}</p>
                </div>
              ))}
            </div>
          </section>

          {/* Services Section */}
          <section id="servicios" className="services-section">
            <div className="section-header">
              <h2>Herramientas diseñadas para el éxito</h2>
              <p>Todo lo que necesitas para gestionar citas, pacientes y evolución clínica en un ecosistema intuitivo y moderno.</p>
            </div>
            <div className="services-grid">
              {services.map((service, index) => (
                <div key={index} className="service-card-modern">
                  <div className="service-icon-wrapper">{service.icon}</div>
                  <h3 className="service-title-modern">{service.title}</h3>
                  <p className="service-desc-modern">{service.description}</p>
                </div>
              ))}
            </div>
          </section>

          {/* About / Features Section */}
          <section id="beneficios" className="features-section">
            <div className="features-grid-modern">
              <div className="features-content">
                <h2>Crecimiento asegurado para tu clínica</h2>
                <p>
                  Olvídate de las agendas de papel y los historiales médicos perdidos. PhysioCare centraliza tu información y blinda tus datos bajo los más estrictos estándares de seguridad y privacidad clínica.
                </p>
                <ul className="feature-list">
                  <li>
                    <Heart className="check-icon" size={20} />
                    <span>Mejora la retención de pacientes con automatizaciones.</span>
                  </li>
                  <li>
                    <Clock className="check-icon" size={20} />
                    <span>Ahorra hasta 10 horas semanales en tareas administrativas.</span>
                  </li>
                  <li>
                    <Shield className="check-icon" size={20} />
                    <span>Privacidad garantizada bajo cumplimiento de normativas.</span>
                  </li>
                </ul>
              </div>
              <div className="features-visual">
                <div className="visual-circle"></div>
                <div className="visual-circle-2"></div>
                <div className="floating-element el-1">
                  <div className="fe-icon"><Users size={24} /></div>
                  <div className="fe-text">
                    <strong>+250</strong>
                    <span>Pacientes Activos</span>
                  </div>
                </div>
                <div className="floating-element el-2">
                  <div className="fe-icon"><ClipboardList size={24} /></div>
                  <div className="fe-text">
                    <strong>100%</strong>
                    <span>Historias Digitales</span>
                  </div>
                </div>
              </div>
            </div>
          </section>

          {/* CTA Banner */}
          <section className="cta-banner">
            <div className="cta-banner-content">
              <h2>¿Listo para transformar tu práctica profesional?</h2>
              <p>Únete a la nueva generación de fisioterapeutas que ya optimizan su tiempo hoy mismo.</p>
              <button className="cta-primary dark" onClick={() => document.querySelector('.login-widget-wrapper button, .login-icon')?.click()}>
                Iniciar tu Prueba
              </button>
            </div>
          </section>

          {/* Footer */}
          <footer className="footer-modern">
            <div className="footer-content">
              <div className="footer-brand">
                <Heart size={24} className="brand-icon-svg" />
                <span>PhysioCare</span>
              </div>
              <p className="footer-text">Innovando el cuidado y la rehabilitación. Desarrollado con 💙 para los fisioterapeutas del futuro.</p>
            </div>
            <div className="footer-bottom">
              <p>© {new Date().getFullYear()} PhysioCare. Todos los derechos reservados.</p>
            </div>
          </footer>
        </main>
      )}
    </div>
  );
}

export default Landing;
