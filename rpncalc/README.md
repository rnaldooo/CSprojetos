# rpncalc

Calculadora **RPN** (notação polonesa reversa, no estilo das calculadoras HP) compacta, feita em C# com Windows Forms para o .NET Framework 4.8.

É uma barra pequena que fica **sempre na frente** das outras janelas, pensada para fazer contas rápidas enquanto se trabalha em outros programas.

## Como compilar

- **Visual Studio:** abra `rpncalc.sln` e compile (Debug ou Release).
- **Linha de comando (MSBuild):**

  ```powershell
  MSBuild rpncalc.sln /p:Configuration=Debug
  ```

O executável fica em `rpncalc\bin\Debug\rpncalc.exe` (ou `bin\Release`).

## A janela principal

| Campo / botão | Para que serve |
|---|---|
| **Verde** | Onde você digita o número. |
| **Roxo** | Último valor da pilha (o "X" da HP). |
| **Laranja** | Penúltimo valor da pilha (o "Y" da HP). |
| **F** | Passar o mouse abre o formulário **Funções**. |
| **L** | Passar o mouse abre a **Lista** com a pilha inteira. |
| **M** | Segure e arraste para mover a calculadora. |
| **O** | Menu, com a opção **Sair**. |

## Teclado (no campo verde)

| Tecla | O que faz |
|---|---|
| **Enter** | Coloca o número digitado na pilha. Com o verde vazio, repete o valor do roxo (duplica o último). |
| **+  -  *  /** | Fazem a conta com os dois últimos valores. Se houver número digitado, ele entra na pilha antes. |
| **-** | É sempre subtração. Única exceção: com a pilha vazia e nada digitado, escreve o "-" para começar um número negativo. |
| **Delete** | Com o verde vazio, apaga o último valor da pilha (o roxo). |
| **Seta para cima** | Troca o roxo com o laranja (X ⇄ Y). |
| **Ponto ou vírgula** | Os dois servem como separador decimal (`2.75` e `2,75` são o mesmo número). |

Exemplo: `10` Enter `3` `-` → **7**.

## Área de transferência

- O resultado de **cada operação** (+ − × ÷ e as funções) vai automaticamente para a área de transferência. É só dar Ctrl+V em outro programa.
- **Clicar no roxo ou no laranja** copia aquele valor.
- **Na Lista**, clicar num item copia o valor (e o coloca no campo verde). **Ctrl+C** também copia o item selecionado.

## Lista (botão L)

Mostra todas as posições da pilha (Posição / Valor).

- Clique num item para copiá-lo.
- **Delete** ou **Backspace** exclui da pilha a posição selecionada.
- O **x** no canto fecha a lista (basta passar o mouse).

## Funções (botão F)

As funções de um número usam o número digitado ou, se não houver, o roxo (X). As de dois números usam o laranja como **y** e o roxo como **x**.

| Grupo | Botões |
|---|---|
| Básicas | `+` `-` `*` `/` `+ \| -` (troca o sinal) `1/x` |
| Potências e raiz | `x^2` `y^x` `raiz(x)` `e^x` `10^x` |
| Logaritmos | `ln` `log` (base 10) `logy(x)` (log de x na base y, ex.: `2` Enter `8` → 3) |
| Trigonometria | `sen` `cos` `tan` `asen` `acos` `atan` |
| Ângulos | `DEG` / `RAD`: alterna entre graus e radianos (começa em graus) |
| Constantes | `π` `e` |

O **x** no canto fecha o formulário (basta passar o mouse), e dá para arrastá-lo pelo fundo.
