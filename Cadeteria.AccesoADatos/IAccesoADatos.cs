using System;
using System.Collections.Generic;

namespace Cadeteria.AccesoADatos
{
    public interface IaccesoADatos<T>
    {
        //T es el tipo de dato que sera especificado por la clase que la implemente
        T GetArchivo(string nombreArchivo);
    }
}

/* esto esta mal pero es un ejemplo de como tenia pensado hacerlo antes de entender del todo las interfaces
string nombreRutaDirectorio = "C:/Users/ASUS/Desktop/Facultad/Taller-de-lenguajes-2/tp1/tl2-tp1-2025-lautaro36/CSV/";
        //string[] lineas = [];
        List<string[]> lineasCSV = new List<string[]>();
        if (!File.Exists(nombreRutaDirectorio + nombreArchivo))
        {
            Console.WriteLine("El directorio no existe");
            return lineasCSV;
        }
        try
        {
            // en estas lineas comentadas tengo mi duda, para el de CSV deberia usar:
            // lineas = File.ReadAllLines(nombreRutaDirectorio + nombreArchivo);
            // foreach (var linea in lineas)
            // {
            //     string[] campo = linea.Split(","); // Dividir la línea por el separador (la coma)
            //     lineasCSV.Add(campo); //agrego cada campo a la lista de filas
            // }
            // pero para la clase de JSON, deberia usar 
            // string jsonString = File.ReadAllText(archivoRuta);
            // return JsonSerializer.Deserialize<List<Productos>>(jsonString);
            // como crees que deberia resolverlo ? podria dejar en el try una funcion que debera ser declarada dentro de cada class ?
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Error de E/S al leer el archivo: {ex.Message}");
            return new List<string[]>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ocurrió un error inesperado: {ex.Message}");
            return new List<string[]>();
        }
        return lineasCSV;
    
*/