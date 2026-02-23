# MANUAL MAESTRO: SISTEMA DE LOGIN Y ROLES (SQL + API + MAUI)
## GUÍA COMPLETA PASO A PASO (VERSIÓN DEFINITIVA)

Este documento es una guía técnica exhaustiva para construir un sistema de seguridad informática basado en roles desde cero. Está diseñado para que cualquier persona, siguiendo los pasos en orden, pueda replicar el sistema sin errores.

---

## ÍNDICE DE CONTENIDOS
1.  **FASE 0: PREPARACIÓN DEL ENTORNO** (Instalaciones y Configuración de Windows)
2.  **FASE 1: CONFIGURACIÓN DE RED Y SEGURIDAD** (SQL Server y Firewall)
3.  **FASE 2: BASE DE DATOS** (Scripts SQL, Tablas y Stored Procedures)
4.  **FASE 3: WEB API .NET 9** (Backend, Swagger y Controladores)
5.  **FASE 4: APP MAUI .NET 9** (Frontend, Android y MVVM)
6.  **FASE 5: MANUAL DE EJECUCIÓN** (Windows, Emulador y Móvil Físico)

---

## FASE 0: PREPARACIÓN DEL ENTORNO

### 1. Instalar Visual Studio 2022 Community
1.  Descarga el instalador: [https://visualstudio.microsoft.com/es/vs/community/](https://visualstudio.microsoft.com/es/vs/community/)
2.  Ejecútalo. En la ventana **"Cargas de trabajo"**, marca OBLIGATORIAMENTE estas casillas:
    *   [x] **Desarrollo de ASP.NET y web** (Para la API).
    *   [x] **Desarrollo de interfaz de usuario de aplicaciones multiplataforma (.NET MAUI)** (Para la App Móvil).
    *   [x] **Desarrollo de escritorio de .NET** (Para probar en Windows).
3.  Haz clic en **Instalar** (Esto tardará unos minutos/horas dependiendo de tu internet).

### 2. Instalar SQL Server y Herramientas
1.  **Motor de Base de Datos:** Descarga **SQL Server Developer Edition** (Gratuito) desde [aquí](https://www.microsoft.com/es-es/sql-server/sql-server-downloads). Instálalo en modo "Básico".
2.  **Administrador Visual (SSMS):** Descarga e instala **SQL Server Management Studio** desde [aquí](https://learn.microsoft.com/es-es/sql/ssms/download-sql-server-management-studio-ssms).

### 3. Configurar Windows (Modo Desarrollador)
1.  Presiona la tecla `Windows`, escribe **Configuración para desarrolladores** y ábrelo.
2.  Activa el interruptor **"Modo de desarrollador"**. Confirma si te pide permiso.

---

## FASE 1: CONFIGURACIÓN DE RED Y SEGURIDAD (CRÍTICO)

Si omites esto, la App no podrá conectarse a la Base de Datos.

### 1. Habilitar Puerto 1433 en SQL Server
1.  Presiona `Windows + R`, escribe `SQLServerManager15.msc` (o busca "Administrador de configuración de SQL Server").
2.  En el menú izquierdo, ve a **Configuración de red de SQL Server** > **Protocolos de MSSQLSERVER**.
3.  A la derecha, verás **TCP/IP**. Si dice "Deshabilitado", haz clic derecho y elige **Habilitar**.
4.  Haz doble clic en **TCP/IP** y ve a la pestaña **Direcciones IP**.
5.  Baja hasta el final, a la sección **IPAll**:
    *   Borra cualquier número en "Puertos dinámicos TCP".
    *   Escribe `1433` en **Puerto TCP**.
6.  Haz clic en **Aceptar**. Te avisará que debes reiniciar.
7.  Ve a **Servicios de SQL Server** (menú izquierdo), clic derecho en `SQL Server (MSSQLSERVER)` > **Reiniciar**.

### 2. Configurar Firewall de Windows (Abrir Puertos)
Necesitamos abrir el puerto 1433 (Base de datos) y el 5000 (API) para que tu celular pueda entrar.
1.  Abre una terminal (PowerShell o CMD) como **Administrador**.
2.  Copia y pega estos comandos:

```powershell
# Regla para SQL Server
netsh advfirewall firewall add rule name="SQL_SERVER_1433" dir=in action=allow protocol=TCP localport=1433

# Regla para nuestra API Web
netsh advfirewall firewall add rule name="API_WEB_5000" dir=in action=allow protocol=TCP localport=5000
```

---

## FASE 2: BASE DE DATOS (SQL SERVER)

1.  Abre **SQL Server Management Studio (SSMS)**.
2.  Conéctate (Server name: `localhost` o `.`).
3.  Haz clic en el botón **New Query** (Nueva Consulta).
4.  Copia, pega y ejecuta (F5) este script completo:

```sql
/* SCRIPT DE BASE DE DATOS - LOGINDB */

-- 1. Crear la BD si no existe
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'LoginDB')
BEGIN
    CREATE DATABASE LoginDB;
END
GO
USE LoginDB;
GO

-- 2. Tabla de ROLES (Catálogo)
IF OBJECT_ID('Roles', 'U') IS NOT NULL DROP TABLE Roles;
CREATE TABLE Roles (
    RolId INT PRIMARY KEY, 
    NombreRol VARCHAR(50) NOT NULL
);
GO

-- 3. Tabla de USUARIOS
IF OBJECT_ID('Usuarios', 'U') IS NOT NULL DROP TABLE Usuarios;
CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NombreUsuario VARCHAR(50) UNIQUE NOT NULL,
    Clave VARCHAR(100) NOT NULL,
    RolId INT NOT NULL,
    FOREIGN KEY (RolId) REFERENCES Roles(RolId)
);
GO

-- 4. INSERTAR DATOS (Los 4 Roles y Usuarios del sistema)
INSERT INTO Roles (RolId, NombreRol) VALUES 
(1, 'Administrador'), 
(2, 'Vendedor'), 
(3, 'Almacen'), 
(4, 'Supervisor');

INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES 
('JUANCITO', '123456', 1), -- Tiene acceso total
('DARIEL',   '123456', 2), -- Solo ventas
('LORENA',   '123456', 3), -- Solo almacén
('DANIELA',  '123456', 4); -- Solo supervisor
GO

-- 5. VISTA (Para reportes fáciles)
IF OBJECT_ID('Vista_Usuarios_Roles', 'V') IS NOT NULL DROP VIEW Vista_Usuarios_Roles;
GO
CREATE VIEW Vista_Usuarios_Roles AS
SELECT U.Id, U.NombreUsuario, U.Clave, R.NombreRol 
FROM Usuarios U 
INNER JOIN Roles R ON U.RolId = R.RolId;
GO

-- 6. STORED PROCEDURE (Seguridad de Login)
-- Usa LTRIM/RTRIM para evitar errores por espacios en blanco
IF OBJECT_ID('sp_ValidarUsuario', 'P') IS NOT NULL DROP PROCEDURE sp_ValidarUsuario;
GO
CREATE PROCEDURE sp_ValidarUsuario
    @user VARCHAR(50),
    @pass VARCHAR(100)
AS
BEGIN
    SELECT U.NombreUsuario, R.NombreRol 
    FROM Usuarios U
    INNER JOIN Roles R ON U.RolId = R.RolId
    WHERE LTRIM(RTRIM(U.NombreUsuario)) = LTRIM(RTRIM(@user)) 
      AND LTRIM(RTRIM(U.Clave)) = LTRIM(RTRIM(@pass));
END
GO
```

---

## FASE 3: WEB API .NET 9 (BACKEND)

Vamos a crear el cerebro del sistema.

### 1. Crear Proyecto desde Terminal
Abre una terminal en tu Escritorio y ejecuta uno por uno:

```powershell
mkdir ProyectoEducativoLogin
cd ProyectoEducativoLogin
dotnet new webapi -n LoginAPI --no-https -f net9.0
cd LoginAPI
dotnet add package Microsoft.Data.SqlClient
dotnet add package Swashbuckle.AspNetCore
```

### 2. Configurar Conexión (`appsettings.json`)
Abre el archivo `appsettings.json` y reemplaza su contenido por esto. 
**NOTA:** Usamos la IP `10.0.0.15` (o tu IP local) para simular un entorno real.

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=10.0.0.15,1433;Database=LoginDB;User Id=JUANCITO;Password=123456;TrustServerCertificate=True;"
  }
}
```

### 3. Crear Modelos (`Models/Models.cs`)
Crea la carpeta `Models` y dentro el archivo `Models.cs`.
**Importante:** Usamos `[JsonPropertyName]` para que Android entienda el JSON.

```csharp
using System.Text.Json.Serialization;

namespace LoginAPI.Models
{
    public class Rol { public int RolId { get; set; } public string NombreRol { get; set; } = string.Empty; }
    
    public class Usuario {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public int RolId { get; set; }
    }

    public class UsuarioDetalle {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string NombreRol { get; set; } = string.Empty;
    }

    public class LoginRequest { 
        [JsonPropertyName("usuario")] public string Usuario { get; set; } = string.Empty; 
        [JsonPropertyName("clave")]   public string Clave { get; set; } = string.Empty; 
    }
}
```

### 4. Crear Controlador de Auth (`Controllers/AuthController.cs`)
Crea la carpeta `Controllers` y dentro el archivo `AuthController.cs`.
**Detalle:** Incluye `Console.WriteLine` para que veas en la terminal si llegan las peticiones.

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using LoginAPI.Models;
using System.Data;

namespace LoginAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly string _connectionString;
        public AuthController(IConfiguration config) { _connectionString = config.GetConnectionString("DefaultConnection")!; }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            Console.WriteLine($" --> INTENTO LOGIN: Usuario=[{request.Usuario}] Clave=[{request.Clave}]");
            try {
                using (SqlConnection conn = new SqlConnection(_connectionString)) {
                    SqlCommand cmd = new SqlCommand("sp_ValidarUsuario", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@user", request.Usuario.Trim());
                    cmd.Parameters.AddWithValue("@pass", request.Clave.Trim());
                    conn.Open();
                    using (var reader = cmd.ExecuteReader()) {
                        if (reader.Read()) {
                            Console.WriteLine(" --> LOGIN EXITOSO");
                            return Ok(new { Usuario = reader["NombreUsuario"], Rol = reader["NombreRol"] });
                        }
                    }
                }
                Console.WriteLine(" --> LOGIN FALLIDO (Credenciales incorrectas)");
                return Unauthorized(new { message = "Incorrecto" });
            } catch (Exception ex) {
                Console.WriteLine($" --> ERROR CRÍTICO: {ex.Message}");
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
```

### 5. Configurar Inicio (`Program.cs`)
Reemplaza el contenido de `Program.cs` para activar Swagger visualmente.

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Generador de documentación
var app = builder.Build();

// Siempre activar Swagger para pruebas
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
```

---

## FASE 4: APP MAUI .NET 9 (FRONTEND)

### 1. Crear Proyecto
En la terminal (estando en la carpeta `ProyectoEducativoLogin`):
```powershell
dotnet new maui -n LoginApp -f net9.0
cd LoginApp
```

### 2. Estructura de Carpetas
Crea estas 4 carpetas dentro de `LoginApp`:
*   `Models`
*   `Services`
*   `ViewModels`
*   `Views`

### 3. Configuración ANDROID (¡CRÍTICO!)
Para que el celular permita conectarse a una IP local (HTTP no seguro), debes editar este archivo:
**Ruta:** `Platforms\Android\AndroidManifest.xml`

Agrega `android:usesCleartextTraffic="true"` dentro de la etiqueta `<application>`:

```xml
<application android:allowBackup="true" 
             android:icon="@mipmap/appicon" 
             android:supportsRtl="true" 
             android:usesCleartextTraffic="true">  <!-- ESTA LINEA ES VITAL -->
</application>
```

### 4. Modelos de la App (`Models/AppModels.cs`)
Usa `JsonPropertyName` para mapear las minúsculas de la API.

```csharp
using System.Text.Json.Serialization;
namespace LoginApp.Models {
    public class LoginResponse { 
        [JsonPropertyName("usuario")] public string Usuario { get; set; } 
        [JsonPropertyName("rol")] public string Rol { get; set; } 
    }
    public class LoginInput { 
        [JsonPropertyName("usuario")] public string Usuario { get; set; } 
        [JsonPropertyName("clave")] public string Clave { get; set; } 
    }
}
```

### 5. Servicio de API (`Services/ApiService.cs`)
Este archivo maneja la conexión. Incluye la propiedad `PropertyNameCaseInsensitive`.

```csharp
using System.Net.Http.Json;
using LoginApp.Models;
using System.Text.Json;

namespace LoginApp.Services {
    public class ApiService {
        private readonly HttpClient _httpClient = new HttpClient();
        public static string BaseUrl { get; set; } = "http://localhost:5000/api/"; // Cambia dinámicamente

        private readonly JsonSerializerOptions _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        public async Task<LoginResponse?> LoginAsync(string usuario, string clave) {
            try {
                var data = new LoginInput { Usuario = usuario, Clave = clave };
                var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}auth/login", data);
                if (response.IsSuccessStatusCode) {
                    return await response.Content.ReadFromJsonAsync<LoginResponse>(_options);
                }
            } catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
            return null;
        }
    }
}
```

### 6. Vista de Configuración (`Views/ConfigPage.xaml`)
Permite elegir dónde está corriendo la API.

**ConfigPage.xaml:**
```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             x:Class="LoginApp.Views.ConfigPage" Title="Configuración Inicial">
    <VerticalStackLayout Spacing="20" Padding="30" VerticalOptions="Center">
        <Label Text="¿Dónde está la API?" FontSize="22" HorizontalOptions="Center" FontAttributes="Bold"/>
        
        <Button Text="Emulador Android (10.0.2.2)" Clicked="OnIpClicked" CommandParameter="http://10.0.2.2:5000/api/" BackgroundColor="#FF9800"/>
        <Button Text="PC Local / Windows (localhost)" Clicked="OnIpClicked" CommandParameter="http://localhost:5000/api/" BackgroundColor="#2196F3"/>
        <Button Text="Red Wi-Fi (10.0.0.15)" Clicked="OnIpClicked" CommandParameter="http://10.0.0.15:5000/api/" BackgroundColor="#4CAF50"/>
        
        <Label x:Name="lblStatus" Text="IP Actual: localhost" HorizontalOptions="Center"/>
        <Button Text="CONTINUAR AL LOGIN" Clicked="OnContinue" BackgroundColor="Black" TextColor="White"/>
    </VerticalStackLayout>
