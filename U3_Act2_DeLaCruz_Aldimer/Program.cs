    using System.Collections.Generic
     ;
    using System.ComponentModel.Design;

    namespace U3_Act2_DeLaCruz_Aldimer
    {
        internal class Program
        {
            static int edadess(string mensaje)
            {
                int edad;
                Console.Write(mensaje);
                while (!int.TryParse(Console.ReadLine(), out edad) || edad < 0)
                {
                    Console.WriteLine("La edad debe ser numérica");
                    Console.Write(mensaje);
                }
                return edad;
            }
            static string nombree(string mensaje)
            {
                string nombre;
                do
                {
                    Console.Write(mensaje);
                    nombre = Console.ReadLine();


                    if (string.IsNullOrWhiteSpace(nombre) || nombre.Any(c => !char.IsLetter(c) && c != ' '))
                        nombre = null;

                } while (nombre == null);

                return nombre;
            }
            static void listasal(
                List<string> nombresGenerales, List<int> edadesGenerales,
                List<string> nombresMayores, List<int> edadesMayores,
               List<string> nombresMenores, List<int> edadesMenores)
            {

                var listasNombres = new List<string>[] { nombresGenerales, nombresMayores, nombresMenores };
                var listasEdades = new List<int>[] { edadesGenerales, edadesMayores, edadesMenores };
                var titulos = new string[] { "Generales", "Mayores", "Menores" };

                for (int l = 0; l < listasNombres.Length; l++)
                {
                    if (listasNombres[l].Count > 0)
                    {
                        Console.WriteLine($"=== {titulos[l]} ===");
                        for (int i = 0; i < listasNombres[l].Count; i++)
                        {
                            Console.WriteLine(listasNombres[l][i] + " - " + listasEdades[l][i]);
                        }
                        Console.WriteLine();
                    }
                }
            }
            static void Main(string[] args)
            {
                int cantidadPersonas;
                int edadPersona;
                string nombrePersona;

                Console.Write("ingresa la cantidad de personas a clasificar: ");


                while (!int.TryParse(Console.ReadLine(), out cantidadPersonas) || cantidadPersonas < 1)
                {
                    Console.WriteLine("La cantidad debe ser numerico");
                    Console.Write("ingresa la cantidad de personas a clasificar: ");
                }

                if (cantidadPersonas == 1)
                {

                    nombrePersona = nombree("Ingresa el nombre");
                    edadPersona = edadess("Ingresa la edad ");

                    if (edadPersona >= 18)
                    {
                        Console.WriteLine(nombrePersona + " Es mayor de edad");
                    }
                    else
                    {
                        Console.WriteLine(nombrePersona + " Es menor de edad");
                    }
                }
                else
                {
                    List<string> nombreGeneral = new List<string>();
                    List<int> edadGeneral = new List<int>();

                    List<string> nombresPersonasMayores = new List<string>();
                    List<int> edadesPersonasMayores = new List<int>();

                    List<string> nombresPersonasMenores = new List<string>();
                    List<int> edadesPersonasMenores = new List<int>();

                    for (int i = 1; i <= cantidadPersonas; i++)
                    {

                        nombrePersona = nombree("ingresa el nombre de la persona: " + i + " = ");
                        edadPersona = edadess("ingresa la edad: " + i + " = ");

                        nombreGeneral.Add(nombrePersona);
                        edadGeneral.Add(edadPersona);

                        if (edadPersona >= 18)
                        {
                            nombresPersonasMayores.Add(nombrePersona);
                            edadesPersonasMayores.Add(edadPersona);
                        }
                        else
                        {
                            nombresPersonasMenores.Add(nombrePersona);
                            edadesPersonasMenores.Add(edadPersona);
                        }
                    }
                    listasal(
                      nombreGeneral, edadGeneral, nombresPersonasMayores, edadesPersonasMayores, nombresPersonasMenores, edadesPersonasMenores
                    );
                }

            }
        }
    }

