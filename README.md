\# Product Catalog API



REST API em ASP.NET Core (.NET 10) para gerir Product Types e Products, com EF Core 10 + SQLite.



\## Como correr



\### Opção A — Docker (API + Keycloak)

```bash

docker compose up --build

```

\- API e documentação: http://localhost:5000/scalar

\- Keycloak: http://localhost:8080 (admin / admin)



\### Opção B — Visual Studio / dotnet CLI

1\. `docker compose up -d keycloak` (só necessário para endpoints de escrita)

2\. `dotnet run --project src/ProductCatalog.Api` ou F5 no Visual Studio

3\. Em Development as migrations são aplicadas no arranque.

&#x20;  Manualmente: `dotnet ef database update --project src/ProductCatalog.Api`



\### Obter um token

Bash (Linux, macOS, Git Bash):

```bash
curl -X POST http://localhost:8080/realms/product-catalog/protocol/openid-connect/token -d grant_type=client_credentials -d client_id=product-catalog-client -d client_secret=dev-secret-change-me
```

PowerShell (Windows):

```powershell
curl.exe -X POST http://localhost:8080/realms/product-catalog/protocol/openid-connect/token -d "grant_type=client_credentials" -d "client_id=product-catalog-client" -d "client_secret=dev-secret-change-me"
```

Usar o `access_token` devolvido no cabeçalho `Authorization: Bearer <token>`. O token expira em 5 minutos.



\### Testes

```bash

dotnet test

```



\## Endpoints

| Método | Rota | Auth |

|---|---|---|

| GET | /api/product-types, /api/product-types/{id} | Público |

| POST/PUT/DELETE | /api/product-types\[/{id}] | Bearer |

| GET | /api/products?page=1\&pageSize=10\&name=..., /api/products/{id} | Público |

| POST/PUT/DELETE | /api/products\[/{id}] | Bearer |



\## Decisões técnicas

\- \*\*Controllers + camada de serviços\*\*: controllers finos só com HTTP; regras de negócio nos serviços, testáveis sem HTTP.

\- \*\*Result pattern\*\* em vez de exceções para casos esperados (not found, conflict, validação de negócio).

\- \*\*DTOs separados das entidades\*\*: os campos readOnly não existem nos requests e `UnmappedMemberHandling.Disallow` rejeita-os com 400.

\- \*\*ProblemDetails (RFC 9457)\*\* em todos os erros, chaves de validação em camelCase.

\- \*\*Consultas\*\*: projeções com `Select` geram um único `INNER JOIN` com só as colunas necessárias, `AsNoTracking`, sem N+1. Ordenação estável (nome, id) para paginação consistente; filtro com `LIKE` escapado e índice em `DisplayName`.

\- \*\*Delete de Product Type com produtos\*\*: verificado no serviço (409) e garantido na BD com FK `ON DELETE RESTRICT`.

\- \*\*Timestamps\*\* preenchidos centralmente no `SaveChanges` via `IAuditable`, com `TimeProvider` injetável para testes; guardados e devolvidos em UTC.

\- \*\*SQLite\*\*: zero configuração para quem avalia. As configurações EF são portáveis para PostgreSQL / SQL Server.

\- \*\*Tags\*\* como primitive collection do EF Core (coluna JSON).

\- \*\*`productTypeId` inexistente = 400\*\* (erro num campo do corpo), não 404.

\- \*\*JWT com Keycloak\*\*: realm importado automaticamente; client credentials; a API valida emissor, audiência e assinatura. GETs públicos.

\- \*\*Exceções inesperadas\*\* tratadas num `IExceptionHandler` global: devolvem ProblemDetails 500 com `traceId` e sem detalhes internos, e o Serilog regista a exceção completa com o mesmo identificador. Logs estruturados na consola e uma linha por pedido (`UseSerilogRequestLogging`).

\- \*\*Testes\*\*: unitários com SQLite em memória (relacional, ao contrário do provider InMemory); integração com `WebApplicationFactory` e um handler de autenticação de teste.



\## Melhorias futuras

\- PostgreSQL em produção (SQLite não ordena/compara `decimal` no servidor e tem concorrência de escrita limitada).

\- Concorrência otimista (row version / ETag + `If-Match`) para evitar lost updates no PUT.

\- `codeName` único por recurso, se o negócio o exigir.

\- Paginação e filtro também em Product Types;

\- Autorização por roles/scopes (ex.: `catalog:write`) em vez de só "autenticado".

\- FluentValidation para regras mais ricas; PATCH para atualizações parciais.

\- Observabilidade: OpenTelemetry (traces e métricas).

\- Rate limiting e versionamento da API.

\- Segredos fora do repositório (user-secrets / variáveis de ambiente);

