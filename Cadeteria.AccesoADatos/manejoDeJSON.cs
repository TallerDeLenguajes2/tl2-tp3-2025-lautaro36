using System.Text.Json; //tuve un error con los enum de la clase pedido, agrego este using necesario para convertir esos enum
using System.Text.Json.Serialization;

namespace Cadeteria.AccesoADatos
{
    public class manejoDeJSON<T> : IaccesoADatos<T> //ahora la clase de implementacion tambien es generica para que la clase sepa qué tipo de objeto debe construir, sin saberlo de antemano.
    {
        private string nombreRutaDirectorio = "C:/Users/ASUS/Desktop/Facultad/Taller-de-lenguajes-2/tp1/tl2-tp1-2025-lautaro36/JSON/";
        public T GetArchivo(string nombreArchivo)
        {
            var rutaCompleta = nombreRutaDirectorio + nombreArchivo;
            if (!File.Exists(rutaCompleta))
            {
                Console.WriteLine("El directorio no existe");
                // Devuelve el valor predeterminado de T (probablemente 'null' para tipos de referencia)
                return default(T);
            }
            try
            {
                var options = new JsonSerializerOptions // opciones de serialización/deserialización
                {
                    Converters = { new JsonStringEnumConverter() } //el conversor para manejar enums como strings
                };

                string jsonString = File.ReadAllText(rutaCompleta);
                // El serializador usa el tipo T (que sera definido al instanciar la clase) para saber a qué mapear el JSON
                return JsonSerializer.Deserialize<T>(jsonString, options); //paso las opciones al deserialize
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Error de formato JSON: Revise si el archivo coincide con la clase C#. {ex.Message}");
                return default(T);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de acceso a archivo: {ex.Message}");
                return default(T);
            }
        }
        public T GetCadeteria()
        {
            return GetArchivo("cadeteria.json");
        }
    }
}