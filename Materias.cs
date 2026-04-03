namespace SistemaEstudiantes
{
        public class Materia
    {
        public string Nombre { get; set; }
        public double Nota { get; set; }
 
        public Materia(string nombre, double nota)
        {
            Nombre = nombre;
            Nota = nota;
        }
 
        public override string ToString()
        {
            return $"  Materia: {Nombre,-20} | Nota: {Nota:F1}";
        }
    }
 
    public class NodoMateria
    {
        public Materia Dato { get; set; }
        public NodoMateria Siguiente { get; set; }
 
        public NodoMateria(Materia materia)
        {
            Dato = materia;
            Siguiente = null;
        }
    }
 
    public class ListaMaterias
    {
        private NodoMateria cabeza;
        private int cantidad;
 
        public ListaMaterias()
        {
            cabeza = null;
            cantidad = 0;
        }
 
        public int Cantidad => cantidad;
 
        /// Agrega una materia al final. Retorna false si ya existe (evita duplicados).
        public bool Agregar(Materia materia)
        {
            NodoMateria actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato.Nombre.ToLower() == materia.Nombre.ToLower())
                    return false; // materia duplicada
                actual = actual.Siguiente;
            }
 
            NodoMateria nuevo = new NodoMateria(materia);
            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                NodoMateria temp = cabeza;
                while (temp.Siguiente != null)
                    temp = temp.Siguiente;
                temp.Siguiente = nuevo;
            }
            cantidad++;
            return true;
        }
 
        /// Busca una materia por nombre. Retorna null si no existe.
        public Materia Buscar(string nombre)
        {
            NodoMateria actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato.Nombre.ToLower() == nombre.ToLower())
                    return actual.Dato;
                actual = actual.Siguiente;
            }
            return null;
        }
 
        /// Modifica la nota de una materia. Retorna false si no existe.
        public bool ModificarNota(string nombre, double nuevaNota)
        {
            NodoMateria actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato.Nombre.ToLower() == nombre.ToLower())
                {
                    actual.Dato.Nota = nuevaNota;
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }
 
        /// Elimina una materia por nombre. Retorna false si no existe.
        public bool Eliminar(string nombre)
        {
            if (cabeza == null) return false;
 
            if (cabeza.Dato.Nombre.ToLower() == nombre.ToLower())
            {
                cabeza = cabeza.Siguiente;
                cantidad--;
                return true;
            }
 
            NodoMateria anterior = cabeza;
            NodoMateria actual = cabeza.Siguiente;
            while (actual != null)
            {
                if (actual.Dato.Nombre.ToLower() == nombre.ToLower())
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
 
        /// Recorre e imprime todas las materias.
        public void Listar()
        {
            if (cabeza == null)
            {
                Console.WriteLine("  (No tiene materias registradas)");
                return;
            }
            NodoMateria actual = cabeza;
            int i = 1;
            while (actual != null)
            {
                Console.WriteLine($"  {i}. {actual.Dato}");
                actual = actual.Siguiente;
                i++;
            }
        }
    }
}