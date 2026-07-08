namespace TpSintaxisSemantica
{
    public class L3Automaton : DeterministicFiniteAutomaton
    {
        public L3Automaton() : base(
            name: "Autómata 1 (L₃ = aⁿb)",
            description: "Reconoce cadenas compuestas de cero o más 'a' seguidas de exactamente una 'b' (sólo minúsculas).",
            initialState: "q0",
            acceptingStates: new string[] { "q1" },
            transitions: new Transition[]
            {
                new Transition("q0", 'a', "q0"),
                new Transition("q0", 'b', "q1")
            },
            condition: "con n ≥ 0")
        {
        }
    }
}
