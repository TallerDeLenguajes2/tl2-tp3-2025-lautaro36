using System.Text.RegularExpressions;
using Cadeteria.AccesoADatos;

namespace Cadeteria.Dominio
{
    public class Cadeteria
    {
        private string nombre;
        private string telefono;
        private List<Cadete> listadoCadetes = new List<Cadete>();
        private List<Pedido> listadoPedidos = new List<Pedido>();

        public string Nombre { get => nombre; set => nombre = value; }
        public string Telefono { get => telefono; set => telefono = value; }//los hago propiedas para que el serializer pueda acceder
        public Cadeteria() { }
        public Cadeteria(string nombre, string telefono)
        {
            this.Nombre = nombre;
            this.Telefono = telefono;
        }
        public void GetCadetesJSON()
        { // renombro para evitar el error variable 'manejoDeJSON' no se puede usar con argumentos de tipoCS0307
            var manejoDeJSON = new manejoDeJSON<List<Cadete>>();
            listadoCadetes = manejoDeJSON.GetArchivo("cadetes.json");
        }
        public void GetPedidosJSON()
        {
            var manejoDeJSON = new manejoDeJSON<List<Pedido>>();
            listadoPedidos = manejoDeJSON.GetArchivo("pedidos.json");
        }
        public void GetCadetesCSV(List<string[]> filas)
        {
            foreach (var campo in filas)
            {
                int.TryParse(campo[0], out int id);
                listadoCadetes.Add(new Cadete(id, campo[1], campo[2], campo[3]));
            }
        }
        /*los metodos getcadetes y getpedidos deberian estar en manejo de csv, poruqe las logicas para mapear esos datos son
        simples, preferia sacrificar el SRP a cambio de esa comodidad, pero se me dificulto mucho el trabajar con los genericos.
        tenia que cumplir con el getarchivo de la interfaz, entonces debia manejar genericos segun el archivo pedido. etc etc, me
        rendi y volvi a dejarlo aca.
        tambien tuve el problema de que si creaba por fuera el listado, o sea en la clase manejo de csv, la relacion dejaba de ser composicion, entonces debia usar una nueva interfaz para crear las listas y luego delegarle esa tarea a una instancia de la clase implementadora, pero tambien me daba problemas con los genericos, tambien me rendi*/
        public void GetPedidosCSV(List<string[]> filas)
        {
            foreach (var campo in filas)
            {
                agregarPedido(campo);
            }
        }
        public List<string[]> GetDatosCadetes()
        {
            List<string[]> listadoDatosCadetes = new List<string[]>();
            foreach (var cadete in listadoCadetes)
            {
                listadoDatosCadetes.Add(cadete.GetDatosCadete());
                /*string[] datosPedido;
                var pedidosDelCadete = GetPedidosDelCadete(cadete);
                foreach (var pedido in pedidosDelCadete)
                {
                    datosPedido = pedido.mostrarPedido();
                }
                string[] lineaDatos = datosCadete.Concat(datosPedido).ToArray;
                listadoDatosCadetes.Add(lineaDatos); es mas conveniente desde root usar mostrarCadetes y mostrarPedidos si quiero mostrar los pedidos de cada cadete. intentar hacer esa logica aca es mas engorroso y no hay beneficio. ademas el metodo tendria mas de una responsabilidad*/
            }
            return listadoDatosCadetes;
        }
        public int GetIndexCadete(int id)
        {
            return listadoCadetes.FindIndex(cadete => cadete.Id == id);
        }
        public void asignarPedido(int indexPedido, int indexCadete)
        {
            listadoPedidos[indexPedido].asignarCadete(listadoCadetes[indexCadete]);
        }
        /*public int buscarCadetePorPedido(Pedido pedidoBuscado)
        {
            return listadoCadetes.FindIndex(cadete => cadete.ListadoPedidos.Contains(pedidoBuscado));
            find busca en el listado de cadetes el indice del cadete cuyo listadopedidos contiene a pedidobuscado
            no uso codigo defensivo para el caso en que no encontrase el pedido cancelado, porque esto
            solo se ejecutara luego de cancelar un pedido
        ya no necesito esta funcion ahora que la referencia al cadete esta en el pedido
         }*/
        public double promedioDeEnvios()
        {
            return listadoPedidos.Count() / listadoCadetes.Count;
        }
        public int contarPedidos()
        {
            return listadoPedidos.Count();
        }
        public List<int> contarPedidosPorCadete()
        {
            List<int> listadoDeTotales = new List<int>();
            foreach (var cadete in listadoCadetes)
            {
                listadoDeTotales.Add(GetPedidosDelCadete(cadete.Id).Count());
            }
            return listadoDeTotales;
        }
        public int contarPedidosEntregados()
        {
            return listadoPedidos.Count(pedido => pedido.EstadoPedido == EstadoPedido.Entregado);
        }
        public List<string[]> GetDatosPedidos() //anteriormente mostrarPedidos 
        {
            var listadoDatosPedidos = new List<string[]>();
            foreach (var pedido in listadoPedidos)
            {
                listadoDatosPedidos.Add(pedido.GetDatosPedido());
            }
            return listadoDatosPedidos;
        } //puro interfaz, se modifica este metodo
        public void agregarPedido(string[] campo)
        {
            int.TryParse(campo[0], out int id);
            Pedido pedido = new Pedido(id, campo[1], EstadoPedido.PendienteDeEntrega);
            pedido.crearCliente(campo[3], campo[4], campo[5], campo[6]);
            listadoPedidos.Add(pedido); //usa la misma logica que GetPedidosCSV porque tiene que construir el pedido a partir del string[]. voy a reemplazar esa logica por esta funcion
        }
        public string GetEstadoPedido(int indexPedido)
        {
            return listadoPedidos[indexPedido].GetEstadoPedido();
        }
        public void CambiarEstado(int indice, string estado)
        {
            listadoPedidos[indice].cambiarEstado(estado);
        }
        public void removerPedido(int indice)
        {
            listadoPedidos[indice].removerCadete();
        }
        public bool isCadeteVacio(int indexPedido)
        {
            return listadoPedidos[indexPedido].Cadete == null;
        }
        public List<string[]> GetPedidosDelCadete(int idCadete) //antes recibia un Cadete y devolvia un list<Pedido>
        {
            Cadete? cadeteBuscado = listadoCadetes.Find(cadete => cadete.Id == idCadete);
            var listadoPedidosDelCadete = listadoPedidos.Where(pedido => pedido.Cadete == cadeteBuscado).ToList();
            var arrayPedidosDelCadete = new List<string[]>();
            foreach (var pedido in listadoPedidosDelCadete)
            {
                arrayPedidosDelCadete.Add(pedido.GetDatosPedido());
            }
            return arrayPedidosDelCadete;
            //del listado de pedidos filtro los que tienen asignado al cadete del parametro. where devuelve un <T>, entonces uso tolist
        }
        public int jornalACobrar(int id)
        {
            var pedidosDelCadete = GetPedidosDelCadete(id);
            return 500 * pedidosDelCadete.Count(pedido => pedido.Contains("Entregado"));
        }
        public int GetIndexPedido(int id)
        {
            return listadoPedidos.FindIndex(pedido => pedido.Id == id);
        }
    }

