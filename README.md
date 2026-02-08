Prueba Técnica – Mapa Interactivo
Aplicación web desarrollada como prueba técnica.  
Incluye registro, inicio de sesión y una página con un mapa interactivo donde el usuario puede crear y mover marcadores.

🛠 Tecnologías
- ASP.NET Core MVC
- Autenticación por Cookies
- Sesiones (Session)
- JavaScript
- OpenStreetMap + Leaflet
- HTML / CSS
- Bootstrap

✨ Funcionalidades
- Registro de usuarios
- Inicio y cierre de sesión
- Acceso protegido al mapa ([Authorize])
- Mapa interactivo con marcadores arrastrables
- Persistencia de marcadores usando sesión
- Middleware global para manejo de excepciones

🔐 Seguridad
- Autenticación mediante Cookies
- Contraseñas almacenadas como hash
- Uso de ViewModels para evitar exponer modelos internos
- Validaciones en formularios
- Protección de rutas mediante [Authorize]

💾 Persistencia
No se utiliza base de datos.  
Los usuarios se almacenan en memoria y los marcadores del mapa se guardan en sesión, por lo que existen únicamente durante la ejecución o hasta cerrar sesión.

▶️ Ejecución
1. Clonar el repositorio
2. Abrir el proyecto en Visual Studio
3. Ejecutar la aplicación
4. La ruta inicial es:
   /Auth/Register

📌 Notas
Este proyecto fue desarrollado con fines de evaluación técnica, priorizando claridad del flujo, separación de responsabilidades y buenas prácticas básicas de seguridad.

