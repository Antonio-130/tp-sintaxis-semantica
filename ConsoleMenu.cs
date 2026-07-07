using System;
using System.Threading;

namespace TpSintaxisSemantica
{
    public class ConsoleMenu
    {
        private readonly IAutomaton[] _automata;
        private bool _showedIntro = false;

        public ConsoleMenu(IAutomaton[] automata)
        {
            _automata = automata;
        }

        public void Run()
        {
            if (!_showedIntro)
            {
                ConsoleHelper.ShowIntro();
                _showedIntro = true;
            }

            bool keepRunning = true;

            while (keepRunning)
            {
                Console.Clear();
                Console.WriteLine("\n");
                ConsoleHelper.DrawBoxHeader("ANALIZADOR DE CADENAS CON AUTÓMATAS", ConsoleColor.Cyan);
                ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);

                for (int i = 0; i < _automata.Length; i++)
                {
                    ConsoleHelper.WriteInBox($"  {i + 1}. {_automata[i].Name}", ConsoleColor.Yellow, ConsoleColor.Cyan);
                    ConsoleHelper.WriteInBox($"     {_automata[i].Description}", ConsoleColor.DarkGray, ConsoleColor.Cyan);
                    ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
                }

                ConsoleHelper.WriteInBox($"  {_automata.Length + 1}. Salir", ConsoleColor.Yellow, ConsoleColor.Cyan);
                ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
                ConsoleHelper.DrawBoxFooter(ConsoleColor.Cyan);
                Console.WriteLine();

                ConsoleHelper.WriteCentered("Seleccione una opción: ", ConsoleColor.Cyan);
                
                // Leemos la opción directamente sin presionar enter
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                char keyChar = keyInfo.KeyChar;

                if (int.TryParse(keyChar.ToString(), out int choice) && choice >= 1 && choice <= _automata.Length + 1)
                {
                    // Efecto visual de opción seleccionada
                    Console.WriteLine();
                    ConsoleHelper.WriteCentered($">> [ Opción {choice} Seleccionada ] <<", ConsoleColor.White);
                    Thread.Sleep(400);

                    if (choice == _automata.Length + 1)
                    {
                        keepRunning = false;
                        Console.Clear();
                        Console.WriteLine("\n\n");
                        ConsoleHelper.DrawBoxHeader("SALIDA", ConsoleColor.Cyan);
                        ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
                        ConsoleHelper.WriteInBox("¡Gracias por usar la aplicación!", ConsoleColor.White, ConsoleColor.Cyan, centerText: true);
                        ConsoleHelper.WriteInBox("Saliendo del sistema de autómatas UTN...", ConsoleColor.DarkGray, ConsoleColor.Cyan, centerText: true);
                        ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
                        ConsoleHelper.DrawBoxFooter(ConsoleColor.Cyan);
                        Console.WriteLine("\n\n");
                        Thread.Sleep(1000);
                        continue;
                    }

                    // Selección de autómata válida
                    IAutomaton selectedAutomaton = _automata[choice - 1];
                    ProcessAutomaton(selectedAutomaton);
                }
                else
                {
                    Console.WriteLine();
                    ConsoleHelper.WriteCentered("Opción inválida. Intente de nuevo...", ConsoleColor.Red);
                    Thread.Sleep(800);
                }
            }
        }

        private void ProcessAutomaton(IAutomaton automaton)
        {
            bool testingAutomaton = true;
            while (testingAutomaton)
            {
                Console.Clear();
                Console.WriteLine("\n");
                ConsoleHelper.DrawBoxHeader(automaton.Name.ToUpper(), ConsoleColor.Cyan);
                ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
                ConsoleHelper.WriteInBox(automaton.Description, ConsoleColor.White, ConsoleColor.Cyan, centerText: true);
                ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
                ConsoleHelper.DrawBoxFooter(ConsoleColor.Cyan);
                Console.WriteLine();

                ConsoleHelper.WriteCentered("Ingrese la cadena a evaluar:", ConsoleColor.Cyan);
                
                // centramos la lectura del cursor para la entrada de texto
                int windowWidth = Console.WindowWidth;
                if (windowWidth <= 0) windowWidth = 80;
                int inputStartCol = (windowWidth - 30) / 2;
                if (inputStartCol < 0) inputStartCol = 0;
                Console.Write(new string(' ', inputStartCol) + "> ");
                
                string input = Console.ReadLine() ?? "";

                ConsoleHelper.WriteCentered("\nProcesando...", ConsoleColor.DarkGray);
                Thread.Sleep(400); // pequeño delay de transición para mayor "realismo", en verdad es todo al instante
                
                bool isRecognized = automaton.Recognize(input);

                Console.WriteLine();
                ConsoleColor resultColor = isRecognized ? ConsoleColor.Green : ConsoleColor.Red;
                string resultText = isRecognized ? "CADENA ACEPTADA (OK)" : "CADENA RECHAZADA (ERROR)";

                ConsoleHelper.DrawBoxHeader("RESULTADO DE EVALUACIÓN", resultColor);
                ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, resultColor);
                ConsoleHelper.WriteInBox($"Entrada: \"{input}\"", ConsoleColor.White, resultColor, centerText: true);
                ConsoleHelper.WriteInBox(resultText, ConsoleColor.White, resultColor, centerText: true);
                ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, resultColor);
                ConsoleHelper.DrawBoxFooter(resultColor);
                Console.WriteLine();

                ConsoleHelper.WriteCentered("¿Desea evaluar otra cadena con este autómata? (S/N) [S]: ", ConsoleColor.Cyan);
                
                // usamos ReadKey para continuar o salir fluidamente
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                if (keyInfo.Key == ConsoleKey.N)
                {
                    testingAutomaton = false;
                }
            }
        }
    }
}
