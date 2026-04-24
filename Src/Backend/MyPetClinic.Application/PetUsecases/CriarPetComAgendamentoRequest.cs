using MyPetClinic.Domain.Enums;

public class CriarPetComAgendamentoRequest
{
    public string Nome { get; set; }
    public TipoPet Tipo { get; set; }

    public DateTime Data { get; set; }
    public TipoAtendimento TipoAtendimento { get; set; }
}