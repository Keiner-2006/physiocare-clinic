export default function StatCard({ label, value, icon: Icon, color = "indigo", trend }) {
    const colors = {
        indigo: "bg-indigo-50 text-indigo-600 border-indigo-100",
        emerald: "bg-emerald-50 text-emerald-600 border-emerald-100",
        blue: "bg-blue-50 text-blue-600 border-blue-100",
        amber: "bg-amber-50 text-amber-600 border-amber-100",
        rose: "bg-rose-50 text-rose-600 border-rose-100",
    };

    return (
        <div className="rounded-xl border border-gray-100 bg-white p-5 shadow-sm hover:shadow-md transition-shadow">
            <div className="flex items-center justify-between">
                <div>
                    <p className="text-sm text-gray-500 font-medium">{label}</p>
                    <p className="mt-1 text-3xl font-bold text-gray-800">{value}</p>
                    {trend && <p className="mt-1 text-xs text-gray-400">{trend}</p>}
                </div>
                {Icon && (
                    <div className={`flex h-12 w-12 items-center justify-center rounded-xl border ${colors[color] || colors.indigo}`}>
                        <Icon className="h-6 w-6" />
                    </div>
                )}
            </div>
        </div>
    );
}