</ContentPage>
```

**ConfigPage.xaml.cs:**
```csharp
using LoginApp.Services;
namespace LoginApp.Views;
public partial class ConfigPage : ContentPage {
    public ConfigPage() { InitializeComponent(); }
    private void OnIpClicked(object sender, EventArgs e) {
        var btn = sender as Button;
        ApiService.BaseUrl = btn.CommandParameter.ToString();
        lblStatus.Text = "IP Seleccionada: " + ApiService.BaseUrl;
    }
    private async void OnContinue(object sender, EventArgs e) {
        await Navigation.PushAsync(new LoginPage());
    }
}
```

### 7. Vista de Login (`Views/LoginPage.xaml`)
**LoginPage.xaml.cs:**
```csharp
using LoginApp.Services;
namespace LoginApp.Views;
public partial class LoginPage : ContentPage {
    private ApiService _service = new ApiService();
    public LoginPage() { InitializeComponent(); }

    private async void OnLogin(object sender, EventArgs e) {
        var res = await _service.LoginAsync(txtUser.Text, txtPass.Text);
        if (res != null) {
            await Navigation.PushAsync(new MenuPage(res.Usuario, res.Rol));
        } else {
            await DisplayAlert("Error", "Usuario o clave incorrectos", "OK");
        }
    }
}
```

### 8. Menú Principal y Roles (`Views/MenuPage.xaml`)
Aquí aplicamos la lógica de negocio.

**MenuPage.xaml.cs:**
```csharp
namespace LoginApp.Views;
public partial class MenuPage : ContentPage {
    private string _rol;
    public MenuPage(string usuario, string rol) {
        InitializeComponent();
        _rol = rol;
        // Asume que tienes un Label llamado lblWelcome en el XAML
        Title = $"Bienvenido {usuario}"; 
    }

