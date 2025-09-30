public class Paciente
{
    public static List<Paciente> ListaPacientes = new List<Paciente>();

    public Guid Id { get; set; }
    public string Nombre_mascota { get; set; }
    public string Nombre_dueño { get; set; }
    public byte Edad_mascota { get; set; }
    public string Especie { get; set; }
    public string Raza { get; set; }
    public string Identificacion_dueño { get; set; }
    public string sintomas { get; set; }

    public Paciente(Guid Id, string Nombre_mascota, string Nombre_dueño, byte Edad_mascota, string Especie, string Raza, string Identificacion_dueño, string sintomas)
    {
        this.Id = Id;
        this.Nombre_mascota = Nombre_mascota;
        this.Nombre_dueño = Nombre_dueño;
        this.Edad_mascota = Edad_mascota;
        this.Especie = Especie;
        this.Raza = Raza;
        this.Identificacion_dueño = Identificacion_dueño;
        this.sintomas = sintomas;
    }

    public void Informacion()
    {
        Console.WriteLine("----- Información del Paciente -----");
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Nombre Del dueño: {Nombre_dueño}");
        Console.WriteLine($"Nombre De la mascota: {Nombre_mascota}");
        Console.WriteLine($"Edad de la mascota: {Edad_mascota}");
        Console.WriteLine($"Especie: {Especie}");
        Console.WriteLine($"Raza: {Raza}");
        Console.WriteLine($"Identificación Del Dueño: {Identificacion_dueño}");
        Console.WriteLine($"Síntomas: {sintomas}");
    }

    public static void AgregarPaciente()
    {
        Console.WriteLine("Formulario para agregar paciente");
        Console.Write("Nombre Del dueño: ");
        string nombreDueño = Console.ReadLine();

        Console.Write("Nombre De la mascota: ");
        string nombreMascota = Console.ReadLine();

        Console.Write("Edad de la mascota: ");
        byte edadMascota;
        while (!byte.TryParse(Console.ReadLine(), out edadMascota))
        {
            Console.WriteLine("Edad inválida. Por favor ingrese un número válido.");
        }

        Console.Write("Especie: ");
        string especie = Console.ReadLine();

        Console.Write("Raza: ");
        string raza = Console.ReadLine();

        Console.Write("Identificación Del Dueño: ");
        string identificacionDueño = Console.ReadLine();

        Console.Write("Síntomas: ");
        string sintomas = Console.ReadLine();

        Paciente nuevoPaciente = new Paciente(Guid.NewGuid(), nombreMascota, nombreDueño, edadMascota, especie, raza, identificacionDueño, sintomas);
        ListaPacientes.Add(nuevoPaciente);

        Console.WriteLine("Paciente agregado correctamente.");
    }

    public static void BorrarPaciente()
    {
        Console.WriteLine("Formulario para borrar paciente:");
        Console.Write("Nombre Del dueño: ");
        string nombreDueño = Console.ReadLine();

        if (ListaPacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        int borrados = ListaPacientes.RemoveAll(p => p.Nombre_dueño.Equals(nombreDueño, StringComparison.OrdinalIgnoreCase));

        if (borrados > 0)
            Console.WriteLine($"{borrados} paciente(s) borrado(s) correctamente.");
        else
            Console.WriteLine("No se encontró paciente con ese nombre de dueño.");
    }

    public static void MostrarPacientes()
    {
        Console.WriteLine("Lista de Pacientes");

        if (ListaPacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        foreach (var paciente in ListaPacientes)
        {
            paciente.Informacion();
            Console.WriteLine();
        }
    }

    public static void ActualizarUsuario()
    {
        Console.WriteLine("Formulario para Actualizar paciente:");
        Console.Write("Identificacion del paciente: ");
        string numeroIdentificacion = Console.ReadLine();

        if (ListaPacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        Paciente pacienteEncontrado = ListaPacientes.Find(p => p.Identificacion_dueño == numeroIdentificacion);

        if (pacienteEncontrado == null)
        {
            Console.WriteLine("Paciente no encontrado.");
            return;
        }

        Console.WriteLine("Formulario para actualizar paciente");

        Console.Write("Nombre Del dueño: ");
        pacienteEncontrado.Nombre_dueño = Console.ReadLine();

        Console.Write("Nombre De la mascota: ");
        pacienteEncontrado.Nombre_mascota = Console.ReadLine();

        Console.Write("Edad de la mascota: ");
        byte edadMascota;
        while (!byte.TryParse(Console.ReadLine(), out edadMascota))
        {
            Console.WriteLine("Edad inválida. Por favor ingrese un número válido.");
        }
        pacienteEncontrado.Edad_mascota = edadMascota;

        Console.Write("Especie: ");
        pacienteEncontrado.Especie = Console.ReadLine();

        Console.Write("Raza: ");
        pacienteEncontrado.Raza = Console.ReadLine();

        Console.Write("Identificación Del Dueño: ");
        pacienteEncontrado.Identificacion_dueño = Console.ReadLine();

        Console.Write("Síntomas: ");
        pacienteEncontrado.sintomas = Console.ReadLine();

        Console.WriteLine("Paciente actualizado correctamente");
    }

    public static void BuscarPaciente()
    {
        Console.WriteLine("Formulario para buscar paciente:");
        Console.Write("Identificacion del paciente: ");
        string numeroIdentificacion = Console.ReadLine();

        var pacienteEncontrado = ListaPacientes.Find(p => p.Identificacion_dueño == numeroIdentificacion);

        if (pacienteEncontrado != null)
        {
            pacienteEncontrado.Informacion();
        }
        else
        {
            Console.WriteLine("Paciente no encontrado.");
        }
    }

    public static void MostrarPacientesPorEspecie()
    {
        Console.WriteLine("Formulario para mostrar pacientes por especie:");
        Console.Write("Especie: ");
        string especieRegistrada = Console.ReadLine();

        if (ListaPacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        bool encontrado = false;

        foreach (var paciente in ListaPacientes)
        {
            if (paciente.Especie.Equals(especieRegistrada, StringComparison.OrdinalIgnoreCase))
            {
                paciente.Informacion();
                Console.WriteLine();
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontraron pacientes con esa especie.");
        }
    }

    public static void MostrarPacientesPorEdad()
    {
        Console.WriteLine("Formulario para mostrar pacientes por edad:");
        Console.Write("Edad mínima de la mascota: ");
        byte edadMinima;
        while (!byte.TryParse(Console.ReadLine(), out edadMinima))
        {
            Console.WriteLine("Edad inválida. Por favor ingrese un número válido.");
        }

        if (ListaPacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        // LINQ - Sintaxis de consulta
        var pacientesFiltrados = from paciente in ListaPacientes where paciente.Edad_mascota >= edadMinima select paciente;

        if (!pacientesFiltrados.Any())
        {
            Console.WriteLine("No se encontraron pacientes con esa edad o mayor.");
            return;
        }

        Console.WriteLine("Pacientes con edad mayor o igual a la indicada:");
        foreach (var paciente in pacientesFiltrados)
        {
            paciente.Informacion();
            Console.WriteLine();
        }
    }
    public static void MostrarPacientesOrdenadosPorNombre(bool ascendente = true)
    {
        IEnumerable<Paciente> pacientesOrdenados;

        if (ascendente)
            pacientesOrdenados = ListaPacientes.OrderBy(p => p.Nombre_mascota);
        else
            pacientesOrdenados = ListaPacientes.OrderByDescending(p => p.Nombre_mascota);

        foreach (var paciente in pacientesOrdenados)
        {
            paciente.Informacion();
            Console.WriteLine();
        }
    }

    public static void MostrarPacientesOrdenadosPorEdad(bool ascendente = true)
    {
        IEnumerable<Paciente> pacientesOrdenados;

        if (ascendente)
            pacientesOrdenados = ListaPacientes.OrderBy(p => p.Edad_mascota);
        else
            pacientesOrdenados = ListaPacientes.OrderByDescending(p => p.Edad_mascota);

        foreach (var paciente in pacientesOrdenados)
        {
            paciente.Informacion();
            Console.WriteLine();
        }
    }

    public static void MostrarPacientesOrdenadosPorEspecie(bool ascendente = true)
    {
        IEnumerable<Paciente> pacientesOrdenados;

        if (ascendente)
            pacientesOrdenados = ListaPacientes.OrderBy(p => p.Especie);
        else
            pacientesOrdenados = ListaPacientes.OrderByDescending(p => p.Especie);

        foreach (var paciente in pacientesOrdenados)
        {
            paciente.Informacion();
            Console.WriteLine();
        }
    }

    public static void MostrarPacientesAgrupadosPorEspecie()
    {
    if (ListaPacientes.Count == 0)
    {
        Console.WriteLine("No hay pacientes registrados.");
        return;
    }

    var gruposPorEspecie = ListaPacientes.GroupBy(p => p.Especie);

    foreach (var grupo in gruposPorEspecie)
    {
        Console.WriteLine($"Especie: {grupo.Key}");
        Console.WriteLine("-----------------------");

        foreach (var paciente in grupo)
        {
            paciente.Informacion();
            Console.WriteLine();
        }
    }
}

}