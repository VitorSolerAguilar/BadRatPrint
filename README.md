<p align="center">
  <img src="BadRatPrint/icon/mascote.png" width="210" alt="Mascote Bad Rat Printer">
</p>

<h1 align="center">Bad Rat Printer</h1>

<p align="center">
  Remova impressoras, drivers e portas de impressão no Windows sem complicação.
</p>

<p align="center">
  <code>C#</code> &nbsp; <code>.NET 10</code> &nbsp; <code>Windows Forms</code> &nbsp; <code>MVVM</code>
</p>

<p align="center">
  <a href="https://github.com/VitorSolerAguilar/BadRatPrint/releases"><strong>Download</strong></a> ·
  <a href="#telas">Telas</a> ·
  <a href="#compatibilidade">Compatibilidade</a> ·
  <a href="#precauções">Precauções</a>
</p>

---

## Sobre o projeto

O **Bad Rat Printer** é uma ferramenta de suporte técnico voltada à manutenção de impressoras no Windows, principalmente impressoras térmicas não fiscais.

Seu objetivo é facilitar a remoção de instalações antigas, duplicadas ou com problemas, sem precisar navegar pelo Registro do Windows ou executar comandos manualmente.

## Funcionalidades

| Recurso | O que faz |
| :--- | :--- |
| Impressoras | Lista, pesquisa e remove filas de impressão específicas, inclusive cópias do mesmo modelo. |
| Drivers | Remove drivers que não estejam vinculados a outras impressoras. |
| Portas | Identifica portas em uso ou disponíveis e permite remover portas livres não protegidas. |
| Driver Store | Tenta identificar e remover o pacote INF associado, quando possível e seguro. |
| Spooler | Reinicia o serviço de impressão em caso de bloqueio temporário, desde que não existam trabalhos pendentes. |
| Execução portátil | Permite utilizar o executável publicado em um pendrive. |

Ao selecionar todas as opções de desinstalação, a ferramenta segue esta ordem:

**Impressora → Driver e pacote INF, quando possível → Porta**

## Telas

### Tela principal

- Exibe o **nome, a porta e o driver** de cada impressora.
- Permite pesquisar pelo nome e selecionar uma ou mais filas, inclusive cópias.
- Oferece opções para remover a impressora, o driver e a porta.
- Atualiza a listagem e dá acesso aos dois gerenciadores.

Impressoras virtuais comuns, como PDF, XPS, Fax e OneNote, são ocultadas por padrão. A indicação de status não garante que uma impressora USB esteja fisicamente conectada.

### Gerenciador de drivers

- Lista drivers instalados, mesmo sem impressoras associadas.
- Permite selecionar e remover drivers individualmente ou em grupo.
- Protege drivers utilizados por outras filas.
- Tenta limpar o pacote INF correspondente, sem forçar sua exclusão.

### Gerenciador de portas

- Lista portas USB, TCP/IP, COM, LPT e outras registradas no Windows.
- Permite selecionar, atualizar e remover portas livres não protegidas.

As cores do texto na coluna **Tipo** facilitam a leitura:

| Indicador | Significado |
| :--- | :--- |
| 🔴 Em uso | Existe uma impressora associada à porta. |
| 🟢 Disponível | Nenhuma impressora consultada utiliza a porta. |

Portas padrão, como COM, LPT, FILE:, NUL: e PORTPROMPT:, são protegidas pela ferramenta.

## Download

**Executável:** acesse [Releases](https://github.com/VitorSolerAguilar/BadRatPrint/releases) e baixe a versão disponível, caso já tenha sido publicada.

**Código-fonte:** utilize `Code > Download ZIP` ou:

```bash
git clone https://github.com/VitorSolerAguilar/BadRatPrint.git
```

Requisitos: Windows x64 compatível com .NET 10, serviço de impressão ativo e permissões administrativas autorizadas. Para compilar, utilize o SDK do .NET 10 e um Visual Studio compatível com Windows Forms.

## Compatibilidade

A ferramenta utiliza o sistema de impressão do Windows, portanto não depende exclusivamente de uma marca.

| Fabricante | Modelos | Situação |
| :--- | :--- | :--- |
| Elgin | i9 (USB) | Remoção da fila e limpeza do INF testadas. |
| Elgin | i9 FULL 2 (USB), i8, i7 Plus, L42PRO FULL | Identificados; remoção completa não validada. |
| Bematech | MP-4200 TH | Remoção do registro testada; INF não identificado. |
| Bematech | MP-4200 HS | Identificado; pacote compartilhado protegido. |
| Bematech | MP-100S TH | Identificado; remoção completa não validada. |
| Epson | TM-T88V Receipt5 | Identificado; remoção completa não validada. |
| 4BARCODE | 4B-2074B | Identificado; remoção completa não validada. |

Outros modelos podem ser reconhecidos. A presença na lista não garante a remoção completa.

## Tratamento de erros

O aplicativo solicita confirmação antes da desinstalação, verifica dependências e apresenta mensagens quando o Windows impede alguma operação. Em caso de falha, a remoção pode ser parcial; as listas são atualizadas para conferência.

| Erro ou aviso | Tratativa |
| :--- | :--- |
| Driver ou porta em uso | A remoção do recurso é bloqueada. |
| Porta protegida | A exclusão não é realizada. |
| Erro 0x80070BB9 | Tenta reiniciar o Spooler e repetir a remoção uma vez, se não houver impressões pendentes. |
| Impressões pendentes | Aguarde a conclusão antes de reiniciar o Spooler. |
| INF não identificado | O programa não tenta excluir um pacote desconhecido. |
| INF compartilhado | O pacote é preservado para proteger outros drivers. |
| Acesso negado | Verifique as permissões administrativas. |
| Impressora não encontrada | Atualize a listagem e confira a seleção. |
| Operação interrompida | Confira quais recursos foram removidos antes de tentar novamente. |
| Executável não abre | Verifique a arquitetura e as opções de publicação. |

## Precauções

> [!WARNING]
> A exclusão de drivers, filas e portas pode exigir reinstalação manual. O aplicativo não oferece restauração automática.

- Utilize apenas em computadores autorizados para manutenção.
- Confira o nome, a porta e o driver da impressora antes de selecionar.
- Aguarde o término das impressões e evite interromper impressoras de outros setores.
- Tenha o instalador original e anote as configurações, como endereço IP e porta.
- Não force a remoção de pacotes compartilhados ou desconhecidos.
- Teste em uma máquina de laboratório antes de utilizar em produção.

<details>
<summary><strong>Detalhes técnicos e verificação</strong></summary>

### Arquitetura

| Camada | Responsabilidade |
| :--- | :--- |
| Model | Dados da impressora. |
| View | Telas e interação. |
| ViewModel | Pesquisa, listagem e ações. |
| Service | Comunicação com o sistema de impressão. |

O projeto utiliza WMI, System.Management, PowerShell, PrintManagement e PnPUtil.

### Conferir a remoção

No PowerShell, consulte os registros de impressão:

```powershell
Get-Printer
Get-PrinterDriver | Select-Object Name, InfPath
Get-PrinterPort
pnputil /enum-drivers
```

Remover um driver não garante a exclusão de todos os componentes auxiliares do fabricante.

### Gerar o executável

No Visual Studio, configure a publicação em **Release**, **win-x64**, **autossuficiente** e **arquivo único**. Teste o resultado em outro computador compatível antes de distribuir.

</details>

---

<p align="center">
  <strong>Bad Rat Printer</strong> · Manutenção de impressoras sem complicação.
</p>
