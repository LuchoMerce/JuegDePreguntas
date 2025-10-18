using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

// Definición de la interfaz IJugador
public interface IJugador
{
    string Nombre { get; set; }
    int Puntaje { get; set; }
    List<(Pregunta pregunta, string respuesta, int puntos)> Respuestas { get; set; }
}

// Implementación de la clase Jugador
public class Jugador : IJugador
{
    public string Nombre { get; set; }
    public int Puntaje { get; set; } = 0; // Inicializamos el puntaje en 0
    public List<(Pregunta pregunta, string respuesta, int puntos)> Respuestas { get; set; } = new List<(Pregunta pregunta, string respuesta, int puntos)>(); // Inicializamos la lista de respuestas
}

// Definición de la clase Pregunta
public class Pregunta
{
    public string Categoria { get; set; }
    public string Enunciado { get; set; }
    public string Respuesta1 { get; set; }
    public string Respuesta2 { get; set; }
    public string Respuesta3 { get; set; }
    public string Respuesta4 { get; set; }
    public string RespuestaCorrecta { get; set; }
}

// Definición de la clase JuegoPreguntas
public class JuegoPreguntas
{
    private List<Pregunta> preguntas;
    private readonly Random random = new Random();

    // Constructor de la clase JuegoPreguntas
    public JuegoPreguntas(string archivoJson)
    {
    // Carga las preguntas desde el archivo JSON al instanciar la clase
        preguntas = CargarPreguntas(archivoJson);
    }

    // Método para cargar las preguntas desde un archivo JSON
    private List<Pregunta> CargarPreguntas(string archivoJson)
    {
        try
        {
            string jsonString = File.ReadAllText(archivoJson);
            return JsonSerializer.Deserialize<List<Pregunta>>(jsonString);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Error: El archivo '{archivoJson}' no se encontró.");
            return new List<Pregunta>();
        }
        catch (JsonException)
        {
            Console.WriteLine($"Error: El archivo '{archivoJson}' tiene un formato JSON incorrecto.");
            return new List<Pregunta>();
        }
    }

