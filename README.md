# 🚀 MANUAL MAESTRO
## 🔐 Sistema de Login y Roles — SQL + API + MAUI
### 📖 Guía Completa Paso a Paso — Versión Definitiva

> **📌 Objetivo:** Construir un sistema de seguridad informática basado en roles **desde cero**, con base de datos SQL Server, backend en .NET 9 Web API y frontend en .NET MAUI (Android, Windows).

---

## 📋 ÍNDICE DE CONTENIDOS

| # | Fase | Descripción |
|---|------|-------------|
| 0️⃣ | **PREPARACIÓN** | Instalaciones y configuración de Windows |
| 1️⃣ | **RED Y SEGURIDAD** | SQL Server, Firewall y Puertos |
| 2️⃣ | **BASE DE DATOS** | Scripts SQL, Tablas y Stored Procedures |
| 3️⃣ | **WEB API .NET 9** | Backend, Swagger y Controladores |
| 4️⃣ | **APP MAUI .NET 9** | Frontend, Android y MVVM |
| 5️⃣ | **EJECUCIÓN** | Windows, Emulador y Móvil Físico |

---

## 🛠️ FASE 0 — PREPARACIÓN DEL ENTORNO

### 🖥️ Paso 1 — Instalar Visual Studio 2022 Community

1. 📥 Descarga el instalador desde: [https://visualstudio.microsoft.com/es/vs/community/](https://visualstudio.microsoft.com/es/vs/community/)
2. ▶️ Ejecútalo. En la ventana **"Cargas de trabajo"**, marca **OBLIGATORIAMENTE** estas casillas:

   | ✅ Carga de Trabajo | 🎯 Para qué sirve |
   |---|---|
   | ☑️ **Desarrollo de ASP.NET y web** | Para la Web API |
   | ☑️ **Desarrollo de interfaz multiplataforma (.NET MAUI)** | Para la App Móvil |
   | ☑️ **Desarrollo de escritorio de .NET** | Para probar en Windows |

3. 🕐 Haz clic en **Instalar** *(puede tardar algunos minutos u horas según tu conexión)*

---

### 🗄️ Paso 2 — Instalar SQL Server y Herramientas

1. **Motor de Base de Datos:**
   - 📥 Descarga **SQL Server Developer Edition** *(gratuito)* → [Microsoft SQL Server Downloads](https://www.microsoft.com/es-es/sql-server/sql-server-downloads)
   - ⚙️ Instálalo en modo **"Básico"**

2. **Administrador Visual (SSMS):**
   - 📥 Descarga e instala **SQL Server Management Studio** → [Descargar SSMS](https://learn.microsoft.com/es-es/sql/ssms/download-sql-server-management-studio-ssms)

---

### ⚙️ Paso 3 — Configurar Windows (Modo Desarrollador)

1. Presiona `🪟 Windows` → escribe **"Configuración para desarrolladores"** → ábrelo
2. 🔘 Activa el interruptor **"Modo de desarrollador"** y confirma si te solicita permiso

---

## 🔒 FASE 1 — CONFIGURACIÓN DE RED Y SEGURIDAD

> ⚠️ **CRÍTICO:** Si omites esta fase, la App **no podrá conectarse** a la Base de Datos.

---

### 🔌 Paso 1 — Habilitar Puerto 1433 en SQL Server

1. Presiona `🪟 + R` → escribe `SQLServerManager15.msc`
   *(o busca "Administrador de configuración de SQL Server")*

2. Navega: **Configuración de red de SQL Server** → **Protocolos de MSSQLSERVER**

3. Busca **TCP/IP** en el panel derecho:
   - Si dice **"Deshabilitado"** → clic derecho → ✅ **Habilitar**

4. Haz doble clic en **TCP/IP** → pestaña **"Direcciones IP"**

5. 🔽 Baja hasta la sección **IPAll** y configura:

   | Campo | Valor |
   |---|---|
   | Puertos dinámicos TCP | *(dejar vacío)* |
   | Puerto TCP | `1433` |

6. Clic en **Aceptar** → te pedirá reiniciar el servicio

7. Ve a **Servicios de SQL Server** → clic derecho en `SQL Server (MSSQLSERVER)` → 🔄 **Reiniciar**

---

### 🛡️ Paso 2 — Configurar Firewall de Windows

> 🔓 Necesitamos abrir el **puerto 1433** (Base de datos) y el **puerto 5000** (API) para que el celular pueda comunicarse.

1. Abre **PowerShell** o **CMD** como 👑 **Administrador**
2. Copia, pega y ejecuta estos comandos:

```powershell
# 🔓 Regla para SQL Server (Puerto 1433)
netsh advfirewall firewall add rule name="SQL_SERVER_1433" dir=in action=allow protocol=TCP localport=1433

# 🔓 Regla para nuestra API Web (Puerto 5000)
netsh advfirewall firewall add rule name="API_WEB_5000" dir=in action=allow protocol=TCP localport=5000
```

---

## 🗃️ FASE 2 — BASE DE DATOS (SQL SERVER)

### 📋 Pasos Previos

1. 🖱️ Abre **SQL Server Management Studio (SSMS)**
2. 🔗 Conéctate → Server name: `localhost` o `.`
3. 📝 Haz clic en **New Query** (Nueva Consulta)
4. 📋 Copia, pega y ejecuta con `F5` el siguiente script completo:

---

### 📜 Script Completo de Base de Datos

```sql
/* ============================================================
   🗃️ SCRIPT DE BASE DE DATOS — LoginDB
   📌 Incluye: BD, Tablas, Datos, Vista y Stored Procedure
   ============================================================ */

-- ✅ 1. Crear la BD si no existe
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'LoginDB')
BEGIN
    CREATE DATABASE LoginDB;
END
GO
USE LoginDB;
GO

-- 🏷️ 2. Tabla de ROLES (Catálogo)
IF OBJECT_ID('Roles', 'U') IS NOT NULL DROP TABLE Roles;
CREATE TABLE Roles (
    RolId INT PRIMARY KEY, 
    NombreRol VARCHAR(50) NOT NULL
);
GO

-- 👤 3. Tabla de USUARIOS
IF OBJECT_ID('Usuarios', 'U') IS NOT NULL DROP TABLE Usuarios;
CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NombreUsuario VARCHAR(50) UNIQUE NOT NULL,
    Clave VARCHAR(100) NOT NULL,
    RolId INT NOT NULL,
    FOREIGN KEY (RolId) REFERENCES Roles(RolId)
);
GO

-- 📥 4. INSERTAR DATOS (Los 4 Roles y Usuarios del sistema)
INSERT INTO Roles (RolId, NombreRol) VALUES 
(1, 'Administrador'), 
(2, 'Vendedor'), 
(3, 'Almacen'), 
(4, 'Supervisor');

INSERT INTO Usuarios (NombreUsuario, Clave, RolId) VALUES 
('JUANCITO', '123456', 1), -- 👑 Tiene acceso total
('DARIEL',   '123456', 2), -- 🛒 Solo ventas
('LORENA',   '123456', 3), -- 📦 Solo almacén
('DANIELA',  '123456', 4); -- 👁️ Solo supervisor
GO

-- 👁️ 5. VISTA (Para reportes fáciles)
IF OBJECT_ID('Vista_Usuarios_Roles', 'V') IS NOT NULL DROP VIEW Vista_Usuarios_Roles;
GO
CREATE VIEW Vista_Usuarios_Roles AS
SELECT U.Id, U.NombreUsuario, U.Clave, R.NombreRol 
FROM Usuarios U 
INNER JOIN Roles R ON U.RolId = R.RolId;
GO

-- 🔐 6. STORED PROCEDURE (Seguridad de Login)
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

### 👥 Usuarios del Sistema

| 👤 Usuario | 🔑 Clave | 🏷️ Rol | 🔓 Acceso |
|---|---|---|---|
| `JUANCITO` | `123456` | 👑 Administrador | Total (todos los módulos) |
| `DARIEL` | `123456` | 🛒 Vendedor | Solo módulo de ventas |
| `LORENA` | `123456` | 📦 Almacen | Solo módulo de almacén |
| `DANIELA` | `123456` | 👁️ Supervisor | Solo módulo de supervisión |

---

## ⚙️ FASE 3 — WEB API .NET 9 (BACKEND)

> 🧠 Vamos a construir el **cerebro del sistema**.

---

### 📁 Paso 1 — Crear Proyecto desde Terminal

Abre una terminal en tu Escritorio y ejecuta los comandos **uno por uno**:

```powershell
# 📁 Crear carpeta del proyecto
mkdir ProyectoEducativoLogin
cd ProyectoEducativoLogin

# 🔧 Crear proyecto Web API
dotnet new webapi -n LoginAPI --no-https -f net9.0
cd LoginAPI

# 📦 Agregar paquetes necesarios
dotnet add package Microsoft.Data.SqlClient
dotnet add package Swashbuckle.AspNetCore
```

---

### 🔗 Paso 2 — Configurar Conexión (`appsettings.json`)

> 📝 Abre `appsettings.json` y **reemplaza su contenido** por esto:
> 
> ⚠️ **NOTA:** Usamos la IP `10.0.0.15` (o tu IP local) para simular un entorno real.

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

---

### 🧩 Paso 3 — Crear Modelos (`Models/Models.cs`)

> 📁 Crea la carpeta `Models` y dentro el archivo `Models.cs`
> 
> 💡 **Importante:** Usamos `[JsonPropertyName]` para que Android entienda el JSON correctamente.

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

---

### 🎮 Paso 4 — Crear Controlador de Auth (`Controllers/AuthController.cs`)

> 📁 Crea la carpeta `Controllers` y dentro el archivo `AuthController.cs`
> 
> 🔍 **Detalle:** Incluye `Console.WriteLine` para ver en la terminal si llegan las peticiones.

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

---

### 🚀 Paso 5 — Configurar Inicio (`Program.cs`)

> 🔄 **Reemplaza** el contenido de `Program.cs` para activar Swagger visualmente:

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // 📚 Generador de documentación interactiva

var app = builder.Build();

// ✅ Siempre activar Swagger para pruebas
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
```

---

### 🗂️ Estructura Final del Proyecto API

```
📁 LoginAPI/
├── 📁 Controllers/
│   └── 📄 AuthController.cs     ← 🎮 Maneja peticiones HTTP
├── 📁 Models/
│   └── 📄 Models.cs             ← 🧩 Clases y modelos de datos
├── 📄 appsettings.json          ← 🔗 Cadena de conexión
└── 📄 Program.cs                ← 🚀 Configuración de inicio
```

---

## 📱 FASE 4 — APP MAUI .NET 9 (FRONTEND)

---

### 📁 Paso 1 — Crear Proyecto

> 📌 Estando en la carpeta `ProyectoEducativoLogin`, ejecuta en terminal:

```powershell
# 📱 Crear proyecto MAUI
dotnet new maui -n LoginApp -f net9.0
cd LoginApp
```

---

### 🏗️ Paso 2 — Estructura de Carpetas

> Crea estas **4 carpetas** dentro de `LoginApp`:

```
📁 LoginApp/
├── 📁 Models/        ← 🧩 Clases de datos de la app
├── 📁 Services/      ← 🌐 Comunicación con la API
├── 📁 ViewModels/    ← 🧠 Lógica de presentación
└── 📁 Views/         ← 🎨 Pantallas de la app
```

---

### 🤖 Paso 3 — Configuración ANDROID *(¡CRÍTICO!)*

> ⚠️ Para que el celular permita conectarse a una IP local (HTTP no seguro), debes editar:
> 
> 📄 **Ruta:** `Platforms\Android\AndroidManifest.xml`
> 
> Agrega `android:usesCleartextTraffic="true"` dentro de la etiqueta `<application>`:

```xml
<application android:allowBackup="true" 
             android:icon="@mipmap/appicon" 
             android:supportsRtl="true" 
             android:usesCleartextTraffic="true">  <!-- ⬅️ ESTA LÍNEA ES VITAL -->
</application>
```

---

### 🧩 Paso 4 — Modelos de la App (`Models/AppModels.cs`)

> 💡 Usa `JsonPropertyName` para mapear correctamente las respuestas de la API.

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

---

### 🌐 Paso 5 — Servicio de API (`Services/ApiService.cs`)

> 🔌 Este archivo maneja **toda la comunicación** con el backend.

```csharp
using System.Net.Http.Json;
using LoginApp.Models;
using System.Text.Json;

namespace LoginApp.Services {
    public class ApiService {
        private readonly HttpClient _httpClient = new HttpClient();
        public static string BaseUrl { get; set; } = "http://localhost:5000/api/"; // 🔄 Cambia dinámicamente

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

---

### ⚙️ Paso 6 — Vista de Configuración (`Views/ConfigPage.xaml`)

> 🎛️ Permite elegir el entorno donde está corriendo la API.

**📄 ConfigPage.xaml:**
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

**📄 ConfigPage.xaml.cs:**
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

---

### 🔐 Paso 7 — Vista de Login (`Views/LoginPage.xaml`)

**📄 LoginPage.xaml.cs:**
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

---

### 🏠 Paso 8 — Menú Principal y Roles (`Views/MenuPage.xaml`)

> 🎯 Aquí se aplica la **lógica de negocio** de control de acceso por roles.

**📄 MenuPage.xaml.cs:**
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

        // 🔑 REGLA DE ORO: Admin pasa siempre. Los demás deben coincidir con su rol.
        if (_rol == "Administrador" || _rol == modulo) {
            await DisplayAlert("✅ Acceso Concedido", $"Entrando a {modulo}...", "OK");
        } else {
            await DisplayAlert("🚫 ACCESO DENEGADO", $"Eres {_rol}, no puedes entrar a {modulo}.", "Cerrar");
        }
    }
}
```

---

### 🚪 Paso 9 — Configurar Inicio (`App.xaml.cs`)

```csharp
namespace LoginApp;
public partial class App : Application {
    public App() { InitializeComponent(); }
    protected override Window CreateWindow(IActivationState? activationState) {
        // 🏁 Iniciamos siempre en la pantalla de Configuración
        return new Window(new NavigationPage(new Views.ConfigPage()));
    }
}
```

---

### 🗂️ Estructura Final del Proyecto MAUI

```
📁 LoginApp/
├── 📁 Models/
│   └── 📄 AppModels.cs          ← 🧩 LoginResponse, LoginInput
├── 📁 Services/
│   └── 📄 ApiService.cs         ← 🌐 Comunicación HTTP con la API
├── 📁 ViewModels/               ← 🧠 (Para lógica futura con MVVM)
├── 📁 Views/
│   ├── 📄 ConfigPage.xaml       ← ⚙️ Selección de entorno/IP
│   ├── 📄 LoginPage.xaml        ← 🔐 Pantalla de inicio de sesión
│   └── 📄 MenuPage.xaml         ← 🏠 Menú principal con control de roles
├── 📁 Platforms/
│   └── 📁 Android/
│       └── 📄 AndroidManifest.xml  ← 🤖 Permisos Android (cleartext)
└── 📄 App.xaml.cs               ← 🚪 Punto de entrada de la app
```

---

## ▶️ FASE 5 — MANUAL DE EJECUCIÓN

> 🙏 Para que el sistema funcione, sigue este orden **sagrado e inamovible**.

---

### 🥇 Paso 1 — Iniciar el SERVIDOR (API)

> ⚠️ **Siempre es lo primero.** La API debe estar corriendo antes de arrancar la app.

```powershell
# 📂 Navegar a la carpeta de la API
cd "C:\Users\User\Desktop\ProyectoEducativoLogin\LoginAPI"

# 🚀 Iniciar la API (acepta conexiones externas)
dotnet run --urls=http://0.0.0.0:5000
```

> 💡 *Si aparece un error de puerto ocupado, cierra otras terminales y vuelve a intentarlo.*

---

### 🥈 Paso 2 — Iniciar la APP (El Cliente)

Elige el escenario que corresponde a tu caso:

---

#### 🖥️ ESCENARIO A — En la misma PC (Windows)

```powershell
# 📂 Navegar a la carpeta de la app
cd "C:\Users\User\Desktop\ProyectoEducativoLogin\LoginApp"

# ▶️ Ejecutar en Windows
dotnet run -f net9.0-windows10.0.19041.0
```

> 📱 En la App, selecciona el botón → **"PC Local / Windows (localhost)"**

---

#### 🤖 ESCENARIO B — Emulador Android

1. 🔓 Abre **Visual Studio**
2. 🔽 Selecciona el target `net9.0-android` y tu emulador configurado
3. ▶️ Dale al botón **Play**
4. 📱 En la App, selecciona → **"Emulador Android (10.0.2.2)"**

> 💡 *Esto usa el puente de red interno de Android para conectarse al host.*

---

#### 📲 ESCENARIO C — Celular Físico (Wi-Fi)

1. 📶 Conecta tu celular al **mismo Wi-Fi** que la PC
2. 🔍 Averigua la IP de tu PC con `ipconfig` en terminal *(Ej: `192.168.1.15`)*
3. 🔓 Abre **Visual Studio** → selecciona tu dispositivo físico
4. ▶️ Dale al botón **Play**
5. 📱 En la App, selecciona el botón **"Red Wi-Fi (10.0.0.15)"**

> ⚠️ *Si falla, revisa que los comandos de Firewall de la **Fase 1** se hayan ejecutado correctamente.*

---

## 🔁 Resumen del Flujo Completo

```
👤 Usuario abre la App
       ↓
⚙️  Pantalla de Configuración → Elige IP de la API
       ↓
🔐  Pantalla de Login → Ingresa usuario y clave
       ↓
🌐  App envía POST a la API → /api/auth/login
       ↓
🗃️  API ejecuta Stored Procedure en SQL Server
       ↓
✅  Credenciales OK → Retorna Usuario + Rol
       ↓
🏠  App navega al Menú Principal
       ↓
🔑  Usuario intenta entrar a un módulo
       ↓
✅ Administrador → Acceso TOTAL
🔒 Otro rol      → Solo su módulo correspondiente
```

---

## ⚠️ Solución Rápida de Problemas

| 🚨 Error | 🔍 Causa Probable | ✅ Solución |
|---|---|---|
| `Connection refused` en la app | La API no está corriendo | Ejecuta `dotnet run --urls=http://0.0.0.0:5000` |
| `Cannot connect to SQL Server` | Puerto 1433 no abierto | Revisa la Fase 1, Paso 1 |
| La app no conecta desde el celular | Firewall bloqueando | Revisa la Fase 1, Paso 2 |
| HTTP bloqueado en Android | Falta `usesCleartextTraffic` | Revisa la Fase 4, Paso 3 |
| `Login incorrecto` aunque datos son correctos | Espacios en blanco | El SP usa `LTRIM/RTRIM` — verifica los datos en BD |

---

> ✅ **¡FIN DEL MANUAL!**
> 
> Siguiendo estos pasos en orden, el sistema funcionará correctamente en **cualquier dispositivo**. 🎉
