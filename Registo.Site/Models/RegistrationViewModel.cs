using System.ComponentModel.DataAnnotations;

namespace Registo.Site.Models;

public class RegistrationViewModel : IValidatableObject
{
    public const string NifEntityTypeMismatchMessage = "NIF não compatível com o tipo de entidade";

    private const string EmailAtom = @"[\p{L}\p{N}!#$%&'*+/=?^_`{|}~-]+";
    private const string DomainLabel = @"[\p{L}\p{Nd}](?:[\p{L}\p{Nd}-]*[\p{L}\p{Nd}])?";
    private const string EmailPattern = EmailAtom + @"(?:\." + EmailAtom + ")*@(?:" + DomainLabel + @"\.)+\p{L}{2,}";

    [Display(Name = "Primeiro Nome")]
    [Required(ErrorMessage = "Introduza o primeiro nome.")]
    [StringLength(20, ErrorMessage = "O primeiro nome pode ter até 20 caracteres.")]
    [RegularExpression(@"\p{L}+", ErrorMessage = "O primeiro nome deve conter apenas letras, sem espaços.")]
    public string? FirstName { get; set; }

    [Display(Name = "Último Nome")]
    [Required(ErrorMessage = "Introduza o último nome.")]
    [StringLength(20, ErrorMessage = "O último nome pode ter até 20 caracteres.")]
    [RegularExpression(@"\p{L}+", ErrorMessage = "O último nome deve conter apenas letras, sem espaços.")]
    public string? LastName { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Introduza o email.")]
    [StringLength(50, ErrorMessage = "O email pode ter até 50 caracteres.")]
    [RegularExpression(EmailPattern, ErrorMessage = "Introduza um email válido, por exemplo nome@dominio.pt.")]
    public string? Email { get; set; }

    [Display(Name = "NIF")]
    [Required(ErrorMessage = "Introduza o NIF.")]
    [RegularExpression("[0-9]{9}", ErrorMessage = "O NIF deve ter nove dígitos.")]
    public string? Nif { get; set; }

    [Display(Name = "Tipo de entidade")]
    [Required(ErrorMessage = "Selecione o tipo de entidade.")]
    [RegularExpression("Particular|Empresa|Outros", ErrorMessage = "Selecione Particular, Empresa ou Outros.")]
    public string? EntityType { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Nif is not { Length: 9 } nif || !nif.All(char.IsAsciiDigit))
        {
            yield break;
        }

        var sum = 0;
        for (var index = 0; index < 8; index++)
        {
            sum += (nif[index] - '0') * (9 - index);
        }

        var remainder = sum % 11;
        var checkDigit = remainder < 2 ? 0 : 11 - remainder;
        if (nif[8] - '0' != checkDigit)
        {
            yield return new ValidationResult("O dígito de controlo do NIF é inválido.", [nameof(Nif)]);
            yield break;
        }

        var nifEntityType = nif[0] switch
        {
            '1' or '2' or '3' => "Particular",
            '4' when nif[1] == '5' => "Particular",
            '5' => "Empresa",
            '6' => "Outros",
            // Comentário adicionado propositadamente para mostrar 1 caso de teste a falhar :)
            //_ when nif.AsSpan(0, 2) is "70" or "71" or "72" or "74" or "75" or "77" or "78" or "79" or "90" or "91" or "98" or "99" => "Outros",
            _ => null
        };

        if (nifEntityType is null)
        {
            yield return new ValidationResult("O prefixo do NIF é inválido.", [nameof(Nif)]);
        }
        else if (nifEntityType != EntityType)
        {
            yield return new ValidationResult(NifEntityTypeMismatchMessage, [nameof(Nif)]);
        }
    }
}
