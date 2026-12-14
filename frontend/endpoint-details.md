GET /api/models/{modelId}/files: Obtiene la lista consolidada de archivos a revisar para un modelo específico. Debe incluir tanto los archivos específicos del modelo como los archivos transversales (por ejemplo, AGENTS.md). Para evitar duplicidades y mantener una estructura clara, las reglas modulares, skills y comandos (por ejemplo, en la carpeta .claude/) se retornan agrupadas jerárquicamente o mediante una propiedad de categoría/tipo, garantizando que cada entrada sea única y no se duplique entre configuraciones generales y específicas.

POST /api/models/{modelId}/files: Registra un nuevo archivo a la lista de verificación de un modelo determinado.

PUT /api/models/{modelId}/files/{fileId}: Actualiza los detalles (propósito, ruta, clasificación) de un archivo registrado previamente.
