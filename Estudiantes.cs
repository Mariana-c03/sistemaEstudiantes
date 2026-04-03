namespace SistemaEstudiantes
{
    public class Estudiante
    {
        public int Codigo { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Direccion { get; set; }
        public string Celular { get; set; }
        public string Email { get; set; }

        // Cada estudiante tiene su propia lista enlazada de materias
        public ListaMaterias Materias { get; private set; }

        public Estudiante(int codigo, string nombre, string apellido,
                          string direccion, string celular, string email)
        {
            Codigo = codigo;
            Nombre = nombre;
            Apellido = apellido;
            Direccion = direccion;
            Celular = celular;
            Email = email;
            Materias = new ListaMaterias();
        }

        public override string ToString()
        {
            return $"  Código: {Codigo}\n" +
                   $"  Nombre: {Nombre} {Apellido}\n" +
                   $"  Dirección: {Direccion}\n" +
                   $"  Celular: {Celular}\n" +
                   $"  Email: {Email}\n" +
                   $"  Materias: {Materias.Cantidad}";
        }
    }

    public class NodoEstudiante
    {
        public Estudiante Dato { get; set; }
        public NodoEstudiante Siguiente { get; set; }

        public NodoEstudiante(Estudiante estudiante)
        {
            Dato = estudiante;
            Siguiente = null;
        }
    }

    public class ListaEstudiantes
    {
        private NodoEstudiante cabeza;
        private int cantidad;
        private int siguienteCodigo; // Código autoincremental, empieza en 1000

        public ListaEstudiantes()
        {
            cabeza = null;
            cantidad = 0;
            siguienteCodigo = 1;
        }

        public int Cantidad => cantidad;

        /// Genera el siguiente código autoincremental.
        private int GenerarCodigo() => siguienteCodigo++;

        /// Agrega un nuevo estudiante al final de la lista.
        public Estudiante Agregar(string nombre, string apellido,
                                  string direccion, string celular, string email)
        {
            Estudiante nuevo = new Estudiante(GenerarCodigo(), nombre, apellido,
                                                 direccion, celular, email);
            NodoEstudiante nodo = new NodoEstudiante(nuevo);

            if (cabeza == null)
            {
                cabeza = nodo;
            }
            else
            {
                NodoEstudiante temp = cabeza;
                while (temp.Siguiente != null)
                    temp = temp.Siguiente;
                temp.Siguiente = nodo;
            }
            cantidad++;
            return nuevo;
        }

        /// Busca un estudiante por código. Retorna null si no existe.
        public Estudiante BuscarPorCodigo(int codigo)
        {
            NodoEstudiante actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato.Codigo == codigo)
                    return actual.Dato;
                actual = actual.Siguiente;
            }
            return null;
        }

        /// Elimina un estudiante por código. Retorna false si no existe.
        public bool Eliminar(int codigo)
        {
            if (cabeza == null) return false;

            if (cabeza.Dato.Codigo == codigo)
            {
                cabeza = cabeza.Siguiente;
                cantidad--;
                return true;
            }

            NodoEstudiante anterior = cabeza;
            NodoEstudiante actual = cabeza.Siguiente;
            while (actual != null)
            {
                if (actual.Dato.Codigo == codigo)
                {
                    anterior.Siguiente = actual.Siguiente;
                    cantidad--;
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            return false;
        }

        /// Recorre e imprime todos los estudiantes.
        public void Listar()
        {
            if (cabeza == null)
            {
                Console.WriteLine("  (No hay estudiantes registrados)");
                return;
            }
            NodoEstudiante actual = cabeza;
            int i = 1;
            while (actual != null)
            {
                Console.WriteLine($"\n[{i}]");
                Console.WriteLine(actual.Dato);
                actual = actual.Siguiente;
                i++;
            }
        }
    }
}