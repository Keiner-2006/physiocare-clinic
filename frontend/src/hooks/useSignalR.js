import { useState, useEffect, useCallback, useRef } from "react";
import { createSignalRConnection } from "@/lib/signalr";
import { getToken } from "@/services/api";

/**
 * Hook personalizado para manejar conexiones SignalR y notificaciones en tiempo real
 */
export function useSignalR() {
    const [connection, setConnection] = useState(null);
    const [isConnected, setIsConnected] = useState(false);
    const [error, setError] = useState(null);
    const connectionRef = useRef(null);

    // Conectar al hub de SignalR
    const connect = useCallback(async () => {
        try {
            const token = getToken();
            if (!token) {
                console.log("[SignalR] No hay token, no se conecta");
                return;
            }

            // Si ya hay una conexión activa, no crear otra
            if (connectionRef.current?.state === "Connected") {
                console.log("[SignalR] Ya hay una conexión activa");
                return;
            }

            const newConnection = createSignalRConnection();

            // Configurar el token JWT en la conexión
            newConnection.accessTokenFactory = () => token;

            // Eventos de conexión
            newConnection.onreconnecting((error) => {
                console.log("[SignalR] Reconectando...", error);
                setIsConnected(false);
            });

            newConnection.onreconnected((connectionId) => {
                console.log("[SignalR] Reconectado con ID:", connectionId);
                setIsConnected(true);
            });

            newConnection.onclose((error) => {
                console.log("[SignalR] Conexión cerrada", error);
                setIsConnected(false);
            });

            newConnection.on("Notificaciones", (message) => {
                console.log("[SignalR] Notificación recibida:", message);
                // Emitir evento personalizado para que los componentes puedan escucharlo
                window.dispatchEvent(new CustomEvent("signalr-notification", { detail: message }));
            });

            // Iniciar conexión
            await newConnection.start();
            console.log("[SignalR] Conectado exitosamente");

            connectionRef.current = newConnection;
            setConnection(newConnection);
            setIsConnected(true);
            setError(null);
        } catch (err) {
            console.error("[SignalR] Error al conectar:", err);
            setError(err.message);
            setIsConnected(false);
        }
    }, []);

    // Desconectar
    const disconnect = useCallback(async () => {
        if (connectionRef.current) {
            try {
                await connectionRef.current.stop();
                console.log("[SignalR] Desconectado");
            } catch (err) {
                console.error("[SignalR] Error al desconectar:", err);
            }
            connectionRef.current = null;
            setConnection(null);
            setIsConnected(false);
        }
    }, []);

    return {
        connection,
        isConnected,
        error,
        connect,
        disconnect,
    };
}

/**
 * Hook para escuchar notificaciones específicas
 */
export function useNotifications(callback) {
    useEffect(() => {
        const handler = (event) => {
            callback(event.detail);
        };

        window.addEventListener("signalr-notification", handler);
        return () => {
            window.removeEventListener("signalr-notification", handler);
        };
    }, [callback]);
}
