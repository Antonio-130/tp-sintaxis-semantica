using System;
using TpSintaxisSemantica;

// se usan comandos de orden superior, sin el Program()

if (args.Length > 0 && (args[0] == "--test" || args[0] == "-t"))
{
    AutomatonTester.RunTests();
    return;
}

IAutomaton[] automata = new IAutomaton[]
{
    new L3Automaton(),
    new L4Automaton(),
    new L5Automaton()
};

ConsoleMenu menu = new ConsoleMenu(automata);
menu.Run();
