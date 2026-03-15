# Ferramentas - Repositório de Utilitários

Este repositório contém uma coleção de ferramentas independentes (Console Applications) para auxiliar em tarefas do dia a dia. Cada ferramenta é auto-contida em sua própria pasta e projeto.

## Estrutura da Solução

O repositório está organizado por funcionalidade, onde cada pasta na raiz representa uma ferramenta distinta.

### Ferramentas Disponíveis

| Ferramenta | Descrição | Documentação |
|------------|-----------|--------------|
| **JuntarPdf** | Consolida múltiplos arquivos PDF (e subpastas) em um único arquivo, mantendo a ordem alfabética intercalada. | [Ver README](./JuntarPdf/README.md) |

## Como Utilizar

Você pode executar qualquer ferramenta a partir da raiz do repositório utilizando o comando `dotnet run` apontando para o projeto desejado.

Exemplo para o **JuntarPdf**:

```bash
dotnet run --project JuntarPdf/Ferramentas.JuntarPdf/Ferramentas.JuntarPdf.csproj
```

Para mais detalhes sobre cada ferramenta, consulte o README específico linkado na tabela acima.
