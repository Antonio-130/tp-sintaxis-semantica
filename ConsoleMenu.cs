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

            int optionCount = _automata.Length + 1; // los automatas + la opcion de salir
            int selectedIndex = 0;
            bool keepRunning = true;

            while (keepRunning)
            {
                DrawMenu(selectedIndex);

                // navegamos con las flechas y confirmamos con enter
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex = (selectedIndex - 1 + optionCount) % optionCount;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedIndex = (selectedIndex + 1) % optionCount;
                        break;
                    case ConsoleKey.Enter:
                        if (selectedIndex == _automata.Length)
                        {
                            keepRunning = false;
                            ShowExitScreen();
                        }
                        else
                        {
                            ProcessAutomaton(_automata[selectedIndex]);
                        }
                        break;
                }
            }
        }

        // dibuja el menu principal resaltando la opcion seleccionada
        private void DrawMenu(int selectedIndex)
        {
            Console.Clear();
            Console.CursorVisible = false;
            Console.WriteLine("\n");
            ConsoleHelper.DrawBoxHeader("ANALIZADOR DE CADENAS CON AUTÓMATAS", ConsoleColor.Cyan);
            ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);

            for (int i = 0; i < _automata.Length; i++)
            {
                ConsoleHelper.WriteMenuOption(_automata[i].Name, i == selectedIndex, ConsoleColor.Cyan);
                ConsoleHelper.WriteInBox($"    {_automata[i].Description}", ConsoleColor.DarkGray, ConsoleColor.Cyan);
                ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
            }

            ConsoleHelper.WriteMenuOption("Salir", selectedIndex == _automata.Length, ConsoleColor.Cyan);
            ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
            ConsoleHelper.DrawBoxFooter(ConsoleColor.Cyan);
            Console.WriteLine();
            ConsoleHelper.WriteCentered("↑/↓ para moverse · Enter para seleccionar", ConsoleColor.DarkGray);
        }

        // pantalla de despedida al salir del programa
        private void ShowExitScreen()
        {
            Console.Clear();
            Console.WriteLine("\n\n");
            ConsoleHelper.DrawBoxHeader("SALIDA", ConsoleColor.Cyan);
            ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
            ConsoleHelper.WriteInBox("¡Gracias por usar la aplicación!", ConsoleColor.White, ConsoleColor.Cyan, centerText: true);
            ConsoleHelper.WriteInBox("Saliendo del sistema de autómatas UTN...", ConsoleColor.DarkGray, ConsoleColor.Cyan, centerText: true);
            ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
            ConsoleHelper.DrawBoxFooter(ConsoleColor.Cyan);
            Console.WriteLine("\n\n");
            Console.CursorVisible = true;
            Thread.Sleep(1000);
        }

        private void ProcessAutomaton(IAutomaton automaton)
        {
            // pantalla de entrada: elegir entre evaluar o volver al menu principal
            bool atEntryScreen = true;
            while (atEntryScreen)
            {
                int entryChoice = SelectOption(() => DrawAutomatonHeader(automaton), new[] { "Evaluar cadena", "Volver al menú" });

                if (entryChoice == 1) // volver al menu
                {
                    atEntryScreen = false;
                    continue;
                }

                // eligio evaluar cadena: repetimos evaluar -> resultado hasta que elija salir
                bool evaluating = true;
                while (evaluating)
                {
                    (string input, bool isRecognized) = EvaluateString(automaton);
                    ConsoleColor resultColor = isRecognized ? ConsoleColor.Green : ConsoleColor.Red;

                    int resultChoice = SelectOption(
                        () => DrawResultHeader(automaton, input, isRecognized),
                        new[] { "Evaluar otra cadena", "Salir" },
                        resultColor);

                    if (resultChoice == 1) // salir -> vuelve directo al menu principal
                    {
                        evaluating = false;
                        atEntryScreen = false;
                    }
                }
            }
        }

        // dibuja el titulo, la condicion formal y la descripcion de un automata
        private void DrawAutomatonHeader(IAutomaton automaton)
        {
            Console.WriteLine("\n");
            ConsoleHelper.DrawBoxHeader(automaton.Name.ToUpper(), ConsoleColor.Cyan);
            ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);

            if (!string.IsNullOrEmpty(automaton.Condition))
            {
                ConsoleHelper.WriteInBox(automaton.Condition, ConsoleColor.Yellow, ConsoleColor.Cyan, centerText: true);
                ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
            }

            ConsoleHelper.WriteInBox(automaton.Description, ConsoleColor.White, ConsoleColor.Cyan, centerText: true);
            ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, ConsoleColor.Cyan);
        }

        // dibuja el cuadro del automata seguido del resultado de una evaluacion (aceptada o rechazada)
        private void DrawResultHeader(IAutomaton automaton, string input, bool isRecognized)
        {
            ConsoleColor resultColor = isRecognized ? ConsoleColor.Green : ConsoleColor.Red;
            string resultText = isRecognized ? "CADENA ACEPTADA (OK)" : "CADENA RECHAZADA (ERROR)";

            // el cuadro del automata se mantiene visible arriba del resultado, con su propio cierre y separacion
            DrawAutomatonHeader(automaton);
            ConsoleHelper.DrawBoxFooter(ConsoleColor.Cyan);
            Console.WriteLine();

            ConsoleHelper.DrawBoxHeader("RESULTADO DE EVALUACIÓN", resultColor);
            ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, resultColor);
            ConsoleHelper.WriteInBox($"Entrada: \"{input}\"", ConsoleColor.White, resultColor, centerText: true);
            ConsoleHelper.WriteInBox(resultText, ConsoleColor.White, resultColor, centerText: true);
            ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, resultColor);
        }

        // pide la cadena a evaluar y devuelve el resultado del reconocimiento
        private (string input, bool isRecognized) EvaluateString(IAutomaton automaton)
        {
            Console.Clear();
            // el menu oculta el cursor, aca lo necesitamos para escribir la cadena
            Console.CursorVisible = true;
            DrawAutomatonHeader(automaton);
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
            return (input, isRecognized);
        }

        // dibuja contenido variable seguido de opciones navegables con flechas y devuelve el indice elegido
        private int SelectOption(Action drawContent, string[] options, ConsoleColor color = ConsoleColor.Cyan)
        {
            int selected = 0;
            while (true)
            {
                Console.Clear();
                Console.CursorVisible = false;
                drawContent();

                for (int i = 0; i < options.Length; i++)
                {
                    ConsoleHelper.WriteMenuOption(options[i], i == selected, color);
                }

                ConsoleHelper.WriteInBox("", ConsoleColor.DarkGray, color);
                ConsoleHelper.DrawBoxFooter(color);
                Console.WriteLine();
                ConsoleHelper.WriteCentered("↑/↓ para moverse · Enter para seleccionar", ConsoleColor.DarkGray);

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        selected = (selected - 1 + options.Length) % options.Length;
                        break;
                    case ConsoleKey.DownArrow:
                        selected = (selected + 1) % options.Length;
                        break;
                    case ConsoleKey.Enter:
                        return selected;
                }
            }
        }
    }
}
