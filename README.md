# NZWalks

[![Build e testes](https://github.com/ddcsilva/NZWalks/actions/workflows/ci.yml/badge.svg)](https://github.com/ddcsilva/NZWalks/actions/workflows/ci.yml)

API REST em C# para cadastrar trilhas da Nova Zelândia e encontrar caminhadas por região, dificuldade e distância. A busca retorna os percursos do mais curto ao mais longo e inclui a região e o nível de dificuldade em cada resultado.

**ASP.NET Core 10** · **Entity Framework Core** · **SQLite** · **Swagger** · **xUnit**

## Executar localmente

Com o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) instalado, execute os comandos abaixo.

```bash
git clone https://github.com/ddcsilva/NZWalks.git
cd NZWalks
dotnet run --project NZWalks/NZWalks.API --launch-profile http
```

Abra o [Swagger UI](http://localhost:5164/swagger) para testar as rotas ou consulte o [contrato OpenAPI](http://localhost:5164/swagger/v1/swagger.json).

Na primeira execução em desenvolvimento, o EF Core cria o arquivo `NZWalks/NZWalks.API/nzwalks.db` e insere três caminhadas, duas regiões e três níveis de dificuldade. Os dados persistem entre execuções. A API é uma demonstração local, com operações de escrita sem autenticação.

## Quais trilhas têm até 10 km?

Em outro terminal, consulte as duas primeiras caminhadas dentro do limite.

```bash
curl 'http://localhost:5164/api/caminhadas?ateKm=10&tamanho=2'
```

Com os dados de exemplo, a resposta contém estes dois itens.

| Trilha | Região | Dificuldade | Distância |
| --- | --- | --- | ---: |
| Lake Hayes Walkway | Otago | Fácil | 3,2 km |
| Hooker Valley Track | Canterbury | Moderada | 10 km |

O limite é inclusivo. A terceira trilha, Roys Peak Track, fica de fora por ter 16 km no catálogo de demonstração. As distâncias são ilustrativas.

Você pode combinar `ateKm`, `regiaoId` e `dificuldadeId`. A paginação começa em `pagina=1` e aceita de 1 a 100 itens por página, com `tamanho=10` por padrão. O campo `total` indica quantas trilhas atendem aos filtros antes da paginação.

## Cadastrar uma caminhada

Use os IDs retornados por `GET /api/regioes` e `GET /api/dificuldades`. O exemplo usa a região de Otago e a dificuldade fácil do banco inicial.

```bash
curl -i http://localhost:5164/api/caminhadas \
  -H 'Content-Type: application/json' \
  -d '{
    "nome": "Trilha do mirante",
    "descricao": "Percurso de demonstração com vista para o lago.",
    "distanciaEmKm": 4.5,
    "regiaoId": "20000000-0000-0000-0000-000000000001",
    "dificuldadeId": "10000000-0000-0000-0000-000000000001"
  }'
```

A API responde com `201 Created` e o endereço do novo recurso no cabeçalho `Location`. Use esse endereço para consultar, atualizar ou excluir a caminhada.

| Recurso | Coleção | Item por `/{id}` |
| --- | --- | --- |
| `/api/caminhadas` | GET, POST | GET, PUT, DELETE |
| `/api/regioes` | GET, POST | GET, PUT, DELETE |
| `/api/dificuldades` | GET | — |

Cada região tem uma sigla única de três letras. Tentar repetir uma sigla ou remover uma região com trilhas vinculadas gera `409 Conflict`. Dados inválidos e referências inexistentes geram `400 Bad Request` com os campos que precisam de correção.

## Testes de integração

Na raiz do repositório, execute `dotnet test NZWalks/NZWalks.sln`.

A [suíte de testes](NZWalks/NZWalks.Tests/ApiTests.cs) cria uma instância da API com um arquivo SQLite temporário por teste. Ela verifica o ciclo de cadastro e exclusão, os vínculos entre entidades, os filtros, a paginação e as respostas documentadas no Swagger.

## Origem

O projeto começou em outubro de 2023 como estudo de ASP.NET Core 7, com modelos de domínio em português e um `DbContext`. A versão atual mantém esses modelos e acrescenta as rotas, a persistência local com migrações, os exemplos e os testes.

O curso [Build ASP.NET Core Web API – Scratch To Finish](https://www.udemy.com/course/build-rest-apis-with-aspnet-core-web-api-entity-framework/), de Sameer Saini, tem um [projeto NZWalks](https://github.com/sameer8saini/NZWalks-Solution) com o mesmo domínio e serve como referência relacionada.

[Licença MIT](LICENSE)
