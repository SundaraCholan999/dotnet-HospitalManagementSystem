using System;
using System.Security.Cryptography;
using System.Text;

namespace HospitalManagementSystem_MiniProject.CommonFunctions
{
    public static class PasswordHashing
    {
        // Name of the environment variable that must contain the passphrase
        private const string EnvVarName = "PASSWORD_ENCRYPTION_KEY";

        // Reads the environment variable and derives a 256-bit key using SHA256
        private static byte[] GetKey()
        {
            var keyString = Environment.GetEnvironmentVariable(EnvVarName);
            if (string.IsNullOrWhiteSpace(keyString))
            {
                throw new InvalidOperationException($"Environment variable '{EnvVarName}' is not set. Set it to a passphrase used for encryption.");
            }

            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(keyString)); // 32 bytes
        }

        // Encrypts a plaintext password and returns base64( IV + ciphertext )
        public static string EncryptPassword(string plainPassword)
        {
            if (plainPassword == null) return null;

            var key = GetKey();

            using var aes = Aes.Create();
            aes.Key = key;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            var plainBytes = Encoding.UTF8.GetBytes(plainPassword);
            var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            // Prepend IV to the ciphertext
            var result = new byte[aes.IV.Length + cipherBytes.Length];
            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);

            return Convert.ToBase64String(result);
        }

        // Decrypts a value produced by EncryptPassword
        public static string DecryptPassword(string encryptedValue)
        {
            if (encryptedValue == null) return null;

            var fullCipher = Convert.FromBase64String(encryptedValue);
            var key = GetKey();

            // Extract IV (first 16 bytes for AES) and ciphertext
            var iv = new byte[16];
            Array.Copy(fullCipher, 0, iv, 0, iv.Length);
            var cipher = new byte[fullCipher.Length - iv.Length];
            Array.Copy(fullCipher, iv.Length, cipher, 0, cipher.Length);

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            var plainBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);
            return Encoding.UTF8.GetString(plainBytes);
        }
    }
}
