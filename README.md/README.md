# API RESTful - Produtos e Categorias

Projeto desenvolvido em ASP.NET Core com Entity Framework Core e SQLite.

O objetivo deste projeto é demonstrar a construção de uma API RESTful aplicando boas práticas de desenvolvimento, arquitetura em camadas, utilização de DTOs, validações de dados e regras de negócio.

---

# Tecnologias Utilizadas

- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- C#

---

# Estrutura do Projeto

- Controllers
- Services
- DTOs
- Models
- Data (DbContext)

---

# Como Executar o Projeto

## 1. Restaurar dependências

```bash
dotnet restore
```

## 2. Aplicar migrations

```bash
dotnet ef database update
```

## 3. Executar a aplicação

```bash
dotnet run
```

A API estará disponível em:

```text
http://localhost:5000
```

---

# Funcionalidades Implementadas

## Categorias

- Criar categoria
- Listar categorias
- Buscar categoria por ID
- Editar categoria
- Excluir categoria

## Produtos

- Criar produto
- Listar produtos
- Buscar produto por ID
- Editar produto
- Excluir produto

## Paginação

Exemplo:

```http
GET /api/produto?pageNumber=1&pageSize=10
```

## Validações

- Nome obrigatório
- Preço maior que zero
- Categoria obrigatória

## Regras de Negócio

- Nome do produto armazenado com a primeira letra maiúscula
- Ordenação dos produtos pelo menor preço
- Aplicação de marcador para produtos em promoção
- Aplicação de desconto progressivo por quantidade

---

# Desconto Progressivo

A aplicação realiza desconto automático conforme a quantidade informada:

- Quantidade maior que 5: 5% de desconto
- Quantidade maior que 10: 10% de desconto
- Quantidade maior que 20: 15% de desconto

---

# Exemplo de JSON para Criação de Produto

O JSON deve conter apenas os campos necessários para criação do produto.

```json
{
  "nome": "Arroz",
  "descricao": "Arroz branco 5kg",
  "preco": 29.90,
  "categoriaId": 1,
  "quantidade": 10
}
```

Não é necessário enviar:
- id
- objeto categoria

---

# Exemplo de JSON para Atualização de Produto

```json
{
  "nome": "Macarrão",
  "descricao": "Rápido e fácil",
  "preco": 19.90,
  "categoriaId": 1,
  "quantidade": 5
}
```

---

# Exemplo de Resposta da API

```json
{
  "dados": {
    "id": 1,
    "nome": "Arroz",
    "descricao": "Arroz branco 5kg",
    "preco": 26.91,
    "categoriaId": 1
  },
  "status": true,
  "mensagem": "Produto criado com sucesso"
}
```

---

# Observações Técnicas

- Utilização de DTOs para evitar referência circular
- Regras de negócio implementadas na camada de Service
- Tratamento de erros utilizando ResponseModel
- Entity Framework Core utilizado para persistência de dados
- SQLite utilizado como banco de dados da aplicação

---

# Autor

Projeto desenvolvido para avaliação técnica utilizando ASP.NET Core e SQLite.