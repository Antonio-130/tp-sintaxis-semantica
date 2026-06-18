namespace TpSintaxisSemantica
{
    public class L5Automaton : DeterministicFiniteAutomaton
    {
        public L5Automaton() : base(
            name: "Autómata 3 (L₅ = aⁿ · w)",
            description: "Reconoce cadenas que comienzan con cero o más 'a's, seguidas de una secuencia de 'b's y 'c's con una cantidad impar de 'c's (sólo minúsculas).",
            initialState: "q0",
            acceptingStates: new string[] { "q2" },
            transitions: new Transition[]
            {
                new Transition("q0", 'a', "q0"),
                new Transition("q0", 'b', "q1"),
                new Transition("q0", 'c', "q2"),
                new Transition("q1", 'b', "q1"),
                new Transition("q1", 'c', "q2"),
                new Transition("q2", 'b', "q2"),
                new Transition("q2", 'c', "q1")
            })
        {
        }
    }
}
