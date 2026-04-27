using PlataformaJogos.Models;

namespace PlataformaJogos.Services
{
    public class JogoService
    {
        // Lista centralizada com todos os jogos da sua pasta images
        private List<Jogo> listaDeJogos = new List<Jogo>
        {
            new Jogo { Id = 1, Nome = "Call of Duty", ImagemUrl = "images/cod.jpg" },
            new Jogo { Id = 2, Nome = "FIFA 23", ImagemUrl = "images/fifa23.jpg" },
            new Jogo { Id = 3, Nome = "GTA 5", ImagemUrl = "images/gta5.jpg" },
            new Jogo { Id = 4, Nome = "Halo", ImagemUrl = "images/halo.jpg" },
            new Jogo { Id = 5, Nome = "Mario", ImagemUrl = "images/mario.jpg" },
            new Jogo { Id = 6, Nome = "Minecraft", ImagemUrl = "images/minecraft.jpg" },
            new Jogo { Id = 7, Nome = "Pokemon", ImagemUrl = "images/pokemon.jpg" },
            new Jogo { Id = 8, Nome = "Sonic", ImagemUrl = "images/sonic.jpg" },
            new Jogo { Id = 9, Nome = "Street Fighter", ImagemUrl = "images/streetfighter.jpg" },
            new Jogo { Id = 10, Nome = "Zelda", ImagemUrl = "images/zelda.jpg" }
        };

        // Retorna a lista para ser exibida no Index.razor ou Jogos.razor
        public List<Jogo> ObterJogos()
        {
            return listaDeJogos;
        }

        // Remove o jogo da lista interna
        public void RemoverJogo(Jogo jogo)
        {
            var item = listaDeJogos.FirstOrDefault(j => j.Id == jogo.Id);
            if (item != null)
            {
                listaDeJogos.Remove(item);
            }
        }
    }
}