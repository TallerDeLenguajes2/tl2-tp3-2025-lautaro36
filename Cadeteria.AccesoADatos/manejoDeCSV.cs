using System;
using System.Collections.Generic;
using ClaseCadeteria = Cadeteria.Dominio.Cadeteria; // estaba teniendio error 'Cadeteria' es espacio de nombres pero se usa como tipoCS0118, para evitarlo uso un alias aplicable solo a este namespace

namespace Cadeteria.AccesoADatos
{
    public class manejoDeCsv : IaccesoADatos<List<string[]>>//especifico el tipo de dato que reemplaza al generico del contrato de la interfaz
    {
        private string nombreRutaDirectorio = "C:/Users/ASUS/Desktop/Facultad/Taller-de-lenguajes-2/tp1/tl2-tp1-2025-lautaro36/CSV/";
        //Lee un archivo CSV de forma manual y devuelve una lista de arrays de strings, donde cada array representa una fila
        public List<string[]> GetArchivo(string nombreArchivo) // tambien se especifica en el metodo (si es que el metodo trabajaba con el tipo generico de la interfaz)
        {
            var rutaCompleta = nombreRutaDirectorio + nombreArchivo;
            List<string[]> lineasCSV = new List<string[]>();
            if (!File.Exists(rutaCompleta))
            {
                Console.WriteLine("El directorio no existe");
                return lineasCSV;
            }
            try
            {
                string[] lineas = File.ReadAllLines(rutaCompleta);
                foreach (var linea in lineas)
                {
                    string[] fila = linea.Split(","); // Dividir la línea por el separador (la coma)
                    lineasCSV.Add(fila); //agrego cada fila a la lista de filas
                }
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
        }
        public ClaseCadeteria GetCadeteria(string nombreArchivo)
        {
            var filas = GetArchivo(nombreArchivo);
            return new ClaseCadeteria(filas[0][0], filas[0][1]);
        }
    }

    /*        public void enviarPedidoACsv(string linea)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter($"{nombreRutaDirectorio}pedidos.csv", true))
                        {
                            sw.WriteLine(linea);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"An error occurred with StreamWriter: {ex.Message}");
                    }
                }*/
}