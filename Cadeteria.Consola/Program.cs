using Cadeteria.Dominio;
using Cadeteria.AccesoADatos;
using System;
using System.Collections.Generic;
using ClaseCadeteria = Cadeteria.Dominio.Cadeteria;

namespace Cadeteria.Consola
{
    public class Program
    {
        private static ClaseCadeteria cadeteria; //solo declaro aca porque despues en ejecucion, saltea esta linea si esta inicializada
        /*use program y main debido a que el compiler tenia problemas de top level statements con las funcionas q no estaban encapsuladas, o sea todas en versiones anteriores de este codigo. tambien hice private static a cadeteria para q las funciones dentro de main puedan acceder. si cadeteria esta en main, las funciones externas no tienen scope*/
        static void Main(string[] args)
        {
            cadeteria = obtenerCadeteria();
            int bandera = 1;
            while (bandera == 1)
            {
                Console.WriteLine($"---Seleccione una de las siguientes opciones:---\n1.Dar de alta un pedido. \n2.Asignar pedido. \n3.Cambiar estado del pedido. \n4.Reasignar pedido a otro cadete.");
                int opcion = parsearEntrada();
                switch (opcion)
                {
                    case 1:
                        Pedido pedido = crearPedido();
                        crearCliente(pedido);
                        var linea = getLineasDatosPedido(pedido);
                        cadeteria.agregarPedido(linea);
                        break;
                    case 2:
                        Console.WriteLine("De la siguiente lista, elija el ID del pedido que desea asignar");
                        mostrarPedidos();
                        int idPedidoElegido = elegirOpcionPorConsola("Ingrese el ID:");
                        Console.WriteLine($"De la siguiente lista, elija el ID del Cadete al que desea asignar el pedido {idPedidoElegido}");
                        mostrarCadetes(0); //muestro solo el listado de cadetes
                        int idCadeteElegido = elegirOpcionPorConsola("Ingrese el ID:");
                        asignarPedido(idPedidoElegido, idCadeteElegido);
                        mostrarCadetes(1);
                        break;
                    case 3:
                        Console.WriteLine("De la siguiente lista, elija el ID del pedido que desea cambiar de estado");
                        mostrarPedidos();
                        int idPedidoACambiar = elegirOpcionPorConsola("Ingrese el ID:");
                        int nuevoEstado = elegirOpcionPorConsola($"Seleccione una de las siguientes opciones para cambiar de estado el pedido: \n1.Entregado\n2.Cancelado");
                        cambiarEstado(nuevoEstado, idPedidoACambiar);
                        break;
                    case 4:
                        Console.WriteLine("De la siguiente lista, elija el ID del pedido que desea asignar");
                        mostrarPedidos();
                        int idPedidoAReasingar = elegirOpcionPorConsola("Ingrese el ID:");
                        Console.WriteLine($"De la siguiente lista, elija el ID del cadete al que reasignara el pedido");
                        mostrarCadetes(0); //muestro solo el listado de cadetes
                        int idCadeteAReasignar = elegirOpcionPorConsola("Ingrese el ID del cadete al que asignara el pedido:");
                        removerPedido(idPedidoAReasingar);
                        asignarPedido(idPedidoAReasingar, idCadeteAReasignar);
                        break;
                }
                bandera = elegirOpcionPorConsola("Desea realizar otra operacion ?\n1. SI\n2. NO");
            }

            Console.WriteLine($"Se hicieron {cadeteria.contarPedidos()} pedidos y se entregaron {cadeteria.contarPedidosEntregados()}.\nEl promedio de envios por cadete es de {cadeteria.promedioDeEnvios()}.");
            cadeteria.contarPedidosPorCadete();
        }

        static int parsearEntrada()
        {
            string? entrada = Console.ReadLine();
            int.TryParse(entrada, out int entradaParseada);
            return entradaParseada;
        }

        static Pedido crearPedido()
        {
            Console.WriteLine("Ingrese los datos del pedido:");
            Console.WriteLine("Numero del pedido:");
            int idPedido = parsearEntrada();
            Console.WriteLine("Observacion:");
            string? observacionPedido = Console.ReadLine();
            Pedido pedido = new Pedido(idPedido, observacionPedido, EstadoPedido.PendienteDeEntrega);
            Console.WriteLine("Pedido creado con exito.");
            return pedido;
        }

        static void crearCliente(Pedido pedido)
        {
            Console.WriteLine("Ingrese los datos del cliente:");
            Console.WriteLine("Nombre:");
            string? nombreCliente = Console.ReadLine();
            Console.WriteLine("Direccion:");
            string? direccionCliente = Console.ReadLine();
            Console.WriteLine("Telefono:");
            string? telefonoCliente = Console.ReadLine();
            Console.WriteLine("Datos de referencia del domicilio");
            string? datosReferenciasDireccionCliente = Console.ReadLine();
            pedido.crearCliente(nombreCliente, telefonoCliente, direccionCliente, datosReferenciasDireccionCliente);
        }

        static int elegirOpcionPorConsola(string texto)
        {
            Console.WriteLine(texto);
            return parsearEntrada();
        }

