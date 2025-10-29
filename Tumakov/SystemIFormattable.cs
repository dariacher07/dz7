public class SystemIFormattable
{
    public static bool CheckIs(object parametr) // используем is, чтобы проверить может ли parametr быть приведён к типу IFormattable
    {
        return parametr is IFormattable; ;
    }
    public static bool CheckAs(object parametr) // используем as пытается привести parametr к типу IFormattable
    {
        return parametr as IFormattable != null;
    }
}