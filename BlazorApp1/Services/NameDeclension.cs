namespace BlazorApp1.Services;

public static class NameDeclension
{
    public static string ToInstrumental(string firstName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return firstName;

        if (firstName.EndsWith("a"))
            return firstName[..^1] + "ou"; // Jana → Janou

        return firstName + "em"; // Honza → Honzou, Petr → Petrem
    }

    public static string LastInitial(string lastName)
    {
        if (string.IsNullOrWhiteSpace(lastName))
            return "";
        return lastName[0] + ".";
    }
}
