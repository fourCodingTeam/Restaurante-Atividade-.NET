using System.ComponentModel.DataAnnotations;

public class PrecoMinimoAttribute : ValidationAttribute
{
    private readonly decimal _minValue;

    public PrecoMinimoAttribute(string minValue)
    {
        _minValue = decimal.Parse(minValue);
        ErrorMessage = $"O preço deve ser pelo menos {_minValue}.";
    }

    public override bool IsValid(object value)
    {
        return value is decimal preco && preco >= _minValue;
    }
}
