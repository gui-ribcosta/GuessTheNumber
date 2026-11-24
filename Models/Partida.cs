namespace GuessTheNumber.Models;

public class Partida
{
    public string Nivel { get; set; } = "facil";
    public int NumeroMaximo { get; set; }
    public int LimiteTentativas { get; set; }
    public int NumeroSecreto { get; set; }
    public int Tentativas { get; set; }
    public bool Encerrada { get; set; }
    public string Mensagem { get; set; } = "Digite seu primeiro palpite. Boa sorte!";

    public static Partida Criar(string? nivel)
    {
        var partida = new Partida { Nivel = nivel is "medio" or "dificil" ? nivel : "facil" };
        (partida.NumeroMaximo, partida.LimiteTentativas) = partida.Nivel switch
        {
            "medio" => (100, 10),
            "dificil" => (1000, 15),
            _ => (10, 5)
        };
        partida.NumeroSecreto = Random.Shared.Next(1, partida.NumeroMaximo + 1);
        return partida;
    }

    public void Adivinhar(int? palpite)
    {
        if (Encerrada) return;
        if (palpite is null || palpite < 1 || palpite > NumeroMaximo)
        {
            Mensagem = $"Digite um número inteiro entre 1 e {NumeroMaximo}. Nenhuma tentativa foi descontada.";
            return;
        }
        Tentativas++;
        if (palpite == NumeroSecreto)
        {
            Encerrada = true;
            Mensagem = $"Você acertou! O número era {NumeroSecreto}. Tentativas usadas: {Tentativas}.";
        }
        else if (Tentativas >= LimiteTentativas)
        {
            Encerrada = true;
            Mensagem = $"As tentativas acabaram! O número era {NumeroSecreto}. Tente outra vez!";
        }
        else
        {
            Mensagem = palpite < NumeroSecreto ? "O número secreto é maior. Tente novamente!" : "O número secreto é menor. Tente novamente!";
        }
    }
}
