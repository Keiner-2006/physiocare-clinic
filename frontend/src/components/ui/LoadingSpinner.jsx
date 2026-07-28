export default function LoadingSpinner({ message = "Cargando..." }) {
    return (
        <div className="flex flex-col items-center justify-center py-16 gap-3">
            <div className="h-10 w-10 animate-spin rounded-full border-4 border-indigo-200 border-t-indigo-600" />
            <p className="text-sm text-gray-500">{message}</p>
        </div>
    );
}
