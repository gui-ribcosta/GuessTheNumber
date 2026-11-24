using System.Text.Json;
using GuessTheNumber.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GuessTheNumber.Pages;

public class JogoModel : PageModel
{
    private const string Chave = "Partida";
    public Partida Partida { get; private set; } = null!;

    public void OnGet(string? nivel)
    {
        Partida = Carregar()!;
        if (nivel is not null || Partida is null)
        {
            Partida = Partida.Criar(nivel);
            Salvar();
        }
    }

    public IActionResult OnPost(int? palpite)
    {
        var partida = Carregar();
        if (partida is null) return RedirectToPage("/Index");
        Partida = partida;
        Partida.Adivinhar(ModelState.IsValid ? palpite : null);
        Salvar();
        // O redirecionamento evita reenviar o palpite ao atualizar a página.
        return RedirectToPage("/Jogo");
    }

    public IActionResult OnPostReiniciar()
    {
        Partida = Partida.Criar(Carregar()?.Nivel);
        Salvar();
        return RedirectToPage("/Jogo");
    }

    private Partida? Carregar()
    {
        var json = HttpContext.Session.GetString(Chave);
        return json is null ? null : JsonSerializer.Deserialize<Partida>(json);
    }

    private void Salvar() => HttpContext.Session.SetString(Chave, JsonSerializer.Serialize(Partida));
}
