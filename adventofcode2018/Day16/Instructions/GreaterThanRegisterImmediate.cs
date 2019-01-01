namespace adventofcode2018.Day16.Instructions
{
    internal class GreaterThanRegisterImmediate : IInstruction
    {
        public Register Execute(Register initialRegister, int a, int b, int c)
        {
            var register = new Register(initialRegister);

            var result = register.GetValue(a) > b ? 1 : 0;
            register.SetValue(c, result);

            return register;
        }
    }
}