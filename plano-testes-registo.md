# Plano de testes do formulário de registo

As tabelas seguem o enunciado e a validação do projeto. O código aceita letras Unicode, incluindo letras acentuadas, limita o email a 50 caracteres e exige exatamente nove algarismos ASCII, um dígito de controlo válido e um prefixo reconhecido para o NIF. As regras de prefixo abaixo são as que a aplicação utiliza.

## Partições de equivalência e valores fronteira

**PV** — partição válida · **PI** — partição inválida · **FV** — fronteira válida · **FI** — fronteira inválida.

**P.O.** — preenchimento obrigatório · **N.P.** — não preenchido · **Dim** — comprimento do texto · **El** — caracteres permitidos em cada posição · **n** — número de caracteres. O travessão indica que a regra não tem uma fronteira aplicável.

Nas linhas **Dim**, as FV indicam os limites do intervalo válido e as FI incluem os valores imediatamente fora desses limites e o campo vazio, quando aplicável. O email tem regras de formato próprias, porque a posição dos caracteres também importa.

| Entradas | PV | PI | FV | FI |
|---|---|---|---|---|
| Primeiro Nome (Dim) | **PV1** P.O.<br>**PV2** 1 ≤ n ≤ 20 | **PI1** N.P. ou só espaços<br>**PI2** n > 20 | **FV1** n = 1<br>**FV2** n = 20 | **FI1** n = 0<br>**FI2** n = 21 |
| Primeiro Nome (El) | **PV3** Letras, incluindo acentuadas | **PI3** Algarismos, espaços ou sinais | — | — |
| Último Nome (Dim) | **PV4** P.O.<br>**PV5** 1 ≤ n ≤ 20 | **PI4** N.P. ou só espaços<br>**PI5** n > 20 | **FV3** n = 1<br>**FV4** n = 20 | **FI3** n = 0<br>**FI4** n = 21 |
| Último Nome (El) | **PV6** Letras, incluindo acentuadas | **PI6** Algarismos, espaços ou sinais | — | — |
| Email (Dim) | **PV7** P.O.<br>**PV8** 6 ≤ n ≤ 50 | **PI7** N.P.<br>**PI8** 1 ≤ n < 6, abaixo do mínimo do formato<br>**PI9** n > 50 | **FV5** n = 6<br>**FV6** n = 50 | **FI5** n = 0<br>**FI6** n = 5<br>**FI7** n = 51 |
| Email — número de arrobas | **PV9** Exatamente um `@` | **PI10** Nenhum `@`<br>**PI11** Dois ou mais `@` | **FV7** Um `@` | **FI8** Zero `@`<br>**FI9** Dois `@` |
| Email — formato | **PV10** Parte local preenchida e válida<br>**PV11** Domínio com pelo menos um ponto, rótulos válidos e extensão de pelo menos duas letras | **PI12** Parte local ou domínio em falta<br>**PI13** Espaços internos ou pontos consecutivos<br>**PI14** Rótulo iniciado ou terminado por hífen<br>**PI15** Domínio sem extensão ou com extensão inválida | **FV8** Parte local com 1 carácter<br>**FV9** Rótulo antes do ponto com 1 carácter<br>**FV10** Extensão de 2 letras | **FI10** Parte local vazia<br>**FI11** Rótulo vazio<br>**FI12** Extensão ausente<br>**FI13** Extensão de 1 letra |
| NIF (Dim) | **PV12** P.O.<br>**PV13** n = 9 | **PI16** N.P.<br>**PI17** 1 ≤ n < 9<br>**PI18** n > 9 | **FV11** n = 9 | **FI14** n = 0<br>**FI15** n = 8<br>**FI16** n = 10 |
| NIF (El) | **PV14** Algarismos ASCII de `0` a `9` | **PI19** Caracteres fora de `0` a `9` | — | — |
| NIF — dígito de controlo | **PV15** Último algarismo igual ao calculado | **PI20** Último algarismo diferente do calculado | **FV12** Resto 0 → dígito 0<br>**FV13** Resto 1 → dígito 0<br>**FV14** Resto 2 → dígito 9 | **FI17** Resto 0 e dígito 1<br>**FI18** Resto 1 e dígito 1<br>**FI19** Resto 2 e dígito 8 |
| NIF — prefixo | **PV16** Particular, com `1`, `2`, `3` ou `45`<br>**PV17** Empresa, com `5`<br>**PV18** Outros, com `6`, `70`, `71`, `72`, `74`, `75`, `77`, `78`, `79`, `90`, `91`, `98` ou `99` | **PI21** Qualquer outro prefixo, mesmo com dígito de controlo válido | **FV15** `45`<br>**FV16** `72`<br>**FV17** `74`<br>**FV18** `75`<br>**FV19** `77`<br>**FV20** `91`<br>**FV21** `98` | **FI20** `44`<br>**FI21** `46`<br>**FI22** `73`<br>**FI23** `76`<br>**FI24** `92`<br>**FI25** `97` |
| Tipo de entidade | **PV19** P.O.<br>**PV20** Particular<br>**PV21** Empresa<br>**PV22** Outros | **PI22** N.P. (sem seleção)<br>**PI23** Valor fora da lista | — | — |
| Correspondência entre NIF e tipo | **PV23** O tipo selecionado coincide com a categoria do NIF válido (3 combinações) | **PI24** O tipo selecionado diverge da categoria do NIF válido (6 combinações) | — | — |

