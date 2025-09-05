using System.Text;
using System.Security.Cryptography;

namespace RailFenceCrypto
{
    /// <summary>
    /// Rail Fence com PBKDF2 e permutação de trilhos
    /// </summary>
    class Program
    {
        private const int SALT_SIZE = 16; // 128 bits - tamanho do salt
        private const int ITERATIONS = 10000; // iterações do PBKDF2
        private const int MIN_RAILS = 3;
        private const int MAX_RAILS = 8;

        static void Main(string[] args)
        {
            try
            {
                #region Validações de Entrada
                if (args.Length != 3)
                {
                    ShowUsage();
                    Environment.Exit(1);
                }

                string inputFile = args[0];
                string password = args[1];
                string operation = args[2].ToLower();

                if (operation != "criptografar" && operation != "decriptografar")
                {
                    Console.WriteLine("Erro: Operação deve ser 'criptografar' ou 'decriptografar'");
                    Environment.Exit(1);
                }

                if (!File.Exists(inputFile))
                {
                    Console.WriteLine($"Erro: Arquivo '{inputFile}' não encontrado.");
                    Environment.Exit(1);
                }

                if (string.IsNullOrEmpty(password))
                {
                    Console.WriteLine("Erro: Senha não pode ser vazia.");
                    Environment.Exit(1);
                }
                #endregion

                if (operation == "criptografar")
                {
                    EncryptFile(inputFile, password);
                }
                else
                {
                    DecryptFile(inputFile, password);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
                Environment.Exit(1);
            }
        }

        static void ShowUsage()
        {
            Console.WriteLine("Uso: RailFenceCrypto <arquivo> <chave> <operacao>");
            Console.WriteLine("  arquivo: arquivo de entrada (.txt)");
            Console.WriteLine("  chave: senha para criptografia/descriptografia");
            Console.WriteLine("  operacao: 'criptografar' ou 'decriptografar'");
            Console.WriteLine();
            Console.WriteLine("Exemplos:");
            Console.WriteLine("  RailFenceCrypto documento.txt minhasenha criptografar");
            Console.WriteLine("  RailFenceCrypto documento_cifrado.txt minhasenha decriptografar");
        }

        /// <summary>
        /// Criptografa um arquivo usando Rail Fence com permutação de trilhos
        /// </summary>
        static void EncryptFile(string inputFile, string password)
        {
            string plaintext = File.ReadAllText(inputFile, Encoding.UTF8);

            // Gera salt aleatório para cada criptografia
            byte[] salt = GenerateRandomSalt();

            // Deriva número de trilhos e permutação usando PBKDF2
            var (rails, railPermutation) = DeriveRailsAndPermutation(password, salt);

            // Aplica Rail Fence com permutação de trilhos
            string ciphertext = RailFenceEncryptWithPermutation(plaintext, rails, railPermutation);

            // Prepara dados para salvar (salt + texto cifrado em Base64)
            string saltBase64 = Convert.ToBase64String(salt);
            string ciphertextBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(ciphertext));
            string finalOutput = $"{saltBase64}:{ciphertextBase64}";

            // Define nome do arquivo de saída
            string outputFile = GetEncryptedFileName(inputFile);

            // Salva o arquivo cifrado
            File.WriteAllText(outputFile, finalOutput, Encoding.UTF8);

            Console.WriteLine($"Arquivo criptografado salvo como: {outputFile}");
            Console.WriteLine($"Trilhos utilizados: {rails}");
            Console.WriteLine($"Permutação de trilhos: [{string.Join(", ", railPermutation)}]");
        }

        /// <summary>
        /// Descriptografa um arquivo usando Rail Fence com permutação de trilhos
        /// </summary>
        static void DecryptFile(string inputFile, string password)
        {
            // Lê o conteúdo do arquivo cifrado
            string encryptedContent = File.ReadAllText(inputFile, Encoding.UTF8);

            // Separa salt e texto cifrado
            string[] parts = encryptedContent.Split(':', 2);
            if (parts.Length != 2)
            {
                throw new ArgumentException("Formato de arquivo cifrado inválido.");
            }

            byte[] salt = Convert.FromBase64String(parts[0]);
            string ciphertextBase64 = parts[1];

            // Deriva número de trilhos e permutação usando o mesmo salt
            var (rails, railPermutation) = DeriveRailsAndPermutation(password, salt);

            // Decodifica o texto cifrado
            byte[] ciphertextBytes = Convert.FromBase64String(ciphertextBase64);
            string ciphertext = Encoding.UTF8.GetString(ciphertextBytes);

            // Descriptografa usando Rail Fence com permutação (processo inverso)
            string plaintext = RailFenceDecryptWithPermutation(ciphertext, rails, railPermutation);

            // Define nome do arquivo de saída
            string outputFile = GetDecryptedFileName(inputFile);

            // Salva o arquivo descriptografado
            File.WriteAllText(outputFile, plaintext, Encoding.UTF8);

            Console.WriteLine($"Arquivo descriptografado salvo como: {outputFile}");
            Console.WriteLine($"Trilhos utilizados: {rails}");
            Console.WriteLine($"Permutação de trilhos: [{string.Join(", ", railPermutation)}]");
        }

        /// <summary>
        /// Gera um salt aleatório usando gerador criptograficamente seguro
        /// </summary>
        static byte[] GenerateRandomSalt()
        {
            using RNGCryptoServiceProvider rng = new();
            byte[] salt = new byte[SALT_SIZE];
            rng.GetBytes(salt);
            return salt;
        }

