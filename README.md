# Investimentos API

Uma API RESTful para gerenciamento de investimentos financeiros, desenvolvida em .NET 10. Permite cadastrar investimentos, calcular rentabilidades estimadas e visualizar dashboards com resumos e gráficos.

## Funcionalidades

- **Gerenciamento de Investimentos**: CRUD completo para investimentos (CDB, LCI, LCA, Tesouro Direto, etc.).
- **Configurações**: Atualização de taxas CDI e IPCA para cálculos.
- **Cálculos de Rentabilidade**: Estimativa de saldo bruto, lucro, impostos (IR e IOF) e saldo líquido.
- **Dashboard**: Resumo geral, gráficos por instituição e tipo de ativo, lista detalhada de ativos.
- **Suporte a Diferentes Tipos de Rentabilidade**: CDI, IPCA, taxas fixas.

## Tecnologias Utilizadas

- **.NET 10**: Framework principal.
- **ASP.NET Core**: Para a API REST.
- **Entity Framework Core**: ORM para acesso ao banco de dados PostgreSQL.
- **PostgreSQL**: Banco de dados.
- **Swagger**: Documentação interativa da API.

## Instalação e Configuração

1. **Pré-requisitos**:
   - .NET 10 SDK instalado.
   - PostgreSQL instalado e rodando.

2. **Clone o repositório**:
   ```
   git clone <url-do-repositorio>
   cd Investimentos
   ```

3. **Configure o banco de dados**:
   - Atualize a string de conexão em `appsettings.json`:
     ```json
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=investimentos;Username=seu_usuario;Password=sua_senha"
     }
     ```

4. **Execute as migrações**:
   ```
   dotnet ef database update
   ```

5. **Execute a aplicação**:
   ```
   dotnet run
   ```

6. **Acesse a API**:
   - Swagger: `https://localhost:5001/swagger`
   - Endpoints principais:
     - `GET /api/investimentos` - Lista investimentos
     - `POST /api/investimentos` - Cria investimento
     - `GET /api/dashboard` - Dashboard com resumos e gráficos
     - `GET/PUT /api/configuracao` - Gerencia configurações

## Importante: Sobre os Cálculos

Os valores calculados pela API (saldo bruto, lucro, impostos e saldo líquido) são **estimativas aproximadas** baseadas em fórmulas simplificadas. Eles não substituem cálculos oficiais de instituições financeiras ou consultores especializados. Fatores como dias úteis, variações diárias de taxas e regras específicas podem afetar os resultados reais. Use como referência inicial, mas sempre verifique com fontes confiáveis para decisões financeiras.

## Estrutura do Projeto

- **Controllers**: Endpoints da API.
- **Models**: Entidades do domínio (Investimento, Configuracao, TipoAtivo).
- **Data**: Contexto do Entity Framework.
- **Services**: Lógica de cálculo de investimentos.
- **DTOs**: Objetos de transferência de dados.