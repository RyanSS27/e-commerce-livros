# 📚 E-Commerce de Livros — Manter Cadastro de Fornecedores (CDU01)

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <img src="https://img.shields.io/badge/C%23-13-239120?logo=csharp&logoColor=white" alt="C# 13">
  <img src="https://img.shields.io/badge/MariaDB-003545?logo=mariadb&logoColor=white" alt="MariaDB">
  <img src="https://img.shields.io/badge/EF_Core-10-512BD4" alt="Entity Framework Core">
  <img src="https://img.shields.io/badge/Architecture-Clean_Architecture-orange" alt="Clean Architecture">
  <img src="https://img.shields.io/badge/Patterns-Facade%20%7C%20DAO%20%7C%20Strategy-009688" alt="Design Patterns">
</p>

Projeto acadêmico desenvolvido para a disciplina de **Engenharia de Software 3** (FATEC Mogi das Cruzes), com foco na aplicação prática de **análise de requisitos**, **fluxos de negócio** e **Design Patterns** (`Facade`, `DAO` e `Strategy`) estruturados sobre **Clean Architecture**.

O sistema implementa o caso de uso **CDU01 — Manter Cadastro de Fornecedores**, responsável por gerenciar o ciclo de vida das empresas fornecedoras de livros da plataforma, servindo como pré-requisito para o controle de entrada em estoque.

---

## 🚀 Funcionalidades e Regras de Negócio (CDU01)

- **Inclusão e Alteração (`RF0081`, `RF0082`, `RN0081`, `RN0082`):** Cadastro e atualização de dados cadastrais, endereço completo e múltiplos telefones, preservando o status atual durante a edição.
- **Identificação e Unicidade de CNPJ (`RN0083`, `RNF0081`):** Geração automática de código único pelo banco de dados e bloqueio de cadastro duplicado com o mesmo CNPJ, independentemente de o fornecedor estar ativo ou inativo.
- **Inativação e Ativação Lógica (`RF0083`, `RF0084`, `RN0084`, `RN0085`, `RN0086`):** Exclusão lógica mediante associação obrigatória de categoria e justificativa, mantendo o histórico de movimentações e restringindo novas entradas em estoque apenas a fornecedores ativos.
- **Consulta Parametrizada e Visualização (`RF0085`, `RNF0011`):** Busca por filtros isolados ou combinados (código, razão social, nome fantasia, CNPJ, cidade, estado e status) e visualização detalhada do registro.
- **Auditoria e Carga de Domínios (`RNF0012`, `RNF0013`):** Registro automático de data, hora, usuário responsável e snapshot dos dados alterados em toda operação de escrita, além de carga inicial das tabelas de domínio (estados, países, tipos de logradouro, tipos de telefone e categorias).

---

## 🛠️ Tecnologias e Conceitos

- **.NET 10 / C#**
- **MariaDB**
- **Entity Framework Core**
- **API REST**

### Arquitetura e Padrões de Projeto

- **Clean Architecture:** Isolamento do núcleo de domínio em relação às camadas de aplicação, persistência e apresentação.
- **Facade (`FornecedorFacade`):** Orquestra os fluxos do caso de uso, permissões, transações e registros de auditoria.
- **Strategy (`IStrategy`):** Encapsula validações de negócio e complementações de dados em classes coesas e reutilizáveis.
- **DAO (`IDAO<T>` / `DaoBase<T>`):** Abstrai o acesso a dados e encapsula consultas filtradas com LINQ.
- **DTOs e Injeção de Dependência**

---

## 🏗️ Estrutura do Projeto

```text
📁 e-commerce-livros/
├── 📁 documentacao/                   # Artefatos de engenharia (DRS, CDU01, Matriz de Rastreabilidade e diagramas)
│
├── 📁 ECommerceAPI/                   # Back-end em .NET 10 (Clean Architecture)
│   ├── 📁 Dominio/                    # Núcleo puro de negócio (zero dependências externas)
│   │   ├── 📁 Comum/                  # Classes base (EntidadeDominio, EntidadeAuditavel) e utilitários
│   │   ├── 📁 Entities/               # Entidades de negócio (Fornecedor, Endereco, Telefone, HistoricoStatus, Auditoria)
│   │   ├── 📁 Enums/                  # Enumerações de status e tipo de movimentação
│   │   └── 📁 Interfaces/             # Contratos de comportamento do domínio (IInativavel)
│   │
│   ├── 📁 Application/                # Casos de uso, regras de negócio e contratos
│   │   ├── 📁 DTOs/                   # Filtros de consulta e objeto padronizado Resultado<T>
│   │   ├── 📁 Facades/                # Orquestração dos fluxos do caso de uso (IFachada<T>, FornecedorFacade)
│   │   ├── 📁 Interfaces/             # Contratos de acesso a dados (IDAO<T>)
│   │   └── 📁 Strategies/             # Regras de complementação e subpasta Validacoes/
│   │
│   ├── 📁 Infrastructure/             # Camada de persistência (EF Core + MariaDB)
│   │   └── 📁 Persistence/
│   │       ├── 📁 Context/            # AppDbContext
│   │       ├── 📁 DAOs/               # DaoBase<T> e DAOs especializados
│   │       ├── 📁 Mappings/           # Configurações Fluent API e carga inicial de domínios
│   │       └── 📁 Migrations/         # Migrações do banco de dados
│   │
│   └── 📁 WebApi/                     # Camada de apresentação HTTP
│       ├── 📁 Controllers/            # Endpoints REST
│       └── 📄 Program.cs              # Configuração de injeção de dependência e pipeline
│
├── 📁 front-end/                      # Interface web da aplicação
├── 📄 .gitignore
├── 📄 LICENSE
└── 📄 README.md
```

---

## 🔗 Endpoints da API

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| **POST** | `/api/fornecedores` | Cadastra um novo fornecedor |
| **GET** | `/api/fornecedores` | Consulta fornecedores com filtros combinados ou isolados |
| **GET** | `/api/fornecedores/{id}` | Visualiza os detalhes completos de um fornecedor |
| **PUT** | `/api/fornecedores/{id}` | Altera os dados cadastrais de um fornecedor |
| **PATCH** | `/api/fornecedores/{id}/inativar` | Inativa um fornecedor mediante categoria e justificativa |
| **PATCH** | `/api/fornecedores/{id}/ativar` | Reativa um fornecedor mediante categoria e justificativa |

---

## ⚙️ Configuração do Ambiente Local

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [MariaDB](https://mariadb.org/)

### 1. Clonar o repositório

```bash
git clone [https://github.com/RyanSS27/e-commerce-livros.git](https://github.com/RyanSS27/e-commerce-livros.git)
cd e-commerce-livros/ECommerceAPI
dotnet restore
```

### 2. Configurar a conexão com o MariaDB

Configure a string de conexão no `appsettings.json` ou via **User Secrets**:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=ecommerce_livros;User=root;Password=SUA_SENHA;"
```

### 3. Aplicar as migrations e executar

```bash
dotnet ef database update --project Infrastructure --startup-project WebApi
dotnet run --project WebApi
```

---

## 🏁 Conclusão

Este projeto demonstra a implementação estruturada de um caso de uso corporativo utilizando **.NET 10**, **MariaDB** e **Clean Architecture**, evidenciando como os padrões **Facade**, **DAO** e **Strategy** trabalham em conjunto para manter as regras de negócio isoladas, rastreáveis e aderentes à documentação de requisitos.
