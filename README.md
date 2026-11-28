# 📚 E-Commerce de Livros — Gestão de Fornecedores (CDU01)

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <img src="https://img.shields.io/badge/C%23-13-239120?logo=csharp&logoColor=white" alt="C# 13">
  <img src="https://img.shields.io/badge/EF_Core-9_(Pomelo)-512BD4" alt="EF Core 9">
  <img src="https://img.shields.io/badge/MariaDB-003545?logo=mariadb&logoColor=white" alt="MariaDB">
  <img src="https://img.shields.io/badge/Tests-xUnit_(16_passing)-2EA44F" alt="xUnit">
  <img src="https://img.shields.io/badge/Architecture-Clean_Architecture-orange" alt="Clean Architecture">
  <img src="https://img.shields.io/badge/Patterns-Facade%20%7C%20DAO%20%7C%20Strategy-009688" alt="Design Patterns">
</p>

Sistema Full Stack desenvolvido para a disciplina de **Engenharia de Software 3** (FATEC Mogi das Cruzes), implementando o caso de uso **CDU01 — Manter Cadastro de Fornecedores** como pré-requisito de homologação para o fluxo de entrada em estoque.

Projetado além de um CRUD convencional, o back-end aplica **Clean Architecture**, **Domain-Driven Design (DDD)** e os padrões **Facade**, **DAO** e **Strategy** com rastreabilidade formal de requisitos (`RF`, `RN`, `RNF`), máquina de estados para inativação/ativação lógica, trilha de auditoria em JSON, controle de permissões por perfil e suíte de testes de integração ponta a ponta.

---

## 🚀 Regras de Negócio e Diferenciais Implementados

- **Cadastro e Atualização (`RF0081`, `RF0082`, `RN0081`, `RN0082`):** Persistência de dados cadastrais, endereço completo e múltiplos telefones, mantendo o status atual intacto durante alterações.
- **Higienização e Unicidade de CNPJ (`RN0083`, `RNF0081`):** Normalização automática para dígitos (`CNPJ`, `CEP`, `DDD` e `Telefone`), validação matemática de dígitos verificadores e bloqueio de duplicidade entre fornecedores ativos e inativos.
- **Máquina de Estados e Exclusão Lógica (`RF0083`, `RF0084`, `RN0084`–`RN0086`):** Transições controladas via `IInativavel` (`PrepararInativacao` / `PrepararAtivacao` / `ConfirmarMovimentacaoStatus`), exigindo categoria compatível com o tipo de evento e justificativa obrigatória, preservando todo o histórico.
- **Consulta Parametrizada (`RF0085`, `RNF0011`):** Filtragem dinâmica combinada por código, razão social, nome fantasia, CNPJ, cidade, estado e status.
- **Auditoria e Controle de Acesso (`RNF0012`, `RNF0013`):** Validação de usuário e permissões via cabeçalho `X-Usuario-Id` (`Administrador` vs. `Operador`) e gravação automática de snapshots JSON na tabela `auditorias` a cada operação de escrita.

---

## 🏗️ Arquitetura e Padrões de Projeto

| Camada / Padrão | Responsabilidade na Solução |
| :--- | :--- |
| **Clean Architecture** | Isola o `Dominio` (regras, invariantes e contratos) de `Aplicacao`, `Infraestrutura` e `WebApi`. |
| **Facade (`FornecedorFacade`)** | Orquestra autenticação/permissão, pipeline de validações, persistência e registro de auditoria. |
| **Strategy (`IStrategy<T>`)** | Encapsula cada regra de negócio (`ValidarCnpj`, `ValidarCnpjUnico`, `ValidarEndereco`, `ValidarTelefones`, `ValidarMovimentacaoStatus`, etc.), acumulando todas as mensagens de erro em uma única resposta. |
| **DAO (`IDAO<T>` / `DaoBase<T>`)** | Abstrai o EF Core com implementações especializadas (`FornecedorDao`, `AuditoriaDao`) e genérica (`DominioDao<T>`). |
| **DTOs & Scalar OpenAPI** | Desacopla contratos HTTP das entidades de domínio e expõe documentação interativa em `/scalar/v1`. |

---

## 🖥️ Telas da Aplicação

### Consulta e Listagem de Fornecedores
![Tela de Consulta de Fornecedores](documentacao/telas/tela-01-consulta.png)

### Cadastro e Movimentação de Status
![Tela de Cadastro e Movimentação](documentacao/telas/tela-02-cadastro.png)

---

## 🧪 Testes Automatizados de Integração

A suíte em `ECommerceAPI.Tests` utiliza **xUnit** e `WebApplicationFactory<Program>` executando contra o banco **MariaDB** real, cobrindo **16 cenários**:

- Carga inicial de todos os endpoints de domínio (`/api/dominios/*`).
- Consultas com filtros combinados, busca textual parcial (`LIKE`) e retorno vazio.
- Acúmulo simultâneo de mensagens de erro das *Strategies* e higienização de máscaras (`CNPJ`, `CEP`, `DDD`, `Telefone`).
- Integridade referencial entre `Estado` e `Pais` e bloqueio de CNPJ duplicado.
- Ciclo de vida completo (`POST` -> `PUT` -> `PATCH /inativar` -> `PATCH /ativar`), bloqueios de transição inválida, histórico de status e verificação dos **4 snapshots** gravados em `auditorias`.
- Controle de permissões por perfil (`Administrador` vs. `Operador` e bloqueio de usuário inexistente).

