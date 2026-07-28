import { Inbox } from "lucide-react";

export default function EmptyState({
    title = "Sin resultados",
    description = "No hay datos para mostrar.",
    icon: IconProp
}) {
    // Use provided icon or default to Inbox
    const Icon = IconProp || Inbox;

    return (
        <div className="flex flex-col items-center justify-center py-16 gap-3 text-center">
            <div className="flex h-16 w-16 items-center justify-center rounded-full bg-gray-100">
                <Icon className="h-8 w-8 text-gray-400" />
            </div>
            <h3 className="text-base font-semibold text-gray-700">{title}</h3>
            <p className="text-sm text-gray-500 max-w-xs">{description}</p>
        </div>
    );
}
