import { Activity, Plus, TrendingUp, CheckCircle, Clock } from 'lucide-react';

export default function EspecialidadesStats({
  totalEspecialidades = 0,
  activos = 0,
  onCreateClick = () => { }
}) {
  const inactivos = totalEspecialidades - activos;
  const porcentajeActivos = totalEspecialidades > 0
    ? Math.round((activos / totalEspecialidades) * 100)
    : 0;

  const stats = [
    {
      label: 'Total',
      value: totalEspecialidades,
      icon: Activity,
      color: '#0d9488',
      bg: 'rgba(13,148,136,0.08)',
      trend: '+2 este mes'
    },
    {
      label: 'Activas',
      value: activos,
      icon: CheckCircle,
      color: '#10b981',
      bg: 'rgba(16,185,129,0.08)',
      trend: `${porcentajeActivos}%`
    },
    {
      label: 'Inactivas',
      value: inactivos,
      icon: Clock,
      color: '#64748b',
      bg: 'rgba(100,116,139,0.08)',
      trend: 'No activas'
    }
  ];

  return (
    <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
      {stats.map((stat, index) => {
        const Icon = stat.icon;
        return (
          <div
            key={index}
            className="bg-white rounded-2xl shadow-sm border border-slate-100 overflow-hidden group hover:shadow-md transition-all"
          >
            <div className="flex items-center gap-4 p-5">
              <div
                className="h-12 w-12 rounded-xl flex items-center justify-center flex-shrink-0 shadow-sm"
                style={{ background: stat.bg }}
              >
                <Icon size={22} style={{ color: stat.color }} />
              </div>
              <div className="flex-1">
                <p className="text-sm font-medium text-slate-500">{stat.label}</p>
                <div className="flex items-baseline gap-2">
                  <p className="text-3xl font-extrabold text-slate-800">{stat.value}</p>
                  <span
                    className="text-xs font-medium px-2 py-0.5 rounded-full"
                    style={{ background: stat.bg, color: stat.color }}
                  >
                    {stat.trend}
                  </span>
                </div>
              </div>
            </div>
          </div>
        );
      })}
    </div>
  );
}
