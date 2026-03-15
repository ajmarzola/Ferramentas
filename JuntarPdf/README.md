# Ferramentas.JuntarPdf - Consolidador de PDFs

Este projeto é uma ferramenta de linha de comando (Console Application) desenvolvida em .NET para mesclar múltiplos arquivos PDF em um único arquivo consolidado.

## Características Principais

- **Busca Recursiva**: Varre o diretório raiz informado e todos os seus subdiretórios.
- **Ordenação Inteligente**: Implementa uma regra de "ordenação intercalada", onde arquivos e pastas são tratados igualmente na ordenação alfabética. Isso garante que a sequência de leitura siga a estrutura natural dos nomes, sem separar pastas de arquivos.
- **Feedback Visual**: Exibe o progresso em tempo real no console (arquivos sendo lidos, diretórios sendo acessados).
- **Tratamento de Erros**: Continua o processamento mesmo se encontrar arquivos corrompidos ou protegidos, logando o erro e avançando para o próximo item.

## Estrutura do Projeto

- **Ferramentas.JuntarPdf**: Código fonte do aplicativo console.
- **Ferramentas.JuntarPdf.Tests**: Projeto de testes unitários.

## Pré-requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) (versão 8.0 ou superior recomendada; o projeto alvo pode estar configurado para .NET 10).

## Como Instalar e Executar

1. Clone o repositório principal:

```bash
git clone https://github.com/ajmarzola/Ferramentas.git
cd Ferramentas
```

2. Você tem duas opções para executar:

   **Opção A: A partir da raiz do repositório (Solução)**

   ```bash
   dotnet run --project JuntarPdf/Ferramentas.JuntarPdf/Ferramentas.JuntarPdf.csproj
   ```

   **Opção B: A partir da pasta da ferramenta**

   ```bash
   cd JuntarPdf
   dotnet run --project Ferramentas.JuntarPdf/Ferramentas.JuntarPdf.csproj
   ```

3. Siga as instruções no terminal:
   - Digite o caminho absoluto do diretório onde estão os arquivos PDF que deseja juntar.
   - O programa irá gerar um arquivo `Merge_Completo_YYYYMMDD_HHMMSS.pdf` na mesma pasta do diretório fonte.

## Regra de Ordenação (Exemplo)

Dada a seguinte estrutura de arquivos no sistema:

- `Ata 01.pdf`
- `Anexos` (Pasta)
  - `Anexo A.pdf`
  - `Anexo B.pdf`
- `Ata 02.pdf`

O PDF final será montado estritamente nesta ordem:

1. `Ata 01.pdf`
2. Conteúdo de `Anexos` (`Anexo A.pdf`, `Anexo B.pdf`)
3. `Ata 02.pdf`

Isso difere do comportamento padrão de alguns sistemas operacionais que agrupam pastas separadamente de arquivos.

## Testes

Para executar os testes automatizados desta ferramenta:

```bash
# A partir da raiz da Solução
dotnet test JuntarPdf/Ferramentas.JuntarPdf.Tests/Ferramentas.JuntarPdf.Tests.csproj

# A partir da pasta JuntarPdf
dotnet test Ferramentas.JuntarPdf.Tests/Ferramentas.JuntarPdf.Tests.csproj