![Saída dos Testes Automatizados](documentacao/testes/print-testes.png)

---

## 📂 Estrutura do Projeto

```text
📁 e-commerce-livros/
├── 📁 documentacao/                        # Artefatos de engenharia, diagramas, telas e evidências de testes
├── 📁 ECommerceAPI/
│   ├── 📁 ECommerceAPI/                    # Projeto principal (.NET 10 Web API)
│   │   ├── 📁 Aplicacao/
│   │   │   ├── 📁 Dtos/                    # Filtro, FiltroFornecedor e Resultado<T>
│   │   │   ├── 📁 Implementacoes/
│   │   │   │   ├── 📁 Fachadas/            # FornecedorFacade e DominioFacade
│   │   │   │   └── 📁 Validacoes/          # 10 Strategies de validação e complementação
│   │   │   └── 📁 Interfaces/              # IFachada<T>, IDAO<T> e IStrategy<T>
│   │   ├── 📁 Dominio/
│   │   │   ├── 📁 Comum/                   # EntidadeDominio, EntidadeAuditavel e Normalizador
│   │   │   ├── 📁 Entities/                # Fornecedor, Endereco, Telefone, HistoricoStatus, Auditoria, Usuario
│   │   │   ├── 📁 Enums/                   # StatusFornecedor e TipoMovimentacaoStatus
│   │   │   └── 📁 Interfaces/              # IInativavel
│   │   ├── 📁 Infraestrutura/
│   │   │   └── 📁 Persistencia/
│   │   │       ├── 📁 Context/             # AppDbContext
│   │   │       ├── 📁 Daos/                # DaoBase<T>, FornecedorDao, AuditoriaDao e DominioDao<T>
│   │   │       └── 📁 Mapeamento/          # Configurações Fluent API (snake_case, índices e FKs)
│   │   ├── 📁 WebApi/
│   │   │   ├── 📁 Controllers/             # FornecedorController e DominiosController
│   │   │   └── 📁 Dtos/                    # Requests, Responses e ApiResponse<T>
│   │   └── 📄 Program.cs                   # Injeção de dependência, pipeline HTTP e Scalar
│   └── 📁 ECommerceAPI.Tests/              # Suíte de testes de integração (xUnit)
├── 📁 front-end/                           # Interface web da aplicação
├── 📄 .gitignore
├── 📄 LICENSE
└── 📄 README.md
```

---

## 🔗 Endpoints da API

> As rotas de fornecedores aceitam o cabeçalho opcional `X-Usuario-Id` (`1` = Administrador [padrão], `2` = Operador). Com a API em execução, a documentação interativa fica disponível em **`/scalar/v1`**.

### Fornecedores (`/api/fornecedores`)

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| **POST** | `/api/fornecedores` | Cadastra um novo fornecedor |
| **GET** | `/api/fornecedores` | Consulta fornecedores com filtros isolados ou combinados |
| **GET** | `/api/fornecedores/{id}` | Visualiza os detalhes completos, telefones e histórico do fornecedor |
| **PUT** | `/api/fornecedores/{id}` | Atualiza dados cadastrais, endereço e telefones |
| **PATCH** | `/api/fornecedores/{id}/inativar` | Inativa o fornecedor mediante categoria de inativação e justificativa |
| **PATCH** | `/api/fornecedores/{id}/ativar` | Reativa o fornecedor mediante categoria de ativação e justificativa |

### Domínios Auxiliares (`/api/dominios`)

| Método | Rota | Descrição |
| :--- | :--- | :--- |
| **GET** | `/api/dominios/paises` | Lista os países cadastrados |
| **GET** | `/api/dominios/estados?paisId={id}` | Lista os estados (com filtro opcional por país) |
| **GET** | `/api/dominios/tipos-logradouro` | Lista os tipos de logradouro |
| **GET** | `/api/dominios/tipos-telefone` | Lista os tipos de telefone |
| **GET** | `/api/dominios/categorias?tipo={tipo}` | Lista categorias de `Inativacao` (`1`) ou `Ativacao` (`2`) |

---

## ⚙️ Configuração e Execução Local

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [MariaDB](https://mariadb.org/)

### 1. Clonar o repositório e restaurar dependências

```bash
git clone https://github.com/RyanSS27/e-commerce-livros.git
cd e-commerce-livros/ECommerceAPI
dotnet restore
```

### 2. Criar o banco de dados e carga inicial

Execute o script DDL + Seeds localizado em `documentacao/` no seu servidor **MariaDB** para criar o banco `ecommerce_livros`, as tabelas padronizadas em `snake_case` e os dados pré-carregados.

### 3. Configurar a string de conexão

```bash
cd ECommerceAPI
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=ecommerce_livros;User=root;Password=SUA_SENHA;"
```

### 4. Executar a API e os Testes

```bash
# Iniciar a API (acesse http://localhost:5000/scalar/v1)
dotnet run

# Executar os 16 testes de integração (a partir de ECommerceAPI/)
cd ..
dotnet test
```