    private async void OnModuloClick(object sender, EventArgs e) {
        var btn = sender as Button;
        string modulo = btn.CommandParameter.ToString(); // Ej: "Vendedor"

        // REGLA DE ORO: Admin pasa siempre. Los demás deben coincidir.
        if (_rol == "Administrador" || _rol == modulo) {
            await DisplayAlert("Acceso Concedido", $"Entrando a {modulo}...", "OK");
        } else {
            await DisplayAlert("ACCESO DENEGADO", $"Eres {_rol}, no puedes entrar a {modulo}.", "Cerrar");
        }
    }
}
```

### 9. Configurar Inicio (`App.xaml.cs`)
```csharp
namespace LoginApp;
public partial class App : Application {
    public App() { InitializeComponent(); }
    protected override Window CreateWindow(IActivationState? activationState) {
        // Iniciamos siempre en la Configuración
        return new Window(new NavigationPage(new Views.ConfigPage()));
    }
}
```

---

## FASE 5: MANUAL DE EJECUCIÓN (SOLUCIÓN DE PROBLEMAS)

Para ejecutar este sistema, debes seguir este orden **SAGRADO**:

### 1. Iniciar el SERVIDOR (API)
Siempre es lo primero. Debe aceptar conexiones externas.
1.  Abre PowerShell.
2.  `cd "C:\Users\User\Desktop\ProyectoEducativoLogin\LoginAPI"`
3.  Ejecuta: `dotnet run --urls=http://0.0.0.0:5000`
    *   *Si sale error de puerto ocupado, cierra otras terminales.*

