using Microsoft.AspNetCore.Mvc;
using ScreenSound.API.Requests;
using ScreenSound.Banco;
using ScreenSound.Modelos;

namespace ScreenSound.API.Endpoints
{
    public static class MusicasExtensions
    {
        public static void AddEndpointsMusicas(this WebApplication app)
        {
            app.MapGet("/Musicas", ([FromServices] DAL<Musica> dal) =>
            {
                return Results.Ok(dal.Listar());
            });
            app.MapGet("/Musicas/{nome}", ([FromServices] DAL<Musica> dal, [FromRoute] string nome) =>
            {
                var musicas = dal.RecuperarPor(a => a.Nome.ToUpper().Equals(nome.ToUpper()));
                if (musicas is null)
                {
                    return Results.NotFound();
                }
                else
                {
                    return Results.Ok(musicas);
                }
            });
            app.MapPost("/Musicas", ([FromBody] Musica musica, [FromServices] DAL<Musica> dal) => {
                dal.Adicionar(musica);
                return Results.Ok("Adicionado");
            });

            app.MapPut("/Musicas", ([FromServices] DAL<Musica> dal, [FromBody] MusicaRequestEdit musicaRequestEdit) => {
                var musicaAAtualizar = dal.RecuperarPor(a => a.Id == musicaRequestEdit.Id);
                if (musicaAAtualizar is null)
                {
                    return Results.NotFound();
                }
                musicaAAtualizar.Nome = musicaRequestEdit.nome;
                musicaAAtualizar.AnoLancamento = musicaRequestEdit.anoLancamento;

                dal.Atualizar(musicaAAtualizar);
                return Results.Ok();
            });
            app.MapDelete("/Musicas/{id}", ([FromRoute] int id, [FromServices] DAL<Musica> dal) => {
                var musica = dal.RecuperarPor(a => a.Id.Equals(id));
                if (musica is not null)
                {
                    dal.Deletar(musica);
                    return Results.Ok("Apagado");
                }
                else
                {
                    return Results.NotFound();
                }
            });
        }
    }
}