## Casos de teste

Em cada execução, partir de **Primeiro Nome** `Ana`, **Último Nome** `Silva`, **Email** `ana@exemplo.pt`, **NIF** `504152980` e **Tipo de entidade** `Empresa`. Aplicar apenas a alteração indicada e clicar em **Registar**. Executar cada valor listado individualmente. `∅` representa um campo vazio e `␠` um espaço literal. Para as linhas com **NIF + Tipo**, aplicar os dois valores do par na mesma execução.

Um caso válido deve apresentar **OK**. Um caso inválido deve apresentar a mensagem de validação indicada, sem apresentar **OK**. Os NIF usados para cobrir os prefixos foram calculados para testar a validação.

| ID | Campo a alterar | Valor ou valores | Resultado esperado |
|---|---|---|---|
| CT-01 | — | Dados base | OK |
| CT-02 | Primeiro Nome ou Último Nome, um de cada vez | `∅`, `␠␠␠` | Erro de preenchimento obrigatório no campo alterado |
| CT-03 | Primeiro Nome ou Último Nome, um de cada vez | `A` (1), `Ab` (2), `Abcdefghijklmnopqrs` (19), `Abcdefghijklmnopqrst` (20), `Ângela` | OK |
| CT-04 | Primeiro Nome ou Último Nome, um de cada vez | `Abcdefghijklmnopqrstu` (21) | Erro de comprimento máximo de 20 caracteres |
| CT-05 | Primeiro Nome ou Último Nome, um de cada vez | `Ana1`, `Ana␠Maria`, `Ana-Maria`, `O'Neil` | Erro de formato do nome |
| CT-06 | Email | `∅` | Erro de preenchimento obrigatório |
| CT-07 | Email | `a@b.pt` (6), `ab@b.pt` (7), `ana.silva+teste@sub.exemplo.com` | OK |
| CT-08 | Email | `abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqr@b.pt` (49), `abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrs@b.pt` (50) | OK |
| CT-09 | Email | `abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrst@b.pt` (51) | Erro de comprimento máximo de 50 caracteres |
| CT-10 | Email | `anab.pt` (0 arrobas), `ana@@b.pt` (2 arrobas) | Erro de formato do email |
| CT-11 | Email | `@b.pt`, `a@`, `a@.pt`, `a@b`, `a@b.`, `a@b.p` (5 caracteres), `a@b.p1` | Erro de formato do email |
| CT-12 | Email | `ana␠silva@b.pt`, `a..b@b.pt`, `a@b..pt`, `a@-b.pt`, `a@b-.pt` | Erro de formato do email |
| CT-13 | NIF | `∅` | Erro de preenchimento obrigatório |
| CT-14 | NIF | `50415298` (8), `5041529800` (10), `50415298A`, `50415␠980`, `５０４１５２９８０` (algarismos de largura completa) | Erro de formato, são exigidos nove algarismos de 0 a 9 |
| CT-15 | NIF + Tipo | `500000050 / Empresa` (resto 0), `500000000 / Empresa` (resto 1), `720000009 / Outros` (resto 2) | OK |
| CT-16 | NIF + Tipo | `500000051 / Empresa`, `500000001 / Empresa`, `720000008 / Outros` | Erro de dígito de controlo |
| CT-17 | NIF + Tipo | `100000002 / Particular`, `200000004 / Particular`, `300000006 / Particular`, `450000001 / Particular` | OK |
| CT-18 | NIF + Tipo | `600000001 / Outros`, `700000003 / Outros`, `710000006 / Outros`, `740000004 / Outros`, `750000007 / Outros`, `770000002 / Outros`, `780000005 / Outros`, `790000008 / Outros`, `900000007 / Outros`, `910000000 / Outros`, `980000009 / Outros`, `990000001 / Outros` | OK |
| CT-19 | NIF | `000000000`, `440000009`, `460000004`, `730000001`, `760000000`, `800000005`, `920000002`, `970000006` | Erro de prefixo do NIF, com dígito de controlo válido |
| CT-20 | Tipo de entidade | `∅` (opção «Selecione») | Erro de seleção obrigatória |
| CT-21 | Tipo de entidade | `Associação` (adicionar temporariamente esta opção ao formulário com as ferramentas do navegador e selecioná-la) | Erro de valor fora da lista |
| CT-22 | NIF + Tipo | `200000004 / Empresa`, `200000004 / Outros` | Erro de correspondência. O prefixo identifica Particular |
| CT-23 | NIF + Tipo | `504152980 / Particular`, `504152980 / Outros` | Erro de correspondência. O prefixo identifica Empresa |
| CT-24 | NIF + Tipo | `600000001 / Particular`, `600000001 / Empresa` | Erro de correspondência. O prefixo identifica Outros |
