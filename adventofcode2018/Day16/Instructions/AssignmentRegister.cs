namespace adventofcode2018.Day16.Instructions
{
    internal class AssignmentRegister : IInstruction
    {
        public Register Execute(Register initialRegister, int a, int b, int c)
        {
            var register = new Register(initialRegister);

            register.SetValue(c, register.GetValue(a));

            return register;
        }
    }
}