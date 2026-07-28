/**
 * Servicio para subir archivos a Cloudinary
 * Configuración: Upload preset "18ypp8" (unsigned)
 */

const CLOUD_NAME = import.meta.env.VITE_CLOUDINARY_CLOUD_NAME || 'djhukuqnc';
const UPLOAD_PRESET = import.meta.env.VITE_CLOUDINARY_UPLOAD_PRESET || 'en18ypp8';

const CLOUDINARY_URL = `https://api.cloudinary.com/v1_1/${CLOUD_NAME}/auto/upload`;

/**
 * Sube un archivo a Cloudinary
 * @param {File} file - El archivo a subir
 * @param {Object} options - Opciones adicionales
 * @param {string} options.folder - Carpeta en Cloudinary (ej: 'fisiotrack/documentos')
 * @returns {Promise<{url: string, publicId: string, secureUrl: string}>}
 */
export const cloudinaryService = {
    /**
     * Subir imagen a Cloudinary
     */
    uploadImage: async (file, options = {}) => {
        return uploadToCloudinary(file, {
            ...options,
            resourceType: 'image'
        });
    },

    /**
     * Subir PDF o documento a Cloudinary
     */
    uploadDocument: async (file, options = {}) => {
        return uploadToCloudinary(file, {
            ...options,
            resourceType: 'raw'
        });
    },

    /**
     * Subir cualquier archivo (auto-detecta el tipo)
     */
    uploadFile: async (file, options = {}) => {
        return uploadToCloudinary(file, options);
    }
};

/**
 * Función interna para subir a Cloudinary
 */
async function uploadToCloudinary(file, options = {}) {
    const { folder = 'fisiotrack', resourceType = 'auto' } = options;

    const formData = new FormData();
    formData.append('file', file);
    formData.append('upload_preset', UPLOAD_PRESET);
    formData.append('folder', folder);

    // Para PDFs usar resource_type: raw
    const url = `https://api.cloudinary.com/v1_1/${CLOUD_NAME}/${resourceType}/upload`;

    try {
        const response = await fetch(url, {
            method: 'POST',
            body: formData
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.error?.message || 'Error al subir archivo a Cloudinary');
        }

        const data = await response.json();

        return {
            url: data.url,
            publicId: data.public_id,
            secureUrl: data.secure_url,
            format: data.format,
            width: data.width,
            height: data.height,
            bytes: data.bytes,
            originalFilename: data.original_filename
        };
    } catch (error) {
        console.error('Cloudinary upload error:', error);
        throw error;
    }
}

export default cloudinaryService;
