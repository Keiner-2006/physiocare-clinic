import { X, Bell } from "lucide-react";

export default function AlertBanner({ alerts = [], onDismiss }) {
    if (alerts.length === 0) return null;

    return (
        <div className="fixed top-4 right-4 z-50 flex flex-col gap-2 max-w-sm">
            {alerts.map((alert) => (
                <div
                    key={alert.id}
                    className="flex items-start gap-3 rounded-lg bg-indigo-600 px-4 py-3 text-white shadow-lg animate-fade-in"
                >
                    <Bell className="h-4 w-4 mt-0.5 shrink-0" />
                    <p className="flex-1 text-sm">{alert.texto}</p>
                    <button
                        onClick={() => onDismiss?.(alert.id)}
                        className="shrink-0 hover:text-indigo-200 transition-colors"
                    >
                        <X className="h-4 w-4" />
                    </button>
                </div>
            ))}
        </div>
    );
}
