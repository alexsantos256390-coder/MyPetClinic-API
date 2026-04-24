# 🐾 MyPetClinic API

API desenvolvida em .NET 8 para gerenciamento de pets e agendamentos (consultas, exames e vacinação).

---

## 🚀 Tecnologias

* .NET 8
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* Swagger (OpenAPI)

---

## 📌 Funcionalidades

* ✅ Criar Pet
* ✅ Criar Agendamento junto com o Pet
* ✅ Listar Pets com seus Agendamentos
* ✅ Deletar Pet
* ✅ Validações de negócio:

  * Nome obrigatório
  * Não permite agendamento no passado
  * Não permite dois agendamentos no mesmo horário
  * Enum validado automaticamente (TipoPet / TipoAtendimento)
* ✅ Tratamento global de erros (Middleware)

---

## 📂 Estrutura do Projeto

```
MyPetClinic
│
├── MyPetClinic.API          # Controllers / Configuração da API
├── MyPetClinic.Application  # UseCases / Regras de negócio
├── MyPetClinic.Domain       # Entidades / Enums / Interfaces
├── MyPetClinic.Infrastructure # EF Core / Repositories / DbContext
```

---

## ⚙️ Configuração

### 1. Clone o projeto

```bash
git clone https://github.com/seu-usuario/seu-repositorio.git
```

---

### 2. Configure a connection string

No arquivo `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=MyPetClinic;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

### 3. Criar banco de dados

```bash
Add-Migration Initial
Update-Database
```

---

### 4. Rodar o projeto

```bash
dotnet run
```

---

## 📄 Swagger

Acesse:

```
https://localhost:7160/swagger
```

---

## 📌 Exemplo de Requisição

### POST `/api/Pet`

```json
{
  "nome": "Rex",
  "tipo": "Cachorro",
  "data": "2026-04-26T09:00:00",
  "tipoAtendimento": "Consulta"
}
```

---

## 📌 Exemplo de Resposta

```json
{
  "id": "guid",
  "name": "Rex",
  "tipo": "Cachorro",
  "agendamentos": [
    {
      "dataHora": "2026-04-26T09:00:00",
      "tipoAtendimento": "Consulta"
    }
  ]
}
```

---

## ⚠️ Regras de Negócio

* ❌ Não permite nome vazio
* ❌ Não permite datas no passado
* ❌ Não permite agendamentos duplicados no mesmo horário
* ❌ Não aceita valores inválidos para enum

---

## 🧠 Arquitetura

O projeto segue princípios de separação de responsabilidades:

* **Domain** → regras de negócio e entidades
* **Application** → casos de uso
* **Infrastructure** → acesso a dados
* **API** → exposição dos endpoints

---

## 📌 Melhorias futuras

* 🔐 Autenticação com JWT
* 📅 Endpoint separado para agendamentos
* 🔎 Filtros por tipo de atendimento
* ✏️ Atualização de agendamento
* 📦 Uso de AutoMapper

---

## 👨‍💻 Autor

Desenvolvido por Alex 🚀
