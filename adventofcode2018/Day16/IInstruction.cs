namespace adventofcode2018.Day16
{
    internal interface IInstruction
    {
        Register Execute(Register initialRegister, int a, int b, int c);
    }
}
