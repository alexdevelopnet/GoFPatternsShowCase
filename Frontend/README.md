# GoF Patterns Frontend

Frontend Angular para o projeto educacional GoF Patterns com temas bíblicos.

## 🚀 Tecnologias Utilizadas

- **Angular 18** - Framework frontend
- **Angular Material** - Componentes UI
- **TypeScript** - Linguagem de programação
- **SCSS** - Estilização
- **RxJS** - Programação reativa

## 📋 Funcionalidades

- ✅ **Interface Responsiva** - Adaptável a diferentes dispositivos
- ✅ **Navegação por Categorias** - Padrões organizados por tipo
- ✅ **Explicações Didáticas** - Cada padrão com tema bíblico
- ✅ **Exemplos Interativos** - Teste os padrões em tempo real
- ✅ **Material Design** - Interface moderna e intuitiva

## 🏗️ Estrutura do Projeto

```
src/
├── app/
│   ├── components/
│   │   ├── home/                    # Página inicial
│   │   ├── creational-patterns/     # Padrões criacionais
│   │   ├── structural-patterns/     # Padrões estruturais
│   │   └── behavioral-patterns/     # Padrões comportamentais
│   ├── models/                      # Interfaces TypeScript
│   ├── services/                    # Serviços para API
│   ├── app.component.ts             # Componente principal
│   ├── app.config.ts               # Configuração da aplicação
│   └── app.routes.ts               # Rotas da aplicação
├── environments/                    # Configurações de ambiente
├── styles.scss                     # Estilos globais
└── index.html                      # HTML principal
```

## 🎯 Padrões Implementados

### 🏗️ Criacionais
- **Factory Method** - Chamado dos Profetas
- **Singleton** - Arca de Noé e Histórias Bíblicas  
- **Abstract Factory** - Pragas do Egito

### 🏛️ Estruturais
- **Adapter** - José como Intérprete no Egito

### 🧠 Comportamentais
- **Command** - Missão dos Discípulos

## 🚀 Como Executar

### Pré-requisitos
- Node.js 18+
- Angular CLI
- Backend .NET rodando na porta 7001

### Instalação
```bash
# Instalar dependências
npm install

# Executar em modo desenvolvimento
ng serve

# Acessar aplicação
# http://localhost:4200
```

### Build para Produção
```bash
# Build otimizado
ng build --configuration production

# Arquivos gerados em dist/
```

## 🔧 Configuração da API

O frontend está configurado para consumir a API backend em:
- **Desenvolvimento:** `https://localhost:7001/api`
- **Produção:** Configurar em `environment.prod.ts`

## 📱 Responsividade

A aplicação é totalmente responsiva e funciona em:
- 📱 **Mobile** - Smartphones
- 📱 **Tablet** - Tablets
- 💻 **Desktop** - Computadores

## 🎨 Temas e Cores

- **Criacionais:** Verde (#4CAF50)
- **Estruturais:** Azul (#2196F3)  
- **Comportamentais:** Laranja (#FF9800)

## 🔗 Integração com Backend

O frontend consome os seguintes endpoints:

### Padrões Criacionais
- `GET /api/creational-patterns/factory-method`
- `POST /api/creational-patterns/factory-method/exemplo`
- `GET /api/creational-patterns/singleton-didatico`
- `POST /api/creational-patterns/singleton/exemplo-historias`
- `POST /api/creational-patterns/singleton/exemplo-arca`

### Padrões Estruturais
- `GET /api/structural-patterns/adapter`
- `POST /api/structural-patterns/adapter/exemplo`

### Padrões Comportamentais
- `GET /api/behavioral-patterns/command`
- `POST /api/behavioral-patterns/command/exemplo`

## 📚 Aprendizado

Este frontend demonstra:
- **Arquitetura Angular Moderna** - Standalone components
- **Comunicação HTTP** - Integração com API REST
- **Gerenciamento de Estado** - RxJS e Observables
- **UI/UX** - Material Design e responsividade
- **TypeScript** - Tipagem forte e interfaces

## 🤝 Contribuindo

1. Faça um fork do projeto
2. Crie uma branch para sua feature
3. Commit suas mudanças
4. Push para a branch
5. Abra um Pull Request

## 📄 Licença

Este projeto é educacional e está disponível sob a licença MIT.
