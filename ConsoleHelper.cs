using System;
using System.Threading;

namespace TpSintaxisSemantica
{
    // colorcitos y mas colorcitos :D
    // mucha ayuda de stackOverflow
    public static class ConsoleHelper
    {
        private const int TargetWidth = 80;

        // escribe una linea de texto centrada en la consola
        public static void WriteCentered(string text, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            int windowWidth = Console.WindowWidth;
            // no puede ser un ancho menor a cero
            if (windowWidth <= 0) windowWidth = TargetWidth;

            // todas las lineas
            string[] lines = text.Split('\n');
            foreach (var line in lines)
            {
                // padding para mas estetica, que no se pegue a los bordes
                int pad = (windowWidth - line.Length) / 2;
                if (pad > 0)
                {
                    Console.Write(new string(' ', pad));
                }
                Console.WriteLine(line);
            }
            Console.ResetColor();
        }

        // dibuja el borde superior de una caja centrada
        public static void DrawBoxHeader(string title, ConsoleColor color = ConsoleColor.Cyan)
        {
            Console.ForegroundColor = color;
            int windowWidth = Console.WindowWidth;
            // no puede ser un ancho menor a cero
            if (windowWidth <= 0) windowWidth = TargetWidth;

            int boxWidth = Math.Min(60, windowWidth - 4);
            int pad = (windowWidth - boxWidth) / 2;
            string padding = pad > 0 ? new string(' ', pad) : "";

            // borde superior
            // si se borra un simbolo, (Windows + .) para ponerlo otra vez
            Console.Write(padding);
            Console.Write("╔");
            Console.Write(new string('═', boxWidth - 2));
            Console.WriteLine("╗");

            // titulo si existe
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

                // linea divisoria interna
                Console.Write(padding);
                Console.Write("╠");
                Console.Write(new string('═', boxWidth - 2));
                Console.WriteLine("╣");
            }
            Console.ResetColor();
        }

        // dibuja un bloque de texto que se ajusta automaticamente al ancho de la caja
        public static void WriteInBox(string text, ConsoleColor textColor = ConsoleColor.White, ConsoleColor borderColor = ConsoleColor.Cyan, bool centerText = false)
        {
            int windowWidth = Console.WindowWidth;
            if (windowWidth <= 0) windowWidth = TargetWidth;

            int boxWidth = Math.Min(60, windowWidth - 4);
            int pad = (windowWidth - boxWidth) / 2;
            string padding = pad > 0 ? new string(' ', pad) : "";
            int maxTextLen = boxWidth - 4;

            // dividimos el texto en lineas ajustadas al ancho de la caja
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

        // escribe una opcion de menu dentro de la caja
        // la opcion seleccionada lleva un triangulo a la izquierda y el texto subrayado
        public static void WriteMenuOption(string text, bool selected, ConsoleColor borderColor = ConsoleColor.Cyan)
        {
            int windowWidth = Console.WindowWidth;
            if (windowWidth <= 0) windowWidth = TargetWidth;

            int boxWidth = Math.Min(60, windowWidth - 4);
            int pad = (windowWidth - boxWidth) / 2;
            string padding = pad > 0 ? new string(' ', pad) : "";
            int maxTextLen = boxWidth - 4;

            string prefix = selected ? "  ► " : "    ";
            // el subrayado se logra con secuencias ANSI que no ocupan ancho visible,
            // por eso el relleno se calcula solo con el texto y el prefijo
            int fill = maxTextLen - prefix.Length - text.Length;
            if (fill < 0) fill = 0;

            Console.ForegroundColor = borderColor;
            Console.Write(padding);
            Console.Write("║ ");
            Console.ForegroundColor = selected ? ConsoleColor.DarkYellow : ConsoleColor.Yellow;
            Console.Write(prefix);
            // \x1b[1m activa la negrita y \x1b[22m la apaga
            // \x1b[4m activa el subrayado y \x1b[24m lo apaga
            Console.Write(selected ? $"\x1b[1m\x1b[4m{text}\x1b[22m\x1b[24m" : text);
            Console.Write(new string(' ', fill));
            Console.ForegroundColor = borderColor;
            Console.WriteLine(" ║");
            Console.ResetColor();
        }

        // divide un texto en lineas cortas que no exceden el ancho maximo, sin cortar palabras.
        private static string[] WrapText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new string[] { "" };
            }

