namespace TpSintaxisSemantica
{
    // interfaz que define el contrato de todos los automatas.
    // se podria usar una clase abstracta en su lugar. Pero romperia con la logica en los tests
    public interface IAutomaton
    {
        string Name { get; }
        string Description { get; }
        bool Recognize(string input);
    }
}
