
using MyPetClinic.Domain.Enums;

namespace MyPetClinic.Application.PetUsecases;

public class CriarPetRequest
{

    public string Nome {  get; set; } = string.Empty;

    public TipoPet tipo { get; set; }

    public DateTime Data { get; set; }

    public TipoAtendimento TipoAtendimento { get; set; }

}
