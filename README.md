# Generador de Sitio Web Estático
### Proyecto de Demostración con C# y Base de Datos

Este proyecto genera un sitio web estático partiendo de una base de datos relacional creada en clase utilizanddo SQL Server  LocalDB. 
Las páginas HTML son generadas usando el motor de templating Scriban, y los datos de respaldo son exportados a sus respectivs archivos Json.

## Requisitos Previos

 tener instalado:
* **.NET SDK** (versión 8.0 o superior)
* **SQL Server LocalDB**

## Configuración de la Base de Datos

1.  Abre SQL Server Management Studio (SSMS) o Visual Studio.
2.  Crea una base de datos usando el script de **`website1`**. que ya tiene todos los datos necesarios para correr la pagina
3.  Asegúrate de que la cadena de conexión en el archivo `Program.cs` tenga la direccion a la base de datos correcta. La cadena de conexión usada es:
    `"Server=(localdb)\\MSSQLLocalDb;Database=website1"`


## Ejecución del Programa

Para generar el sitio web:
1.  Abre la solución en Visual Studio.
2.  Ejecuta el programa presionando el boton `iniciar`.
3.  El programa se conectará a la base de datos, generará los archivos HTML usando scriban y los archivos de respaldo JSON en las carpetas `Pages/HTML` y `Data` mediante las funciones **`File.ReadAllText`** y **`File.WriteAllText`**
4.  Si ocurre algún error durante la ejecución, el programa lo registrara en un archivo llamado `log(con la fecha de creacion).txt` en el directorio de salida del proyecto (`bin/Debug/net8.0`).

## Navegación de la pagina

si el programa se ejecuta con exito, los archivos HTML generados se encuentran en la carpeta `Pages/HTML`. Puedes abrirlos directamente en tu navegador web y asi poder ver el sitio completo.

* `sobremi.html`
* `youtubers.html`
* `pasatiempos.html`
* `animes.html`
* `contacto.html`

---

## Pruebas Unitarias

Para ejecutar la prueba unitaria creada
* En el solution explorer abre el proyecto `WebsiteTest2.Tests.`
* abre el archivo `UnitTest1.cs`
*ejecutalo presionando el boton iniciar
