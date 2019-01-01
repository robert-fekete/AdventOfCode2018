namespace adventofcode2018.Day16.Instructions
{
    internal class EqualityImmediateRegister : IInstruction
    {
        public Register Execute(Register initialRegister, int a, int b, int c)
        {
            var register = new Register(initialRegister);

            var result = a == register.GetValue(b) ? 1 : 0;
            register.SetValue(c, result);

            return register;
        }
    }
}