namespace TpSintaxisSemantica
{
    public interface IAutomaton
    {
        string Name { get; }
        string Description { get; }
        bool Recognize(string input);
    }
}
