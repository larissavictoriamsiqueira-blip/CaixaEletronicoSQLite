# CaixaEletronicoSQLite

Sistema de Caixa Eletrônico desenvolvido em C# Console App utilizando SQLite para armazenamento dos dados.

- Objetivo
  O projeto simula um caixa eletrônico, permitindo realizar operações bancárias básicas, com persistência de dados em banco SQLite.

Funcionalidades
* Criar conta
* Gerar número da conta automaticamente
* Depositar
* Sacar
* Transferir entre as contas
* Consultar saldo
* Consultar historico (extrato)
* Persistência dos dados utilizando SQLite

Tecnologias utilizadas
* C#
* .NET
* SQLite
* Microsoft.Data.Sqlite
* Visual Studio
* Git
* GitHub

Estrutura do projeto

CaixaEletronicoSQLite
│
├── Data
│   └── Database.cs
│
├── Models
│   ├── Conta.cs
│   └── Transacao.cs
│
├── Services
│   └── ContaService.cs
│
├── Program.cs
└── caixa.db


Banco de Dados 

O sistema utiliza SQLite e cria automaticamente as tabelas:

-Cotnas
-Transacoes

Os dados permanecem salvos mesmo após o fechamento da aplicação.

Como executar

1. Clone este repositório:
git clone https://github.com/larissavictoriamsiqueira-blip/CaixaEletronicoSQLite.git

2. Abra a solução no Visual Studio.

3. Execute o projeto.

-MENU-

===== CAIXA ELETRÔNICO =====

1 - Criar Conta
2 - Depositar
3 - Sacar
4 - Transferir
5 - Consultar Saldo
6 - Consultar Histórico
0 - Sair


Autora:
Larissa Siqueira
Projeto desenvolvido como desafio Backend em C# utilizando SQLite.


