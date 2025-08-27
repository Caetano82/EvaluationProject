# 📘 Ambev Developer Evaluation

## 📋 Pré-requisitos
- **Docker Desktop** (última versão estável)  
- **.NET 8 SDK**  
- **Visual Studio 2022** ou **VS Code** com suporte a .NET  
- **Git** (opcional, para clonar o repositório)

---

## ▶️ Instruções de Execução

### 1. Subir os containers
Antes de rodar a aplicação pelo Visual Studio, **execute o script `Startup.bat`** na raiz do projeto.  
Esse script irá:
- Rodar `docker compose up -d --build`  
- Criar/atualizar os containers necessários (**PostgreSQL, Redis, MongoDB e WebApi**)  
- Garantir que o banco PostgreSQL está disponível e saudável antes de iniciar a aplicação  

**Comando:**
```bat
Startup.bat
```

⚠️ **Importante**: se o banco de dados não estiver iniciado, a aplicação não conseguirá aplicar as migrations nem conectar.

---

### 2. Rodar a aplicação no Visual Studio
1. Abra a solução `EvaluationProject.sln` no **Visual Studio 2022**.  
2. Configure o projeto de inicialização para **Ambev.DeveloperEvaluation.WebApi**.  
3. Pressione **F5** (ou `Ctrl + F5`) para executar.  
4. A API será exposta em:
   - **HTTP**: http://localhost:8080  
   - **Swagger UI**: http://localhost:8080/swagger  

---

### 3. Migrações de banco de dados
As migrations são aplicadas automaticamente no startup da aplicação (se a variável `AUTO_MIGRATE=true` estiver configurada no ambiente/container).  

Caso queira aplicar manualmente:
```powershell
dotnet ef database update --context DefaultContext `
  --project src/Ambev.DeveloperEvaluation.ORM `
  --startup-project src/Ambev.DeveloperEvaluation.WebApi
```

---

### 4. pgAdmin (opcional)
Se estiver usando pgAdmin (rodando em container ou local), configure a conexão para:
- **Host**: `localhost` (ou `ambev.developerevaluation.database` se for dentro do compose)  
- **Port**: `5432` (ou `5433` se alterado)  
- **Database**: `developer_evaluation`  
- **User**: `developer`  
- **Password**: `ev@luAt10n`  

---

## ⚡ Resumo do fluxo
1. Execute **Startup.bat** → sobe containers do banco/cache/nosql.  
2. Abra o projeto no **Visual Studio** → configure **WebApi** como startup.  
3. Rode **F5** → migrations são aplicadas automaticamente e a API fica disponível em `http://localhost:8080/swagger`.  
