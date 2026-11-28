# 🧪 Suíte de Testes de Integração — CDU01 (Fornecedores)

Os testes automatizados estão implementados no projeto **`ECommerceAPI.Tests`** (`FornecedorEndpointsTests.cs`), utilizando **xUnit** e **`WebApplicationFactory<Program>`** para exercitar toda a pilha da aplicação (Controllers, Facades, Strategies, DAOs e Entity Framework Core) diretamente contra o banco **MariaDB**.

Ao todo, são **11 métodos de teste** que resultam em **16 cenários executados**.

---

## 📋 Cenários Cobertos

| Teste | Execuções | Requisito | O que verifica |
| :--- | :---: | :---: | :--- |
| **`Teste01_Dominios_DeveRetornarDadosPreCarregados`** | 6 | `RNF0013` | Valida se os 6 endpoints de domínios auxiliares (`/api/dominios/paises`, `estados`, `tipos-logradouro`, `tipos-telefone` e `categorias` de ativação e inativação) retornam `HTTP 200 OK` com listas preenchidas. |
| **`Teste02_Consultar_ComFiltrosCombinados_DeveRetornarFornecedoresCorrespondentes`** | 1 | `RF0085` | Testa a consulta filtrada combinando `estadoId` e `status`, garantindo que apenas fornecedores correspondentes aos critérios sejam retornados. |
| **`Teste03_Consultar_PorTextoParcialESemResultados_DeveRetornarListaFiltradaOuVazia`** | 1 | `RF0085` | Verifica a busca textual parcial (`LIKE` por razão social) retornando registros compatíveis e a busca sem correspondências retornando `HTTP 200 OK` com lista vazia. |
| **`Teste04_Visualizar_FornecedorInexistente_DeveRetornarBadRequest`** | 1 | `RNF0011` | Confirma que a consulta pontual de um código inexistente (`GET /api/fornecedores/999999`) retorna `HTTP 400 Bad Request` com mensagem de registro não encontrado. |
| **`Teste05_Salvar_DadosInvalidos_DeveAcumularMensagensDeValidacao`** | 1 | `RF0081`<br>`RN0081` | Envia uma requisição inválida no `POST` e verifica se o pipeline de *Strategies* acumula simultaneamente todas as falhas de validação em uma única resposta `HTTP 400 Bad Request`. |
| **`Teste06_Salvar_ComMascaras_DeveHigienizarParaSomenteDigitos`** | 1 | `RN0081` | Garante que valores enviados com máscaras (`CNPJ`, `CEP`, `DDD` e `Telefone`) sejam higienizados pelo domínio para conter apenas dígitos numéricos antes da persistência (`HTTP 201 Created`). |
| **`Teste07_Salvar_ChavesEstrangeirasInvalidasOuEstadoIncompativel_DeveBloquear`** | 1 | `RN0081` | Bloqueia (`HTTP 400 Bad Request`) o cadastro quando o `Estado` não pertence ao `Pais` informado e quando `TipoLogradouroId` ou `TipoTelefoneId` não existem no banco. |
| **`Teste08_Salvar_CnpjDuplicado_DeveBloquearCadastro`** | 1 | `RN0083` | Garante a unicidade de CNPJ bloqueando (`HTTP 400 Bad Request`) a tentativa de cadastrar um fornecedor com CNPJ já existente na base. |
| **`Teste09_FluxoCompleto_SalvarAlterarInativarEAtivar_DeveFuncionarComAuditoria`** | 1 | `RF0081`–`RF0084`<br>`RN0082`–`RN0086`<br>`RNF0012` | Exercita o ciclo de vida completo: inclusão (`POST`), alteração mantendo o próprio CNPJ (`PUT`), bloqueio de transições e categorias incompatíveis, inativação (`PATCH /inativar`), reativação (`PATCH /ativar`), histórico de status e verificação dos **4 snapshots** gravados em `auditorias`. |
| **`Teste10_Permissoes_UsuarioOperador_DevePermitirConsultaEBloquearEscrita`** | 1 | `RNF0012` | Simula um usuário com perfil `Operador` (`X-Usuario-Id: 2`), confirmando permissão para consultas (`GET`) e bloqueio (`HTTP 400 Bad Request`) em todas as operações de escrita (`POST`, `PUT`, `PATCH`). |
| **`Teste11_Permissoes_UsuarioInexistente_DeveBloquearOperacao`** | 1 | `RNF0012` | Verifica o bloqueio imediato (`HTTP 400 Bad Request`) quando o cabeçalho `X-Usuario-Id` informa um usuário inexistente no sistema. |

---

## ▶️ Execução e Evidência

Para executar a suíte localmente (com o banco `ecommerce_livros` ativo):

```bash
cd ECommerceAPI
dotnet test
```

### Resultado da Execução (`16/16` aprovados)

![Saída dos Testes Automatizados](print-testes.png)