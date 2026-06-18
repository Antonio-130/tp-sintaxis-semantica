using System;
using System.Threading;

namespace TpSintaxisSemantica
{
    public static class ConsoleHelper
    {
        private const int TargetWidth = 80;

        // Escribe una línea de texto centrada en la consola
        public static void WriteCentered(string text, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            int windowWidth = Console.WindowWidth;
            if (windowWidth <= 0) windowWidth = TargetWidth;

            string[] lines = text.Split('\n');
            foreach (var line in lines)
            {
                int pad = (windowWidth - line.Length) / 2;
                if (pad > 0)
                {
                    Console.Write(new string(' ', pad));
                }
                Console.WriteLine(line);
            }
            Console.ResetColor();
        }

        // Dibuja el borde superior de una caja centrada
        public static void DrawBoxHeader(string title, ConsoleColor color = ConsoleColor.Cyan)
        {
            Console.ForegroundColor = color;
            int windowWidth = Console.WindowWidth;
            if (windowWidth <= 0) windowWidth = TargetWidth;

            int boxWidth = Math.Min(60, windowWidth - 4);
            int pad = (windowWidth - boxWidth) / 2;
            string padding = pad > 0 ? new string(' ', pad) : "";

            // Borde superior
            Console.Write(padding);
            Console.Write("╔");
            Console.Write(new string('═', boxWidth - 2));
            Console.WriteLine("╗");

            // Título si existe
            if (!string.IsNullOrEmpty(title))
            {
                Console.Write(padding);
                Console.Write("║");
                string titleText = $" {title} ";
                int titlePadLeft = (boxWidth - 2 - titleText.Length) / 2;
                int titlePadRight = boxWidth - 2 - titleText.Length - titlePadLeft;
                Console.Write(new string(' ', titlePadLeft));
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(titleText);
                Console.ForegroundColor = color;
                Console.Write(new string(' ', titlePadRight));
                Console.WriteLine("║");

                // Línea divisoria interna
                Console.Write(padding);
                Console.Write("╠");
                Console.Write(new string('═', boxWidth - 2));
                Console.WriteLine("╣");
            }
            Console.ResetColor();
        }

        // Dibuja un bloque de texto que se ajusta automáticamente al ancho de la caja
        public static void WriteInBox(string text, ConsoleColor textColor = ConsoleColor.White, ConsoleColor borderColor = ConsoleColor.Cyan, bool centerText = false)
        {
            int windowWidth = Console.WindowWidth;
            if (windowWidth <= 0) windowWidth = TargetWidth;

            int boxWidth = Math.Min(60, windowWidth - 4);
            int pad = (windowWidth - boxWidth) / 2;
            string padding = pad > 0 ? new string(' ', pad) : "";
            int maxTextLen = boxWidth - 4;

            // Dividimos el texto en líneas ajustadas al ancho de la caja
            string[] wrappedLines = WrapText(text, maxTextLen);

            foreach (string line in wrappedLines)
            {
                Console.ForegroundColor = borderColor;
                Console.Write(padding);
                Console.Write("║ ");
                Console.ForegroundColor = textColor;

                if (centerText)
                {
                    int textPadLeft = (maxTextLen - line.Length) / 2;
                    int textPadRight = maxTextLen - line.Length - textPadLeft;
                    Console.Write(new string(' ', textPadLeft));
                    Console.Write(line);
                    Console.Write(new string(' ', textPadRight));
                }
                else
                {
                    Console.Write(line.PadRight(maxTextLen));
                }

                Console.ForegroundColor = borderColor;
                Console.WriteLine(" ║");
            }
            Console.ResetColor();
        }

        // Divide un texto en líneas cortas que no exceden el ancho máximo, sin cortar palabras.
        private static string[] WrapText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new string[] { "" };
            }

            // Si el texto ya cabe, lo devolvemos inmediatamente
            if (text.Length <= maxLength)
            {
                return new string[] { text };
            }

            string[] words = text.Split(' ');
            string[] tempLines = new string[words.Length];
            int lineCount = 0;
            string currentLine = "";

            foreach (string word in words)
            {
                if (currentLine.Length == 0)
                {
                    currentLine = word;
                }
                else if (currentLine.Length + 1 + word.Length <= maxLength)
                {
                    currentLine += " " + word;
                }
                else
                {
                    tempLines[lineCount] = currentLine;
                    lineCount++;
                    currentLine = word;
                }
            }

            if (currentLine.Length > 0)
            {
                tempLines[lineCount] = currentLine;
                lineCount++;
            }

            // Copiamos al arreglo definitivo de tamaño exacto
            string[] finalLines = new string[lineCount];
            for (int i = 0; i < lineCount; i++)
            {
                finalLines[i] = tempLines[i];
            }

            return finalLines;
        }

        // Dibuja el borde inferior de una caja centrada
        public static void DrawBoxFooter(ConsoleColor color = ConsoleColor.Cyan)
        {
            Console.ForegroundColor = color;
            int windowWidth = Console.WindowWidth;
            if (windowWidth <= 0) windowWidth = TargetWidth;

            int boxWidth = Math.Min(60, windowWidth - 4);
            int pad = (windowWidth - boxWidth) / 2;
            string padding = pad > 0 ? new string(' ', pad) : "";

            Console.Write(padding);
            Console.Write("╚");
            Console.Write(new string('═', boxWidth - 2));
            Console.WriteLine("╝");
            Console.ResetColor();
        }

        // Muestra la animación de entrada con el logo ASCII y la barra de progreso
        public static void ShowIntro()
        {
            Console.Clear();
            Console.CursorVisible = false;

            string asciiLogo = 
                "    _   _   _ _____ ___  __  __   _ _____ _   ___ \n" +
                "   /_\\ | | | |_   _/ _ \\|  \\/  | /_\\_   _/_\\ / __|\n" +
                "  / _ \\| |_| | | || (_) | |\\/| |/ _ \\| |/ _ \\\\__ \\\n" +
                " /_/ \\_\\\\___/  |_| \\___/|_|  |_/_/ \\_\\_/_/ \\_\\___/\n" +
                "\n" +
                "                  _   _ _____ _  _ \n" +
                "                 | | | |_   _| \\| |\n" +
                "                 | |_| | | | | . ` |\n" +
                "                  \\___/  |_| |_|\\_|\n";

            Console.WriteLine("\n\n");
            WriteCentered(asciiLogo, ConsoleColor.Cyan);
            Console.WriteLine("\n");
            WriteCentered("Cargando el sistema de reconocimiento...", ConsoleColor.DarkGray);
            Console.WriteLine();
            
            DrawProgressBar(1500); // 1.5 segundos de carga
            
            Console.CursorVisible = true;
            Console.Clear();
        }

        // Dibuja una barra de carga animada
        private static void DrawProgressBar(int durationMs)
        {
            int windowWidth = Console.WindowWidth;
            if (windowWidth <= 0) windowWidth = TargetWidth;

            int barWidth = 30;
            int pad = (windowWidth - (barWidth + 8)) / 2;
            string padding = pad > 0 ? new string(' ', pad) : "";

            int steps = 100;
            int sleepTime = durationMs / steps;

            for (int i = 0; i <= steps; i++)
            {
                int filledWidth = (i * barWidth) / 100;
                string filled = new string('█', filledWidth);
                string empty = new string('░', barWidth - filledWidth);

                Console.Write($"\r{padding}[{filled}{empty}] {i}%");
                Thread.Sleep(sleepTime);
            }
            Console.WriteLine();
        }
    }
}
