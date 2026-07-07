using System;

namespace TpSintaxisSemantica
{

    // clase para probar los automatas, con cadenas de prueba (derivaciones)
    public static class AutomatonTester
    {
        public static void RunTests()
        {
            Console.WriteLine("Ejecutando pruebas unitarias de autómatas...\n");

            bool allPassed = true;

            allPassed &= TestAutomaton(new L3Automaton(), L3Tests.Cases);
            Console.WriteLine();

            allPassed &= TestAutomaton(new L4Automaton(), L4Tests.Cases);
            Console.WriteLine();

            allPassed &= TestAutomaton(new L5Automaton(), L5Tests.Cases);

            Console.WriteLine($"\nResultado de las pruebas: {(allPassed ? "TODAS PASARON" : "HUBO FALLAS")}");
        }

        // se usa la interfaz para funcione de "manera generica" (binding dinamico)
        private static bool TestAutomaton(IAutomaton automaton, (string Input, bool Expected)[] testCases)
        {
            bool automatonPassed = true;
            Console.WriteLine($"--- Pruebas para: {automaton.Name} ---");

            foreach (var test in testCases)
            {
                bool result = automaton.Recognize(test.Input);
                bool passed = result == test.Expected;
                if (passed)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"[PASS] Entrada: '{test.Input}' => Resultado: {result}");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[FAIL] Entrada: '{test.Input}' => Resultado: {result} (Esperado: {test.Expected})");
                    automatonPassed = false;
                }
            }

            Console.ResetColor();
            return automatonPassed;
        }
    }
}
