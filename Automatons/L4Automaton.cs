namespace TpSintaxisSemantica
{
    public class L4Automaton : DeterministicFiniteAutomaton
    {
        public L4Automaton() : base(
            name: "Autómata 2 (L₄ = {(ab)ⁿ · (cᵖ | b)})",
            description: "Reconoce cadenas que comienzan con una o más repeticiones de 'ab', seguidas de cero o más 'c', O seguidas de exactamente una 'b' (sólo minúsculas).",
            initialState: "q0",
            acceptingStates: new string[] { "q2", "q3", "q4" },
            transitions: new Transition[]
            {
                new Transition("q0", 'a', "q1"),
                new Transition("q1", 'b', "q2"),
                new Transition("q2", 'a', "q1"),
                new Transition("q2", 'c', "q3"),
                new Transition("q2", 'b', "q4"),
                new Transition("q3", 'c', "q3")
            },
            condition: "con n ≥ 1 ∧ p ≥ 0")
        {
        }
    }
}
