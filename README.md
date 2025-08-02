# GoF Patterns Showcase

Um projeto educacional que demonstra os padrões de design Gang of Four (GoF) com temas bíblicos inspiradores.

## 📖 Sobre o Projeto

Este projeto combina o aprendizado de padrões de design de software com narrativas bíblicas, tornando o conteúdo mais memorável e engajante. Cada padrão GoF é apresentado com um tema bíblico correspondente e um versículo relacionado.

## 🏗️ Arquitetura

O projeto segue a **Clean Architecture** com separação clara de responsabilidades:

- **GoFPatterns.API** - Camada de apresentação (ASP.NET Core Web API)
- **GoFPatterns.Core** - Lógica de negócio e serviços
- **GoFPatterns.Models** - Modelos de dados e DTOs

## 🚀 Tecnologias Utilizadas

- .NET 9
- ASP.NET Core Web API
- Swagger/OpenAPI
- C# 12

## 📋 Funcionalidades

- ✅ **Educacional**: Cada padrão GoF explicado com tema bíblico
- ✅ **Interativo**: Simulação de execução dos padrões
- ✅ **Completo**: Suporte às 3 categorias GoF
- ✅ **RESTful API**: Endpoints bem estruturados
- ✅ **Documentação**: Swagger integrado

## 🔗 Endpoints da API

```
GET    /api/patterns                    - Todos os padrões
GET    /api/patterns/category/{category} - Padrões por categoria
GET    /api/patterns/{id}               - Padrão específico
POST   /api/patterns/{id}/execute       - Executar simulação
GET    /api/patterns/{id}/code          - Código fonte do padrão
GET    /api/patterns/categories         - Todas as categorias
```

## 🎯 Padrões Implementados

### 🏗️ Criacionais (Creational)

| ID | Padrão | Tema Bíblico | Versículo | Descrição |
|---|---|---|---|---|
| **1** | **Factory Method** | Impressão de Versículos | "Toda Escritura é inspirada por Deus" - 2 Timóteo 3:16 | Cria objetos sem especificar suas classes concretas |
| **2** | **Singleton** | Arca de Noé | "Faze para ti uma arca" - Gênesis 6:14 | Garante uma única instância de uma classe |
| **3** | **Abstract Factory** | Testamentos | "Eis que dias vêm, diz o Senhor, em que farei um concerto novo" - Jeremias 31:31 | Cria famílias de objetos relacionados |

### 🏛️ Estruturais (Structural)

| ID | Padrão | Tema Bíblico | Versículo | Descrição |
|---|---|---|---|---|
| **8** | **Adapter** | Paulo adaptando a mensagem | "Fiz-me fraco para com os fracos, para ganhar os fracos" - 1 Coríntios 9:22 | Permite que classes incompatíveis trabalhem juntas |

### ⚡ Comportamentais (Behavioral)

| ID | Padrão | Tema Bíblico | Versículo | Descrição |
|---|---|---|---|---|
| **15** | **Command** | Milagres de Jesus | "Levanta-te, toma o teu leito e anda" - João 5:8 | Encapsula uma solicitação como um objeto |

## 🛠️ Como Executar

1. **Pré-requisitos**
   - .NET 9 SDK
   - Visual Studio 2022 ou VS Code

2. **Clonando o repositório**
   ```bash
   git clone https://github.com/alexdevelopnet/GoFPatternsShowCase.git
   cd GoFPatternsShowCase
   ```

3. **Executando a API**
   ```bash
   cd Backend
   dotnet restore
   dotnet build
   dotnet run --project GoFPatterns.API
   ```

4. **Acessando a documentação**
   - Abra o navegador em `https://localhost:7000` (ou a porta indicada)
   - A documentação Swagger estará disponível na raiz

## 📚 Exemplos de Uso

### Obter todos os padrões

```http
GET /api/patterns
```

### Obter padrões por categoria

```http
GET /api/patterns/category/Creational
GET /api/patterns/category/Structural
GET /api/patterns/category/Behavioral
```

### Obter padrão específico por ID

```http
GET /api/patterns/1   # Factory Method
GET /api/patterns/2   # Singleton (Arca de Noé)
GET /api/patterns/3   # Abstract Factory (Testamentos)
GET /api/patterns/8   # Adapter (Paulo)
GET /api/patterns/15  # Command (Milagres de Jesus)
```

### Executar simulação de padrão

```http
POST /api/patterns/2/execute   # Executar Singleton (Arca de Noé)
Content-Type: application/json

{
  "parameters": {}
}
```

```http
POST /api/patterns/15/execute  # Executar Command (Milagres)
Content-Type: application/json

{
  "parameters": {
    "paciente": "Paralítico",
    "local": "Betesda"
  }
}
```

### Obter código fonte de um padrão

```http
GET /api/patterns/1/code   # Código do Factory Method
GET /api/patterns/2/code   # Código do Singleton
GET /api/patterns/8/code   # Código do Adapter
```

### Obter todas as categorias

```http
GET /api/patterns/categories
```

## 🎨 Temas Bíblicos

Cada padrão de design é associado a uma história ou conceito bíblico:

- **Singleton + Arca de Noé**: "Apenas uma arca foi construída para salvar a humanidade"
- **Abstract Factory + Testamentos**: "Criação de famílias de objetos do Antigo e Novo Testamento"
- **Adapter + Paulo**: "Paulo adaptava sua mensagem para diferentes culturas"
- **Command + Milagres**: "Jesus executava milagres como comandos divinos"

## 🤝 Contribuindo

1. Faça um fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## 👨‍💻 Autor

**Alex Developer**
- GitHub: [@alexdevelopnet](https://github.com/alexdevelopnet)

---

*"Porque dele, e por ele, e para ele são todas as coisas; glória, pois, a ele eternamente. Amém." - Romanos 11:36*
