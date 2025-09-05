# Rail Fence Criptografia

Implementação do algoritmo de criptografia Rail Fence com melhorias de segurança usando PBKDF2 e permutação de trilhos.

## Descrição

O Rail Fence é uma cifra de transposição clássica que organiza o texto em padrão de zigue-zague sobre trilhos. Esta implementação adiciona camadas modernas de segurança:

- **PBKDF2** para derivação segura de chaves
- **Salt aleatório** para cada criptografia
- **Permutação de trilhos** baseada na senha
- **Número variável de trilhos** (3 a 8)

## Requisitos

- **.NET 6.0 ou superior**
- **Sistema operacional:** Windows, Linux ou macOS
- **Terminal/Prompt de comando**

## Compilação

### No Windows:
```bash
dotnet build -c Release
```

### No Linux (conforme especificado no trabalho):
```bash
dotnet build -c Release
cd bin/Release/net6.0/
```

## Execução

### Sintaxe:
```bash
dotnet RailFenceCrypto.dll <arquivo> <chave> <operacao>
```

### Parâmetros:
- **arquivo**: arquivo de entrada (.txt)
- **chave**: senha para criptografia/descriptografia
- **operacao**: `criptografar` ou `decriptografar`

### Exemplos:

#### Criptografar um arquivo:
```bash
dotnet RailFenceCrypto.dll documento.txt minhasenha123 criptografar
```
**Saída:** `documento_cifrado.txt`

#### Descriptografar um arquivo:
```bash
dotnet RailFenceCrypto.dll documento_cifrado.txt minhasenha123 decriptografar
```
**Saída:** `documento_decifrado.txt`

## Exemplos Práticos

### 1. Criar arquivo de teste:
```bash
echo "Este é um texto de exemplo para testar o algoritmo Rail Fence." > teste.txt
```

### 2. Criptografar:
```bash
dotnet RailFenceCrypto.dll teste.txt senha123 criptografar
```

### 3. Descriptografar:
```bash
dotnet RailFenceCrypto.dll teste_cifrado.txt senha123 decriptografar
```

### 4. Verificar resultado:
```bash
diff teste.txt teste_decifrado.txt
```
*(Não deve haver diferenças se a senha estiver correta)*

## Funcionamento

### Criptografia:
1. Gera salt aleatório de 128 bits
2. Deriva número de trilhos (3-8) e permutação usando PBKDF2
3. Organiza texto em padrão zigue-zague
4. Lê trilhos na ordem embaralhada
5. Salva resultado com salt em Base64

### Descriptografia:
1. Extrai salt do arquivo cifrado
2. Deriva mesmos parâmetros usando PBKDF2
3. Reconstrói matriz seguindo permutação inversa
4. Recupera texto original seguindo padrão zigue-zague

## Estrutura de Arquivos

```
RailFenceCrypto/
├── Program.cs          # Código principal
├── README.md          # Este arquivo
└── RailFenceCrypto.csproj  # Arquivo de projeto
```

## Tratamento de Erros

O programa valida:
-  Número correto de argumentos (3)
-  Existência do arquivo de entrada
-  Operação válida (criptografar/decriptografar)
-  Senha não vazia
-  Formato do arquivo cifrado

### Mensagens de erro comuns:

```bash
# Argumentos incorretos
Uso: RailFenceCrypto <arquivo> <chave> <operacao>

# Arquivo não encontrado
Erro: Arquivo 'inexistente.txt' não encontrado.

# Operação inválida
Erro: Operação deve ser 'criptografar' ou 'decriptografar'

# Arquivo cifrado corrompido
Erro: Formato de arquivo cifrado inválido.
```

## Segurança

### Características implementadas:
- **PBKDF2** com 10.000 iterações
- **Salt criptograficamente seguro** (RNGCryptoServiceProvider)
- **Permutação baseada em chave** derivada
- **Número variável de trilhos** imprevisível

### Limitações:
- Cifra de transposição preserva frequência de caracteres
- Recomendado apenas para fins educacionais
- Para uso real, prefira AES-256

## Testes

### Conjunto de testes recomendados:

```bash
# Teste 1: Arquivo pequeno
echo "HELLO WORLD" > pequeno.txt
dotnet RailFenceCrypto.dll pequeno.txt teste criptografar
dotnet RailFenceCrypto.dll pequeno_cifrado.txt teste decriptografar

# Teste 2: Arquivo com acentos
echo "Olá, como você está? Ação e reação!" > acentos.txt
dotnet RailFenceCrypto.dll acentos.txt senha123 criptografar
dotnet RailFenceCrypto.dll acentos_cifrado.txt senha123 decriptografar

# Teste 3: Arquivo grande
curl -s https://www.gutenberg.org/files/1/1-0.txt > livro.txt
dotnet RailFenceCrypto.dll livro.txt senhaforte criptografar
dotnet RailFenceCrypto.dll livro_cifrado.txt senhaforte decriptografar

# Teste 4: Senha incorreta (deve falhar)
dotnet RailFenceCrypto.dll pequeno_cifrado.txt senhaerrada decriptografar
```

## Informações do Desenvolvedor

- **Curso:** Análise e Desenvolvimento de Sistemas
- **Disciplina:** Segurança de Sistemas - 2025/2
- **Instituição:** IFRS Campus Canoas
- **Algoritmo:** Rail Fence com PBKDF2 e permutação

## Melhorias Implementadas

1. **Função de derivação de chaves:** PBKDF2 com salt
2. **Permutação de trilhos:** ordem embaralhada baseada na chave
3. **Número variável de trilhos:** entre 3 e 8, derivado da senha
4. **Tratamento robusto de erros:** validações completas
5. **Compatibilidade UTF-8:** suporte a caracteres especiais

---

*Trabalho desenvolvido para demonstrar aplicação prática de conceitos de criptografia clássica.*