### 2. Iniciar la APP (El Cliente)

#### ESCENARIO A: En la misma PC (Windows)
1.  Abre otra terminal.
2.  `cd "C:\Users\User\Desktop\ProyectoEducativoLogin\LoginApp"`
3.  Ejecuta: `dotnet run -f net9.0-windows10.0.19041.0`
4.  En la App, elige **LOCALHOST**.

#### ESCENARIO B: Emulador Android
1.  Abre Visual Studio.
2.  Selecciona `net9.0-android` y tu emulador. Dale al botón Play.
3.  En la App, elige **EMULADOR ANDROID (10.0.2.2)**.
    *   *Esto usa el puente de red interno de Android.*

#### ESCENARIO C: Celular Físico (Wi-Fi)
1.  Conecta tu celular al mismo Wi-Fi que la PC.
2.  Averigua la IP de tu PC (`ipconfig` en terminal). Supongamos `192.168.1.15`.
3.  En Visual Studio, selecciona tu dispositivo físico.
4.  Dale al botón Play.
5.  En la App, pulsa el botón **10.0.0.15** (o escribe tu IP real si programaste un campo de texto).
    *   *Si falla, revisa que el comando de Firewall de la Fase 1 se haya ejecutado.*

---

**FIN DEL MANUAL.** Siguiendo estos pasos, el sistema funcionará en cualquier dispositivo.
