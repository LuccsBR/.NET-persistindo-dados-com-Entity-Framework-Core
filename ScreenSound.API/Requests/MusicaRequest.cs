using System.ComponentModel.DataAnnotations;

namespace ScreenSound.API.Requests
{
    public record class MusicaRequest([Required] string nome, [Required] int ArtistaId, int anoLancamento);
    public record MusicaRequestEdit(int Id, string nome, int ArtistaId, int anoLancamento)
    : MusicaRequest(nome, ArtistaId, anoLancamento);

}