    public class Cadete
    {
        private int id;
        private string nombre;
        private string direccion;
        private string telefono;
        public Cadete() { } //serializer usa el constructor vacío y luego setea las propiedades
        public Cadete(int id, string nombre, string direccion, string telefono)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Direccion = direccion;
            this.Telefono = telefono;
        }
        public string[] GetDatosCadete()
        {
            // Console.WriteLine($"--- Cadete ID: {Id} ---");
            // Console.WriteLine($"Nombre: {Nombre}"); puro UI
            string idString = id.ToString();
            return [idString, nombre];
        }
        /*public void agregarPediodo(List<Pedido> listadoPedidos, Pedido pedido)
        {
            listadoPedidos.Add(pedido);
            esta funcion ya no es necesaria ahora que la referencia a cadete esta en pedido
        }*/
        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string Telefono { get => telefono; set => telefono = value; } //los agrego para el serializer, sin esto no puede mapear
    }

    public class Pedido
    {
        private int id;
        private string observacion;
        private Cliente cliente;
        private Cadete cadete;
        private EstadoPedido estadoPedido;

        public Pedido() { } //serializer usa el constructor vacío y luego setea las propiedades
        public Pedido(int id, string observacion, EstadoPedido estado)
        {
            this.Id = id;
            this.Observacion = observacion;
            this.estadoPedido = estado;
        }

        public void crearCliente(string nombre, string telefono, string direccion, string datosReferenciasDireccion)
        {
            this.Cliente = new Cliente(nombre, telefono, direccion, datosReferenciasDireccion);
        }
        public string verDireccionCliente()
        {
            // Console.WriteLine($"La direccion del cliente es: {Cliente.Direccion}"); UI
            return cliente.Direccion;
        }
        public string[] verDatosClientes()
        {
            // Console.WriteLine($"Nombre: {Cliente.Nombre}\nTelefono: {Cliente.Telefono} \nReferencias de la direccion: {Cliente.DatosReferenciasDireccion}"); UI
            return [cliente.Nombre, cliente.Telefono, cliente.Direccion, cliente.DatosReferenciasDireccion];
        }
        public string[] GetDatosPedido() //anteriormente mostrarPedido, es mas correcto el nuevo termino
        {
            // Console.WriteLine($"--- Pedido ID: {Id} ---");
            // Console.WriteLine($"Observación: {Observacion}");
            // Console.WriteLine($"Estado: {estadoPedido}");
            // Console.WriteLine("-------------------------\n"); UI
            string idString = id.ToString();
            string estadoPedidoString = estadoPedido.ToString();
            return [idString, observacion, estadoPedidoString];
        }
        public void asignarCadete(Cadete cadete) //no pude resolver este metodo ->>>
        //no deberia recibir un tipo de dato no primitivo. si le paso un id o index no puedo filtrar porque no tengo la lista de cadetes aca. si le paso un string[] con los datos del cadete y lo construyo aca no seria el mismo de la lista. tampoco puedo delegarle esta operacion a cadeteria porque estaria viendo mas alla de lo q le corresponde.
        {
            this.cadete = cadete;
        }
        public void removerCadete()
        {
            cadete = null;
        }
        public void cambiarEstado(string estado)
        {
            estadoPedido = (EstadoPedido)Enum.Parse(typeof(EstadoPedido), estado); //convierto el string a enum
        }
        public string GetEstadoPedido()
        {
            return estadoPedido.ToString();
        }
        public int Id { get => id; set => id = value; }
        public EstadoPedido EstadoPedido { get => estadoPedido; set => estadoPedido = value; }
        public Cadete Cadete { get => cadete; set => cadete = value; }
        public string Observacion { get => observacion; set => observacion = value; }
        public Cliente Cliente { get => cliente; set => cliente = value; }
    }
    public class Cliente
    {
        private string nombre;
        private string telefono;
        private string direccion;
        private string datosReferenciasDireccion;

        public Cliente(string nombre, string telefono, string direccion, string datosReferenciasDireccion)
        {
            this.Nombre = nombre;
            this.Telefono = telefono;
            this.Direccion = direccion;
            this.DatosReferenciasDireccion = datosReferenciasDireccion;
        }

        public string Nombre { get => nombre; set => nombre = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string DatosReferenciasDireccion { get => datosReferenciasDireccion; set => datosReferenciasDireccion = value; }
    }

    public enum EstadoPedido
    {
        PendienteDeEntrega,
        Entregado,
        Cancelado
    }

}
