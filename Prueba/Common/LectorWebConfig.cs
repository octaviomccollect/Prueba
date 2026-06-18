using System.Xml.Linq;

namespace Prueba.Common
{
    public class LectorWebConfig
    {
        /**
         * Proposito es la lectura del XMl para sacar nuestra MiConexionDB
         */

        public XElement Lector() {
            // Buscamos el documento
            string rutaWebConfig = Path.Combine(AppContext.BaseDirectory, "Web.config");

            // Busca en la raíz 
            if (!File.Exists(rutaWebConfig))
            {
                rutaWebConfig = Path.Combine(Directory.GetCurrentDirectory(), "Web.config");
            }

            if (!File.Exists(rutaWebConfig))
            {
                throw new FileNotFoundException("No se pudo encontrar el archivo Web.config en el directorio de la aplicación.");
            }

            // Cargamos el XML
            var doc = XDocument.Load(rutaWebConfig);

            // Buscamos la etiqueta <add> que tenga el nombre "MiConexionDB"
            XElement? nodoConexion = doc.Descendants("add")
                .FirstOrDefault(x => (string)x.Attribute("name") == "MiConexionDB");

            if (nodoConexion == null)
            {
                throw new Exception("No se encontró una conexión llamada 'MiConexionDB' dentro del web.config.");
            }

            return nodoConexion;
        }

    }
}
