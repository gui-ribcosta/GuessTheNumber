# 🎯 GuessTheNumber

**Um número escondido. Algumas chances. Qual é o seu palpite?**

Um jogo de adivinhação feito com **C# e ASP.NET Core Razor Pages**, criado no contexto da mentoria em grupo **Primeiros Commits**. Você escolhe o desafio, arrisca um número e recebe pistas até acertar — ou acabar o estoque de tentativas. 👀

## 🎮 Escolha sua missão

| Nível | Número escondido | Suas chances |
| :--- | :--- | :---: |
| 🟢 Fácil | De 1 a 10 | 5 |
| 🟡 Médio | De 1 a 100 | 10 |
| 🔴 Difícil | De 1 a 1000 | 15 |

A cada erro, o jogo avisa se o número secreto é **maior** ou **menor** que o seu palpite. Acertou? Vitória! Acabaram as chances? O segredo é revelado e uma nova partida está a um clique.

> 💡 Palpite fora do intervalo ou entrada inválida? Nenhuma tentativa é descontada. Aqui, só chute válido entra na conta.

## 🚀 Do clone ao primeiro palpite

Você precisa do **SDK do .NET 10** instalado.

```bash
git clone https://github.com/gui-ribcosta/GuessTheNumber.git
cd GuessTheNumber
dotnet run --launch-profile http
```

Abra [localhost:5107](http://localhost:5107), escolha um nível e deixe a intuição trabalhar. Ou a lógica. A lógica costuma ajudar. 😄

## 🧩 Por trás do ponto de interrogação

Sem banco de dados e sem JavaScript: as regras rodam no servidor, e as telas usam Razor Pages, HTML e CSS.

| Arquivo ou pasta | O que acontece ali |
| :--- | :--- |
| `Models/Partida.cs` | Sorteia o número, valida palpites e decide o resultado. |
| `Pages/Index.cshtml` | Apresenta os níveis de dificuldade. |
| `Pages/Jogo.cshtml` e `Jogo.cshtml.cs` | Exibem a partida e processam os palpites e o reinício. |
| `wwwroot/css/style.css` | Dá ao jogo suas cores, cartões e interrogações. |
| `Program.cs` | Configura a aplicação e a sessão. |

A partida fica na **sessão do navegador**, com expiração após **30 minutos sem atividade**. Os dados ficam na memória do servidor e se perdem quando a aplicação é reiniciada.

## 🧠 Um truque antes de jogar

Comece pelo meio do intervalo e use cada pista para cortar as possibilidades pela metade. Entre 1 e 100, que tal começar no **50**?

Agora é com você: **quantos palpites até acertar?**
