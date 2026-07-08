namespace TpSintaxisSemantica
{
    // clase auxiliar para definir una transicion de estado en el automata
    // sintaxis para transiciones (estado inicial, simbolo, estado al que transisiona)
    //                   Ejemplo: (q0, a, q1)
    public class Transition
    {
        public string SourceState { get; }
        public char Symbol { get; }
        public string TargetState { get; }

        public Transition(string sourceState, char symbol, string targetState)
        {
            SourceState = sourceState;
            Symbol = symbol;
            TargetState = targetState;
        }
    }

    public class DeterministicFiniteAutomaton : IAutomaton
    {
        public string Name { get; }
        public string Description { get; }
        public string Condition { get; }

        // el estado inicial
        private readonly string _initialState;
        // estados finales
        private readonly string[] _acceptingStates;
        // transiciones
        private readonly Transition[] _transitions;

        public DeterministicFiniteAutomaton(
            string name,
            string description,
            string initialState,
            string[] acceptingStates,
            Transition[] transitions,
            string condition = "")
        {
            Name = name;
            Description = description;
            Condition = condition;
            _initialState = initialState;
            _acceptingStates = acceptingStates;
            _transitions = transitions;
        }

        // metodo que reconoce o no una cadena de entrada
        public bool Recognize(string input)
        {
            // ningun automata para los ejemplos, reconoce la cadena vacia epsilon
            if (input == null) return false;

            // arranco en q0
            string currentState = _initialState;

            // vamos letra por letra de la cadena
            foreach (char symbol in input)
            {
                string? nextState = GetNextState(currentState, symbol);
                if (nextState == null)
                {
                    // Si no hay transición definida para el simbolo, caemos en un estado de error
                    return false;
                }
                currentState = nextState;
            }

            // comprobamos si el estado final se encuentra en los estados de aceptación
            foreach (string state in _acceptingStates)
            {
                if (state == currentState)
                {
                    return true;
                }
            }

            return false;
        }

        private string? GetNextState(string currentState, char symbol)
        {
            // buscamos una transicion que coincida con el estado actual y el simbolo ingresado
            foreach (Transition transition in _transitions)
            {
                if (transition.SourceState == currentState && transition.Symbol == symbol)
                {
                    return transition.TargetState;
                }
            }
            return null; // retorna null si no se encuentra ninguna transicion (estado de error)
        }
    }
}
