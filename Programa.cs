using SistemaEstudiantes;

ListaEstudiantes listaEstudiantes = new ListaEstudiantes();
bool salir = false;

MostrarBienvenida();

while (!salir)
{
    MostrarMenuPrincipal();
    string opcion = Console.ReadLine()?.Trim() ?? "";

    switch (opcion)
    {
        case "1": AgregarEstudiante();    break;
        case "2": ListarEstudiantes();    break;
        case "3": BuscarEstudiante();     break;
        case "4": EliminarEstudiante();   break;
        case "5": GestionarMaterias();    break;
        case "6": salir = true;           break;
        default:
            ColorMensaje("Opción no válida. Intente de nuevo.", ConsoleColor.Yellow);
            break;
    }
}

Console.WriteLine("\n  Hasta luego. Cerrando el sistema...\n");

// ─────────────────────────────────────────────────────────────
// MENÚS
// ─────────────────────────────────────────────────────────────

void MostrarBienvenida()
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("╔══════════════════════════════════════════════════╗");
    Console.WriteLine("║    SISTEMA DE GESTIÓN DE ESTUDIANTES Y MATERIAS  ║");
    Console.WriteLine("╚══════════════════════════════════════════════════╝");
    Console.ResetColor();
}

void MostrarMenuPrincipal()
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("        MENÚ PRINCIPAL           ");
    Console.WriteLine("  1. Agregar estudiante          ");
    Console.WriteLine("  2. Listar estudiantes          ");
    Console.WriteLine("  3. Buscar estudiante           ");
    Console.WriteLine("  4. Eliminar estudiante         ");
    Console.WriteLine("  5. Gestionar materias          ");
    Console.WriteLine("  6. Salir                       ");
    Console.ResetColor();
    Console.Write("  Seleccione una opción: ");
}

void MostrarMenuMaterias()
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("       GESTIÓN DE MATERIAS       ");
    Console.WriteLine("  1. Agregar materia             ");
    Console.WriteLine("  2. Listar materias             ");
    Console.WriteLine("  3. Modificar nota              ");
    Console.WriteLine("  4. Eliminar materia            ");
    Console.WriteLine("  5. Volver al menú principal    ");
    Console.ResetColor();
    Console.Write("  Seleccione una opción: ");
}

void AgregarEstudiante()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n  ── Agregar Estudiante ──");
    Console.ResetColor();

    Console.Write("  Nombre    : ");
    string nombre = LeerTextoNoVacio();
    Console.Write("  Apellido  : ");
    string apellido = LeerTextoNoVacio();
    Console.Write("  Dirección : ");
    string direccion = LeerTextoNoVacio();
    Console.Write("  Celular   : ");
    string celular = LeerTextoNoVacio();
    Console.Write("  Email     : ");
    string email = LeerTextoNoVacio();

    Estudiante creado = listaEstudiantes.Agregar(nombre, apellido, direccion, celular, email);
    ColorMensaje($"\n  Estudiante registrado con código: {creado.Codigo}", ConsoleColor.Green);
}

void ListarEstudiantes()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n  ── Lista de Estudiantes ({listaEstudiantes.Cantidad} registrados) ──");
    Console.ResetColor();
    listaEstudiantes.Listar();
    Pausa();
}

void BuscarEstudiante()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n  ── Buscar Estudiante ──");
    Console.ResetColor();

    int codigo = LeerEntero("  Ingrese el código del estudiante: ");
    Estudiante est = listaEstudiantes.BuscarPorCodigo(codigo);

    if (est == null)
        ColorMensaje($"  No se encontró ningún estudiante con código {codigo}.", ConsoleColor.Red);
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n  ── Datos del Estudiante ──");
        Console.ResetColor();
        Console.WriteLine(est);
    }
    Pausa();
}

void EliminarEstudiante()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n  ── Eliminar Estudiante ──");
    Console.ResetColor();

    int codigo = LeerEntero("  Ingrese el código del estudiante a eliminar: ");
    Estudiante est = listaEstudiantes.BuscarPorCodigo(codigo);

    if (est == null)
    {
        ColorMensaje($"  No se encontró ningún estudiante con código {codigo}.", ConsoleColor.Red);
        return;
    }

    Console.WriteLine($"\n  Estudiante encontrado: {est.Nombre} {est.Apellido}");
    Console.Write("  ¿Confirma la eliminación? (s/n): ");
    string confirmacion = Console.ReadLine()?.Trim().ToLower() ?? "n";

    if (confirmacion == "s")
    {
        listaEstudiantes.Eliminar(codigo);
        ColorMensaje("  Estudiante eliminado correctamente.", ConsoleColor.Green);
    }
    else
        ColorMensaje("  Operación cancelada.", ConsoleColor.Yellow);
}

