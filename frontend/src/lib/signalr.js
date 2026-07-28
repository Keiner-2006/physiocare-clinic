import { HubConnectionBuilder, LogLevel } from "@microsoft/signalr";

const BASE_URL = import.meta.env.VITE_API_BASE_URL || "https://fisiotrack-api.onrender.com";

export function createSignalRConnection() {
    return new HubConnectionBuilder()
        .withUrl(`${BASE_URL}/Hub/NotificacionesHub`)
        .withAutomaticReconnect()
        .configureLogging(LogLevel.Information)
        .build();
}
