# PlataformaJogos

PlataformaJogos é uma aplicação web construída com ASP.NET Core e Blazor para simular uma pequena loja de jogos. O projeto foi organizado com foco didático: catálogo visual, navegação entre páginas, carrinho em memória e componentes Razor separados por responsabilidade.

## Objetivo do projeto

Este projeto foi desenvolvido para:
- praticar desenvolvimento com C# e Blazor;
- estruturar páginas e layouts com Razor Components;
- aplicar CSS e Bootstrap em uma interface de catálogo;
- simular um fluxo simples de e-commerce com catálogo e carrinho.

## Stack utilizada

- C#
- ASP.NET Core
- Blazor com renderização interativa no servidor
- Razor Components
- CSS
- Bootstrap
- .NET 10

## Funcionalidades atuais

### Página inicial

A rota inicial `/` apresenta:
- banner principal com destaque visual para o projeto;
- seção “Mais vendidos” com cards em rolagem horizontal;
- botão para acessar o catálogo completo;
- layout responsivo corrigido para não estourar horizontalmente ao navegar de volta para Home.

### Catálogo de jogos

A rota `/jogos` exibe:
- cards com imagem, nome, descrição e preço;
- botão para adicionar o item ao carrinho;
- paginação por blocos de 4 jogos;
- controles `Anterior` e `Próximo`;
- indicador de página atual no formato `1 / 3`.

### Carrinho

A rota `/carrinho` mostra:
- os itens adicionados em memória;
- o valor individual de cada jogo;
- o total da compra.

## Estrutura do projeto

### `PlataformaJogos/Components`

Contém a interface principal da aplicação:
- `App.razor`: documento base e carregamento de estilos;
- `Routes.razor`: configuração das rotas;
- `Layout/`: layout principal, menu lateral e estilos do layout;
- `Pages/`: páginas como Home, Jogos e Carrinho.

### `PlataformaJogos/Services`

Contém os serviços usados pela aplicação:
- `CartService`: mantém os itens do carrinho e calcula o total;
- `JogoService`: serviço preparado para fornecer dados dos jogos.

### `PlataformaJogos/Models`

Contém os modelos de domínio, como `Jogo`.

### `PlataformaJogos/wwwroot`

Contém os arquivos estáticos:
- imagens dos jogos;
- folhas de estilo;
- bibliotecas front-end.

### `PlataformaJogos/Program.cs`

Ponto de entrada da aplicação, registro de serviços e configuração do pipeline HTTP.

## Fluxo principal

1. O usuário acessa a Home.
2. O usuário explora os jogos em destaque.
3. O usuário abre o catálogo completo em `/jogos`.
4. O usuário adiciona jogos ao carrinho.
5. O usuário consulta o resumo da compra em `/carrinho`.

## Melhorias recentes

As últimas alterações implementadas no projeto incluem:
- correção da desconfiguração visual ao navegar para a Home;
- ajuste do layout para evitar overflow horizontal causado pelo carrossel;
- atualização do banner principal para usar imagem válida e contraste melhor;
- versionamento dos arquivos CSS no documento base para evitar cache antigo no navegador.

## Como executar localmente

### Pré-requisitos

- SDK do .NET 10 instalado.

### Execução

Na raiz do workspace, execute:

```bash
dotnet run --project PlataformaJogos/PlataformaJogos.csproj
```

Depois, abra no navegador:

```text
http://localhost:5122
```

## Rotas principais

- `/`: página inicial
- `/jogos`: catálogo completo
- `/carrinho`: carrinho de compras
- `/counter`: página padrão de exemplo do template
- `/weather`: página padrão de exemplo do template

## Próximas melhorias sugeridas

- integrar persistência de dados para catálogo e carrinho;
- adicionar acesso direto ao carrinho no menu principal;
- remover ou substituir páginas de exemplo do template (`Counter` e `Weather`);
- implementar filtros por categoria, preço e nome;
- adicionar testes automatizados para serviços e páginas.

## Resumo

PlataformaJogos é uma base de estudo para Blazor com foco em componentes, navegação, catálogo visual e estado simples de carrinho. O projeto já possui fluxo funcional e agora também está documentado de acordo com o comportamento atual da interface.
