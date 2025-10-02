using Dapper;
using Microsoft.Data.SqlClient;
using Scriban;
using Serilog;
using System.Data;
using System.IO;
using WebsiteTest2.Models;
using WebsiteTest2.Repositories;
using WebsiteTest2.Repository;
using WebsiteTest2.Services;
using static Azure.Core.HttpHeader;

Log.Logger = new LoggerConfiguration()
    .WriteTo.File("log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("El generador de paginas web ha iniciado");
    var connectionString = "Server=(localdb)\\MSSQLLocalDb;Database=website1";

    //////////////////////// para la pagina de los youtubers //////////////////////////////

    var youtuberRepository = new YoutuberRepository(connectionString);

    var youtubers = youtuberRepository.GetYoutubers();

    var youtuberContent = File.ReadAllText("Templates\\Youtubers.html");
    var youtuberTemplate = Template.Parse(youtuberContent);
    var youtuberModel = new { youtubers = youtubers };
    var youtuberResult = youtuberTemplate.Render(youtuberModel);

    //////////////////////// para la pagina de los pasatiempos ////////////////////////////

    var pasatiemposRepository = new PasatiempoRepository(connectionString);

    var pasatiempos = pasatiemposRepository.GetPasatiempos();
    var pasatiempoContent = File.ReadAllText("Templates\\Pasatiempos1.html");
    var pasatiempoTemplate = Template.Parse(pasatiempoContent);
    var pasatiempoModel = new { pasatiempos = pasatiempos };
    var pasatiempoResult = pasatiempoTemplate.Render(pasatiempoModel);

    //////////////////////para la pagina de los Anime ////////////////////////////////
    var animesSeriesRepository = new AnimesSeriesRepository(connectionString);
    var animesSeries = animesSeriesRepository.GetAnimesSeries();
    var animesSeriesContent = File.ReadAllText("Templates\\Animes.html");
    var animesSeriesTemplate = Template.Parse(animesSeriesContent);
    var animesSeriesModel = new { animesSeries = animesSeries };
    var animesSeriesResult = animesSeriesTemplate.Render(animesSeriesModel);

    /////////////////////////para la pagina de Sobre mi ////////////////////////////////

    var usuarioRepository = new UsuarioRepository(connectionString);
    var usuario = usuarioRepository.GetUsuarios().FirstOrDefault();

    var genealogiaRepository = new GenealogiaRepository(connectionString);
    var genealogias = genealogiaRepository.GetGenealogias();

    var sobreMiContent = File.ReadAllText("Templates\\Sobremi.html");
    var sobreMiTemplate = Template.Parse(sobreMiContent);
    var sobreMiModel = new { usuario = usuario, genealogias = genealogias };
    var sobreMiResult = sobreMiTemplate.Render(sobreMiModel);

    //////////////////// para contactos /////////////////////////////////

    var contactoContent = File.ReadAllText("Templates\\Contacto.html");

    ///////////////////////// para escribir el backup en json ///////////////////////


    var dataExporter = new DataBackup();

    try
    {
        dataExporter.ExportarAJson(youtubers, "Data\\youtubers.json");
        dataExporter.ExportarAJson(animesSeries, "Data\\animes.json");
        dataExporter.ExportarAJson(genealogias, "Data\\genealogias.json");
        dataExporter.ExportarAJson(usuario, "Data\\genealogias.json");
        dataExporter.ExportarAJson(pasatiempos, "Data\\pasatiempos.json");

    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al escribir los archivos Json: {ex.Message}");

    }



    try
    {
        File.WriteAllText("Pages\\HTML\\contacto.html", contactoContent);
        File.WriteAllText("Pages\\HTML\\sobremi.html", sobreMiResult);
        File.WriteAllText("Pages\\HTML\\youtubers.html", youtuberResult);
        File.WriteAllText("Pages\\HTML\\pasatiempos.html", pasatiempoResult);
        File.WriteAllText("Pages\\HTML\\animes.html", animesSeriesResult);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al escribir los archivos HTML: {ex.Message}");
        Log.Error(ex, "Error Stored in log: Error al escribir los archivos");
    }



    Console.WriteLine("Archivos HTML y json generados correctamente.");
}
catch (Exception ex)
{
    Log.Fatal(ex, "El Programa ha terminado inesperadamente");
}
finally
{
    Log.CloseAndFlush();
}



