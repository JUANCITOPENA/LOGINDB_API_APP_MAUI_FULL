# Proyecto Educativo: Sistema de Login (SQL + API + MAUI)

Este proyecto ha sido generado para fines educativos, mostrando la integración de una base de datos SQL Server, una API REST en ASP.NET Core y una aplicación móvil/escritorio con .NET MAUI.

## 1. Base de Datos (SQL Server)
- **Archivo:** `Setup_Database.sql`
- **Instrucciones:** Ejecuta el contenido de este archivo en SQL Server Management Studio (SSMS) para crear la base de datos `LoginDB`, las tablas y la vista.
- **Consultas de prueba:**
  ```sql
  -- Listar usuarios con su rol (JOIN)
  SELECT * FROM Vista_Usuarios_Roles;
  
  -- Verificar login manualmente
  SELECT * FROM Usuarios WHERE NombreUsuario = 'admin' AND Clave = '1234';
  ```

## 2. Web API (ASP.NET Core)
- **Carpeta:** `LoginAPI`
- **Cómo ejecutar:**
  1. Abre una terminal en la carpeta `LoginAPI`.
  2. Ejecuta: `dotnet run --urls=http://localhost:5000`
- **Endpoints para probar (Postman/Browser):**
  - `GET http://localhost:5000/api/usuarios` (Lista usuarios con roles)
  - `GET http://localhost:5000/api/roles` (Lista roles)
  - `POST http://localhost:5000/api/auth/login` (Body JSON: `{"Usuario":"admin", "Clave":"1234"}`)

## 3. Aplicación MAUI (C# + XAML)
- **Carpeta:** `LoginApp`
- **Cómo ejecutar:**
  1. Abre la solución en Visual Studio.
  2. Asegúrate de que la API esté corriendo.
  3. Ejecuta el proyecto en modo "Windows Machine" o "Android Emulator".
- **Lógica principal:**
  - El usuario ingresa credenciales.
  - La app llama a la API.
  - Si es correcto, navega a `AdminPage` y muestra el Rol obtenido.
  - Muestra una lista de usuarios consumiendo la vista de la API.

## Notas de Simplicidad
- Se utilizó `Microsoft.Data.SqlClient` para consultas manuales para entender mejor el flujo de SQL.
- No se implementó cifrado de claves ni JWT para mantener el código legible para principiantes.
- Se configuró el puerto `5000` sin HTTPS para evitar problemas de certificados locales durante el aprendizaje.
