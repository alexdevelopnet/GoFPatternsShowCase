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

### Padrões Criacionais
```
GET    /api/creational-patterns/factory-method      - Factory Method
POST   /api/creational-patterns/factory-method/exemplo
GET    /api/creational-patterns/abstract-factory-didatico
POST   /api/creational-patterns/abstract-factory/exemplo
GET    /api/creational-patterns/singleton           - Singleton
POST   /api/creational-patterns/singleton/exemplo-historias
POST   /api/creational-patterns/singleton/exemplo-arca
GET    /api/creational-patterns/builder             - Builder
POST   /api/creational-patterns/builder/exemplo
GET    /api/creational-patterns/prototype           - Prototype
POST   /api/creational-patterns/prototype/exemplo
```

### Padrões Estruturais
```
GET    /api/structural-patterns/adapter             - Adapter
POST   /api/structural-patterns/adapter/exemplo
GET    /api/structural-patterns/bridge              - Bridge
POST   /api/structural-patterns/bridge/exemplo
GET    /api/structural-patterns/composite           - Composite
POST   /api/structural-patterns/composite/exemplo
GET    /api/structural-patterns/decorator           - Decorator
POST   /api/structural-patterns/decorator/exemplo
```

### Padrões Comportamentais
```
GET    /api/behavioral-patterns/command             - Command
POST   /api/behavioral-patterns/command/exemplo
GET    /api/behavioral-patterns/observer            - Observer
POST   /api/behavioral-patterns/observer/exemplo
GET    /api/behavioral-patterns/strategy            - Strategy
POST   /api/behavioral-patterns/strategy/exemplo
GET    /api/behavioral-patterns/template-method     - Template Method
POST   /api/behavioral-patterns/template-method/exemplo
```

## 🎯 Padrões Implementados

### 🏗️ Criacionais (Creational)

| ID | Padrão | Tema Bíblico | Versículo | Descrição |
|---|---|---|---|---|
| **1** | **Factory Method** | Impressão de Versículos | "Toda Escritura é inspirada por Deus" - 2 Timóteo 3:16 | Cria objetos sem especificar suas classes concretas |
| **2** | **Singleton** | Arca de Noé | "Faze para ti uma arca" - Gênesis 6:14 | Garante uma única instância de uma classe |
| **3** | **Abstract Factory** | Testamentos | "Eis que dias vêm, diz o Senhor, em que farei um concerto novo" - Jeremias 31:31 | Cria famílias de objetos relacionados |
| **4** | **Builder** | Construção do Templo | "E edificou Salomão a casa do Senhor" - 2 Crônicas 3:1 | Constrói objetos complexos passo a passo |
| **5** | **Prototype** | Multiplicação dos Pães | "E tomando os cinco pães e os dois peixes" - Lucas 9:16 | Cria novos objetos clonando protótipos |

### 🏛️ Estruturais (Structural)

| ID | Padrão | Tema Bíblico | Versículo | Descrição |
|---|---|---|---|---|
| **8** | **Adapter** | Paulo adaptando a mensagem | "Fiz-me fraco para com os fracos, para ganhar os fracos" - 1 Coríntios 9:22 | Permite que classes incompatíveis trabalhem juntas |
| **9** | **Bridge** | Dons Espirituais | "Há diversidade de dons, mas o Espírito é o mesmo" - 1 Coríntios 12:4 | Desacopla abstração de implementação |
| **10** | **Composite** | Corpo de Cristo | "Porque, assim como o corpo é um, e tem muitos membros" - 1 Coríntios 12:12 | Trata objetos individuais e compostos uniformemente |
| **11** | **Decorator** | Vestes do Sumo Sacerdote | "E farás vestes sagradas a Arão" - Êxodo 28:2 | Adiciona responsabilidades dinamicamente |

### ⚡ Comportamentais (Behavioral)

| ID | Padrão | Tema Bíblico | Versículo | Descrição |
|---|---|---|---|---|
| **15** | **Command** | Milagres de Jesus | "Levanta-te, toma o teu leito e anda" - João 5:8 | Encapsula uma solicitação como um objeto |
| **16** | **Observer** | Profetas e Discípulos | "Eis que eu envio o meu mensageiro" - Malaquias 3:1 | Define dependência um-para-muitos |
| **17** | **Strategy** | Formas de Oração | "Orai sem cessar" - 1 Tessalonicenses 5:17 | Encapsula algoritmos intercambiáveis |
| **18** | **Template Method** | Rituais do Templo | "Tudo tem o seu tempo determinado" - Eclesiastes 3:1 | Define esqueleto de algoritmo |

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
POST /api/creational-patterns/builder/exemplo
Content-Type: application/json

{
  "fundacao": true,
  "paredes": true,
  "teto": true,
  "mobiliar": true
}
```

```http
POST /api/creational-patterns/prototype/exemplo
Content-Type: application/json

{
  "quantidade": 5
}
```

```http
POST /api/structural-patterns/bridge/exemplo
Content-Type: application/json

{
  "ministrio": "apostolo",
  "dom": "profecia"
}
```

```http
POST /api/structural-patterns/composite/exemplo
Content-Type: application/json

{
  "membros": ["João", "Maria", "Pedro"],
  "ministerios": ["Louvor", "Ensino", "Intercessão"]
}
```

```http
POST /api/structural-patterns/decorator/exemplo
Content-Type: application/json

{
  "decoradores": ["peitoral", "turban", "cinto"]
}
```

```http
POST /api/behavioral-patterns/observer/exemplo
Content-Type: application/json

{
  "profeta": "Jeremias",
  "mensagem": "Arrependei-vos!",
  "discipulos": ["Baruque", "Ezequiel"]
}
```

```http
POST /api/behavioral-patterns/strategy/exemplo
Content-Type: application/json

{
  "tipo": "adoracao"
}
```

```http
POST /api/behavioral-patterns/template-method/exemplo
Content-Type: application/json

{
  "ritual": "oferta_queimada"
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

### 🏗️ Padrões Criacionais
- **Factory Method + Profetas**: "Deus chama diferentes profetas para missões específicas"
- **Singleton + Arca de Noé**: "Apenas uma arca foi construída para salvar a humanidade"
- **Abstract Factory + Pragas do Egito**: "Criação de famílias de pragas relacionadas"
- **Builder + Templo de Salomão**: "Construção passo a passo do templo sagrado"
- **Prototype + Multiplicação dos Pães**: "Jesus multiplica pães clonando o original"

### 🏛️ Padrões Estruturais
- **Adapter + José no Egito**: "José adapta mensagens divinas para Faraó"
- **Bridge + Dons Espirituais**: "Dons são independentes dos ministérios que os exercem"
- **Composite + Corpo de Cristo**: "Igreja como corpo com membros individuais e grupos"
- **Decorator + Vestes do Sumo Sacerdote**: "Vestes sagradas adicionam funcionalidades"

### ⚡ Padrões Comportamentais
- **Command + Milagres de Jesus**: "Jesus executava milagres como comandos divinos"
- **Observer + Profetas e Discípulos**: "Profetas anunciam, discípulos observam e reagem"
- **Strategy + Formas de Oração**: "Diferentes estratégias de oração (adoração, súplica, etc.)"
- **Template Method + Rituais do Templo**: "Rituais seguem sequência fixa com variações"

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
