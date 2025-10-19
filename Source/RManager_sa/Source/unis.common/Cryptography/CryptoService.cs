using System;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace unis.common
{
    public class CryptoService
    {
      
        // SHA 256
        public static string CreateSaltedSHA256(string source)
        {
            string cryptResult;
            byte[] data = Common.GetBytes(source);// Encoding.UTF8.GetBytes(source);
            using (HashAlgorithm sha = new SHA256Managed())
            {
                byte[] encryptedBytes = sha.TransformFinalBlock(data, 0, data.Length);
                //string s = Convert.ToBase64String(sha.Hash);  // base 64 string
                cryptResult = BitConverter.ToString(sha.Hash);
                cryptResult = cryptResult.Replace("-", "");
            }
            return cryptResult;
            

            /* 다른 방법  
            string cryptResult;
            // Get the source  
            byte[] pwdBytes = Encoding.UTF8.GetBytes(source);
            System.Security.Cryptography.SHA256Managed sha256 = new System.Security.Cryptography.SHA256Managed();
            byte[] outputBytes = sha256.ComputeHash(pwdBytes);
            cryptResult = BitConverter.ToString(outputBytes);
            cryptResult = cryptResult.Replace("-", "");
            return cryptResult;
            */

            /* 다른 방법  
            // Get the source  
            byte[] pwdBytes = Encoding.UTF8.GetBytes(source);
            System.Security.Cryptography.SHA256Managed sha256 = new System.Security.Cryptography.SHA256Managed();
            byte[] outputBytes = sha256.ComputeHash(pwdBytes);
            string strOutput = Convert.ToBase64String(outputBytes);      
            */

            /* 다른 방법           
            byte[] result;
            string salted = username+pass;
            byte[] bytes = new byte[salted.Length * sizeof(char)];
            System.Buffer.BlockCopy(salted.ToCharArray(), 0, bytes, 0, bytes.Length);

            using (SHA256 shaM = new SHA256Managed())
                result = shaM.ComputeHash(bytes);

            string hex = BitConverter.ToString(result);
            hex = hex.Replace("-", "");

            return hex;
             */
            
        }
              

        public static string GetMD5Hash(string input)
        {
            if (String.IsNullOrEmpty(input))
                return String.Empty;

            // step 1, calculate MD5 hash from input
            MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
            byte[] hash = md5.ComputeHash(inputBytes);

            // step 2, convert byte array to hex string
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                sb.Append(hash[i].ToString("x2"));
            }
            return sb.ToString();
        }

        public static string GetHMACSHA256(string unicodeStr, string salt)
        {
            //string unicodeString = "미잘";
            //string salt = "말";
            byte[] ansi = Encoding.Default.GetBytes(unicodeStr);
            byte[] utf8 = Encoding.Convert(Encoding.Default, Encoding.UTF8, ansi);
            System.Security.Cryptography.HMACSHA256 sha256 = new System.Security.Cryptography.HMACSHA256();
            byte[] hashAnsi, hashUtf8; sha256.Key = Encoding.Default.GetBytes(salt);
            hashAnsi = sha256.ComputeHash(ansi);
            sha256.Key = Encoding.UTF8.GetBytes(salt);
            hashUtf8 = sha256.ComputeHash(utf8);
            Console.Write("BYTE-A: ");
            PrintByteArray(ansi);
            Console.Write("BYTE-U: ");
            PrintByteArray(utf8);
            Console.Write("HASH-A: ");
            PrintByteArray(hashAnsi);
            Console.Write("HASH-U: ");
            PrintByteArray(hashUtf8);
            Console.ReadLine();

            return "";
        }
        private static void PrintByteArray(byte[] array)
        {
            int i; for (i = 0; i < array.Length; i++)
            {
                Console.Write(String.Format("{0:X2}", array[i])); if ((i % 4) == 3) Console.Write(" ");
            }
            Console.WriteLine();
        }



        ///////////////////////////////////////////////////////////////////////////////////////////////////








        private SymmetricAlgorithm m_cryptoService;

        public enum SymmProvEnum : int
        {
            DES, RC2, Rijndael
        }

        public CryptoService(SymmProvEnum NetSelected)
        {
            switch (NetSelected)
            {
                case SymmProvEnum.DES:
                    m_cryptoService = new DESCryptoServiceProvider();
                    break;
                case SymmProvEnum.RC2:
                    m_cryptoService = new RC2CryptoServiceProvider();
                    break;
                case SymmProvEnum.Rijndael:
                    m_cryptoService = new RijndaelManaged();
                    break;
            }
        }

        public string Encrypting(string Source, string Key)
        {
            byte[] bytIn = System.Text.ASCIIEncoding.ASCII.GetBytes(Source);
            // create a MemoryStream so that the process can be done without I/O files
            System.IO.MemoryStream ms = new System.IO.MemoryStream();

            byte[] bytKey = GetLegalKey(Key);

            // set the private key
            m_cryptoService.Key = bytKey;
            m_cryptoService.IV = bytKey;

            // create an Encryptor from the Provider Service instance
            ICryptoTransform encrypto = m_cryptoService.CreateEncryptor();

            // create Crypto Stream that transforms a stream using the encryption
            CryptoStream cs = new CryptoStream(ms, encrypto, CryptoStreamMode.Write);

            // write out encrypted content into MemoryStream
            cs.Write(bytIn, 0, bytIn.Length);
            cs.FlushFinalBlock();

            // get the output and trim the '\0' bytes
            byte[] bytOut = ms.GetBuffer();
            int i = 0;
            for (i = 0; i < bytOut.Length; i++)
                if (bytOut[i] == 0)
                    break;

            // convert into Base64 so that the result can be used in xml
            return System.Convert.ToBase64String(bytOut, 0, i);
        }

        public string Decrypting(string Source, string Key)
        {
            // convert from Base64 to binary
            byte[] bytIn = System.Convert.FromBase64String(Source);
            // create a MemoryStream with the input
            System.IO.MemoryStream ms = new System.IO.MemoryStream(bytIn, 0, bytIn.Length);

            byte[] bytKey = GetLegalKey(Key);

            // set the private key
            m_cryptoService.Key = bytKey;
            m_cryptoService.IV = bytKey;

            // create a Decryptor from the Provider Service instance
            ICryptoTransform encrypto = m_cryptoService.CreateDecryptor();

            // create Crypto Stream that transforms a stream using the decryption
            CryptoStream cs = new CryptoStream(ms, encrypto, CryptoStreamMode.Read);

            // read out the result from the Crypto Stream
            System.IO.StreamReader sr = new System.IO.StreamReader(cs);
            return sr.ReadToEnd();
        }

        private byte[] GetLegalKey(string Key)
        {
            string sTemp;
            if (m_cryptoService.LegalKeySizes.Length > 0)
            {
                int lessSize = 0, moreSize = m_cryptoService.LegalKeySizes[0].MinSize;
                // key sizes are in bits
                while (Key.Length * 8 > moreSize)
                {
                    lessSize = moreSize;
                    moreSize += m_cryptoService.LegalKeySizes[0].SkipSize;
                }
                sTemp = Key.PadRight(moreSize / 8, ' ');
            }
            else
                sTemp = Key;

            // convert the secret key to byte array
            return ASCIIEncoding.ASCII.GetBytes(sTemp);
        }







        /*
         *  RSA 암호화
         *         public CryptoService()
        {
        }
        // max size - byte array: 117
        public  string EncryptStringUsingRegistryKey(string encryptValue, string publicKey)
        {
            // This is the variable that will be returned to the user
            string encryptedValue = string.Empty;

            // Make sure user supplied a value for the registry key
            if (string.IsNullOrEmpty(publicKey))
                throw new ArgumentNullException("You must provide the name of the registry key for the public key");

            // Create the CspParameters object which is used to create the RSA provider
            // without it generating a new private/public key.
            // Parameter value of 1 indicates RSA provider type - 13 would indicate DSA provider
            CspParameters csp = new CspParameters(1);

            // Registry key name containing the RSA private/public key
            csp.KeyContainerName = publicKey;

            // Supply the provider name
            csp.ProviderName = "Microsoft Strong Cryptographic Provider";

            try
            {
                //Create new RSA object passing our key info
                RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(csp);

                // Before encrypting the value we must convert it over to byte array
                byte[] bytesToEncrypt = System.Text.Encoding.UTF8.GetBytes(encryptValue);

                // Encrypt our byte array. The false parameter has to do with 
                // padding (not to clear on this point but you can look it up and decide which is better for your use)
                byte[] bytesEncrypted = rsa.Encrypt(bytesToEncrypt, false);

                // Extract our encrypted byte array into a string value to return to our user
                encryptedValue = Convert.ToBase64String(bytesEncrypted);
            }
            catch (CryptographicException cex)
            {
                Console.WriteLine(cex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return encryptedValue;

        }

        public  string DecryptStringUsingRegistryKey(string decryptValue, string privateKey)
        {
            // This is the variable that will be returned to the user
            string decryptedValue = string.Empty;

            // Make sure user supplied a value for the registry key
            if (string.IsNullOrEmpty(privateKey))
                throw new ArgumentNullException("You must provide the name of the registry key for the public key");

            // Create the CspParameters object which is used to create the RSA provider
            // without it generating a new private/public key.
            // Parameter value of 1 indicates RSA provider type - 13 would indicate DSA provider
            CspParameters csp = new CspParameters(1);

            // Registry key name containing the RSA private/public key
            csp.KeyContainerName = privateKey;

            // Supply the provider name
            csp.ProviderName = "Microsoft Strong Cryptographic Provider";

            try
            {
                //Create new RSA object passing our key info
                RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(csp);

                // Before decryption we must convert this ugly string into a byte array
                byte[] valueToDecrypt = Convert.FromBase64String(decryptValue);

                // Decrypt the passed in string value - Again the false value has to do with padding
                byte[] plainTextValue = rsa.Decrypt(valueToDecrypt, false);

                // Extract our decrypted byte array into a string value to return to our user
                decryptedValue = System.Text.Encoding.UTF8.GetString(plainTextValue);

            }
            catch (CryptographicException cex)
            {
                Console.WriteLine(cex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return decryptedValue;
        }

         * */



        /* Aes 암호화 사용법
        public static void Main()
        {
            try
            {

                string original = "Here is some data to encrypt!";

                // Create a new instance of the AesCryptoServiceProvider 
                // class.  This generates a new key and initialization  
                // vector (IV). 
                using (AesCryptoServiceProvider myAes = new AesCryptoServiceProvider())
                {

                    // Encrypt the string to an array of bytes. 
                    byte[] encrypted = EncryptStringToBytes_Aes(original, myAes.Key, myAes.IV);

                    // Decrypt the bytes to a string. 
                    string roundtrip = DecryptStringFromBytes_Aes(encrypted, myAes.Key, myAes.IV);

                    //Display the original data and the decrypted data.
                    Console.WriteLine("Original:   {0}", original);
                    Console.WriteLine("Round Trip: {0}", roundtrip);
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("Error: {0}", e.Message);
            }
        }
         * */

        static byte[] EncryptStringToBytes_Aes(string plainText, byte[] Key, byte[] IV)
        {
            // Check arguments. 
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("plainText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("Key");
            byte[] encrypted;
            // Create an AesCryptoServiceProvider object 
            // with the specified key and IV. 
            using (AesCryptoServiceProvider aesAlg = new AesCryptoServiceProvider())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for encryption. 
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {

                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }


            // Return the encrypted bytes from the memory stream. 
            return encrypted;

        }

        static string DecryptStringFromBytes_Aes(byte[] cipherText, byte[] Key, byte[] IV)
        {
            // Check arguments. 
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");

            // Declare the string used to hold 
            // the decrypted text. 
            string plaintext = null;

            // Create an AesCryptoServiceProvider object 
            // with the specified key and IV. 
            using (AesCryptoServiceProvider aesAlg = new AesCryptoServiceProvider())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for decryption. 
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {

                            // Read the decrypted bytes from the decrypting stream 
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }

            }

            return plaintext;
        }

        /// <summary>
        /// Encrpt data with a private key. Allows for decryption
        /// Max 2,147,483,647 characters ( 2 Gb )
        /// </summary>
        /// <param name="data">Data to encrypt</param>
        /// <param name="key">Key to encrpt with (8 bytes)</param>
        /// <param name="IV">IV to encrypt with (8 bytes)</param>
        /// <returns>Encrypted data</returns>
        public static byte[] Encrypt_des(byte[] data, byte[] key, byte[] IV)
        {
            MemoryStream writer = new MemoryStream();
            writer.SetLength(0);

            DESCryptoServiceProvider crypto = new DESCryptoServiceProvider();
            crypto.Padding = System.Security.Cryptography.PaddingMode.PKCS7;

            CryptoStream encStream = new CryptoStream(writer, crypto.CreateEncryptor(key, IV), CryptoStreamMode.Write);

            encStream.Write(data, 0, data.Length);
            encStream.FlushFinalBlock();

            byte[] b = new byte[writer.Length];
            writer.Position = 0;
            writer.Read(b, 0, (int)writer.Length);

            encStream.Close();
            writer.Close();

            return b;
        }

        /// <summary>
        /// Decrpt data with a private key.
        /// Max 2,147,483,647 characters ( 2 Gb )
        /// </summary>
        /// <param name="data">Data to decrypt</param>
        /// <param name="key">Key to decrypt with (8 bytes)</param>
        /// <param name="IV">IV to decrypt with (8 bytes)</param>
        /// <returns>Decrypted data</returns>
        public static Stream Decrypt_des(byte[] data, byte[] key, byte[] IV)
        {
            MemoryStream writer = new MemoryStream();
            writer.SetLength(0);

            DESCryptoServiceProvider crypto = new DESCryptoServiceProvider();
            crypto.Padding = System.Security.Cryptography.PaddingMode.PKCS7;

            CryptoStream encStream = new CryptoStream(writer, crypto.CreateDecryptor(key, IV), CryptoStreamMode.Write);

            encStream.Write(data, 0, data.Length);
            encStream.FlushFinalBlock();

            writer.Position = 0;
            return writer;
        }

    }
}
