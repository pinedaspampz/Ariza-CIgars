# # Sistema de Gestión - Ariza Cigars

Aplicación de escritorio desarrollada en **C# (Windows Forms)** y **SQL Server** para la administración y gestión operativa de **Ariza Cigars** (usuarios, clientes, vitolas y pedidos).

* **Fabricio Josue Torrez (`@fabriciojosue14`):** Desarrollo completo del Módulo de Gestión de Vitolas (interfaz, CRUD, validaciones y consultas SQL).

---

##  Requisitos Previos

Antes de instalar y ejecutar el sistema, asegúrate de contar con las siguientes herramientas:

* **Visual Studio 2022** (o superior) con la carga de trabajo de *Desarrollo de escritorio de .NET*.
* **SQL Server** (Express, Developer o Standard) y **SQL Server Management Studio (SSMS)**.
* **.NET** (según la versión configurada en la solución).

---

##  Configuración de la Base de Datos

1. Abre **SQL Server Management Studio (SSMS)** e inicia sesión en tu instancia local.
2. Crea una nueva base de datos llamada **`ArizaCigars`** (o ejecuta directamente el script si ya incluye la creación).
3. Abre el archivo de script **`.sql`** incluido en este repositorio y ejecútalo (`F5`) para generar la estructura de tablas, procedimientos almacenados, vistas y registros iniciales necesarios para el funcionamiento del sistema.

---

##  Configuración de la Cadena de Conexión

Para conectar la aplicación con tu servidor local de SQL Server:

1. Abre la solución en **Visual Studio**.
2. En el **Explorador de soluciones**, dirígete al archivo **`Clasesb/Clases/ClaseConexion.cs`**.
3. Ubica la variable `cadenaConexion` (líneas 11-12) y reemplaza `localhost` por el **nombre de tu servidor en SQL Server** (por ejemplo: `.\SQLEXPRESS`, `TU-PC\SQLEXPRESS` o `.`):

```csharp
private readonly string cadenaConexion =
    "Server=NombredelServidorR;Database=ArizaCigars;Trusted_Connection=True;TrustServerCertificate=True;";
```

*(Nota: Si utilizas autenticación de SQL Server con usuario y contraseña en lugar de autenticación de Windows, ajusta los parámetros `User Id` y `Password` según corresponda).*

---

##  Instalación y Ejecución

1. Clona este repositorio o descarga el código fuente en tu equipo:
   ```bash
   git clone <URL_DEL_REPOSITORIO>
   ```
2. Haz doble clic sobre el archivo de solución **`.sln`** para abrir el proyecto en Visual Studio.
3. Restaura los paquetes NuGet si Visual Studio lo solicita y compila la solución (**`Ctrl + Shift + B`**) para verificar que no existan errores.
4. Asegúrate de que el proyecto principal (con el formulario de `Login`) esté establecido como **Proyecto de inicio**.
5. Presiona **`F5`** o haz clic en **Iniciar** para ejecutar el sistema.
