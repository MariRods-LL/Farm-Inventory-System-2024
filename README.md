
# Fazenda Urbana de Aquaponia

**Projeto acadêmico desenvolvido em 2024 — Análise e Desenvolvimento de Sistemas**

[Português](#português) | [English](#english)

---



# Português

## Sobre o projeto

![1796838561332](image/README/1796838561332.png)

O Fazenda Urbana de Aquaponia é um projeto acadêmico desenvolvido em 2024 como parte das atividades da graduação em Análise e Desenvolvimento de Sistemas.

A proposta consiste em um sistema de gerenciamento de uma fazenda urbana de aquaponia, permitindo o cadastro de usuários, gerenciamento de produtos, compras e consulta de pedidos.

O projeto foi desenvolvido com o objetivo de aplicar conhecimentos adquiridos durante a graduação, especialmente em programação orientada a objetos, desenvolvimento de aplicações desktop, banco de dados e integração entre tecnologias.

**Observação:** este repositório preserva um projeto acadêmico histórico. O desenvolvimento original foi descontinuado após a conclusão das atividades da faculdade. Algumas funcionalidades podem estar incompletas ou necessitar de ajustes para execução.

## Tecnologias utilizadas

### Aplicação desktop

- C#
- Windows Forms
- .NET Framework 4.7.2
- SQLite

### API complementar e páginas web

- Node.js
- Express.js
- SQLite3
- HTML5
- CSS3
- JavaScript
- Bootstrap

## Funcionalidades propostas

### Usuários

- Login e autenticação.
- Cadastro de usuários.
- Consulta e atualização de informações cadastrais.
- Gerenciamento de perfil.

### Produtos e estoque

- Cadastro de produtos.
- Consulta e visualização de produtos.
- Remoção de produtos.
- Consulta de preços.

### Compras

- Seleção de produtos.
- Registro de pedidos.
- Consulta de compras.
- Simulação de pagamento.
- Protótipo de rastreamento de pedidos.



### **Todas as imagens**

![1796838634207](image/README/1796838634207.png)![1796838644931](image/README/1796838644931.png)![1796838654072](image/README/1796838654072.png)![1796838662566](image/README/1796838662566.png)

*Nem todas as funcionalidades foram concluídas ou integradas entre os módulos.*

## Estrutura do projeto

```text
Fazenda-Urbana/
│
├── C#/
│   ├── PIM_IV_Trabalho/
│   ├── Controle/
│   └── Modelo/
│
├── API/
│   ├── Server.js
│   ├── package.json
│   ├── index.html
│   ├── cadastro.html
│   ├── cadastro2.html
│   ├── pagamento.html
│   ├── rastreamento.html
│   └── refinarsenha.html
│
├── database/
│   └── schema.sql
│
├── docs/
│
├── .gitignore
└── README.md
```

A estrutura poderá sofrer pequenos ajustes conforme a organização final dos arquivos.

## Arquitetura

A aplicação desktop foi organizada em três projetos principais:

- **PIM_IV_Trabalho:** aplicação e interface gráfica.
- **Controle:** operações e comunicação com o banco de dados.
- **Modelo:** classes responsáveis pela representação dos dados.

A API complementar foi desenvolvida separadamente utilizando Node.js e Express, com persistência em SQLite.

## API complementar

A API possui rotas desenvolvidas para:

| Método | Endpoint                 | Descrição               |
| ------- | ------------------------ | ------------------------- |
| GET     | `/`                    | Verificação do servidor |
| POST    | `/api/cadastrar`       | Cadastro de usuário      |
| POST    | `/api/Refinar_Senha`   | Alteração de senha      |
| GET     | `/api/compras`         | Consulta de compras       |
| POST    | `/api/payment/confirm` | Simulação de pagamento  |

A API representa uma implementação acadêmica e não deve ser utilizada em produção.

## Como executar

### Aplicação desktop

1. Instale o Visual Studio.
2. Abra o arquivo `.sln`.
3. Restaure as dependências NuGet.
4. Confira as configurações de conexão com o SQLite.
5. Compile e execute o projeto.

Requisito original: .NET Framework 4.7.2.

### API complementar

1. Instale o Node.js.
2. Acesse a pasta `API`.
3. Instale as dependências:

```bash
npm install
```

4. Configure o caminho do banco SQLite conforme a estrutura local.
5. Execute o servidor:

```bash
node Server.js
```

O servidor foi originalmente configurado para utilizar a porta `4000`.

**Atenção:** a API preservada neste repositório ainda necessita de correções na estrutura do banco e em algumas rotas antes de sua execução funcional.

## Limitações conhecidas

- Algumas funcionalidades não foram finalizadas.
- A integração entre a aplicação desktop e a API não está completamente estabelecida.
- O processamento de pagamentos é apenas demonstrativo.
- Algumas configurações originais dependiam de caminhos locais.
- A estrutura do banco precisa estar alinhada entre os módulos.
- A autenticação original necessita de melhorias de segurança.

Nenhuma informação real de usuários ou credenciais deve ser utilizada na execução ou publicada neste repositório.

## Objetivo educacional

Este projeto representa uma etapa do meu aprendizado durante a graduação, reunindo conhecimentos de desenvolvimento desktop, C#, orientação a objetos, SQL, integração com Node.js e construção de interfaces web.

O repositório tem finalidade educacional e de portfólio, preservando o trabalho desenvolvido originalmente em 2024.

---

# English

## About the project

Fazenda Urbana de Aquaponia (Urban Aquaponics Farm) is an academic project developed in 2024 as part of an Associate Degree in Systems Analysis and Development.

The project proposes a management system for an urban aquaponics farm, supporting user registration, product management, purchases, and order inquiries.

It was developed to apply knowledge acquired throughout the degree program, particularly object-oriented programming, desktop application development, database management, and technology integration.

**Note:** This repository preserves a historical academic project. Original development was discontinued after the completion of the college assignment. Some features may be incomplete or require adjustments to run.

## Technologies

### Desktop application

- C#
- Windows Forms
- .NET Framework 4.7.2
- SQLite

### Complementary API and web pages

- Node.js
- Express.js
- SQLite3
- HTML5
- CSS3
- JavaScript
- Bootstrap

## Proposed features

### User management

- Login and authentication.
- User registration.
- User information lookup and updates.
- Profile management.

### Products and inventory

- Product registration.
- Product browsing and visualization.
- Product removal.
- Price lookup.

### Purchases

- Product selection.
- Order registration.
- Purchase inquiries.
- Payment simulation.
- Order tracking prototype.

*Not all features were completed or integrated across the different modules.*

## Project structure

```text
Fazenda-Urbana/
│
├── C#/
│   ├── PIM_IV_Trabalho/
│   ├── Controle/
│   └── Modelo/
│
├── API/
│   ├── Server.js
│   ├── package.json
│   ├── index.html
│   ├── cadastro.html
│   ├── cadastro2.html
│   ├── pagamento.html
│   ├── rastreamento.html
│   └── refinarsenha.html
│
├── database/
│   └── schema.sql
│
├── docs/
│
├── .gitignore
└── README.md
```

The structure may be adjusted during repository organization.

## Architecture

The desktop application was organized into three main projects:

- **Desktop:** desktop application and graphical interface.
- **Controle:** operations and database communication.
- **Modelo:** data representation classes.

The complementary API was developed separately using Node.js and Express, with SQLite persistence.

## Complementary API

The API includes routes for:

| Method | Endpoint                 | Description         |
| ------ | ------------------------ | ------------------- |
| GET    | `/`                    | Server health check |
| POST   | `/api/cadastrar`       | User registration   |
| POST   | `/api/Refinar_Senha`   | Password update     |
| GET    | `/api/compras`         | Purchase lookup     |
| POST   | `/api/payment/confirm` | Payment simulation  |

The API represents an academic implementation and is not intended for production use.

## How to run

### Desktop application

1. Install Visual Studio.
2. Open the `.sln` file.
3. Restore NuGet dependencies.
4. Check the SQLite connection settings.
5. Build and run the project.

Original requirement: .NET Framework 4.7.2.

### Complementary API

1. Install Node.js.
2. Navigate to the `API` directory.
3. Install dependencies:

```bash
npm install
```

4. Configure the SQLite database path according to your local environment.
5. Start the server:

```bash
node Server.js
```

The original server configuration uses port `4000`.

**Note:** The preserved API still requires database schema and route corrections before it can be considered fully functional.

## Known limitations

- Some features were not completed.
- Integration between the desktop application and API is not fully established.
- Payment processing is demonstrative only.
- Some original configurations relied on local machine paths.
- Database structures need to be aligned across modules.
- Original authentication requires security improvements.

Real user information and credentials must not be used or published in this repository.

## Educational purpose

This project represents a stage of my learning journey during college, bringing together desktop development, C#, object-oriented programming, SQL, Node.js integration, and web interface development.

This repository is intended for educational and portfolio purposes, preserving the work originally developed in 2024.

---

**Project status:** Archived academic project — preserved for educational and portfolio purposes.
