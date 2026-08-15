# Sistema de Entregas — Arquitetura de Microsserviços

Solução desenvolvida em **.NET / C#** com arquitetura de microsserviços para gerenciamento e logística de entregas.

---

## 🛠️ Microsserviços da Solução

### 🔑 1. AuthService
Responsável pelo gerenciamento de usuários, autenticação e geração de tokens de acesso seguros (JWT).
* **Controladores Principais:** `AuthController`
* **Entidades:** `Usuario`
* **Tecnologias/Recursos:**
  * Autenticação e Autorização via JWT (`JwtTokenGenerator`)
  * Entity Framework Core (`AppDbContext`)
  * Repositórios e Interfaces (`IUsuarioRepository`, `IJwtTokenGenerator`)

### 🏢 2. SupplierService
Responsável pela gestão, cadastro e controle dos fornecedores do sistema de entregas.
* **Arquitetura:** Clean Architecture / DDD simples
* **Tecnologias:** .NET Web API, Entity Framework Core

---

## 🚀 Tecnologias Utilizadas

* **Linguagem:** C# (.NET Core / .NET 10)
* **API Framework:** ASP.NET Core Web API
* **Persistência de Dados:** Entity Framework Core
* **Autenticação:** JWT (JSON Web Tokens)
* **Arquitetura:** Microsserviços (Monorepo)

---

## 💻 Como Rodar o Projeto Localmente

1. **Clone o repositório:**
   ```bash
   git clone [https://github.com/Rafael-89/SistemaEntregas.Microservices.git](https://github.com/Rafael-89/SistemaEntregas.Microservices.git)