void GestionarMaterias()
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("\n  ── Gestión de Materias ──");
    Console.ResetColor();

    int codigo = LeerEntero("  Ingrese el código del estudiante: ");
    Estudiante est = listaEstudiantes.BuscarPorCodigo(codigo);

    if (est == null)
    {
        ColorMensaje($"  No se encontró ningún estudiante con código {codigo}.", ConsoleColor.Red);
        return;
    }

    ColorMensaje($"\n  Gestionando materias de: {est.Nombre} {est.Apellido}", ConsoleColor.Magenta);

    bool volverMenu = false;
    while (!volverMenu)
    {
        MostrarMenuMaterias();
        string opcion = Console.ReadLine()?.Trim() ?? "";

        switch (opcion)
        {
            case "1": AgregarMateria(est);    break;
            case "2": ListarMaterias(est);    break;
            case "3": ModificarNota(est);     break;
            case "4": EliminarMateria(est);   break;
            case "5": volverMenu = true;       break;
            default:
                ColorMensaje("  Opción no válida.", ConsoleColor.Yellow);
                break;
        }
    }
}

void AgregarMateria(Estudiante est)
{
    Console.Write("\n  Nombre de la materia: ");
    string nombre = LeerTextoNoVacio();

    double nota = LeerNota("  Nota (0.0 - 5.0): ");

    bool agregada = est.Materias.Agregar(new Materia(nombre, nota));

    if (agregada)
        ColorMensaje($"  Materia '{nombre}' agregada con nota {nota:F1}.", ConsoleColor.Green);
    else
        ColorMensaje($"  La materia '{nombre}' ya está registrada para este estudiante.", ConsoleColor.Red);
}

void ListarMaterias(Estudiante est)
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine($"\n  ── Materias de {est.Nombre} {est.Apellido} ({est.Materias.Cantidad} materia(s)) ──");
    Console.ResetColor();
    est.Materias.Listar();
    Pausa();
}

void ModificarNota(Estudiante est)
{
    Console.Write("\n  Nombre de la materia a modificar: ");
    string nombre = LeerTextoNoVacio();

    Materia mat = est.Materias.Buscar(nombre);
    if (mat == null)
    {
        ColorMensaje($"  No se encontró la materia '{nombre}'.", ConsoleColor.Red);
        return;
    }

    Console.WriteLine($"  Nota actual: {mat.Nota:F1}");
    double nuevaNota = LeerNota("  Nueva nota (0.0 - 5.0): ");

    est.Materias.ModificarNota(nombre, nuevaNota);
    ColorMensaje($"  Nota de '{nombre}' actualizada a {nuevaNota:F1}.", ConsoleColor.Green);
}

void EliminarMateria(Estudiante est)
{
    Console.Write("\n  Nombre de la materia a eliminar: ");
    string nombre = LeerTextoNoVacio();

    bool eliminada = est.Materias.Eliminar(nombre);

    if (eliminada)
        ColorMensaje($"  Materia '{nombre}' eliminada.", ConsoleColor.Green);
    else
        ColorMensaje($"  No se encontró la materia '{nombre}'.", ConsoleColor.Red);
}

string LeerTextoNoVacio()
{
    string texto = Console.ReadLine()?.Trim() ?? "";
    while (string.IsNullOrWhiteSpace(texto))
    {
        ColorMensaje("  El campo no puede estar vacío. Intente de nuevo: ", ConsoleColor.Yellow, false);
        texto = Console.ReadLine()?.Trim() ?? "";
    }
    return texto;
}

int LeerEntero(string mensaje)
{
    Console.Write(mensaje);
    while (true)
    {
        if (int.TryParse(Console.ReadLine()?.Trim(), out int valor))
            return valor;
        ColorMensaje("  Ingrese un número entero válido: ", ConsoleColor.Yellow, false);
    }
}

double LeerNota(string mensaje)
{
    Console.Write(mensaje);
    while (true)
    {
        string entrada = Console.ReadLine()?.Trim().Replace(',', '.') ?? "";
        if (double.TryParse(entrada, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out double nota)
            && nota >= 0.0 && nota <= 5.0)
            return nota;
        ColorMensaje("  Ingrese una nota entre 0.0 y 5.0: ", ConsoleColor.Yellow, false);
    }
}

void ColorMensaje(string mensaje, ConsoleColor color, bool nuevaLinea = true)
{
    Console.ForegroundColor = color;
    if (nuevaLinea) Console.WriteLine(mensaje);
    else Console.Write(mensaje);
    Console.ResetColor();
}

void Pausa()
{
    Console.WriteLine();
    ColorMensaje("  Presione ENTER para continuar...", ConsoleColor.DarkGray);
    Console.ReadLine();
}