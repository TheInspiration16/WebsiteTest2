using NUnit.Framework;
using WebsiteTest2.Services;
using System.IO;
using System.Collections.Generic;

namespace WebsiteTest2.Tests
{
    [TestFixture]
    public class DataBackupTests
    {
        [Test]
        public void ExportarAJson_GeneraArchivoJsonValido()
        {
            // 1. Arrange (Preparación):
            var dataBackup = new DataBackup();
            var dataEjemplo = new List<string> { "Dato1", "Dato2", "Dato3" };
            var filePath = "testdata.json";

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // 2. Act (Acción):
            dataBackup.ExportarAJson(dataEjemplo, filePath);

            
            // Verifica que el archivo existe.
            Assert.That(File.Exists(filePath), Is.True, "El archivo JSON debería haber sido creado.");

            string jsonContent = File.ReadAllText(filePath);

            // Verifica que el contenido del archivo no esté vacío.
            Assert.That(jsonContent, Is.Not.Empty, "El archivo JSON no debe estar vacío.");

            // Verifica que el contenido del JSON contenga un dato de prueba específico.
            Assert.That(jsonContent, Does.Contain("Dato1"), "El contenido del JSON debe contener el dato de prueba.");

            // Limpieza: Elimina el archivo de prueba.
            File.Delete(filePath);
        }
    }
}