        static void asignarPedido(int idPedido, int idCadete)
        {
            //si un cadete ya tiene el pedido, no puede asignarse a otro cadete, debe elegir la opcion reasignar
            //si el pedido esta entregado o pendiente no puede asignarse
            int indexPedido = cadeteria.GetIndexPedido(idPedido);
            int indexCadete = cadeteria.GetIndexCadete(idCadete);
            if (indexCadete != -1 && indexPedido != -1)
            {
                if (cadeteria.isCadeteVacio(indexPedido) && cadeteria.GetEstadoPedido(indexPedido) == "PendienteDeEntrega")
                {
                    cadeteria.asignarPedido(indexPedido, indexCadete);
                    Console.WriteLine($"Pedido {idPedido} asignado al cadete {idCadete}");
                }
                else Console.WriteLine("El pedido ya pertence a otro cadete o ya no esta pendiente de entrega");
            }
            else
            {
                Console.WriteLine("IDs incorrectos");
            }
        }

        static void cambiarEstado(int nuevoEstado, int idPedido)
        {
            int indice = cadeteria.GetIndexPedido(idPedido);
            if (cadeteria.GetEstadoPedido(indice) == "PendienteDeEntrega")
            {
                switch (nuevoEstado)
                {
                    case 1:
                        if (!cadeteria.isCadeteVacio(indice)) cadeteria.CambiarEstado(indice, "Entregado");
                        else Console.WriteLine("El pedido no tiene un cadete asignado, no puede ser entregado");
                        break;
                    case 2:
                        cadeteria.CambiarEstado(indice, "Cancelado");
                        cadeteria.removerPedido(indice);
                        //cambiamos el estado del pedido y luego removemos el pedido del listadocadete, pero sin sacarlo del listado original
                        //en esta version borramos al cadete del pedido
                        break;
                }
                Console.WriteLine("Pedido cambiado con exito");
            }
            else Console.WriteLine("El pedido ya fue cancelado o entregado, no es posible cambiar su estado.");
        }

        static void removerPedido(int idPedido)
        {
            int indexPedido = cadeteria.GetIndexPedido(idPedido);
            if (indexPedido >= 0) //si findex no encuentra un valor devuelve -1
            {
                cadeteria.removerPedido(indexPedido);
            }
            //remover pedido en esta version no quita el pedido de listadoPedidos del cadete, como ahora listadoPedidos esta en cadeteria y hay una referencia a cadete en Pedido, borro esa referencia
        }

        static Cadeteria.Dominio.Cadeteria obtenerCadeteria()
        {
            int opcion = elegirOpcionPorConsola($"---Bienvenido a gestion de pedidos---\nSeleccione la fuente de donde cargara los datos:\n1. Archivos CSV. \n2. Archivos Json.");
            ClaseCadeteria cadeteria;
            if (opcion == 1)
            {
                manejoDeCsv manejoDeCsv = new manejoDeCsv();
                List<string[]> filasCsvCadetes = manejoDeCsv.GetArchivo("cadetes.csv");
                List<string[]> filasCsvPedidos = manejoDeCsv.GetArchivo("pedidos.csv");
                cadeteria = manejoDeCsv.GetCadeteria("cadeteria.csv");
                cadeteria.GetCadetesCSV(filasCsvCadetes);
                cadeteria.GetPedidosCSV(filasCsvPedidos);
            }
            else
            {
                manejoDeJSON<ClaseCadeteria> manejoDeJSON = new manejoDeJSON<ClaseCadeteria>();
                cadeteria = manejoDeJSON.GetCadeteria();
                cadeteria.GetCadetesJSON();
                cadeteria.GetPedidosJSON();
            }
            return cadeteria;
        }
        static string[] getLineasDatosPedido(Pedido pedido)
        {
            string[] lineaPedido = pedido.GetDatosPedido();
            string[] lineaCliente = pedido.verDatosClientes();
            return lineaPedido.Concat(lineaCliente).ToArray();
        }

        static void mostrarPedidos()
        {
            var lineasPedidos = cadeteria.GetDatosPedidos();
            foreach (var pedido in lineasPedidos)
            {
                Console.WriteLine($"--- Pedido ID: {pedido[0]} ---");
                Console.WriteLine($"Observación: {pedido[1]}");
                Console.WriteLine($"Estado: {pedido[2]}");
                Console.WriteLine("-------------------------\n");
            }
        }

        static void mostrarCadetes(int bandera)
        {
            var lineasCadetes = cadeteria.GetDatosCadetes();
            foreach (var cadete in lineasCadetes)
            {
                Console.WriteLine($"--- Cadete ID: {cadete[0]} ---");
                Console.WriteLine($"Nombre: {cadete[1]}");
                Console.WriteLine("-------------------------\n");
                if (bandera == 1)
                {
                    int.TryParse(cadete[0], out int id);
                    var lineasPedidos = cadeteria.GetPedidosDelCadete(id);
                    foreach (var pedido in lineasPedidos)
                    {
                        Console.WriteLine($"--- Pedido ID: {pedido[0]} ---");
                        Console.WriteLine($"Observación: {pedido[1]}");
                        Console.WriteLine($"Estado: {pedido[2]}");
                        Console.WriteLine("-------------------------\n");
                    }
                }
            }
        }
    }
}