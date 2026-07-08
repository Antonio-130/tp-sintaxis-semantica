namespace TpSintaxisSemantica
{
    // interfaz que define el contrato de todos los automatas.
    // se podria usar una clase abstracta en su lugar. Pero romperia con la logica en los tests
    public interface IAutomaton
    {
        string Name { get; }
        string Description { get; }
        // condicion formal del lenguaje (ej: "con n ≥ 1 ∧ p ≥ 0"), vacia si no aplica
        string Condition { get; }
        bool Recognize(string input);
    }
}
