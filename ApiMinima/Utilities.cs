internal class Utilities
{
    // Solución para CS0161: asegúrate de que todas las rutas devuelvan un valor.
    // Solución para IDE0060: usa el parámetro tdparam en la validación.
    internal static string? IsValid(Todo tdparam)
    {
        if (tdparam == null)
            return "El objeto Todo no puede ser nulo.";

        if (string.IsNullOrWhiteSpace(tdparam.Title))
            return "El título no puede estar vacío.";

        if (tdparam.DueBy != null && tdparam.DueBy < DateOnly.FromDateTime(DateTime.Today))
            return "La fecha de vencimiento no puede ser anterior a hoy.";

        // Si todo es válido, retorna null.
        return null;
    }
}