            // si el texto ya entra, lo devolvemos inmediatamente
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

            // copiamos al arreglo definitivo de tamaño exacto
            string[] finalLines = new string[lineCount];
            for (int i = 0; i < lineCount; i++)
            {
                finalLines[i] = tempLines[i];
            }

            return finalLines;
        }

        // dibuja el borde inferior de una caja centrada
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

        // dibuja el logo en bloques con una sombra desplazada abajo a la derecha (efecto 3d)
        // la sombra se genera sola: donde hay un espacio pero arriba a la izquierda
        // habia un bloque, se dibuja un ░ en el color de sombra
        public static void WriteLogoWithShadow(string logo, ConsoleColor logoColor = ConsoleColor.Cyan, ConsoleColor shadowColor = ConsoleColor.DarkGray)
        {
            string[] lines = logo.Split('\n');

            // ancho maximo de todas las lineas para tratar el logo como una grilla
            int width = 0;
            foreach (string line in lines)
            {
                if (line.Length > width) width = line.Length;
            }

            int windowWidth = Console.WindowWidth;
            if (windowWidth <= 0) windowWidth = TargetWidth;

            // un mismo padding para todas las filas, contando la columna extra de sombra
            int pad = (windowWidth - (width + 1)) / 2;
            string padding = pad > 0 ? new string(' ', pad) : "";

            // recorremos una fila y una columna de mas para que entre la sombra
            for (int row = 0; row <= lines.Length; row++)
            {
                string current = row < lines.Length ? lines[row].PadRight(width) : new string(' ', width);
                string above = row > 0 ? lines[row - 1].PadRight(width) : new string(' ', width);

                Console.Write(padding);
                for (int col = 0; col <= width; col++)
                {
                    char c = col < width ? current[col] : ' ';
                    if (c == '█')
                    {
                        Console.ForegroundColor = logoColor;
                        Console.Write('█');
                    }
                    else if (col > 0 && above[col - 1] == '█')
                    {
                        Console.ForegroundColor = shadowColor;
                        Console.Write('░');
                    }
                    else
                    {
                        Console.Write(' ');
                    }
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }

        // muestra la animacion de entrada con el logo ASCII y la barra de progreso
        // se puede usar alguna pagina para generar el ASCII
        public static void ShowIntro()
        {
            Console.Clear();
            Console.CursorVisible = false;

            // la parte de UTN lleva espacios a la izquierda para quedar centrada
            // respecto del bloque de arriba, asi todo el logo es una sola grilla
            string asciiLogo =
                " ████  ██  ██ ██████  ████  ██    ██  ████  ██████  ████   █████\n" +
                "██  ██ ██  ██   ██   ██  ██ ███  ███ ██  ██   ██   ██  ██ ██    \n" +
                "██████ ██  ██   ██   ██  ██ ██ ██ ██ ██████   ██   ██████  ████ \n" +
                "██  ██ ██  ██   ██   ██  ██ ██    ██ ██  ██   ██   ██  ██     ██\n" +
                "██  ██  ████    ██    ████  ██    ██ ██  ██   ██   ██  ██ █████ \n" +
                "\n" +
                "                     ██  ██ ██████ ██   ██\n" +
                "                     ██  ██   ██   ███  ██\n" +
                "                     ██  ██   ██   ██ █ ██\n" +
                "                     ██  ██   ██   ██  ███\n" +
                "                      ████    ██   ██   ██\n";

            Console.WriteLine("\n\n");
            WriteLogoWithShadow(asciiLogo, ConsoleColor.Cyan, ConsoleColor.DarkGray);
            Console.WriteLine("\n");
            WriteCentered("Cargando el sistema de reconocimiento...", ConsoleColor.DarkGray);
            Console.WriteLine();
            
            DrawProgressBar(1500); // 1.5 segundos de carga
            
            Console.CursorVisible = true;
            Console.Clear();
        }

        // dibuja una barra de carga animada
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
                // estos simbolos █, ░ mejor encontrarlos en la web
                string filled = new string('█', filledWidth);
                string empty = new string('░', barWidth - filledWidth);

                Console.Write($"\r{padding}[{filled}{empty}] {i}%");
                Thread.Sleep(sleepTime);
            }
            Console.WriteLine();
        }
    }
}
