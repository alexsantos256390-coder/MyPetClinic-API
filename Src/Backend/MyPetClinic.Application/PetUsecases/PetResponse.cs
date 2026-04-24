
namespace MyPetClinic.Application.PetUsecases;

public class PetResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Tipo { get; set; }

    public List<AgendamentoResponse> Agendamentos { get; set; }


}
