using System.ComponentModel.DataAnnotations;

namespace Restaurante.Application.Validations;

public class NomeUnicoAttribute : ValidationAttribute
{
    // Neste exemplo, somente valida formato
    public override bool IsValid(object value)
    {
        if (value is string nome)
            return !string.IsNullOrWhiteSpace(nome);

        return false;
    }
}
