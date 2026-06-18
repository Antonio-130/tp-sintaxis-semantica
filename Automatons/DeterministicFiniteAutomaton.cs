namespace TpSintaxisSemantica
{
    // Clase auxiliar para definir una transición de estado en el autómata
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

        private readonly string _initialState;
        private readonly string[] _acceptingStates;
        private readonly Transition[] _transitions;

        public DeterministicFiniteAutomaton(
            string name,
            string description,
            string initialState,
            string[] acceptingStates,
            Transition[] transitions)
        {
            Name = name;
            Description = description;
            _initialState = initialState;
            _acceptingStates = acceptingStates;
            _transitions = transitions;
        }

        public bool Recognize(string input)
        {
            if (input == null) return false;

            string currentState = _initialState;

            foreach (char symbol in input)
            {
                string? nextState = GetNextState(currentState, symbol);
                if (nextState == null)
                {
                    // Si no hay transición definida para el símbolo, caemos en un estado de error
                    return false;
                }
                currentState = nextState;
            }

            // Comprobamos si el estado final se encuentra en los estados de aceptación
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
            // Buscamos una transición que coincida con el estado actual y el símbolo ingresado
            foreach (Transition transition in _transitions)
            {
                if (transition.SourceState == currentState && transition.Symbol == symbol)
                {
                    return transition.TargetState;
                }
            }
            return null; // Retorna null si no se encuentra ninguna transición (estado de error)
        }
    }
}