    // Método principal para iniciar el juego
    public void Iniciar()
    {
        Console.WriteLine("¡Bienvenido a mi trivia!");

        // 1.- Solicitar el nombre del jugador
        Console.Write("Por favor, ingresa tu nombre: ");
        string nombreJugador = Console.ReadLine();
        Jugador jugador = new Jugador { Nombre = nombreJugador };

        Console.WriteLine($"¡Ahora si MAQUINOLA, {jugador.Nombre}! Prepárate para jugar.");

        // Realizar 5 juegos
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"\n--- Juego {i + 1} ---");
            RealizarJugada(jugador);
        }

        // Mostrar el resultado final
        MostrarResultado(jugador);
    }

    // Método para realizar una jugada (tiro de dado, pregunta, respuesta)
    private void RealizarJugada(Jugador jugador)
    {
        // 2.- Tiro del dado para seleccionar la categoría
        int tiroDado = random.Next(1, 7); // Genera un número aleatorio entre 1 y 6
        Console.WriteLine($"\nHas tirado un {tiroDado}.");

        // Mapeo del número del dado a la categoría
        string categoriaSeleccionada = ObtenerCategoria(tiroDado);
        Console.WriteLine($"La categoría seleccionada es: {categoriaSeleccionada}");

        // Obtener una pregunta aleatoria de la categoría seleccionada
        Pregunta preguntaActual = ObtenerPreguntaAleatoria(categoriaSeleccionada);

        if (preguntaActual != null)
        {
            MostrarPregunta(preguntaActual);

            // Solicitar la respuesta del jugador
            string respuestaJugador = ObtenerRespuestaJugador();

            // Verificar la respuesta
            int puntosObtenidos = VerificarRespuesta(jugador, preguntaActual, respuestaJugador);
            Console.WriteLine($"Tu respuesta fue: {respuestaJugador}.");

            if (puntosObtenidos > 0)
            {
                Console.WriteLine($"¡Correcto! Has ganado {puntosObtenidos} punto(s).");
            }
            else
            {
                Console.WriteLine($"Incorrecto. La respuesta correcta era: {preguntaActual.RespuestaCorrecta}.");
            }

            jugador.Puntaje += puntosObtenidos;
        }
        else
        {
            Console.WriteLine($"No se encontraron preguntas para la categoría '{categoriaSeleccionada}'.");
        }
    }

    // Método para obtener la categoría según el tiro del dado
    private string ObtenerCategoria(int tiroDado)
    {
        return tiroDado switch
        {
            1 => "Naturaleza",
            2 => "Clima",
            3 => "Arte",
            4 => "Paises",
            5 => "Espacio",
            6 => "Plantas",
            _ => "Desconocida", // Por si acaso, aunque no debería ocurrir
        };
    }

    // Método para obtener una pregunta aleatoria de una categoría
    private Pregunta ObtenerPreguntaAleatoria(string categoria)
    {
        var preguntasDeCategoria = preguntas.Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)).ToList();
        if (preguntasDeCategoria.Any())
        {
            int indiceAleatorio = random.Next(preguntasDeCategoria.Count);
            return preguntasDeCategoria[indiceAleatorio];
        }
        return null;
    }

    // Método para mostrar la pregunta y las opciones
    private void MostrarPregunta(Pregunta pregunta)
    {
        Console.WriteLine($"\nPregunta de {pregunta.Categoria}:");
        Console.WriteLine(pregunta.Enunciado);
        Console.WriteLine($"1. {pregunta.Respuesta1}");
        Console.WriteLine($"2. {pregunta.Respuesta2}");
        Console.WriteLine($"3. {pregunta.Respuesta3}");
        Console.WriteLine($"4. {pregunta.Respuesta4}");
        Console.Write("Elige el número de tu respuesta crack: ");
    }

    // Método para obtener la respuesta del jugador con validación
    private string ObtenerRespuestaJugador()
    {
        string respuesta = Console.ReadLine();
        while (respuesta != "1" && respuesta != "2" && respuesta != "3" && respuesta != "4")
        {
            Console.Write("Respuesta inválida. Por favor, elige 1, 2, 3 o 4: ");
            respuesta = Console.ReadLine();
        }

        // Devolver la respuesta textual correspondiente al número
        return respuesta switch
        {
            "1" => "Respuesta1",
            "2" => "Respuesta2",
            "3" => "Respuesta3",
            "4" => "Respuesta4",
            _ => "" // No debería llegar aquí por la validación
        };
    }

    // Método para verificar la respuesta del jugador y otorgar puntos
    private int VerificarRespuesta(Jugador jugador, Pregunta pregunta, string respuestaJugador)
    {
        if (pregunta.GetType().GetProperty(respuestaJugador)?.GetValue(pregunta)?.ToString() == pregunta.RespuestaCorrecta)
        {
            // Acertó al primer intento
            jugador.Respuestas.Add((pregunta, respuestaJugador, 2));
            return 2;
        }
        else
        {
            Console.WriteLine("¡Incorrecto! Tienes una oportunidad más.");
            Console.Write("Elige nuevamente tu respuesta: ");
            string segundaRespuesta = ObtenerRespuestaJugador();

            if (pregunta.GetType().GetProperty(segundaRespuesta)?.GetValue(pregunta)?.ToString() == pregunta.RespuestaCorrecta)
            {
                // Acertó al segundo intento
                jugador.Respuestas.Add((pregunta, segundaRespuesta, 1));
                return 1;
            }
            else
            {
                // No acertó en ningún intento
                jugador.Respuestas.Add((pregunta, segundaRespuesta, 0));
                return 0;
            }
        }
    }

    // 3.- Método privado para mostrar el resultado final
    private void MostrarResultado(Jugador jugador)
    {
        Console.WriteLine("\n--- Resultado Final ---");
        Console.WriteLine($"Jugador: {jugador.Nombre}");
        Console.WriteLine($"Puntaje Total: {jugador.Puntaje} puntos");

        Console.WriteLine("\n--- Detalles de las Preguntas ---");
        foreach (var resultado in jugador.Respuestas)
        {
            string acertado = resultado.respuesta == resultado.pregunta.RespuestaCorrecta ? "Sí" : "No";
            Console.WriteLine($"- Pregunta: {resultado.pregunta.Enunciado}");
            Console.WriteLine($"  Tu respuesta: {resultado.respuesta}");
            Console.WriteLine($"  Respuesta correcta: {resultado.pregunta.RespuestaCorrecta}");
            Console.WriteLine($"  Acertado: {acertado}, Puntos: {resultado.puntos}");
        }

        // 5.- Otorgar premio o aliento según el puntaje
        if (jugador.Puntaje >= 8)
        {
            Console.WriteLine("\n¡Felicidades! Has obtenido un gran puntaje. ¡Aquí tienes un premio!");
            // Aquí podrías agregar la lógica para el premio
        }
        else if (jugador.Puntaje >= 4)
        {
            Console.WriteLine("\n¡Bien hecho! Un buen puntaje. Sigue así.");
            // Aquí podrías agregar otra lógica para un premio diferente
        }
        else
        {
            Console.WriteLine("\n¡No te desanimes! Sigue jugando y aprendiendo. ¡La próxima será mejor!");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // 6.- Generar el archivo JSON con las preguntas (solo la primera vez o cuando se necesite)
        GenerarArchivoJson("preguntas.json"); 

        // Crear una instancia del juego y comenzar
        JuegoPreguntas juego = new JuegoPreguntas("preguntas.json");
        juego.Iniciar();
    }

    //(opcional, ejecutar solo cuando se necesite)
    static void GenerarArchivoJson(string nombreArchivo)
    {
        List<Pregunta> preguntas = new List<Pregunta>()
        {
            new Pregunta
            {
                Categoria = "Paises",
                Enunciado = "¿Cuál es la moneda oficial de Argentina?",
                Respuesta1 = "Peso mexicano",
                Respuesta2 = "Real brasileño",
                Respuesta3 = "Peso argentino",
                Respuesta4 = "Dólar estadounidense",
                RespuestaCorrecta = "Peso argentino"
            },
            new Pregunta
            {
                Categoria = "Espacio",
                Enunciado = "¿Cuál es el satélite natural de la Tierra?",
                Respuesta1 = "Europa",
                Respuesta2 = "Titán",
                Respuesta3 = "Luna",
                Respuesta4 = "Ío",
                RespuestaCorrecta = "Luna"
            },
            new Pregunta
            {
                Categoria = "Plantas",
                Enunciado = "¿Qué árbol es conocido por sus grandes flores blancas y su madera blanda?",
                Respuesta1 = "Roble",
                Respuesta2 = "Pino",
                Respuesta3 = "Magnolia",
                Respuesta4 = "Abedul",
                RespuestaCorrecta = "Magnolia"
            },
            new Pregunta
            {
                Categoria = "Naturaleza",
                Enunciado = "¿Cuál es el desierto más grande del mundo?",
                Respuesta1 = "Sáhara",
                Respuesta2 = "Antártida",
                Respuesta3 = "Gobi",
                Respuesta4 = "Australiano",
                RespuestaCorrecta = "Antártida"
            },
            new Pregunta
            {
                Categoria = "Clima",
                Enunciado = "¿Qué instrumento se utiliza para medir la velocidad del viento?",
                Respuesta1 = "Barómetro",
                Respuesta2 = "Termómetro",
                Respuesta3 = "Anemómetro",
                Respuesta4 = "Higrómetro",
                RespuestaCorrecta = "Anemómetro"
            },
            new Pregunta
            {
                Categoria = "Arte",
                Enunciado = "¿Quién pintó la Mona Lisa?",
                Respuesta1 = "Rafael",
                Respuesta2 = "Miguel Ángel",
                Respuesta3 = "Leonardo da Vinci",
                Respuesta4 = "Sandro Botticelli",
                RespuestaCorrecta = "Leonardo da Vinci"
            },
            new Pregunta
            {
                Categoria = "Paises",
                Enunciado = "¿Cuál es el país más poblado del mundo?",
                Respuesta1 = "India",
                Respuesta2 = "Estados Unidos",
                Respuesta3 = "China",
                Respuesta4 = "Indonesia",
                RespuestaCorrecta = "India"
            },
            new Pregunta
            {
                Categoria = "Espacio",
                Enunciado = "¿Cuántos planetas tiene nuestro sistema solar?",
                Respuesta1 = "Siete",
                Respuesta2 = "Ocho",
                Respuesta3 = "Nueve",
                Respuesta4 = "Diez",
                RespuestaCorrecta = "Ocho"
            },
            new Pregunta
            {
                Categoria = "Plantas",
                Enunciado = "¿Qué tipo de planta es un cactus?",
                Respuesta1 = "Árbol",
                Respuesta2 = "Arbusto",
                Respuesta3 = "Suculenta",
                Respuesta4 = "Enredadera",
                RespuestaCorrecta = "Suculenta"
            },
            new Pregunta
            {
                Categoria = "Naturaleza",
                Enunciado = "¿Cuál es el lago más grande del mundo por superficie?",
                Respuesta1 = "Lago Superior",
                Respuesta2 = "Mar Caspio",
                Respuesta3 = "Lago Victoria",
                Respuesta4 = "Lago Hurón",
                RespuestaCorrecta = "Mar Caspio"
            },
            new Pregunta
            {
                Categoria = "Clima",
                Enunciado = "¿Qué son las nubes cumulonimbus?",
                Respuesta1 = "Nubes bajas y estratificadas",
                Respuesta2 = "Nubes de lluvia y tormenta",
                Respuesta3 = "Nubes altas y delgadas",
                Respuesta4 = "Nubes medias y fibrosas",
                RespuestaCorrecta = "Nubes de lluvia y tormenta"
            },
            new Pregunta
            {
                Categoria = "Arte",
                Enunciado = "¿Qué estilo artístico se caracteriza por la representación de la luz y el color en pinceladas cortas?",
                Respuesta1 = "Cubismo",
                Respuesta2 = "Surrealismo",
                Respuesta3 = "Impresionismo",
                Respuesta4 = "Expresionismo",
                RespuestaCorrecta = "Impresionismo"
            },
            new Pregunta
            {
                Categoria = "Paises",
                Enunciado = "¿Cuál es la capital de Canadá?",
                Respuesta1 = "Toronto",
                Respuesta2 = "Montreal",
                Respuesta3 = "Ottawa",
                Respuesta4 = "Vancouver",
                RespuestaCorrecta = "Ottawa"
            },
            new Pregunta
            {
                Categoria = "Espacio",
                Enunciado = "¿Cuál es la estrella más cercana a nuestro sistema solar?",
                Respuesta1 = "Sirio",
                Respuesta2 = "Alfa Centauri",
                Respuesta3 = "Vega",
                Respuesta4 = "Betelgeuse",
                RespuestaCorrecta = "Alfa Centauri"
            },
            new Pregunta
            {
                Categoria = "Plantas",
                Enunciado = "¿Qué parte de la flor se convierte en fruto?",
                Respuesta1 = "Pétalo",
                Respuesta2 = "Sépalo",
                Respuesta3 = "Ovario",
                Respuesta4 = "Estambre",
                RespuestaCorrecta = "Ovario"
            },
            new Pregunta
            {
                Categoria = "Naturaleza",
                Enunciado = "¿Cuál es el gas más abundante en la atmósfera terrestre?",
                Respuesta1 = "Oxígeno",
                Respuesta2 = "Dióxido de carbono",
                Respuesta3 = "Nitrógeno",
                Respuesta4 = "Argón",
                RespuestaCorrecta = "Nitrógeno"
            },
            new Pregunta
            {
                Categoria = "Clima",
                Enunciado = "¿Qué es la niebla?",
                Respuesta1 = "Lluvia ligera",
                Respuesta2 = "Nubes bajas que tocan el suelo",
                Respuesta3 = "Hielo en forma de agujas",
                Respuesta4 = "Nieve granulada",
                RespuestaCorrecta = "Nubes bajas que tocan el suelo"
            },
            new Pregunta
            {
                Categoria = "Arte",
                Enunciado = "¿Qué famoso pintor tiene un periodo conocido como su 'periodo azul'?",
                Respuesta1 = "Salvador Dalí",
                Respuesta2 = "Pablo Picasso",
                Respuesta3 = "Henri Matisse",
                Respuesta4 = "Joan Miró",
                RespuestaCorrecta = "Pablo Picasso"
            },
            new Pregunta
            {
                Categoria = "Paises",
                Enunciado = "¿En qué continente se encuentra el país de Egipto?",
                Respuesta1 = "Asia",
                Respuesta2 = "África",
                Respuesta3 = "Europa",
                Respuesta4 = "América",
                RespuestaCorrecta = "África"
            },
            new Pregunta
            {
                Categoria = "Espacio",
                Enunciado = "¿Cuál es el segundo planeta de nuestro sistema solar?",
                Respuesta1 = "Marte",
                Respuesta2 = "Venus",
                Respuesta3 = "Mercurio",
                Respuesta4 = "Júpiter",
                RespuestaCorrecta = "Venus"
            },
            new Pregunta
            {
                Categoria = "Plantas",
                Enunciado = "¿Qué se obtiene de la savia del árbol de arce?",
                Respuesta1 = "Caucho",
                Respuesta2 = "Jarabe de arce",
                Respuesta3 = "Resina",
                Respuesta4 = "Corcho",
                RespuestaCorrecta = "Jarabe de arce"
            },
            new Pregunta
            {
                Categoria = "Naturaleza",
                Enunciado = "¿Cuál es el felino más grande del mundo?",
                Respuesta1 = "León",
                Respuesta2 = "Tigre",
                Respuesta3 = "Jaguar",
                Respuesta4 = "Leopardo",
                RespuestaCorrecta = "Tigre"
            },
            new Pregunta
            {
                Categoria = "Clima",
                Enunciado = "¿Qué es un huracán?",
                Respuesta1 = "Una tormenta de nieve",
                Respuesta2 = "Una tormenta tropical con vientos fuertes",
                Respuesta3 = "Una erupción volcánica",
                Respuesta4 = "Un terremoto",
                RespuestaCorrecta = "Una tormenta tropical con vientos fuertes"
            },
            new Pregunta
            {
                Categoria = "Arte",
                Enunciado = "¿Quién escribió la obra 'Romeo y Julieta'?",
                Respuesta1 = "William Shakespeare",
                Respuesta2 = "Jane Austen",
                Respuesta3 = "Charles Dickens",
                Respuesta4 = "George Orwell",
                RespuestaCorrecta = "William Shakespeare"
            },
            new Pregunta
            {
                Categoria = "Paises",
                Enunciado = "¿Cuál es la capital de Australia?",
                Respuesta1 = "Sídney",
                Respuesta2 = "Melbourne",
                Respuesta3 = "Canberra",
                Respuesta4 = "Brisbane",
                RespuestaCorrecta = "Canberra"
            },
            new Pregunta
            {
                Categoria = "Espacio",
                Enunciado = "¿Qué es un agujero negro?",
                Respuesta1 = "Una estrella muy brillante",
                Respuesta2 = "Una región del espacio con gravedad extremadamente fuerte",
                Respuesta3 = "Un planeta sin luz",
                Respuesta4 = "Un conjunto de asteroides",
                RespuestaCorrecta = "Una región del espacio con gravedad extremadamente fuerte"
            },
            new Pregunta
            {
                Categoria = "Plantas",
                Enunciado = "¿Qué es el xilema en una planta?",
                Respuesta1 = "Tejido que transporta azúcares",
                Respuesta2 = "Tejido que transporta agua y nutrientes",
                Respuesta3 = "Capa protectora externa",
                Respuesta4 = "Órgano reproductivo",
                RespuestaCorrecta = "Tejido que transporta agua y nutrientes"
            },
            new Pregunta
            {
                Categoria = "Naturaleza",
                Enunciado = "¿Cuál es el océano más grande del mundo?",
                Respuesta1 = "Océano Atlántico",
                Respuesta2 = "Océano Índico",
                Respuesta3 = "Océano Pacífico",
                Respuesta4 = "Océano Ártico",
                RespuestaCorrecta = "Océano Pacífico"
            },
            new Pregunta
            {
                Categoria = "Clima",
                Enunciado = "¿Qué es el ozono?",
                Respuesta1 = "Un gas que causa la lluvia ácida",
                Respuesta2 = "Una forma de oxígeno que protege de la radiación UV",
                Respuesta3 = "Un gas de efecto invernadero muy potente",
                Respuesta4 = "Un componente principal del aire que respiramos",
                RespuestaCorrecta = "Una forma de oxígeno que protege de la radiación UV"
            },
            new Pregunta
            {
                Categoria = "Arte",
                Enunciado = "¿Quién compuso la ópera 'Carmen'?",
                Respuesta1 = "Giuseppe Verdi",
                Respuesta2 = "Wolfgang Amadeus Mozart",
                Respuesta3 = "Georges Bizet",
                Respuesta4 = "Richard Wagner",
                RespuestaCorrecta = "Georges Bizet"
            },
            new Pregunta
            {
                Categoria = "Paises",
                Enunciado = "¿Cuál es el río más largo de América del Sur?",
                Respuesta1 = "Río Paraná",
                Respuesta2 = "Río Orinoco",
                Respuesta3 = "Río Amazonas",
                Respuesta4 = "Río de la Plata",
                RespuestaCorrecta = "Río Amazonas"
            },
            new Pregunta
            {
                Categoria = "Espacio",
                Enunciado = "¿Qué es una nebulosa?",
                Respuesta1 = "Un planeta enano",
                Respuesta2 = "Una nube gigante de gas y polvo en el espacio",
                Respuesta3 = "Un cinturón de asteroides",
                Respuesta4 = "Una estrella fugaz",
                RespuestaCorrecta = "Una nube gigante de gas y polvo en el espacio"
            },
            new Pregunta
            {
                Categoria = "Plantas",
                Enunciado = "¿Qué son las angiospermas?",
                Respuesta1 = "Plantas sin flores",
                Respuesta2 = "Plantas con flores y frutos",
                Respuesta3 = "Hongos",
                Respuesta4 = "Algas",
                RespuestaCorrecta = "Plantas con flores y frutos"
            }
        };

        var options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(preguntas, options);

        try
        {
            File.WriteAllText(nombreArchivo, jsonString);
            Console.WriteLine($"Se ha generado el archivo '{nombreArchivo}' con las preguntas.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al escribir en el archivo '{nombreArchivo}': {ex.Message}");
        }
    }
}