        /// <summary>
        /// Deriva número de trilhos e permutação usando PBKDF2
        /// Esta é a função de derivação de chaves exigida no trabalho
        /// </summary>
        static (int rails, int[] railPermutation) DeriveRailsAndPermutation(string password, byte[] salt)
        {
            using Rfc2898DeriveBytes pbkdf2 = new(password, salt, ITERATIONS);

            // Deriva um byte para determinar o número de trilhos
            byte[] railsByte = pbkdf2.GetBytes(1);
            int rails = MIN_RAILS + (railsByte[0] % (MAX_RAILS - MIN_RAILS + 1));

            // Deriva bytes para criar permutação dos trilhos
            byte[] permutationBytes = pbkdf2.GetBytes(rails);
            int[] railPermutation = CreateRailPermutation(rails, permutationBytes);

            return (rails, railPermutation);
        }

        /// <summary>
        /// Cria permutação dos trilhos baseada nos bytes derivados da chave
        /// Melhoria: torna a ordem dos trilhos imprevisível sem a chave correta
        /// </summary>
        static int[] CreateRailPermutation(int numRails, byte[] permutationBytes)
        {
            // Cria lista sequencial dos índices dos trilhos
            List<int> railIndices = Enumerable.Range(0, numRails).ToList();
            int[] result = new int[numRails];

            // Embaralha usando os bytes derivados da chave
            for (int i = 0; i < numRails; i++)
            {
                int randomIndex = permutationBytes[i] % railIndices.Count;
                result[i] = railIndices[randomIndex];
                railIndices.RemoveAt(randomIndex);
            }

            return result;
        }

        /// <summary>
        /// Rail Fence tradicional com permutação de trilhos
        /// Aplica permutação na ordem de leitura dos trilhos
        /// </summary>
        static string RailFenceEncryptWithPermutation(string plaintext, int numRails, int[] railPermutation)
        {
            if (numRails == 1) return plaintext;

            char[,] rails = new char[numRails, plaintext.Length];

            // Preenche as trilhas em padrão zigue-zague
            int currentRail = 0;
            bool goingDown = true;

            for (int i = 0; i < plaintext.Length; i++)
            {
                rails[currentRail, i] = plaintext[i];

                if (currentRail == 0)
                    goingDown = true;
                else if (currentRail == numRails - 1)
                    goingDown = false;

                currentRail += goingDown ? 1 : -1;
            }

            // Lê os trilhos na ordem da permutação (não sequencial)
            StringBuilder result = new();
            for (int i = 0; i < numRails; i++)
            {
                int railIndex = railPermutation[i]; // Usa ordem permutada
                for (int j = 0; j < plaintext.Length; j++)
                {
                    if (rails[railIndex, j] != '\0')
                        result.Append(rails[railIndex, j]);
                }
            }

            return result.ToString();
        }

        /// <summary>
        /// Rail Fence descriptografia com permutação
        /// Processo inverso da criptografia
        /// </summary>
        static string RailFenceDecryptWithPermutation(string ciphertext, int numRails, int[] railPermutation)
        {
            if (numRails == 1) return ciphertext;

            // Cria as trilhas
            char[,] rails = new char[numRails, ciphertext.Length];

            // Marca as posições que serão preenchidas (padrão zigue-zague)
            int currentRail = 0;
            bool goingDown = true;

            for (int i = 0; i < ciphertext.Length; i++)
            {
                rails[currentRail, i] = '*'; // Marca posição

                if (currentRail == 0)
                    goingDown = true;
                else if (currentRail == numRails - 1)
                    goingDown = false;

                currentRail += goingDown ? 1 : -1;
            }

            // Preenche trilhos na ordem da permutação
            int index = 0;
            for (int i = 0; i < numRails; i++)
            {
                int railIndex = railPermutation[i]; // Usa ordem permutada
                for (int j = 0; j < ciphertext.Length; j++)
                {
                    if (rails[railIndex, j] == '*' && index < ciphertext.Length)
                    {
                        rails[railIndex, j] = ciphertext[index++];
                    }
                }
            }

            // Reconstrói seguindo o padrão zigue-zague original
            StringBuilder result = new();
            currentRail = 0;
            goingDown = true;

            for (int i = 0; i < ciphertext.Length; i++)
            {
                result.Append(rails[currentRail, i]);

                if (currentRail == 0)
                    goingDown = true;
                else if (currentRail == numRails - 1)
                    goingDown = false;

                currentRail += goingDown ? 1 : -1;
            }

            return result.ToString();
        }

        /// <summary>
        /// Gera o nome do arquivo criptografado
        /// </summary>
        static string GetEncryptedFileName(string inputFile)
        {
            var directory = Path.GetDirectoryName(inputFile);
            var fileName = Path.GetFileNameWithoutExtension(inputFile);
            var extension = Path.GetExtension(inputFile);

            var newFileName = $"{fileName}_cifrado{extension}";
            return string.IsNullOrEmpty(directory) ? newFileName : Path.Combine(directory, newFileName);
        }

        /// <summary>
        /// Gera o nome do arquivo descriptografado
        /// </summary>
        static string GetDecryptedFileName(string inputFile)
        {
            var directory = Path.GetDirectoryName(inputFile);
            var fileName = Path.GetFileNameWithoutExtension(inputFile);
            var extension = Path.GetExtension(inputFile);

            if (fileName.EndsWith("_cifrado", StringComparison.Ordinal))
            {
                fileName = fileName[..^"_cifrado".Length];
            }

            var newFileName = $"{fileName}_decifrado{extension}";
            return string.IsNullOrEmpty(directory) ? newFileName : Path.Combine(directory, newFileName);
        }
    }
}