# API RESTful - Produtos e Categorias

Projeto desenvolvido em ASP.NET Core com Entity Framework Core e SQLite.

O objetivo é demonstrar boas práticas de desenvolvimento backend, arquitetura em camadas, uso de DTOs e regras de negócio.

---

# Tecnologias utilizadas

- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- C#

---

# Estrutura do projeto

- Controllers
- Services
- DTOs
- Models
- Data (DbContext)

---

# Como executar o projeto

1. Restaurar dependências
dotnet restore

2. Aplicar migrations
dotnet ef database update

3. Executar a API
dotnet run

📌 Funcionalidades
✔ Categorias
Criar categoria
Listar categorias
Buscar por ID
Editar categoria
Excluir categoria
✔ Produtos
Criar produto
Listar produtos com paginação
Buscar produto por ID
Editar produto
Excluir produto

📊 Paginação

Exemplo de uso:

GET /api/produto?pageNumber=1&pageSize=10

📥 Exemplo de JSON - Criar Produto

⚠️ O JSON deve conter apenas os campos necessários:

{
  "nome": "Arroz",
  "descricao": "Arroz branco 5kg",
  "preco": 29.90,
  "categoriaId": 1,
  "quantidade": 10
}

❌ NÃO enviar:

id
objeto categoria
🔄 Exemplo de JSON - Atualizar Produto
{
  "nome": "Macarrão",
  "descricao": "Rápido e fácil",
  "preco": 19.90,
  "categoriaId": 1,
  "quantidade": 5
}

🧠 Regras de negócio aplicadas
Nome do produto sempre com primeira letra maiúscula
Preço deve ser maior que zero
Categoria obrigatória
Validação de entrada de dados
💰 Regra de desconto progressivo

Aplicado automaticamente no produto:

Acima de 5 unidades → 5% de desconto
Acima de 10 unidades → 10% de desconto
Acima de 20 unidades → 15% de desconto
📌 Exemplo de resposta da API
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
🧠 Observações técnicas
Arquitetura em camadas (Controller → Service)
Uso de DTOs para entrada e saída
Entity Framework Core com SQLite
Regras de negócio implementadas na camada de Service
Tratamento de erros com ResponseModel
👨‍💻 Autor

Projeto desenvolvido para avaliação técnica de API RESTful com ASP.NET Core.
