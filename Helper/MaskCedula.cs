namespace Helper;

public static  class MasckId
{
    public static string MaskCedula(string cedula)
{
    if (string.IsNullOrEmpty(cedula) || cedula.Length < 4)
        return cedula;

    return cedula.Substring(0, cedula.Length - 4) + "****";
}

}