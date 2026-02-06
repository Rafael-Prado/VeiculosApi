# VeiculosApi (.NET 8 + EF InMemory + JWT + MediatR + FluentValidation)

API REST para **cadastro e consulta de usuários e veículos**, com autenticação **JWT**.
Arquitetura em camadas conforme solicitado:

- **WebApi** (Controllers, Swagger, AuthN/AuthZ, Middleware)
- **Application** (Services, Commands/Queries/Handlers, Validation, Options)
- **Domain** (Entidades, Enum, Interfaces de Repository)
- **Infra** (DbContext InMemory, Repositórios, Seed)

> **Seed:** ao iniciar, é criado um usuário `admin` / `admin123`.

---

## Como executar (local)

Pré-requisitos:
- .NET SDK 8

Na raiz do projeto:

```bash
dotnet restore
dotnet run --project src/VeiculosApi.WebApi
```

Acesse:
- Swagger: `https://localhost:xxxx/swagger`

---

## Como executar (Docker)

Pré-requisitos:
- Docker

```bash
docker build -t veiculos-api .
docker run --rm -p 8080:8080 veiculos-api
```

Acesse:
- Swagger: `http://localhost:8080/swagger`

---

## Fluxo de uso no Swagger

1. **Cadastrar usuário**
   - `POST /api/usuarios`
2. **Login e gerar token**
   - `POST /api/auth/login`
3. No Swagger, clique em **Authorize** e informe:
   - `Bearer {SEU_TOKEN}`
4. Agora você pode acessar os endpoints de **veículos** (protegidos por JWT).

---

## Exemplos de JSON

### Cadastrar usuário

`POST /api/usuarios`

```json
{
  "nome": "Maria Júlia do Prado",
  "login": "mariajulia",
  "senha": "senha123"
}
```

### Login

`POST /api/auth/login`

```json
{
  "login": "admin",
  "senha": "admin123"
}
```

Resposta:

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer"
}
```

### Cadastrar veículo (JWT obrigatório)

`POST /api/veiculos`

```json
{
  "descricao": "Carro para uso urbano",
  "marca": 2,
  "modelo": "Gol 1.6",
  "opcionais": "Ar, Direção, Vidro elétrico",
  "valor": 45000
}
```

> **Marca** é um Enum. Ex.: `Fiat=1`, `Volkswagen=2`, `Chevrolet=3`, `Ford=4`, `Toyota=5`, `Honda=6`, `Hyundai=7`, `Renault=8`, `Nissan=9`, `Bmw=10`, `MercedesBenz=11`, `Audi=12`, `Outro=99`.

### Atualizar veículo (JWT obrigatório)

`PUT /api/veiculos/{id}`

```json
{
  "descricao": "Carro revisado",
  "marca": 2,
  "modelo": "Gol 1.6",
  "opcionais": "Ar, Direção, Vidro elétrico, Som",
  "valor": 47000
}
```

---

## Regras de negócio implementadas

### Usuário
- Nome: obrigatório, mínimo 3 caracteres
- Login: obrigatório, mínimo 3 caracteres, **único**
- Senha: obrigatória, mínimo 6 caracteres
- Senha armazenada como **hash BCrypt**

### Veículo
- Descrição: obrigatória, máximo 100 caracteres
- Marca: obrigatória (Enum válido)
- Modelo: obrigatório, máximo 30 caracteres
- Valor: se informado, deve ser >= 0

---

## Erros e validação

- **Validação (FluentValidation)** → HTTP 400 (ProblemDetails / ValidationProblemDetails)
- **Login inválido** → HTTP 401
- **Sem token / token inválido nos veículos** → HTTP 401
- **Recurso não encontrado** → HTTP 404
- **Login duplicado** → HTTP 409

---

## Pontos de arquitetura

- Controllers **sem regra de negócio**, apenas HTTP ↔ MediatR
- Serviços em Application encapsulam regras e orquestração
- Infra implementa repositórios e DbContext InMemory
- Pipeline do MediatR executa validações antes dos handlers
- Middleware global converte exceptions em ProblemDetails
